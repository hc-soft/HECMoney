namespace HECMoney
{
    partial class StatementForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StatementForm));
            this.operationPanel = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.debitTabPage = new System.Windows.Forms.TabPage();
            this.debitOperation = new HECMoney.Controls.EditOperation();
            this.creditTabPage = new System.Windows.Forms.TabPage();
            this.creditOperation = new HECMoney.Controls.EditOperation();
            this.transferTabPage = new System.Windows.Forms.TabPage();
            this.transferOperation = new HECMoney.Controls.EditTransfer();
            this.tabImageList = new System.Windows.Forms.ImageList(this.components);
            this.operationView = new System.Windows.Forms.DataGridView();
            this.NumColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StateColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.DebitColumn = new HECMoney.Controls.CurrencyColumn();
            this.CreditColumn = new HECMoney.Controls.CurrencyColumn();
            this.BalanceColumn = new HECMoney.Controls.CurrencyColumn();
            this.listImageList = new System.Windows.Forms.ImageList(this.components);
            this.statementToolStrip = new System.Windows.Forms.ToolStrip();
            this.addToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.deleteToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.refreshToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.operationPanel.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.debitTabPage.SuspendLayout();
            this.creditTabPage.SuspendLayout();
            this.transferTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.operationView)).BeginInit();
            this.statementToolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // operationPanel
            // 
            this.operationPanel.Controls.Add(this.tabControl1);
            this.operationPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.operationPanel.Location = new System.Drawing.Point(0, 439);
            this.operationPanel.Name = "operationPanel";
            this.operationPanel.Size = new System.Drawing.Size(1267, 191);
            this.operationPanel.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.debitTabPage);
            this.tabControl1.Controls.Add(this.creditTabPage);
            this.tabControl1.Controls.Add(this.transferTabPage);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.ImageList = this.tabImageList;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1267, 191);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // debitTabPage
            // 
            this.debitTabPage.Controls.Add(this.debitOperation);
            this.debitTabPage.ImageKey = "expense_16.png";
            this.debitTabPage.Location = new System.Drawing.Point(4, 24);
            this.debitTabPage.Name = "debitTabPage";
            this.debitTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.debitTabPage.Size = new System.Drawing.Size(1259, 163);
            this.debitTabPage.TabIndex = 1;
            this.debitTabPage.Text = "Debit";
            this.debitTabPage.UseVisualStyleBackColor = true;
            // 
            // debitOperation
            // 
            this.debitOperation.Account = null;
            this.debitOperation.BackColor = System.Drawing.Color.PeachPuff;
            this.debitOperation.Categories = null;
            this.debitOperation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.debitOperation.Location = new System.Drawing.Point(3, 3);
            this.debitOperation.Name = "debitOperation";
            this.debitOperation.Operation = null;
            this.debitOperation.Size = new System.Drawing.Size(1253, 157);
            this.debitOperation.TabIndex = 0;
            this.debitOperation.Load += new System.EventHandler(this.debitOperation_Load);
            // 
            // creditTabPage
            // 
            this.creditTabPage.Controls.Add(this.creditOperation);
            this.creditTabPage.ImageKey = "revenu_16.png";
            this.creditTabPage.Location = new System.Drawing.Point(4, 24);
            this.creditTabPage.Name = "creditTabPage";
            this.creditTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.creditTabPage.Size = new System.Drawing.Size(192, 72);
            this.creditTabPage.TabIndex = 0;
            this.creditTabPage.Text = "Credit";
            this.creditTabPage.UseVisualStyleBackColor = true;
            // 
            // creditOperation
            // 
            this.creditOperation.Account = null;
            this.creditOperation.BackColor = System.Drawing.Color.Honeydew;
            this.creditOperation.Categories = null;
            this.creditOperation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.creditOperation.Location = new System.Drawing.Point(3, 3);
            this.creditOperation.Name = "creditOperation";
            this.creditOperation.Operation = null;
            this.creditOperation.Size = new System.Drawing.Size(186, 66);
            this.creditOperation.TabIndex = 0;
            this.creditOperation.TypeOperation = HECMoney.Controls.EditOperation.TypeOperations.credit;
            // 
            // transferTabPage
            // 
            this.transferTabPage.Controls.Add(this.transferOperation);
            this.transferTabPage.ImageKey = "virement_16.png";
            this.transferTabPage.Location = new System.Drawing.Point(4, 24);
            this.transferTabPage.Name = "transferTabPage";
            this.transferTabPage.Size = new System.Drawing.Size(192, 72);
            this.transferTabPage.TabIndex = 2;
            this.transferTabPage.Text = "Transfer";
            this.transferTabPage.UseVisualStyleBackColor = true;
            // 
            // transferOperation
            // 
            this.transferOperation.Account = null;
            this.transferOperation.BackColor = System.Drawing.Color.LightCyan;
            this.transferOperation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.transferOperation.Location = new System.Drawing.Point(0, 0);
            this.transferOperation.Name = "transferOperation";
            this.transferOperation.Operation = null;
            this.transferOperation.Size = new System.Drawing.Size(192, 72);
            this.transferOperation.TabIndex = 0;
            // 
            // tabImageList
            // 
            this.tabImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.tabImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("tabImageList.ImageStream")));
            this.tabImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.tabImageList.Images.SetKeyName(0, "revenu_16.png");
            this.tabImageList.Images.SetKeyName(1, "expense_16.png");
            this.tabImageList.Images.SetKeyName(2, "virement_16.png");
            // 
            // operationView
            // 
            this.operationView.AllowUserToAddRows = false;
            this.operationView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.operationView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.NumColumn,
            this.DateColumn,
            this.NameColumn,
            this.StateColumn,
            this.DebitColumn,
            this.CreditColumn,
            this.BalanceColumn});
            this.operationView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.operationView.Location = new System.Drawing.Point(0, 55);
            this.operationView.MultiSelect = false;
            this.operationView.Name = "operationView";
            this.operationView.RowTemplate.Height = 25;
            this.operationView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.operationView.Size = new System.Drawing.Size(1267, 384);
            this.operationView.TabIndex = 1;
            this.operationView.VirtualMode = true;
            this.operationView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.operationView_CellClick);
            this.operationView.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.operationView_CellEndEdit);
            this.operationView.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.operationView_CellValidating);
            this.operationView.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.operationView_CellValueChanged);
            this.operationView.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.operationView_CellValueNeeded);
            this.operationView.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.operationView_DataError);
            this.operationView.SelectionChanged += new System.EventHandler(this.operationView_SelectionChanged);
            this.operationView.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.operationView_UserDeletingRow);
            // 
            // NumColumn
            // 
            this.NumColumn.Frozen = true;
            this.NumColumn.HeaderText = "Num";
            this.NumColumn.Name = "NumColumn";
            // 
            // DateColumn
            // 
            this.DateColumn.Frozen = true;
            this.DateColumn.HeaderText = "Date";
            this.DateColumn.Name = "DateColumn";
            // 
            // NameColumn
            // 
            this.NameColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.NameColumn.Frozen = true;
            this.NameColumn.HeaderText = "Name";
            this.NameColumn.MaxInputLength = 100;
            this.NameColumn.Name = "NameColumn";
            this.NameColumn.Width = 64;
            // 
            // StateColumn
            // 
            this.StateColumn.Frozen = true;
            this.StateColumn.HeaderText = "St";
            this.StateColumn.Name = "StateColumn";
            this.StateColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.StateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.StateColumn.Width = 25;
            // 
            // DebitColumn
            // 
            this.DebitColumn.Frozen = true;
            this.DebitColumn.HeaderText = "Debit";
            this.DebitColumn.Name = "DebitColumn";
            this.DebitColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.DebitColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.DebitColumn.Unit = null;
            // 
            // CreditColumn
            // 
            this.CreditColumn.Frozen = true;
            this.CreditColumn.HeaderText = "Credit";
            this.CreditColumn.Name = "CreditColumn";
            this.CreditColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.CreditColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.CreditColumn.Unit = null;
            // 
            // BalanceColumn
            // 
            this.BalanceColumn.Frozen = true;
            this.BalanceColumn.HeaderText = "Balance";
            this.BalanceColumn.Name = "BalanceColumn";
            this.BalanceColumn.ReadOnly = true;
            this.BalanceColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.BalanceColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.BalanceColumn.Unit = null;
            // 
            // listImageList
            // 
            this.listImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.listImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("listImageList.ImageStream")));
            this.listImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.listImageList.Images.SetKeyName(0, "pointed_16.png");
            this.listImageList.Images.SetKeyName(1, "reconciled_16.png");
            // 
            // statementToolStrip
            // 
            this.statementToolStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statementToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addToolStripButton,
            this.deleteToolStripButton,
            this.refreshToolStripButton});
            this.statementToolStrip.Location = new System.Drawing.Point(0, 0);
            this.statementToolStrip.MinimumSize = new System.Drawing.Size(0, 55);
            this.statementToolStrip.Name = "statementToolStrip";
            this.statementToolStrip.Size = new System.Drawing.Size(1267, 55);
            this.statementToolStrip.TabIndex = 2;
            this.statementToolStrip.Text = "toolStrip1";
            // 
            // addToolStripButton
            // 
            this.addToolStripButton.Image = global::HECMoney.Properties.Resources.plus32;
            this.addToolStripButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.addToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addToolStripButton.Name = "addToolStripButton";
            this.addToolStripButton.Size = new System.Drawing.Size(89, 52);
            this.addToolStripButton.Text = "Add Operation";
            this.addToolStripButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.addToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.addToolStripButton.Click += new System.EventHandler(this.addToolStripButton_Click);
            // 
            // deleteToolStripButton
            // 
            this.deleteToolStripButton.Image = global::HECMoney.Properties.Resources.remove_32;
            this.deleteToolStripButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.deleteToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.deleteToolStripButton.Name = "deleteToolStripButton";
            this.deleteToolStripButton.Size = new System.Drawing.Size(100, 52);
            this.deleteToolStripButton.Text = "Delete Operation";
            this.deleteToolStripButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.deleteToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.deleteToolStripButton.Click += new System.EventHandler(this.deleteToolStripButton_Click);
            // 
            // refreshToolStripButton
            // 
            this.refreshToolStripButton.Image = global::HECMoney.Properties.Resources.refresh_32;
            this.refreshToolStripButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.refreshToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.refreshToolStripButton.Name = "refreshToolStripButton";
            this.refreshToolStripButton.Size = new System.Drawing.Size(50, 52);
            this.refreshToolStripButton.Text = "Refresh";
            this.refreshToolStripButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.refreshToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            // 
            // StatementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1267, 630);
            this.Controls.Add(this.operationView);
            this.Controls.Add(this.statementToolStrip);
            this.Controls.Add(this.operationPanel);
            this.Name = "StatementForm";
            this.Text = "Statement";
            this.Load += new System.EventHandler(this.StatementForm_Load);
            this.operationPanel.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.debitTabPage.ResumeLayout(false);
            this.creditTabPage.ResumeLayout(false);
            this.transferTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.operationView)).EndInit();
            this.statementToolStrip.ResumeLayout(false);
            this.statementToolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Panel operationPanel;
        private DataGridView operationView;
        private TabControl tabControl1;
        private TabPage creditTabPage;
        private Controls.EditOperation creditOperation;
        private TabPage debitTabPage;
        private Controls.EditOperation debitOperation;
        private TabPage transferTabPage;
        private Controls.EditTransfer transferOperation;
        private ImageList listImageList;
        private ImageList tabImageList;
        private DataGridViewTextBoxColumn NumColumn;
        private DataGridViewTextBoxColumn DateColumn;
        private DataGridViewTextBoxColumn NameColumn;
        private DataGridViewImageColumn StateColumn;
        private Controls.CurrencyColumn DebitColumn;
        private Controls.CurrencyColumn CreditColumn;
        private Controls.CurrencyColumn BalanceColumn;
        private ToolStrip statementToolStrip;
        private ToolStripButton addToolStripButton;
        private ToolStripButton deleteToolStripButton;
        private ToolStripButton refreshToolStripButton;
    }
}