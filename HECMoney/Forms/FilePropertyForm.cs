using HECMoney.BusinessLayer;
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

namespace HECMoney.Forms
{
    public partial class FilePropertyForm : Form
    {
        private MoneyFile _File;
        public FilePropertyForm(MoneyFile file)
        {
            _File=file;
            InitializeComponent();
        }

        private void FilePropertyForm_Load(object sender, EventArgs e)
        {
            unitComboBox.Items.Clear();
            
            foreach (var unit in CurrencyUnit.List)
            {
                unitComboBox.Items.Add(unit);
            }
            versionValue.Text = (_File.Parameters.Version??new Version()).ToString();
            filenameValue.Text = _File.Filename;
            unitComboBox.SelectedItem = _File.Parameters.DefaultCurrencyUnit;
            accountCountValue.Text = _File.Accounts.Count().ToString();
        }

        private void changePasswordButton_Click(object sender, EventArgs e)
        {
            string newPwd = "";
            if ((newPwd=PasswordDialog.ShowChange())!=null)
            {
                try
                {
                    _File.Connection.ChangePassword(newPwd);
                    if (newPwd != "")
                        MessageBox.Show("Password Changed successfully", "Change password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Password Removed successfully", "Change password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception err)
                {
                    MessageBox.Show($"Error changing password {err.Message}", "Change password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
