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
    public partial class EditTransfer : UserControl
    {
        
        private Operation _Operation = null;
        private Account _Account = null;
        public Account Account { 
            get { return _Account; } 
            set 
            { 
                _Account = value;
                if (value!=null) SourceAccountLabel.Text = _Account.Name;
                if (value != null)
                {
                    ToComboBox.Accounts = value.File.Accounts;
                    ToComboBox.ExcludedAccounts = new Account[] { _Account };
                }
            } 
        }
        public delegate void SaveDelegate(Operation operation);
        public event SaveDelegate Save;
        public delegate void CreateDelegate(OperationType type);
        public event CreateDelegate Create;
        public EditTransfer()
        {
            InitializeComponent();

            
        }
        public bool Changed
        {
            get
            {
                if (Operation == null) return true;
                return (Operation.Name != NameTextBox.Text || Operation.Memo != MemoTextBox.Text || Operation.RelatedOperation.Account != ToComboBox.SelectedAccount);

            }
        }
        public Operation Operation 
        {
            get
            {
                return _Operation;
            }
            set
            {
                
                _Operation = value;
                SourceAccountLabel.Text = Account != null ? Account.Name : "";
                if (_Operation != null)
                {
                    NameTextBox.Text = _Operation.Name;
                    MemoTextBox.Text = _Operation.Memo;
                    operationDate.Value = _Operation.Date;
                    if (_Operation.RelatedOperation != null)
                    {
                        ToComboBox.SelectedAccount = _Operation.RelatedOperation.Account;
                    }
                    else
                        ToComboBox.SelectedAccount = null;
                    amount.CurrencyUnit = _Operation.Account.CurrencyUnit;
                    amount.Value = _Operation.Amount.Value==0?null: _Operation.Amount;
                    numComboBox.Text = _Operation.Num==""?"Transfer": _Operation.Num;
                }
                else
                {
                    NameTextBox.Text = "";
                    MemoTextBox.Text = "";
                    operationDate.Value = DateTime.Now;
                    ToComboBox.SelectedAccount = null;
                    amount.Value = null;
                    numComboBox.Text = "Transfer";
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Checks
            if (ToComboBox.SelectedAccount==null)
            {
                MessageBox.Show("You must select a destination account", "Save operation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ToComboBox.Select();
            }
            if(amount.Value==null)
            {
                MessageBox.Show("You must define amount", "Save operation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                amount.Select();
            }

            if (Save!=null)
            {
                if (_Operation == null) _Operation = new Operation(Account);
                _Operation.Name = NameTextBox.Text;
                _Operation.Memo = MemoTextBox.Text;
                _Operation.Amount.Value = amount.Value!=null ? -amount.Value.Value : 0;
                _Operation.Date = operationDate.Value;
                _Operation.Num = numComboBox.Text;
                if (_Operation.RelatedOperation == null)
                {
                    
                    var newRelatedOp = new Operation(ToComboBox.SelectedAccount);
                    
                    newRelatedOp.Name = _Operation.Name;
                    newRelatedOp.Memo = _Operation.Memo;
                    newRelatedOp.Amount.Value=-_Operation.Amount.Value;
                    newRelatedOp.Date = _Operation.Date;
                    newRelatedOp.Num = _Operation.Num;
                    newRelatedOp.OperationType = OperationType.transferfrom;
                    _Operation.RelatedOperation = new RelatedOperation(true, ToComboBox.SelectedAccount, newRelatedOp);
                }
                else
                {
                    _Operation.RelatedOperation.Account = ToComboBox.SelectedAccount;
                    _Operation.RelatedOperation.Operation.Name = _Operation.Name;
                    _Operation.RelatedOperation.Operation.Memo = _Operation.Memo;
                    _Operation.RelatedOperation.Operation.Amount.Value=-_Operation.Amount.Value;
                    _Operation.RelatedOperation.Operation.Date = _Operation.Date;
                    _Operation.RelatedOperation.Operation.OperationType =  OperationType.transferfrom;
                    _Operation.RelatedOperation.Operation.Num = _Operation.Num;
                }
                
                
                Save(_Operation);
            }
        }

        private void NewButton_Click(object sender, EventArgs e)
        {
            if (Changed)
            {
                var res = MessageBox.Show("You will lose your change, do you want to continue?", "Create operation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (res == DialogResult.No) return;
            }
            if (Create != null) Create(OperationType.transferto);
        }

        private void ToComboBox_Leave(object sender, EventArgs e)
        {
            if (NameTextBox.Text == "" && ToComboBox.SelectedAccount!=null) NameTextBox.Text = $"Transfer from {_Account.Name} to {ToComboBox.SelectedAccount.Name}";
        }
    }
}
