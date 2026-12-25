using HECMoney.BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{

    public class OperationCategoryItem : IComparable<OperationCategoryItem>
    {
        private Currency _Amount = null;
       
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public string Memo { get; set; }

        [JsonPropertyName("Amount")]
        public int AmountValue { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public Currency Amount { get; set; }

        public int Index { get; set; }


        public int CompareTo(OperationCategoryItem? other)
        {
            int ret;
            if (other == null) return 1;
            if (CategoryId == other.CategoryId)
            {
                ret = Memo.CompareTo(other.Memo);
                if (ret == 0)
                {
                    return Amount.CompareTo(other.Amount);

                }
                else
                    return ret;
            }
            else
                return CategoryId.CompareTo(other.CategoryId);
        }
        public override string ToString()
        {
            return $"{Category.Name}={Amount}";
        }

        public override bool Equals(object? obj)
        {
            var objItem = obj as OperationCategoryItem;
            if (objItem == null) return false;

            if (CategoryId != objItem.CategoryId) return false;
            if (Amount != objItem.Amount) return false;
            if (Memo != objItem.Memo) return false;
            
            
            return true;
        }
    }

    public class OperationCategory : IComparable<OperationCategory>
    {
        private Category _Category = null;
        private List<OperationCategoryItem> _Items;
        private Operation _Operation = null;
        public OperationCategory(Operation operation)
        {
            _Operation = operation;
            //if (json != null)
            //    SetItemsAsync(json);
            //else
            _Items = null;
            _Category = null;

        }
        public OperationCategory(Operation operation, Category category)
        {
            _Operation = operation;
            _Items = null;
            _Category = category;

        }

        public OperationCategory(OperationCategory category)
        {
            if (category != null)
            {
                _Operation = category.Operation;

                if (category.Items != null)
                    _Items = new List<OperationCategoryItem>(category.Items);
                else _Items = null;
                _Category = category.Category;
            }
            else
            {
                _Operation = null;
                _Category = null;
                _Items = null;
            }

        }

        public async Task SetItemsAsync(string json)
        {
            _Items = JsonSerializer.Deserialize<List<OperationCategoryItem>>(json);
            foreach(var i in _Items)
            {
                if (i.Category==null && i.CategoryId>0)
                {
                    i.Category = await _Operation.Account.File.Categories.GetCategoryAsync(i.CategoryId);
                }
                if (i.Amount==null)
                {
                    i.Amount = new Currency(i.AmountValue, _Operation.Account.CurrencyUnit);
                }
            }
        }

        public Category Category { 
            get
            {
                if (_Category==null && CategoryId.HasValue && CategoryId.Value>0)
                {
                    var task = _Operation.Account.File.Categories.GetCategoryAsync(CategoryId.Value);
                    task.Wait();
                    _Category = task.Result;
                }
                return _Category;
            }
            set
            {
                _Category = value;
                _Items = null;
            }
        }
        public Operation Operation {  get { return _Operation; } }
        public bool SingleCategory {  get { return _Items == null; } }
        public OperationCategoryItem AddDetail(Category category, Currency amount, string memo)
        {
            if (_Items == null) _Items = new List<OperationCategoryItem>();
            var newItem = new OperationCategoryItem() { Category = category, CategoryId = category.Id, Amount = amount, Memo = memo, Index=_Items.Count };
            _Items.Add(newItem);
            return newItem;

        }
        public int? CategoryId {  get
            {
                if (_Category != null) return _Category.Id;
                else return -1;
            } 
        }
        public void RemoveDetail(int index)
        {
            if (_Items == null) throw new NullReferenceException($"No detail defined");
            if (index >= 0 && index < _Items.Count) _Items.RemoveAt(index);
            for (int i = index; i < _Items.Count; i++)
                _Items[i].Index = i;
        }

        private void ReIndex()
        {
            int index = 0;
            if (_Items != null)
                foreach (var i in _Items)
                {
                    i.Index = index;
                    index++;
                }
        }

        public OperationCategoryItem[] Items
        {
            get {  if (_Items != null) return _Items.ToArray(); else return null; }
            set { if (value == null) _Items = null; else _Items = new List<OperationCategoryItem>(value); ReIndex();  }
        }

        public void Fill(OperationCategory obj)
        {
            Category = obj.Category;
            if (obj._Items != null)
                _Items = new List<OperationCategoryItem>(obj._Items);
            else
                _Items = null;
        }
        
        public int CompareTo(OperationCategory? other)
        {
            if (other == null) return 1;
            if (Category == other.Category)
            {
                if (_Items != null && other.Items == null) return 1;
                else if (_Items == null && other.Items != null) return -1;
                else if (_Items == null && other.Items == null) return 0;
                else if (_Items.Count != other.Items.Length) return _Items.Count - other.Items.Length;
                else
                {
                    for (int i = 0; i < _Items.Count; i++)
                    {
                        var ret = _Items[i].CompareTo(other.Items[i]);
                        if (ret != 0) return ret;
                    }
                }
            }
            else if (Category != null && other.Category == null)
                return 1;
            else if (Category == null && other.Category != null)
                return -1;
            else return Category.Id.CompareTo(other.Category.Id);
            return 0;
        }

        public OperationCategory Clone()
        {
            var o = new OperationCategory(_Operation);
            o.Category = Category;
            o.Items = Items;
            return o;
        }

        public override string ToString()
        {
            if (Category != null)
                return $"{Category.Name}";
            else if (_Items == null)
                return "No Category";
            else
                return $"{_Items.Count} Categories";
        }
    }
}
