using HECMoney.BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HECMoney.Controls
{
    public partial class EditOperation : UserControl
    {
        private Account _Account;
        private Operation _Operation = null;
        public Account Account { get { return _Account; } set { _Account = value; if(value!=null) amount.CurrencyUnit = _Account.CurrencyUnit; } }
        public delegate void SaveDelegate(Operation operation);
        public event SaveDelegate Save;
        public event SaveDelegate Cancel;
        public delegate void CreateDelegate(OperationType type);
        public event CreateDelegate Create;
        public enum TypeOperations
        {
            debit=1, credit=2
        }
        private TypeOperations _TypeOperation = EditOperation.TypeOperations.credit;
        public EditOperation()
        {
            InitializeComponent();
            TypeOperation = TypeOperations.debit;
            
        }
        [Browsable(true)]
        [DefaultValue(1)]
        [Category("Data")]
        [Description("Define Type of Operation (credit or debit)")]
        public TypeOperations TypeOperation { get { return _TypeOperation; } 
            set 
            {
                _TypeOperation = value;
                if (_TypeOperation== TypeOperations.credit)
                {
                    typeOperLabel.Text = "Credit";
                    typeOperLabel.ForeColor = Color.Blue;
                    NameLabel.Text = "From :";
                }
                else
                {
                    typeOperLabel.Text = "Debit";
                    typeOperLabel.ForeColor = Color.Red;
                    NameLabel.Text = "To :";
                }
            } 
        }
        public bool Changed
        {
            get
            {
                if (Operation == null) return true;
                return (Operation.Name != NameTextBox.Text || Operation.Memo != MemoTextBox.Text || Operation.Category.CompareTo( CategoryEdit.Category)!=0);
                
            }
            }
        public Categories Categories { get { return CategoryEdit.Categories; } set { CategoryEdit.Categories = value; } }

        public Operation Operation 
        {
            get
            {
                return _Operation;
            }
            set
            {
                _Operation = value;
                
                if (_Operation != null)
                {
                    NameTextBox.Text = _Operation.Name;
                    MemoTextBox.Text = _Operation.Memo;
                    CategoryEdit.Operation= _Operation;
                    try
                    {
                        operationDate.Value = _Operation.Date;
                    }
                    catch
                    {

                    }
                    amount.CurrencyUnit = _Operation.Account.CurrencyUnit;
                    amount.Value = _Operation.Amount;
                    numComboBox.Text = _Operation.Num;
                }
                else
                {
                    NameTextBox.Text = "";
                    MemoTextBox.Text = "";
                    operationDate.Value = DateTime.Now;
                    CategoryEdit.Category=null;
                    if (Account!=null)
                        amount.CurrencyUnit = Account.CurrencyUnit;
                    amount.Value = null;
                    numComboBox.Text = "";
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (Save!=null)
            {
                if (_Operation == null) _Operation = new Operation(Account);
                _Operation.Name = NameTextBox.Text;
                _Operation.Memo = MemoTextBox.Text;
                _Operation.Category.Fill(CategoryEdit.Category);
                
                _Operation.Date = operationDate.Value;
                _Operation.Num = numComboBox.Text;
                if (_TypeOperation== TypeOperations.debit)
                    _Operation.OperationType = OperationType.debit;
                else
                    _Operation.OperationType = OperationType.credit;
                _Operation.Amount = amount != null ? amount.Value : Currency.Zero(_Operation.Account.CurrencyUnit);
                //if (_Operation.RecordState == RecordStates.no_change) _Operation.RecordState = RecordStates.updated_record;
                Save(_Operation);
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            Operation = Operation;   // Retrieve previous info
            if (Cancel != null) Cancel(Operation);
        }

        private void newButton_Click(object sender, EventArgs e)
        {
            if(Changed)
            {
                var res = MessageBox.Show("You will lose your change, do you want to continue?", "Create operation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (res == DialogResult.No) return;
            }
            if (Create != null) Create( TypeOperation== TypeOperations.credit? OperationType.credit:OperationType.debit);
        }

        private void CategoryEdit_Load(object sender, EventArgs e)
        {

        }
    }
}
