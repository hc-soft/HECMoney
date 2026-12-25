using HECMoney.BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.Controls
{
    public  class CategoryComboBox : ComboBox
    {
        /// <summary>
        ///  Manage a Combo box Category item
        /// </summary>
        public class CategoryComboBoxItem
        {
            public CategoryComboBoxItem(string header = null, Category category = null)
            {
                Category = category;
                Header = header;
                Index = -1;
                Split = false;
            }
            public Category Category { get; set; }
            public string Header { get; set; }
            public bool Split { get; set; }
            public string FullName
            {
                get
                {
                    if (Category == null) return "";
                    return string.Join(" : ", Category.Path.Union(new string[] { Category.Name }));
                }
            }
            public string ListDisplayName
            {
                get
                {
                    if (Category == null) return Header;
                    else return (Category.Parent != null ? "    : " : "") + Category.Name;
                }
            }
            public int Index { get; set; }
            public override string ToString()
            {
                if (Category != null)
                    return FullName;
                else
                    return Header;
            }
        }
        CategoryType _CategoryType = CategoryType.credit | CategoryType.debit;
        private List<CategoryComboBoxItem> _Items = null;
        private Categories _Categories = null;
        private bool _Invalidate = false;
        private bool _AddMultiCategories = false;
        private CategoryComboBoxItem _MultiCategoryItem = null;
        public CategoryComboBox(): base()
        {
            CategoryType = CategoryType.debit | CategoryType.credit;
            DrawMode = DrawMode.OwnerDrawFixed;
            DrawItem += CategoryComboBox_DrawItem;
            TextChanged += CategoryComboBox_TextChanged;
        }
     

        public Categories Categories
        {
            get { return _Categories; }
            set { _Categories = value; RefreshCategories(); }
        }
        
        public Category SelectedCategory
        {
            get
            {
                var selectedItem = SelectedItem as CategoryComboBoxItem;
                if (selectedItem != null)
                    return selectedItem.Category;
                else
                    return null;
            }
            set
            {
                if (value == null)
                {
                    SelectedItem = null;
                }
                else
                {
                    if (Items.Count == 0 && _Items.Count > 0) RefreshCategories();
                    var found = _Items.FirstOrDefault(x => x.Category != null && x.Category.Id == value.Id);
                    if (found != null)
                        SelectedIndex = found.Index;
                    else
                        SelectedIndex = -1;
                }
                

            }
        }

        [Browsable(true)]
        [DefaultValue(null)]
        [Category("Behavior")]
        [Description("Define Label for Multi-Categorie. If null, not add this Multi-Category item")]
        public string MultiCategoriesLabel
        {
            get { if (_MultiCategoryItem == null) return null; else return _MultiCategoryItem.Header ; }
            set {
                if (string.IsNullOrEmpty(value)) _MultiCategoryItem = null;
                else _MultiCategoryItem=new(header:value); RefreshCategories(); }
        }

        [Browsable(true)]
        [DefaultValue(0)]
        [Category("Data")]
        [Description("Define Type of Operation (credit or debit)")]
        public CategoryType CategoryType
        {
            get { return _CategoryType; }
            set { _CategoryType = value; RefreshCategories(); }
        }
        public void RefreshCategories()
        {
            int itemIndex;
            _Invalidate = true;
            CategoryComboBoxItem newItem;
            try
            {
                Items.Clear();
                _Items = new List<CategoryComboBoxItem>();
                AutoCompleteCustomSource = new AutoCompleteStringCollection();

                Category currentSelection = SelectedCategory;

                if (_Categories == null) return;


                if(_MultiCategoryItem!=null)
                    itemIndex = Items.Add(_MultiCategoryItem);


                if ((_CategoryType & CategoryType.credit) != 0)
                {
                    Items.Add(new CategoryComboBoxItem("Revenues"));
                    foreach (var c in _Categories.GroupedCategories.Where(x => (x.Type & CategoryType.credit) != 0))
                    {
                        newItem = new CategoryComboBoxItem(category: c);
                        _Items.Add(newItem);
                        AutoCompleteCustomSource.Add(newItem.FullName);
                        itemIndex = Items.Add(newItem);
                        newItem.Index = itemIndex;
                        
                    }
                }
                if ((_CategoryType & CategoryType.debit) != 0)
                {
                    Items.Add(new CategoryComboBoxItem("Expenses"));
                    foreach (var c in _Categories.GroupedCategories.Where(x => (x.Type & CategoryType.debit) != 0))
                    {
                        newItem = new CategoryComboBoxItem(category: c);
                        _Items.Add(newItem);
                        AutoCompleteCustomSource.Add(newItem.FullName);
                        itemIndex = Items.Add(newItem);
                        newItem.Index = itemIndex;
                        
                    }
                }
                if (currentSelection != null) SelectedCategory = currentSelection;
            }
            catch (Exception err)
            {
                throw err;
            }
            finally
            { _Invalidate = false; }
        }

        private void CategoryComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            var comboBox = sender as ComboBox;

            if (comboBox == null) return;
            var headerFont = new Font(comboBox.Font, FontStyle.Bold);

            CategoryComboBoxItem item = null;

            if (e.Index > -1)
                item = comboBox.Items[e.Index] as CategoryComboBoxItem;
            e.DrawBackground();
            if (item != null)
            {

                var size = TextRenderer.MeasureText(e.Graphics, item.ListDisplayName, item.Category != null ? comboBox.Font : headerFont);
                TextRenderer.DrawText(e.Graphics, item.ListDisplayName, item.Category != null ? comboBox.Font : headerFont, e.Bounds, e.ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                if (item.Category == null && !e.State.HasFlag(DrawItemState.ComboBoxEdit)) //Index of separator
                    e.Graphics.DrawLine(Pens.Black, e.Bounds.Left + size.Width, e.Bounds.Top + (e.Bounds.Height / 2),
                        e.Bounds.Right, e.Bounds.Top + (e.Bounds.Height / 2));
            }

        }

        private void CategoryComboBox_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void CategoryComboBox_TextChanged(object sender, EventArgs e)
        {
            if (_Invalidate || _Categories == null || _Items == null) return;

            var find = _Items.FirstOrDefault(x => x.FullName.ToLower().StartsWith(Text.ToLower()));
            if (find != null)
            {
                try
                {
                    _Invalidate = true;
                    Text = find.FullName;
                    SelectionStart = Text.Length;
                }
                finally
                {
                    _Invalidate = false;
                }
            }
        }

        protected virtual void OnValueChanged(EventArgs eventargs)
        {

        }

    }
}
