using HECMoney.BusinessLayer.Models;
using HECMoney.Forms;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HECMoney.Controls
{
    public partial class EditCategory : UserControl
    {
        public class EditCategoryItem
        {
            public EditCategoryItem(string header = null, Category category = null)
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

        private OperationCategory _Category;

        CategoryType _CategoryType = CategoryType.credit | CategoryType.debit;
        private List<EditCategoryItem> _Items = null;
        private Categories _Categories = null;
        private bool _Invalidate = false;
        private EditCategoryItem _SplitDetail = null;
        private Operation _Operation = null;
        private bool _AllowAllocation = true;
        public EditCategory()
        {
            InitializeComponent();

            CategoryType = CategoryType.debit | CategoryType.credit;
        }

        public Operation Operation
        {
            get { return _Operation; }
            set
            {
                _Operation = value;

                if (_Operation != null)
                {
                    Category = _Operation.Category;
                }
                else
                    Category = null;
            }
        }
        public OperationCategory Category
        {
            get
            {
                if (CategoryComboBox.SelectedItem != null)
                {
                    _Category.Category = (CategoryComboBox.SelectedItem as EditCategoryItem).Category;
                }
                return _Category;
            }
            set
            {
                if (value == null)
                {
                    _Category = new OperationCategory(_Operation);
                }
                else
                {
                    _Category = value.Clone();   // Clone to avoid to scratch previous data until save...
                }
                if (!_Category.SingleCategory)
                {

                    CategoryComboBox.SelectedIndex = 0;
                }
                else if (_Category.Category == null)
                    CategoryComboBox.SelectedIndex = -1;
                else
                {
                    var found = _Items.FirstOrDefault(x => x.Category != null && x.Category.Id == _Category.Category.Id);
                    if (found != null)
                    {
                        CategoryComboBox.SelectedIndex = found.Index;
                    }
                    else
                        CategoryComboBox.SelectedIndex = -1;
                }

            }
        }


        public Categories Categories
        {
            get { return _Categories; }
            set
            {
                _Categories = value;
                RefreshCategories();

            }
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
            EditCategoryItem newItem;
            try
            {
                CategoryComboBox.Items.Clear();
                _Items = new List<EditCategoryItem>();
                CategoryComboBox.AutoCompleteCustomSource = new AutoCompleteStringCollection();
                if (_Categories == null) return;


                _SplitDetail = new EditCategoryItem(header: "{Many categories}");
                _SplitDetail.Split = true;
                itemIndex = CategoryComboBox.Items.Add(_SplitDetail);

                CategoryComboBox.SelectedIndex = 0;

                if ((_CategoryType & CategoryType.credit) != 0)
                {
                    CategoryComboBox.Items.Add(new EditCategoryItem("Revenues"));
                    foreach (var c in _Categories.GroupedCategories.Where(x => (x.Type & CategoryType.credit) != 0))
                    {
                        newItem = new EditCategoryItem(category: c);
                        _Items.Add(newItem);
                        CategoryComboBox.AutoCompleteCustomSource.Add(newItem.FullName);
                        itemIndex = CategoryComboBox.Items.Add(newItem);
                        newItem.Index = itemIndex;
                        if (_Category.CategoryId == c.Id)
                            CategoryComboBox.SelectedItem = itemIndex;
                    }
                }
                if ((_CategoryType & CategoryType.debit) != 0)
                {
                    CategoryComboBox.Items.Add(new EditCategoryItem("Expenses"));
                    foreach (var c in _Categories.GroupedCategories.Where(x => (x.Type & CategoryType.debit) != 0))
                    {
                        newItem = new EditCategoryItem(category: c);
                        _Items.Add(newItem);
                        CategoryComboBox.AutoCompleteCustomSource.Add(newItem.FullName);
                        itemIndex = CategoryComboBox.Items.Add(newItem);
                        newItem.Index = itemIndex;
                        if (_Category.CategoryId == c.Id)
                            CategoryComboBox.SelectedItem = itemIndex;
                    }
                }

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

            EditCategoryItem item = null;

            if (e.Index > -1)
                item = comboBox.Items[e.Index] as EditCategoryItem;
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

            var find = _Items.FirstOrDefault(x => x.FullName.ToLower().StartsWith(CategoryComboBox.Text.ToLower()));
            if (find != null)
            {
                try
                {
                    _Invalidate = true;
                    CategoryComboBox.Text = find.FullName;
                    CategoryComboBox.SelectionStart = CategoryComboBox.Text.Length;
                }
                finally
                {
                    _Invalidate = false;
                }
            }
        }
        [Browsable(true)]
        [DefaultValue(0)]
        [Category("Behavior")]
        [Description("Define if button Allocate will be displayed or not")]
        public bool AllowAllocation { get { return _AllowAllocation; } 
            set 
            { 
                _AllowAllocation = value;
                AllocateButton.Visible = value;
            } 
        }
        private void AllocateButton_Click(object sender, EventArgs e)
        {
            try
            {
                var dialog = new AllocationForm();
                dialog.Operation = _Operation;
                if (dialog.ShowDialog() == DialogResult.OK)
                {

                }
            }catch (Exception err)
            {
                MessageBox.Show(err.Message, "Allocate Categories", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        protected virtual void OnValueChanged(EventArgs eventargs)
        {
        }
    }
}
