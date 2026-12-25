using HECMoney.BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HECMoney.Forms
{
    public partial class AccountForm : Form
    {
        
        Account _Account = null;
        public AccountForm()
        {
            InitializeComponent();

            
        }

        private void RefreshLists()
        {
            AccountTypeComboBox.Items.Clear();
            foreach (var t in _Account.File.AccountTypes)
            {
                AccountTypeComboBox.Items.Add(t);
            }
            currencyComboBox.Items.Clear();
            int n;
            foreach(var c in CurrencyUnit.List)
            {
                n=currencyComboBox.Items.Add(c);
                
            }
        }

        public Account Account { get { return _Account;} 
            set 
            { 
                _Account = value;
                RefreshLists();
                if (_Account!=null)
                {
                    NameTextBox.Text = _Account.Name;
                    BankNameTextBox.Text = _Account.BankName;
                    AccountTypeComboBox.SelectedItem = _Account.Type;
                    InitialBalanceCurrency.Value = _Account.InitialBalance ;
                    currencyComboBox.SelectedItem = _Account.CurrencyUnit;
                }
                //RefreshLists();
            } 
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            _Account.Name = NameTextBox.Text;
            _Account.BankName = BankNameTextBox.Text;
            _Account.Type = AccountTypeComboBox.SelectedItem as AccountType;
            _Account.InitialBalance.Value = InitialBalanceCurrency.Value.Value;
            _Account.InitialBalance.Unit = _Account.CurrencyUnit;
            _Account.CurrencyUnit = currencyComboBox.SelectedItem as CurrencyUnit;

            
        }
    }
}
