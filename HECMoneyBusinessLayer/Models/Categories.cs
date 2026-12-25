using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{
    public class Categories : IEnumerable<Category>
    {
        private MoneyFile _File;
        private Dictionary<int, Category> _Categories = null;
        private List<Category> _Grouped = null;
        public Categories(MoneyFile file)
        {
            _File = file;
        }

        public Dictionary<int, Category> GetCategories()
        {
            var task = GetCategoriesAsync();
            task.Wait();
            return task.Result;
        }
        public MoneyFile File { get { return _File; } }
        public async Task<Dictionary<int, Category>> GetCategoriesAsync()
        {
            int id;
            string name = "";
            int parentId;
            Category parent = null;
            CategoryType type;
            int typeId;
            if (_Categories == null)
            {
                _Categories = new Dictionary<int, Category>();
                var command = _File.Connection.CreateCommand();
                command.CommandText = "SELECT Id, Name, Type, ParentId FROM Category ORDER BY ParentId, Name";
                using (var reader = await command.ExecuteReaderAsync(System.Data.CommandBehavior.Default))
                {
                    while (await reader.ReadAsync())
                    {
                        var newItem = new Category(this);
                        await newItem.FillFromReader(reader);
                        _Categories.Add(newItem.Id, newItem);
                    }
                }
                // Group Categories :
                _Grouped = new List<Category>();
                int level = 1;
                foreach (var cat in ParentCategories)
                {
                    cat.Level = level;
                    _Grouped.Add(cat);
                    ProcessChilds(cat, level + 1);
                }
            }
            return _Categories;
        }



        

        public Category[] ParentCategories
        {
            get
            {
                if (_Categories == null) GetCategories();
                return _Categories.Values.OrderBy(x => x.Type == CategoryType.credit ? 1 : 2).Where(x => x.Parent == null).ToArray();
            }
        }

        /// <summary>
        /// Read categories again and get the first level for a type
        /// </summary>
        public async Task<Category[]> GetParentCategoriesAsync(CategoryType? type)
        {
            _Categories = null;
            await GetCategoriesAsync();
            return ParentCategories.Where(x => type == null || x.Type == type).ToArray();
        }

        /// <summary>
        /// Delete a category. Operations that use it are kept, without category
        /// </summary>
        /// <param name="category">Category to delete</param>
        /// <param name="withChilds">true to delete child categories too, false to refuse if there are some</param>
        public async Task DeleteAsync(Category category, bool withChilds = false)
        {
            if (category.Childs.Count > 0 && !withChilds) throw new ApplicationException($"Category {category.Name} has child categories");
            foreach (var child in category.Childs.ToArray())
            {
                await DeleteAsync(child, true);
            }
            foreach (var query in new string[] { "UPDATE Operation SET CategoryId=NULL WHERE CategoryId=?",
                                                 "DELETE FROM OperationCategory WHERE CategoryId=?",
                                                 "DELETE FROM Category WHERE Id=?" })
            {
                await _File.Connection.ExecuteNonQueryAsync(query, new Data.Parameters().Add("Id", System.Data.DbType.Int32, category.Id));
            }
            _Categories = null;
        }

        public Category[] GroupedCategories
        {
            get
            {
                if (_Categories == null) GetCategories();
                return _Grouped.ToArray();
            }
        }

        private void ProcessChilds(Category cat, int level)
        {
            cat.Childs.Clear();

            foreach (var c in _Categories.Values.Where(x => x.Parent != null && x.Parent.Id == cat.Id))
            {
                c.Path = cat.Path.Union(new string[] { cat.Name }).ToArray();
                cat.Childs.Add(c);
                c.Level = level;
                _Grouped.Add(c);
                ProcessChilds(c, level + 1);
            }
        }

        public Category this[int id]
        {
            get
            {
                if (_Categories == null)
                {
                    var task = GetCategoriesAsync();
                    task.Wait();
                }
                if (_Categories.ContainsKey(id))
                    return _Categories[id];
                else
                    return null;
            }
        }
        public Category this[string name]
        {
            get
            {
                if (_Categories == null)
                {
                    var task = GetCategoriesAsync();
                    task.Wait();
                }

                var item = _Categories.Values.FirstOrDefault(x => string.Compare(x.Name, name, true) == 0);
                return item;

            }
        }
        /// <summary>
        /// Get Category from his name (if have : search in Chids)
        /// </summary>
        /// <param name="name">Category name</param>
        /// <param name="splitChar">Split char for sub-categories</param>
        /// <returns>Category or null</returns>
        public async Task<Category> GetCategoryAsync(string name, char splitChar = ':')
        {
            if (_Categories == null) await GetCategoriesAsync();

            string[] categorySplitted = name.Split(splitChar);

            var item = _Categories.Values.FirstOrDefault(x => string.Compare(x.Name, categorySplitted[0], true) == 0);
            if (item != null && categorySplitted.Length > 1)
            {
                item = item.GetChild(string.Join(splitChar, categorySplitted.Skip(1)));
            }
            return item;
        }
        /// <summary>
        /// Get Category rom his id
        /// </summary>
        /// <param name="id">Id of category</param>
        /// <returns>Category or null</returns>
        public async Task<Category> GetCategoryAsync(int id)
        {
            if (_Categories == null) await GetCategoriesAsync();
            if (_Categories.ContainsKey(id))
                return _Categories[id];
            else
                return null;
        }

        public async Task<Category> AddAsync(string name, CategoryType type, Category parent)
        {
            if (_Categories == null) await GetCategoriesAsync();
            var exists = await GetCategoryAsync(name);
            if (exists != null)
                return exists;
            else
            {

                var newItem = new Category(this) { Id = 0, Name = name, Type = type, Parent = parent };
                return newItem;
            }
        }

        public IEnumerator<Category> GetEnumerator()
        {
            if (_Categories == null) GetCategories();
            return _Grouped.GetEnumerator();
        }

        public async Task<Category> CreateRecurseAsync(string name, CategoryType type, char splitChar=':')
        {
            //await File.Connection.BeginTransactionAsync();
            var splitted = name.Split(splitChar);
            Category parent=null, newCategory=null;
            foreach(var c in splitted)
            {
                newCategory = await GetCategoryAsync(c);
                if (newCategory == null)
                {
                    newCategory = await CreateAsync(c, type, parent);
                }
                parent = newCategory;
            }
            return newCategory;
        }

        public async Task<Category> CreateAsync(string name, CategoryType type, Category parent=null)
        {
            var newCategory = new Category(this) { Name = name, Type = type, Parent = parent, Level = parent == null ? 1 : parent.Level + 1 };
            await newCategory.SaveAsync();
            _Categories.Add(newCategory.Id, newCategory);
            if (parent == null) _Grouped.Add(newCategory);
            else parent.Childs.Add(newCategory);
            return newCategory;

        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            throw new NotImplementedException();
        }
    }
}
