using HECMoney.BusinessLayer;
using HECMoney.BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.Controls
{
    public class CategoryColumn : DataGridViewColumn
    {
        public CategoryColumn() : base(new CategoryCell())
        { }
        public override DataGridViewCell CellTemplate
        {
            get { return base.CellTemplate; }
            set
            {
                //Ensure that the cell used for the template is a CategoryCell
                if (value?.GetType().IsAssignableFrom(typeof(CategoryCell)) == false)
                {
                    throw new InvalidCastException("Must be a string");
                }
                base.CellTemplate = value;
            }
        }

        
    }

    public class CategoryCell : DataGridViewComboBoxCell
    {

        public CategoryCell() : base() { }
        private Category _OriginalCategory = null;

        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue,
            DataGridViewCellStyle dataGridViewCellStyle)
        {
            base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
            if (DataGridView.EditingControl is CategoryComboBox category)
            {
                if (category.Categories==null) category.Categories = MoneyFile.Current.Categories;
                

                if (this.Value == null)
                    category.SelectedIndex = -1;
                else
                    category.SelectedCategory = this.Value as Category;
                _OriginalCategory = this.Value as Category;
            }
        }

        protected override void OnEnter(int rowIndex, bool throughMouseClick)
        {
            if (throughMouseClick)
            {
                DataGridView.BeginEdit(false);
            }
        }

        public override Type EditType
        {
            get { return typeof(CategoryEditingControl); }
        }

        public override Type ValueType
        {
            get { return typeof(Category); }
        }

        public override object DefaultNewRowValue
        {
            get { return null; }
        }


        public override Type FormattedValueType => base.FormattedValueType;

        public override object ParseFormattedValue(object formattedValue, DataGridViewCellStyle cellStyle, TypeConverter formattedValueTypeConverter, TypeConverter valueTypeConverter)
        {
            return base.ParseFormattedValue(formattedValue, cellStyle, formattedValueTypeConverter, valueTypeConverter);
        }

        protected override object GetFormattedValue(object value, int rowIndex, ref DataGridViewCellStyle cellStyle, TypeConverter valueTypeConverter, TypeConverter formattedValueTypeConverter, DataGridViewDataErrorContexts context)
        {
            try
            {
                //var formatted= base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter, formattedValueTypeConverter, context);
                if (value == null) 
                    return "";
                else
                    return value.ToString();
            }
            catch(Exception err)
            {
                throw err;
            }
        }

        protected override object GetValue(int rowIndex)
        {
            return base.GetValue(rowIndex);
        }

        protected override bool SetValue(int rowIndex, object value)
        {
            return base.SetValue(rowIndex, value);
        }
    }

    public class CategoryEditingControl : CategoryComboBox, IDataGridViewEditingControl
    {
        private Category _Original = null;
        private bool _Changed = false;
        public CategoryEditingControl() { MultiCategoriesLabel = null; }
        public object EditingControlFormattedValue
        {
            get
            {
                return SelectedCategory;
                
            }
            set
            {
                if (value is Category cat)
                {
                    try
                    {
                        SelectedCategory = cat;
                    }
                    catch
                    {
                        SelectedCategory = null;
                    }
                }
                else
                    SelectedCategory = null;
                _Original = SelectedCategory;
            }
        }

        public object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
        {
            
            return EditingControlFormattedValue;
        }

        

        public void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
        {
            Font = dataGridViewCellStyle.Font;
            ForeColor = dataGridViewCellStyle.ForeColor;
            BackColor = dataGridViewCellStyle.BackColor;
        }

        public int EditingControlRowIndex { get; set; }

        public bool EditingControlWantsInputKey(Keys key, bool datagridviewWantsInputKey)
        {
            switch (key & Keys.KeyCode)
            {
                case Keys.Left:
                case Keys.Up:
                case Keys.Down:
                case Keys.Right:
                case Keys.Home:
                case Keys.End:
                case Keys.PageDown:
                case Keys.PageUp:
                    return true;
                default:
                    return !datagridviewWantsInputKey;
            }
        }

        public void PrepareEditingControlForEdit(bool selectAll)
        {
        }

        public bool RepositionEditingControlOnValueChange => false;

        public DataGridView EditingControlDataGridView { get; set; }

        public bool EditingControlValueChanged { 
            get { 
                return _Changed || _Original != SelectedCategory; 
            } 
            set 
            { 
                _Changed = value; 
            } 
        }

        public Cursor EditingPanelCursor => base.Cursor;

        protected override void OnValueChanged(EventArgs eventargs)
        {
            EditingControlValueChanged = true;
            EditingControlDataGridView.NotifyCurrentCellDirty(true);
            base.OnValueChanged(eventargs);
        }
        
    }

}
