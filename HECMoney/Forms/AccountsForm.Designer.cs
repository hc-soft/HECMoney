namespace HECMoney
{
    partial class AccountsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountsForm));
            this.accountListView = new System.Windows.Forms.ListView();
            this.columnHeaderAccountName = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderAccountType = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderBalance = new System.Windows.Forms.ColumnHeader();
            this.currencyColumnHeader = new System.Windows.Forms.ColumnHeader();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.accountsToolStrip = new System.Windows.Forms.ToolStrip();
            this.OpenToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.addToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.editToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.importToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.accountsToolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // accountListView
            // 
            this.accountListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderAccountName,
            this.columnHeaderAccountType,
            this.columnHeaderBalance,
            this.currencyColumnHeader});
            this.accountListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accountListView.Location = new System.Drawing.Point(0, 0);
            this.accountListView.Name = "accountListView";
            this.accountListView.Size = new System.Drawing.Size(800, 450);
            this.accountListView.TabIndex = 0;
            this.accountListView.UseCompatibleStateImageBehavior = false;
            this.accountListView.View = System.Windows.Forms.View.Details;
            this.accountListView.SelectedIndexChanged += new System.EventHandler(this.accountListView_SelectedIndexChanged);
            this.accountListView.DoubleClick += new System.EventHandler(this.accountListView_DoubleClick);
            // 
            // columnHeaderAccountName
            // 
            this.columnHeaderAccountName.Text = "Name";
            this.columnHeaderAccountName.Width = 400;
            // 
            // columnHeaderAccountType
            // 
            this.columnHeaderAccountType.Text = "Type";
            this.columnHeaderAccountType.Width = 100;
            // 
            // columnHeaderBalance
            // 
            this.columnHeaderBalance.Text = "Balance";
            // 
            // currencyColumnHeader
            // 
            this.currencyColumnHeader.Text = "Currency";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // accountsToolStrip
            // 
            this.accountsToolStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.accountsToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.OpenToolStripButton,
            this.toolStripSeparator1,
            this.addToolStripButton,
            this.editToolStripButton,
            this.importToolStripButton,
            this.toolStripButton1});
            this.accountsToolStrip.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.accountsToolStrip.Location = new System.Drawing.Point(0, 0);
            this.accountsToolStrip.MinimumSize = new System.Drawing.Size(0, 60);
            this.accountsToolStrip.Name = "accountsToolStrip";
            this.accountsToolStrip.Size = new System.Drawing.Size(800, 60);
            this.accountsToolStrip.TabIndex = 2;
            this.accountsToolStrip.Text = "toolStrip1";
            // 
            // OpenToolStripButton
            // 
            this.OpenToolStripButton.Image = global::HECMoney.Properties.Resources.accounts_32;
            this.OpenToolStripButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.OpenToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.OpenToolStripButton.Name = "OpenToolStripButton";
            this.OpenToolStripButton.Size = new System.Drawing.Size(88, 57);
            this.OpenToolStripButton.Text = "Open Account";
            this.OpenToolStripButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.OpenToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.OpenToolStripButton.Click += new System.EventHandler(this.OpenToolStripButton_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 60);
            // 
            // addToolStripButton
            // 
            this.addToolStripButton.Image = global::HECMoney.Properties.Resources.plus32;
            this.addToolStripButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.addToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addToolStripButton.Name = "addToolStripButton";
            this.addToolStripButton.Size = new System.Drawing.Size(81, 57);
            this.addToolStripButton.Text = "Add Account";
            this.addToolStripButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.addToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.addToolStripButton.Click += new System.EventHandler(this.addToolStripButton_Click);
            // 
            // editToolStripButton
            // 
            this.editToolStripButton.Image = global::HECMoney.Properties.Resources.param32;
            this.editToolStripButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.editToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.editToolStripButton.Name = "editToolStripButton";
            this.editToolStripButton.Size = new System.Drawing.Size(79, 57);
            this.editToolStripButton.Text = "Edit Account";
            this.editToolStripButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.editToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.editToolStripButton.Click += new System.EventHandler(this.editToolStripButton_Click);
            // 
            // importToolStripButton
            // 
            this.importToolStripButton.Image = global::HECMoney.Properties.Resources.import_32;
            this.importToolStripButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.importToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.importToolStripButton.Name = "importToolStripButton";
            this.importToolStripButton.Size = new System.Drawing.Size(95, 57);
            this.importToolStripButton.Text = "Import Account";
            this.importToolStripButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.importToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.importToolStripButton.Click += new System.EventHandler(this.importToolStripButton_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Image = global::HECMoney.Properties.Resources.remove_32;
            this.toolStripButton1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(92, 57);
            this.toolStripButton1.Text = "Delete Account";
            this.toolStripButton1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.toolStripButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // AccountsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.accountsToolStrip);
            this.Controls.Add(this.accountListView);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AccountsForm";
            this.Text = "Accounts";
            this.Load += new System.EventHandler(this.AccountsForm_Load);
            this.accountsToolStrip.ResumeLayout(false);
            this.accountsToolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ListView accountListView;
        private ColumnHeader columnHeaderAccountName;
        private ColumnHeader columnHeaderAccountType;
        private ColumnHeader columnHeaderBalance;
        private OpenFileDialog openFileDialog1;
        private ColumnHeader currencyColumnHeader;
        private ToolStrip accountsToolStrip;
        private ToolStripButton addToolStripButton;
        private ToolStripButton editToolStripButton;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton importToolStripButton;
        private ToolStripButton OpenToolStripButton;
        private ToolStripButton toolStripButton1;
    }
}