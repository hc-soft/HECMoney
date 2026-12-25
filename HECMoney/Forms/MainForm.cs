using HECMoney.BusinessLayer.Data;
using HECMoney.BusinessLayer.Models;
using HECMoney.Forms;
using HECMoney.Helpers;
using System.Windows.Forms;

namespace HECMoney
{
    public partial class MainForm : Form
    {
        public static HECMoney.BusinessLayer.MoneyFile CurrentFile = null;
        private static AccountsForm _AccountsForm = null;
        private static CategoriesForm _CategoriesForm = null;
        private IChildWindow _LastActivatedChild = null;
        private Dictionary<int, StatementForm> _StatementForms = new Dictionary<int, StatementForm>();
        public MainForm()
        {
            InitializeComponent();
            CurrentFile = null;
            EnableControls();

        }

        private async void createToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await CreateFile();
        }

        private void RefreshAccountMenu()
        {
            try
            {
                accountsToolStripMenuItem.DropDownItems.Clear();
                foreach (var account in CurrentFile.Accounts)
                {
                    var item = accountsToolStripMenuItem.DropDownItems.Add(account.Name, Properties.Resources.accounts_16);
                    item.Click += AccountMenu_Click;
                    item.Tag = account;
                }
            }
            catch (Exception err)
            {
                MessageBox.Show($"Error filling account menu {err.Message}", "Show account list", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AccountMenu_Click(object? sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem menu)
            {
                if (menu.Tag is Account account)
                {
                    OpenAccount(account);
                }
            }
        }

        public void OpenAccount(Account account)
        {
            StatementForm opForm;
                
            if (_StatementForms.ContainsKey(account.Id))
            {
                opForm = _StatementForms[account.Id];
            }
            else
            {
                opForm = new StatementForm(account);
                opForm.MdiParent = this ;
                opForm.FormClosed += OpForm_FormClosed; ;
                _StatementForms.Add(account.Id, opForm);

            }
            opForm.Show();
            opForm.WindowState = FormWindowState.Maximized;
            opForm.Select();
        }

        

        private void OpForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (sender is StatementForm opForm)
            {
                if (_StatementForms.ContainsKey(opForm.Account.Id))
                    _StatementForms.Remove(opForm.Account.Id);
            }
        }
    

        private void ShowAccountsForm()
        {
            try
            {
                if (_AccountsForm == null)
                {
                    _AccountsForm = new AccountsForm(CurrentFile);
                    _AccountsForm.MdiParent = this;
                    _AccountsForm.FormClosed += _AccountsForm_FormClosed;
                    _AccountsForm.OnCreateAccount += _AccountsForm_OnCreateAccount;
                    _AccountsForm.OnOpenAccount += _AccountsForm_OnOpenAccount;
                    _AccountsForm.OnDeleteAccount += _AccountsForm_OnDeleteAccount;
                }
                _AccountsForm.Show();
                _AccountsForm.Select();
                _AccountsForm.WindowState = FormWindowState.Maximized;
            }
            catch(Exception err)
            {
                MessageBox.Show($"Error opening list of account {err.Message}" , "Show account list", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _AccountsForm_OnDeleteAccount(Account account)
        {
            RefreshAccountMenu();
        }

        private void _AccountsForm_OnOpenAccount(Account account)
        {
            OpenAccount(account);
        }

        private void _AccountsForm_OnCreateAccount(Account newAccount)
        {
            RefreshAccountMenu();
        }

        private void _AccountsForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _AccountsForm = null;
        }

        private void ShowCategoriesForm()
        {
            if (_CategoriesForm == null)
            {
                _CategoriesForm = new CategoriesForm(CurrentFile);
                _CategoriesForm.MdiParent = this;
                _CategoriesForm.FormClosed += _CategoriesForm_FormClosed;
            }
            _CategoriesForm.Show();
            _CategoriesForm.WindowState = FormWindowState.Maximized;
            _CategoriesForm.Select();
        }

        private void _CategoriesForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _CategoriesForm = null;
        }

        private async void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await OpenFile();

        }

        private void importMenuItem_Click(object sender, EventArgs e)
        {

           

        }

        private void EnableControls()
        {
            if (CurrentFile==null)
            {
                accountsToolStripButton.Enabled = false;
                categorieToolStripButton.Enabled = false;
                propertiesToolStripMenuItem.Enabled = false;
                closeToolStripMenuItem.Enabled = false;
                accountsToolStripMenuItem.Visible = false;
                categoriesToolStripMenuItem.Visible = false;
            }
            else
            {
                accountsToolStripButton.Enabled = true;
                categorieToolStripButton.Enabled = true;
                propertiesToolStripMenuItem.Enabled = true;
                closeToolStripMenuItem.Enabled = true;
                accountsToolStripMenuItem.Visible = true;
                categoriesToolStripMenuItem.Visible = true;
            }

        }

        public AccountsForm AccountsForm { get { return _AccountsForm; } }
        public CategoriesForm CategoriesForm { get { return _CategoriesForm; } }

        private async Task OpenFile()
        {
            try
            {
                openFileDialog1.FileName = "";
                openFileDialog1.Filter = "HEC Money file|*.hecmny|All Files|*.*";
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    while (true)
                    {
                        var password = PasswordDialog.ShowOpen();
                        if (password != null)
                        {
                            try
                            {
                                CurrentFile = await BusinessLayer.MoneyFile.OpenAsync(openFileDialog1.FileName, password);
                                EnableControls();
                                ShowAccountsForm();
                                RefreshAccountMenu();
                                break;
                            }
                            catch (Exception err)
                            {
                                MessageBox.Show("File is not HECMoney file or password is incorrect. Try to type password again.", "Error opening file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else break;
                    }
                }
                
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Error opening file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task CreateFile()
        {
            try
            {
                saveFileDialog1.Filter = "HEC Money file|*.hecmny|All Files|*.*";
                saveFileDialog1.Title = "Create a new file";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    var password = PasswordDialog.ShowChange();
                    if (password != null)
                    {
                        CurrentFile = await BusinessLayer.MoneyFile.CreateAsync(saveFileDialog1.FileName, password);
                        EnableControls();
                        ShowAccountsForm();
                    }
                }
                RefreshAccountMenu();
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Error creating new file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void accountsToolStripButton_Click(object sender, EventArgs e)
        {
            ShowAccountsForm();
        }

        private void categorieToolStripButton_Click(object sender, EventArgs e)
        {
            ShowCategoriesForm();
        }

        private void accountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //ShowAccountsForm();
        }

        private void categoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowCategoriesForm();
        }

        private void openToolStripButton_Click(object sender, EventArgs e)
        {
            OpenFile();
        }

        private void CloseFile()
        {
            foreach (var child in MdiChildren)
            {
                child.Close();
            }
            CurrentFile.Connection.Close();
            CurrentFile = null;
            EnableControls();
            
        }

        private void ChildSelection()
        {
            if (ActiveMdiChild == null) return;
            var child = ActiveMdiChild.Name;
            foreach(ToolStripItem item in mainToolStrip.Items)
            {
                if (item.Tag != null)
                {
                    if (item.Tag.ToString().Equals(child))
                        item.BackColor = Color.DarkGray;
                    else
                        item.BackColor = DefaultBackColor;
                }
            }

        }

        private void MainForm_MdiChildActivate(object sender, EventArgs e)
        {
            if (_LastActivatedChild!=null)
            {
                _LastActivatedChild.ToolStrip.Show();
                ToolStripManager.RevertMerge(mainToolStrip, _LastActivatedChild.ToolStrip);
            }
            IChildWindow child = ActiveMdiChild as IChildWindow;
            ChildSelection();
            if (child != null)
            {
                
                ToolStripManager.Merge(child.ToolStrip, mainToolStrip);
                child.ToolStrip.Hide();

                (child as Form).FormClosing += delegate (object sender2, FormClosingEventArgs fe)
                {
                    if (_LastActivatedChild == child) _LastActivatedChild = null;
                    child.ToolStrip.Show();
                    ToolStripManager.RevertMerge(mainToolStrip, child.ToolStrip);
                };
                _LastActivatedChild = child;
            }
        }

        private void propertiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentFile != null)
            {
                var propertiesDlg = new FilePropertyForm(CurrentFile);
                
                propertiesDlg.ShowDialog();
            }
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseFile();
        }
    }
}