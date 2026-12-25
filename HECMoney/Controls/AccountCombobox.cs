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
    public partial class AccountCombobox : UserControl
    {
        public class AccountComboboxItem
        {
            public AccountComboboxItem(string header = null, Account account = null)
            {
                Account = account;
                Header = header;
                Index = -1;
            }
            public Account Account { get; set; }
            public string Header { get; set; }
            public int Id {  get { if (Account == null) return -1; else return Account.Id; } }
            
            public string DisplayName
            {
                get
                {
                    if (Account == null) return Header;
                    else return Account.Name;
                }
            }
            public int Index { get; set; }
            public override string ToString()
            {
                if (Account != null)
                    return Account.Name;
                else
                    return Header;
            }
        }
        public delegate void AccountChangeDelegate(Account pervAccount, Account newAccount);
        public event AccountChangeDelegate AccountChange;
        private Accounts _Accounts = null;
        private AccountComboboxItem _Selected = null;
        private Account[] _ExcludedAccounts;
        private Dictionary<int, AccountComboboxItem> _Items = null;
        private bool _Invalidate = false;
        Accounts.AccountSortOrder _SortOrder;
        public AccountCombobox()
        {
            InitializeComponent();
            _ExcludedAccounts = new Account[] { };
            SortOrder = Accounts.AccountSortOrder.name;
        }
        /// <summary>
        /// Get or Set Account list
        /// </summary>
        public Accounts Accounts
        {
            get { return _Accounts; }
            set { _Accounts = value;RefreshAccounts(); }
        }
        [Browsable(true)]
        [DefaultValue(0)]
        [Category("Data")]
        [Description("Define Sort order (by name or by type")]

        public Accounts.AccountSortOrder SortOrder { 
            get { return _SortOrder; } 
            set { 
                _SortOrder = value; 
                sortButton.ImageIndex = _SortOrder == Accounts.AccountSortOrder.name ? 1 : 0;
                RefreshAccounts();
            } 
        }

        /// <summary>
        /// Get or Set list of Account to Exclude of the list. For example current Account for Destination Account Combo in Transfer
        /// </summary>
        public Account[] ExcludedAccounts { get { return _ExcludedAccounts; } set { if (value != null) _ExcludedAccounts = value; else _ExcludedAccounts = new Account[] { }; RefreshAccounts(); } }
        /// <summary>
        /// Refresh list of Accounts
        /// </summary>
        /// <exception cref="ApplicationException"></exception>
        public void RefreshAccounts()
        {
            _Invalidate = true;
            int index = -1;
            AccountComboboxItem item = null;
            _Items = new Dictionary<int, AccountComboboxItem>();
            var selected = AccountCombo.SelectedItem as AccountComboboxItem;
            try
            {
                int typeId = -1;
                AccountCombo.Items.Clear();
                if (_Accounts == null) return;
                foreach (var account in _Accounts.GetSortedList( SortOrder))
                {
                    if (!ExcludedAccounts.Any(x => x.Id == account.Id))
                    {
                        if (SortOrder== Accounts.AccountSortOrder.type && typeId!=account.Type.Id)
                        {
                            AccountCombo.Items.Add(new AccountComboboxItem(header:account.Type.Name));
                            typeId = account.Type.Id;
                        }
                        item = new AccountComboboxItem(account: account);
                        _Items.Add(account.Id, item);
                        index = AccountCombo.Items.Add(item);
                        item.Index = index;
                        if (selected != null && selected.Id == account.Id) AccountCombo.SelectedItem = index;
                    }

                }
            }catch(Exception err)
            {
                throw new ApplicationException($"Error filling list of accounts : {err.Message}", err);
            }
            finally
            {
                _Invalidate = false;
            }
        }

        private void AccountCombo_DrawItem(object sender, DrawItemEventArgs e)
        {
            var comboBox = sender as ComboBox;

            if (comboBox == null) return;
            var headerFont = new Font(comboBox.Font, FontStyle.Bold);

            AccountComboboxItem item = null;

            if (e.Index > -1)
                item = comboBox.Items[e.Index] as AccountComboboxItem;
            e.DrawBackground();
            if (item != null)
            {

                var size = TextRenderer.MeasureText(e.Graphics, item.DisplayName, item.Account != null ? comboBox.Font : headerFont);
                TextRenderer.DrawText(e.Graphics, item.DisplayName, item.Account != null ? comboBox.Font : headerFont, e.Bounds, e.ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                if (item.Account == null && !e.State.HasFlag(DrawItemState.ComboBoxEdit)) //Index of separator
                    e.Graphics.DrawLine(Pens.Black, e.Bounds.Left + size.Width, e.Bounds.Top + (e.Bounds.Height / 2),
                        e.Bounds.Right, e.Bounds.Top + (e.Bounds.Height / 2));
            }

        }
        public AccountComboboxItem SelectedItem
        {
            get
            {
                return AccountCombo.SelectedItem as AccountComboboxItem;
            }
            set
            {
                AccountCombo.SelectedItem = value;
            }

        }
        public Account SelectedAccount
        {
            get 
            {
                var selected = AccountCombo.SelectedItem as AccountComboboxItem;
                if (selected != null)
                    return selected.Account;
                else 
                    return null;
            }
            set 
            {
                if (value == null) AccountCombo.SelectedItem = null;
                else if (_Items.ContainsKey(value.Id))
                    AccountCombo.SelectedItem = _Items[value.Id];
                else
                    AccountCombo.SelectedItem = null;
            }
        }
        
        private void sortButton_Click(object sender, EventArgs e)
        {
            if (SortOrder == Accounts.AccountSortOrder.name) SortOrder = Accounts.AccountSortOrder.type;
            else SortOrder = Accounts.AccountSortOrder.name;
        }

        private void AccountCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_Invalidate) return;
            
            var prev = _Selected;
            if (SelectedAccount == null)
            {
                _Invalidate = true;
                AccountCombo.SelectedItem= _Selected;
                _Invalidate = false;
                return;
            }
            _Selected = SelectedItem;
            var prevAccount = prev == null ? null : prev.Account;
            var newAccount = _Selected == null ? null : _Selected.Account;
            if (AccountChange != null) AccountChange(prevAccount, newAccount);
        }
        public int DropDownHeight
        {
            get { return AccountCombo.DropDownHeight; }
            set { AccountCombo.DropDownHeight = value; }
        }
        private void AccountCombo_SelectedValueChanged(object sender, EventArgs e)
        {
            
        }
    }
}
