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
    public partial class PasswordDialog : Form
    {
        bool _CreatePaswordMode = false;
        public PasswordDialog(bool create=false)
        {
            
         
            InitializeComponent();
            ChangePasswordMode = create;
        }

        public bool ChangePasswordMode
        {
            set
            {
                _CreatePaswordMode=value;
                if (_CreatePaswordMode)
                {
                    titleLabel.Text = "Enter password to Create/Change";
                    confirmLabelPanel.Visible = true;
                    confirmPasswordPanel.Visible = true;
                    Height = 275;
                }
                else
                {
                    titleLabel.Text = "Enter password to Open file";
                    confirmLabelPanel.Visible = false;
                    confirmPasswordPanel.Visible = false;
                    Height = 175;
                }
            }
        }

        public static string ShowChange()
        {
            var dlg = new PasswordDialog(true);
            if (dlg.ShowDialog() == DialogResult.OK)
                return dlg.passwordTextbox.Text;
            else
                return null;
        }
        public static string ShowOpen()
        {
            var dlg = new PasswordDialog(false);
            if (dlg.ShowDialog() == DialogResult.OK)
                return dlg.passwordTextbox.Text;
            else
                return null;
        }

        private void PasswordDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            if (_CreatePaswordMode) 
            { 
                if (passwordTextbox.Text!= confirmPasswordTextBox.Text)
                {
                    MessageBox.Show("Password are not identical");
                    e.Cancel = true;
                    return;
                }
            }
        }

        private void PasswordDialog_Load(object sender, EventArgs e)
        {
            passwordTextbox.Select();
        }
    }

    
}
