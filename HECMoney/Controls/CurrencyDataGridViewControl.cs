using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HECMoney.BusinessLayer.Models;
using HECMoney.Helpers;

namespace HECMoney.Controls
{
    public class CurrencyColumn : DataGridViewColumn
    {
        public CurrencyUnit Unit { get; set; }
        public CurrencyColumn() : base(new CurrencyCell())
        { }
        public override DataGridViewCell CellTemplate
        {
            get { return base.CellTemplate; }
            set
            {
                //Ensure that the cell used for the template is a CurrencyCell
                if (value?.GetType().IsAssignableFrom(typeof(CurrencyCell)) == false)
                {
                    throw new InvalidCastException("Must be a string");
                }
                base.CellTemplate = value;
                (base.CellTemplate as CurrencyCell).Unit = Unit;
            }
        }
    }

    public class CurrencyCell : DataGridViewTextBoxCell
    {
        public CurrencyUnit Unit { get; set; }
        private CurrencyBox _EditControl;
        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue,
            DataGridViewCellStyle dataGridViewCellStyle)
        {
            base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
            if (DataGridView.EditingControl is CurrencyBox currency)
            {
                _EditControl = currency;
                currency.AllowNegative = true;
                currency.Value = Currency.Parse(Value.ToString(), unit:Unit, abs:true);
                _EditControl.CurrencyUnit = Unit;
            }
        }

        protected override void OnEnter(int rowIndex, bool throughMouseClick)
        {
            if (throughMouseClick)
            {
                
                DataGridView.BeginEdit(false);
                if (_EditControl != null) _EditControl.SelectAll();
            }
        }
        
        public override Type EditType
        {
            get { return typeof(CurrencyEditingControl); }
        }

        public override Type ValueType
        {
            get { return typeof(Currency); }
        }

        public override object DefaultNewRowValue
        {
            get { return 0; }
        }

        protected override object GetFormattedValue(object value, int rowIndex, ref DataGridViewCellStyle cellStyle, TypeConverter valueTypeConverter, TypeConverter formattedValueTypeConverter, DataGridViewDataErrorContexts context)
        {
            //return base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter, formattedValueTypeConverter, context);

            if (value is null) return "";
            else if (value is Currency cval)
            {
                
                return ((Currency)value).ToString();
            }
            else
                return value.ToString();
        }
        protected override object GetValue(int rowIndex)
        {
            return base.GetValue(rowIndex);
        }
        protected override bool SetValue(int rowIndex, object value)
        {
            return base.SetValue(rowIndex, value);
        }
        public override Type FormattedValueType => typeof(string);

        public override object ParseFormattedValue(object formattedValue, DataGridViewCellStyle cellStyle, TypeConverter formattedValueTypeConverter, TypeConverter valueTypeConverter)
        {
            return (Value as Currency).FromString(formattedValue.ToString());
        }
    }

    public class CurrencyEditingControl : CurrencyBox, IDataGridViewEditingControl
    {
      

        public object EditingControlFormattedValue
        {
            get => Value;
            set
            {
                if (value is Currency number)
                {
                    try
                    {
                        Value = number;
                    }
                    catch
                    {
                        Value = null;
                    }
                }
                else
                {
                    Value = Currency.Parse(value.ToString(), CurrencyUnit);
                }
            }
        }

        public object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
        {
            //if ((context & DataGridViewDataErrorContexts.Parsing) != 0)
            //{
                
            //    if (Value == null) return "";
            //    else return Value;
            //}
            return EditingControlFormattedValue;
        }

        

        public void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
        {
            Font = dataGridViewCellStyle.Font;
            ForeColor = dataGridViewCellStyle.ForeColor;
            BackColor = dataGridViewCellStyle.BackColor;
        }

        public int EditingControlRowIndex { get; set; }

        public CurrencyUnit Unit
        {
            get
            {
                return Value.Unit;
            }
            set
            {
                Value.Unit = value;
            }
        }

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

        public bool EditingControlValueChanged { get ; set ; }

        public Cursor EditingPanelCursor => base.Cursor;

        protected override void OnValueChanged(EventArgs eventargs)
        {
            EditingControlValueChanged = true;
            EditingControlDataGridView.NotifyCurrentCellDirty(true);
            base.OnValueChanged(eventargs);
        }

        public override string Text { 
            get => Value.ToString(); 
            set => Value = Currency.Parse(value); }

        
    }

}
