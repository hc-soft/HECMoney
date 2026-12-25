using HECMoney.BusinessLayer.Models;
using HECMoney.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HECMoney.Controls
{
    public partial class CurrencyBox : UserControl
    {
        private const char NO_OPERATION = '\0';
        private char _LastOper = NO_OPERATION;
        private static IFormatProvider provider = CultureInfo.InvariantCulture;
        private char _DecimalChar;
        private char _DecimalCharToChange;
        private bool _StartOper = false;
        private Currency _Value = null;

        public CurrencyBox()
        {
            InitializeComponent();

            var defaultProvider = CultureInfo.CurrentCulture;
            _DecimalChar = defaultProvider.NumberFormat.CurrencyDecimalSeparator[0];
            if (_DecimalChar == '.') _DecimalCharToChange = ',';
            else _DecimalCharToChange = '.';
            LastOper = NO_OPERATION;
            AllowNegative = false;
        }

        public bool AllowNegative { get; set; }
        private int GetCaretPosition()
        {
            Point p = new Point();
            WinApi.GetCaretPos(out p);
            return valueTextBox.GetCharIndexFromPosition(p);

        }

        private void valueTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {


            if (e.KeyChar == _DecimalCharToChange)
            {
                e.KeyChar = _DecimalChar;

            }
            e.Handled = true;
            switch (e.KeyChar)
            {
                case '-':
                case '+':
                case '/':
                case '*':
                    if (e.KeyChar == '-' && GetCaretPosition() == 0 && AllowNegative) { e.Handled = false; return; }
                    if (LastOper != NO_OPERATION)
                        Calculate();
                    if (GetDecimalValue() != null)
                    {
                        LastOper = e.KeyChar;

                    }
                    else
                    {
                        LastOper = NO_OPERATION;

                    }
                    break;
                case '\r':
                case '\n':
                case '\t':
                    if (LastOper == NO_OPERATION && e.KeyChar == '\r') e.KeyChar = '\t';
                    else Calculate();
                    break;
            }
            if ((e.KeyChar >= '0' && e.KeyChar <= '9') || (e.KeyChar == '.' || e.KeyChar == ','))
            {
                if (LastOper != NO_OPERATION && _StartOper)
                {
                    _Value = GetDecimalValue();
                    valueTextBox.Text = "";
                    _StartOper = false;
                }
                e.Handled = false;
            }
            else if (e.KeyChar == '\b' || e.KeyChar == '\t')
                e.Handled = false;

        }
        private char LastOper
        {
            get { return _LastOper; }
            set { _LastOper = value; operLabel.Text = _LastOper.ToString(); _StartOper = _LastOper != NO_OPERATION; if (_LastOper == NO_OPERATION) _Value = null; }
        }
        private void SetTextBox(Currency value)
        {
            if (value == null) valueTextBox.Text = "";
            else
            {
                valueTextBox.Text = value.DoubleValue.ToString($"0.00");
                CurrencyUnit = value.Unit;
            }
        }
        public CurrencyUnit CurrencyUnit { get;set;}
        
        private void Calculate()
        {
            Currency value = GetDecimalValue();
            if (value==null) SetTextBox(_Value);
            else if (_Value==null) SetTextBox(value);
            else
            {
                switch (_LastOper)
                {
                    case '+':
                        value = _Value + value;
                        break;
                    case '-':
                        value = _Value - value;
                        break;
                    case '/':
                        value = _Value / value;
                        break;
                    case '*':
                        value = _Value * value;
                        break;
                }
                SetTextBox(value);

            }
            LastOper = NO_OPERATION;
            
        }

       

        private Currency? GetDecimalValue()
        {
            if (valueTextBox.Text == "")
                return null;
            else
            {
                try
                {
                    var value= Currency.Parse(valueTextBox.Text,CurrencyUnit);
                    //if (_DecimalChar!='.')
                    //    value.DoubleValue= float.Parse(valueTextBox.Text.Replace(_DecimalChar,'.'), provider);
                    //else
                    //    value.DoubleValue= float.Parse(valueTextBox.Text, provider);
                    return value; 
                }
                catch
                {
                    return null;
                }

            }
        }

      

        public Currency Value
        {
            get
            {
                
                return GetDecimalValue();
            }
            set
            {
                if (value == null) return;
                CurrencyUnit = value.Unit;
                unitLabel.Text = CurrencyUnit.Symbol;
                unitLabel.Visible = true;
                _Value=new Currency(value) ;
                if (_Value.IsNegative && !AllowNegative) _Value.Value *= -1;
                if (_Value!=null)
                {
                    valueTextBox.Text = _Value.DoubleValue.ToString();
                }
                else
                {
                    valueTextBox.Text = "";
                }
                LastOper = NO_OPERATION;

            }
        }

        protected virtual void OnValueChanged(EventArgs eventargs)
        {
            Calculate();
            
        }
        public void SelectAll()
        {
            valueTextBox.SelectAll();
        }

    }
}
