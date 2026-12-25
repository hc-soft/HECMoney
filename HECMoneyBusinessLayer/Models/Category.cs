using HECMoney.BusinessLayer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{
    [System.Flags]
    public enum CategoryType
    {
        debit=1,
        credit=2
    }
    public class Category : Record
    {
        public Category(Categories categories)
        {
            Id = 0;
            Childs = new List<Category>();
            Path = new string[] { };
            Categories = categories;
        }
        public Categories Categories { get; internal set; }
        public int Id { get; internal set; }
        public string Name { get; set; }
        public Category Parent { get; set; }
        public CategoryType Type { get; set; }

        public int Order { get; set; }

        public int Level { get; set; }

        public List<Category> Childs { get; set; }

        public string[] Path { get; set; }
        
        public override string ToString()
        {
            return string.Join(" : ", Path.Append(Name));
        }

        public Category GetChild(string name, char splitChar=':')
        {
            var categorySplitted = name.Split(splitChar).Select(x=>x.Trim()).ToArray();
            var item = Childs.FirstOrDefault(x => string.Compare(x.Name, categorySplitted[0], true) == 0);
            if (item != null && categorySplitted.Length > 1)
                item = item.GetChild(String.Join(splitChar, categorySplitted.Skip(1)));
            return item;
        }

        public override async Task FillFromReader(Data.IReader reader)
        {
            Id = reader.GetInt32(0);
            Name = reader.GetString(1);
            Type = (CategoryType)reader.GetInt32(2);
            int parentId;
            if (!reader.IsDBNull(3))
            {
                parentId = int.Parse("0" + reader[3].ToString());
                Parent = await Categories.GetCategoryAsync(parentId);
            }
            else Parent = null;
            Level = Parent == null ? 0 : Parent.Level + 1;
            RecordState = RecordStates.no_change;
        }

        public override async Task SaveAsync()
        {
            string query = "";
            var command = Categories.File.Connection.CreateCommand();
            if(Id==0)
            {
                command.CommandText = "INSERT INTO Category (Name, Type, ParentId) VALUES (?,?,?)";
                command.AddParameter("Name", System.Data.DbType.String, Name);
                command.AddParameter("Type", System.Data.DbType.Int32, (int)Type);
                command.AddParameter("ParentId", System.Data.DbType.Int32, Parent==null?null:Parent.Id);
                await command.ExecuteNonQueryAsync();
                Id = Convert.ToInt32( Categories.File.Connection.LastInsertRowId);

            }
            else
            {
                command.CommandText = "UPDATE Category SET Name=?, Type=?, ParentId=? WHERE Id=?";
                command.AddParameter("Name", System.Data.DbType.String, Name);
                command.AddParameter("Type", System.Data.DbType.Int32, (int)Type);
                command.AddParameter("ParentId", System.Data.DbType.Int32, Parent == null ? null : Parent.Id);
                command.AddParameter("Id", System.Data.DbType.Int32, Id);
                await command.ExecuteNonQueryAsync();
            }
            
        }
    }

   
}
