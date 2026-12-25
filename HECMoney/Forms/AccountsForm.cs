using HECMoney.BusinessLayer;
using HECMoney.BusinessLayer.Data;
using HECMoney.BusinessLayer.Models;
using HECMoney.Controls;
using HECMoney.Forms;
using HECMoney.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HECMoney
{
    public partial class AccountsForm : Form, IChildWindow
    {
        private MoneyFile _File = null;
        public delegate void OnCreateAccountDelegate(Account newAccount);
        public event OnCreateAccountDelegate OnCreateAccount;
        public delegate void OnOpenAccountDelegate(Account account);
        public event OnOpenAccountDelegate OnOpenAccount;
        public delegate void OnDeleteAccountDelegate(Account account);
        public event OnDeleteAccountDelegate OnDeleteAccount;
        public ToolStrip ToolStrip => accountsToolStrip;

        public AccountsForm(MoneyFile file)
        {
            InitializeComponent();
            _File = file;
            EnableControls();
        }

        public async Task RefreshContentAsync()
        {

            
            accountListView.Items.Clear();
            await _File.Accounts.GetAccountsAsync();
            foreach(var account in _File.Accounts)
            {
                var item=accountListView.Items.Add(account.Name);
                item.SubItems.Add (account.Type.Name);
                item.SubItems.Add((await account.GetBalanceAsync()).ToString());
                item.SubItems.Add(account.CurrencyUnit.Symbol);
                item.Tag = account;
            }
            EnableControls();
        }

        private void accountListView_DoubleClick(object sender, EventArgs e)
        {
            OpenAccount();
        }

        private void EnableControls()
        {
            editToolStripButton.Enabled = accountListView.SelectedItems.Count == 1;
            OpenToolStripButton.Enabled = accountListView.SelectedItems.Count == 1;
        }

        private async void AccountsForm_Load(object sender, EventArgs e)
        {
            

            await RefreshContentAsync();
        }

        private void OpenAccount()
        {
            if (accountListView.SelectedItems.Count == 1)
            {
                
                var account = accountListView.SelectedItems[0].Tag as Account;
                if (OnOpenAccount != null) OnOpenAccount(account);
            }
        }

        
        private async void addToolStripButton_Click(object sender, EventArgs e)
        {
            await Add();
        }

        private async Task Add()
        {
            var editAccount = new AccountForm();

            //editAccount.MdiParent = this.MdiParent;
            editAccount.Account = _File.CreateAccount();
            if (editAccount.ShowDialog() == DialogResult.OK)
            {
                await _File.AddAccountAsync(editAccount.Account);
                await RefreshContentAsync();
                if (OnCreateAccount != null) OnCreateAccount(editAccount.Account);
            }
        }

        private async Task Edit()
        {
            if (accountListView.SelectedItems.Count == 1)
            {
                var editAccount = new AccountForm();
                var account = accountListView.SelectedItems[0].Tag as Account;
                //editAccount.MdiParent = this.MdiParent;
                editAccount.Account = account;
                if (editAccount.ShowDialog() == DialogResult.OK)
                {
                    await editAccount.Account.SaveAsync();
                    await RefreshContentAsync();
                }

            }
        }

        private async Task DeleteAccountAsync()
        {
            if (accountListView.CheckedItems.Count == 1 && accountListView.SelectedItems[0].Tag is Account account)
            {

                if (MessageBox.Show($"Do you want to delete account {account.Name}", "Delete an account", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    await _File.Accounts.DeleteAsync(account);
                    if (OnDeleteAccount != null) OnDeleteAccount(account);
                    MessageBox.Show($"Account '{account.Name}' deleted", "Delete an account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private async Task Import()
        {
            if (accountListView.SelectedItems.Count == 1)
            {

                var account = accountListView.SelectedItems[0].Tag as Account;
                openFileDialog1.Filter = "*QIF File (*.qif)|*.qif|All Files(*.*)|*.*";
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var import = new QIFImport(openFileDialog1.FileName, account.CurrencyUnit);
                        int imported = await import.Import(account);
                        MessageBox.Show($"{imported} operation imported", "Import operations", MessageBoxButtons.OK, MessageBoxIcon.Error);
                       
                    }
                    catch (Exception err)
                    {
                        MessageBox.Show(err.Message, "Import operations", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    await RefreshContentAsync();
                }
            }
        }
        private async void editToolStripButton_Click(object sender, EventArgs e)
        {
            await Edit();
        }

        private async void importToolStripButton_Click(object sender, EventArgs e)
        {
            await Import();
        }

        private void accountListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableControls();
        }

        private void OpenToolStripButton_Click(object sender, EventArgs e)
        {
            OpenAccount();
        }

        private async void toolStripButton1_Click(object sender, EventArgs e)
        {
            await DeleteAccountAsync();
        }
    }
}
