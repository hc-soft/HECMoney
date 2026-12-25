namespace HECMoney.Forms
{
    partial class AccountForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.InitialBalanceLabel = new System.Windows.Forms.Label();
            this.TypeLabel = new System.Windows.Forms.Label();
            this.BankNameTextBox = new System.Windows.Forms.TextBox();
            this.BankNameLabel = new System.Windows.Forms.Label();
            this.AccountNameLabel = new System.Windows.Forms.Label();
            this.NameTextBox = new System.Windows.Forms.TextBox();
            this.AccountTypeComboBox = new System.Windows.Forms.ComboBox();
            this.InitialBalanceCurrency = new HECMoney.Controls.CurrencyBox();
            this.label1 = new System.Windows.Forms.Label();
            this.currencyComboBox = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SaveButton = new System.Windows.Forms.Button();
            this.CancelButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.InitialBalanceLabel, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.TypeLabel, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.BankNameTextBox, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.BankNameLabel, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.AccountNameLabel, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.NameTextBox, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.AccountTypeComboBox, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.InitialBalanceCurrency, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.currencyComboBox, 1, 4);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 254);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // InitialBalanceLabel
            // 
            this.InitialBalanceLabel.AutoSize = true;
            this.InitialBalanceLabel.Location = new System.Drawing.Point(3, 135);
            this.InitialBalanceLabel.Name = "InitialBalanceLabel";
            this.InitialBalanceLabel.Size = new System.Drawing.Size(86, 15);
            this.InitialBalanceLabel.TabIndex = 6;
            this.InitialBalanceLabel.Text = "Initial Balance :";
            // 
            // TypeLabel
            // 
            this.TypeLabel.AutoSize = true;
            this.TypeLabel.Location = new System.Drawing.Point(3, 90);
            this.TypeLabel.Name = "TypeLabel";
            this.TypeLabel.Size = new System.Drawing.Size(85, 15);
            this.TypeLabel.TabIndex = 4;
            this.TypeLabel.Text = "Account Type :";
            // 
            // BankNameTextBox
            // 
            this.BankNameTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BankNameTextBox.Location = new System.Drawing.Point(103, 48);
            this.BankNameTextBox.Name = "BankNameTextBox";
            this.BankNameTextBox.Size = new System.Drawing.Size(694, 23);
            this.BankNameTextBox.TabIndex = 3;
            // 
            // BankNameLabel
            // 
            this.BankNameLabel.AutoSize = true;
            this.BankNameLabel.Location = new System.Drawing.Point(3, 45);
            this.BankNameLabel.Name = "BankNameLabel";
            this.BankNameLabel.Size = new System.Drawing.Size(74, 15);
            this.BankNameLabel.TabIndex = 2;
            this.BankNameLabel.Text = "Bank Name :";
            // 
            // AccountNameLabel
            // 
            this.AccountNameLabel.AutoSize = true;
            this.AccountNameLabel.Location = new System.Drawing.Point(3, 0);
            this.AccountNameLabel.Name = "AccountNameLabel";
            this.AccountNameLabel.Size = new System.Drawing.Size(93, 15);
            this.AccountNameLabel.TabIndex = 0;
            this.AccountNameLabel.Text = "Account Name :";
            // 
            // NameTextBox
            // 
            this.NameTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NameTextBox.Location = new System.Drawing.Point(103, 3);
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.Size = new System.Drawing.Size(694, 23);
            this.NameTextBox.TabIndex = 1;
            // 
            // AccountTypeComboBox
            // 
            this.AccountTypeComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AccountTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AccountTypeComboBox.FormattingEnabled = true;
            this.AccountTypeComboBox.Location = new System.Drawing.Point(103, 93);
            this.AccountTypeComboBox.MaximumSize = new System.Drawing.Size(300, 0);
            this.AccountTypeComboBox.Name = "AccountTypeComboBox";
            this.AccountTypeComboBox.Size = new System.Drawing.Size(300, 23);
            this.AccountTypeComboBox.TabIndex = 5;
            // 
            // InitialBalanceCurrency
            // 
            this.InitialBalanceCurrency.AllowNegative = false;
            this.InitialBalanceCurrency.BackColor = System.Drawing.SystemColors.Window;
            this.InitialBalanceCurrency.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.InitialBalanceCurrency.CurrencyUnit = null;
            this.InitialBalanceCurrency.Dock = System.Windows.Forms.DockStyle.Fill;
            this.InitialBalanceCurrency.Location = new System.Drawing.Point(103, 138);
            this.InitialBalanceCurrency.MaximumSize = new System.Drawing.Size(150, 23);
            this.InitialBalanceCurrency.Name = "InitialBalanceCurrency";
            this.InitialBalanceCurrency.Size = new System.Drawing.Size(150, 23);
            this.InitialBalanceCurrency.TabIndex = 7;
            this.InitialBalanceCurrency.Value = null;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 180);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 15);
            this.label1.TabIndex = 9;
            this.label1.Text = "Currency :";
            // 
            // currencyComboBox
            // 
            this.currencyComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.currencyComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.currencyComboBox.FormattingEnabled = true;
            this.currencyComboBox.Location = new System.Drawing.Point(103, 183);
            this.currencyComboBox.MaximumSize = new System.Drawing.Size(300, 0);
            this.currencyComboBox.Name = "currencyComboBox";
            this.currencyComboBox.Size = new System.Drawing.Size(300, 23);
            this.currencyComboBox.TabIndex = 11;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.SaveButton);
            this.panel1.Controls.Add(this.CancelButton);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 322);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 30);
            this.panel1.TabIndex = 1;
            // 
            // SaveButton
            // 
            this.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.SaveButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.SaveButton.Image = global::HECMoney.Properties.Resources.save16;
            this.SaveButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SaveButton.Location = new System.Drawing.Point(605, 0);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.SaveButton.Size = new System.Drawing.Size(99, 30);
            this.SaveButton.TabIndex = 0;
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // CancelButton
            // 
            this.CancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.CancelButton.Image = global::HECMoney.Properties.Resources.cancel16;
            this.CancelButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.CancelButton.Location = new System.Drawing.Point(704, 0);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.CancelButton.Size = new System.Drawing.Size(96, 30);
            this.CancelButton.TabIndex = 1;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.UseVisualStyleBackColor = true;
            // 
            // AccountForm
            // 
            this.AcceptButton = this.SaveButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 352);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "AccountForm";
            this.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.Text = "AccountForm";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label InitialBalanceLabel;
        private Label TypeLabel;
        private TextBox BankNameTextBox;
        private Label BankNameLabel;
        private Label AccountNameLabel;
        private TextBox NameTextBox;
        private ComboBox AccountTypeComboBox;
        private Controls.CurrencyBox InitialBalanceCurrency;
        private Panel panel1;
        private Button SaveButton;
        private Button CancelButton;
        private Label label1;
        private ComboBox currencyComboBox;
    }
}