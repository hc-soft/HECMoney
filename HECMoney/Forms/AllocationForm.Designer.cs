namespace HECMoney.Forms
{
    partial class AllocationForm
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
            this.headerLabel = new System.Windows.Forms.Label();
            this.bottomPanel = new System.Windows.Forms.Panel();
            this.affectedPercentage = new System.Windows.Forms.ProgressBar();
            this.operationAmount = new System.Windows.Forms.Label();
            this.remainingValue = new System.Windows.Forms.Label();
            this.affectedValue = new System.Windows.Forms.Label();
            this.opAmountLabel = new System.Windows.Forms.Label();
            this.remainLabel = new System.Windows.Forms.Label();
            this.SumLabel = new System.Windows.Forms.Label();
            this.cancelButton = new System.Windows.Forms.Button();
            this.okButton = new System.Windows.Forms.Button();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.deleteAllButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.allocationGrid = new System.Windows.Forms.DataGridView();
            this.CategoryColumn = new HECMoney.Controls.CategoryColumn();
            this.DescriptionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AmountColumn = new HECMoney.Controls.CurrencyColumn();
            this.bottomPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.allocationGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // headerLabel
            // 
            this.headerLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerLabel.Location = new System.Drawing.Point(0, 0);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(800, 50);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "Define amount spent for each category. Total must be Operation total amount";
            // 
            // bottomPanel
            // 
            this.bottomPanel.Controls.Add(this.affectedPercentage);
            this.bottomPanel.Controls.Add(this.operationAmount);
            this.bottomPanel.Controls.Add(this.remainingValue);
            this.bottomPanel.Controls.Add(this.affectedValue);
            this.bottomPanel.Controls.Add(this.opAmountLabel);
            this.bottomPanel.Controls.Add(this.remainLabel);
            this.bottomPanel.Controls.Add(this.SumLabel);
            this.bottomPanel.Controls.Add(this.cancelButton);
            this.bottomPanel.Controls.Add(this.okButton);
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Location = new System.Drawing.Point(0, 350);
            this.bottomPanel.Name = "bottomPanel";
            this.bottomPanel.Size = new System.Drawing.Size(800, 100);
            this.bottomPanel.TabIndex = 1;
            // 
            // affectedPercentage
            // 
            this.affectedPercentage.Location = new System.Drawing.Point(363, -2);
            this.affectedPercentage.Name = "affectedPercentage";
            this.affectedPercentage.Size = new System.Drawing.Size(313, 17);
            this.affectedPercentage.TabIndex = 9;
            // 
            // operationAmount
            // 
            this.operationAmount.Location = new System.Drawing.Point(549, 69);
            this.operationAmount.Name = "operationAmount";
            this.operationAmount.Size = new System.Drawing.Size(93, 22);
            this.operationAmount.TabIndex = 8;
            this.operationAmount.Text = "0,00 €";
            this.operationAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // remainingValue
            // 
            this.remainingValue.Location = new System.Drawing.Point(549, 42);
            this.remainingValue.Name = "remainingValue";
            this.remainingValue.Size = new System.Drawing.Size(93, 22);
            this.remainingValue.TabIndex = 7;
            this.remainingValue.Text = "0,00 €";
            this.remainingValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // affectedValue
            // 
            this.affectedValue.Location = new System.Drawing.Point(549, 18);
            this.affectedValue.Name = "affectedValue";
            this.affectedValue.Size = new System.Drawing.Size(93, 22);
            this.affectedValue.TabIndex = 6;
            this.affectedValue.Text = "0,00 €";
            this.affectedValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // opAmountLabel
            // 
            this.opAmountLabel.Location = new System.Drawing.Point(337, 71);
            this.opAmountLabel.Name = "opAmountLabel";
            this.opAmountLabel.Size = new System.Drawing.Size(145, 20);
            this.opAmountLabel.TabIndex = 5;
            this.opAmountLabel.Text = "Operation amount :";
            this.opAmountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // remainLabel
            // 
            this.remainLabel.Location = new System.Drawing.Point(337, 42);
            this.remainLabel.Name = "remainLabel";
            this.remainLabel.Size = new System.Drawing.Size(145, 20);
            this.remainLabel.TabIndex = 4;
            this.remainLabel.Text = "Remaining amount :";
            this.remainLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // SumLabel
            // 
            this.SumLabel.Location = new System.Drawing.Point(337, 17);
            this.SumLabel.Name = "SumLabel";
            this.SumLabel.Size = new System.Drawing.Size(145, 23);
            this.SumLabel.TabIndex = 3;
            this.SumLabel.Text = "Total affected :";
            this.SumLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(687, 53);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(101, 23);
            this.cancelButton.TabIndex = 2;
            this.cancelButton.Text = "&Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // okButton
            // 
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(687, 17);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(101, 23);
            this.okButton.TabIndex = 1;
            this.okButton.Text = "&Terminate";
            this.okButton.UseVisualStyleBackColor = true;
            // 
            // rightPanel
            // 
            this.rightPanel.Controls.Add(this.deleteAllButton);
            this.rightPanel.Controls.Add(this.deleteButton);
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.rightPanel.Location = new System.Drawing.Point(676, 50);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.Size = new System.Drawing.Size(124, 300);
            this.rightPanel.TabIndex = 2;
            // 
            // deleteAllButton
            // 
            this.deleteAllButton.Location = new System.Drawing.Point(11, 49);
            this.deleteAllButton.Name = "deleteAllButton";
            this.deleteAllButton.Size = new System.Drawing.Size(101, 23);
            this.deleteAllButton.TabIndex = 1;
            this.deleteAllButton.Text = "Delete &All";
            this.deleteAllButton.UseVisualStyleBackColor = true;
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(11, 11);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(101, 23);
            this.deleteButton.TabIndex = 0;
            this.deleteButton.Text = "&Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            // 
            // allocationGrid
            // 
            this.allocationGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.allocationGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CategoryColumn,
            this.DescriptionColumn,
            this.AmountColumn});
            this.allocationGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.allocationGrid.Location = new System.Drawing.Point(0, 50);
            this.allocationGrid.Name = "allocationGrid";
            this.allocationGrid.RowTemplate.Height = 25;
            this.allocationGrid.Size = new System.Drawing.Size(676, 300);
            this.allocationGrid.TabIndex = 3;
            this.allocationGrid.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.allocationGrid_CellBeginEdit);
            this.allocationGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.allocationGrid_CellEndEdit);
            this.allocationGrid.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.allocationGrid_CellFormatting);
            this.allocationGrid.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.allocationGrid_CellLeave);
            this.allocationGrid.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.allocationGrid_DataError);
            this.allocationGrid.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.allocationGrid_EditingControlShowing);
            this.allocationGrid.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.allocationGrid_RowsRemoved);
            // 
            // CategoryColumn
            // 
            this.CategoryColumn.Frozen = true;
            this.CategoryColumn.HeaderText = "Category";
            this.CategoryColumn.Name = "CategoryColumn";
            this.CategoryColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.CategoryColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.CategoryColumn.Width = 250;
            // 
            // DescriptionColumn
            // 
            this.DescriptionColumn.Frozen = true;
            this.DescriptionColumn.HeaderText = "Description";
            this.DescriptionColumn.Name = "DescriptionColumn";
            this.DescriptionColumn.Width = 250;
            // 
            // AmountColumn
            // 
            this.AmountColumn.Frozen = true;
            this.AmountColumn.HeaderText = "Amount";
            this.AmountColumn.Name = "AmountColumn";
            this.AmountColumn.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.AmountColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.AmountColumn.Unit = null;
            this.AmountColumn.Width = 125;
            // 
            // AllocationForm
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.allocationGrid);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.bottomPanel);
            this.Controls.Add(this.headerLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AllocationForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Multi-Category operation";
            this.Load += new System.EventHandler(this.AllocationForm_Load);
            this.bottomPanel.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.allocationGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Label headerLabel;
        private Panel bottomPanel;
        private Panel rightPanel;
        private DataGridView allocationGrid;
        private ProgressBar affectedPercentage;
        private Label operationAmount;
        private Label remainingValue;
        private Label affectedValue;
        private Label opAmountLabel;
        private Label remainLabel;
        private Label SumLabel;
        private Button cancelButton;
        private Button okButton;
        private Button deleteAllButton;
        private Button deleteButton;
        private Controls.CategoryColumn CategoryColumn;
        private DataGridViewTextBoxColumn DescriptionColumn;
        private Controls.CurrencyColumn AmountColumn;
    }
}