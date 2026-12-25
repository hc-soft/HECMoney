namespace HECMoney.Controls
{
    partial class EditTransfer
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.NameLabel = new System.Windows.Forms.Label();
            this.CategoryLabel = new System.Windows.Forms.Label();
            this.NoteLabel = new System.Windows.Forms.Label();
            this.MemoTextBox = new System.Windows.Forms.TextBox();
            this.numComboBox = new System.Windows.Forms.ComboBox();
            this.operationDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.amount = new HECMoney.Controls.CurrencyBox();
            this.typeOperLabel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SourceAccountLabel = new System.Windows.Forms.Label();
            this.NameTextBox = new System.Windows.Forms.TextBox();
            this.ToComboBox = new HECMoney.Controls.AccountCombobox();
            this.bottomPanel = new System.Windows.Forms.Panel();
            this.NewButton = new System.Windows.Forms.Button();
            this.SaveButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.CancelButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.bottomPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 119F));
            this.tableLayoutPanel1.Controls.Add(this.NameLabel, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.CategoryLabel, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.NoteLabel, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.MemoTextBox, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.numComboBox, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.operationDate, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.amount, 4, 2);
            this.tableLayoutPanel1.Controls.Add(this.typeOperLabel, 4, 3);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.SourceAccountLabel, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.NameTextBox, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.ToComboBox, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(858, 127);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.NameLabel.Location = new System.Drawing.Point(3, 37);
            this.NameLabel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(26, 15);
            this.NameLabel.TabIndex = 6;
            this.NameLabel.Text = "To :";
            // 
            // CategoryLabel
            // 
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.CategoryLabel.Location = new System.Drawing.Point(3, 66);
            this.CategoryLabel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.Size = new System.Drawing.Size(46, 15);
            this.CategoryLabel.TabIndex = 7;
            this.CategoryLabel.Text = "Name :";
            // 
            // NoteLabel
            // 
            this.NoteLabel.AutoSize = true;
            this.NoteLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.NoteLabel.Location = new System.Drawing.Point(3, 100);
            this.NoteLabel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.NoteLabel.Name = "NoteLabel";
            this.NoteLabel.Size = new System.Drawing.Size(46, 15);
            this.NoteLabel.TabIndex = 8;
            this.NoteLabel.Text = "Notes :";
            // 
            // MemoTextBox
            // 
            this.MemoTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MemoTextBox.Location = new System.Drawing.Point(93, 98);
            this.MemoTextBox.Name = "MemoTextBox";
            this.MemoTextBox.Size = new System.Drawing.Size(527, 23);
            this.MemoTextBox.TabIndex = 6;
            // 
            // numComboBox
            // 
            this.numComboBox.FormattingEnabled = true;
            this.numComboBox.Location = new System.Drawing.Point(742, 3);
            this.numComboBox.Name = "numComboBox";
            this.numComboBox.Size = new System.Drawing.Size(113, 23);
            this.numComboBox.TabIndex = 1;
            // 
            // operationDate
            // 
            this.operationDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.operationDate.Location = new System.Drawing.Point(742, 35);
            this.operationDate.Name = "operationDate";
            this.operationDate.Size = new System.Drawing.Size(113, 23);
            this.operationDate.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(647, 5);
            this.label1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Num. :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(647, 37);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Date :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(647, 66);
            this.label3.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Amount :";
            // 
            // amount
            // 
            this.amount.AllowNegative = false;
            this.amount.BackColor = System.Drawing.SystemColors.Window;
            this.amount.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.amount.CurrencyUnit = null;
            this.amount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.amount.Location = new System.Drawing.Point(742, 64);
            this.amount.MaximumSize = new System.Drawing.Size(500, 23);
            this.amount.Name = "amount";
            this.amount.Size = new System.Drawing.Size(113, 23);
            this.amount.TabIndex = 5;
            this.amount.Value = null;
            // 
            // typeOperLabel
            // 
            this.typeOperLabel.AutoSize = true;
            this.typeOperLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.typeOperLabel.Location = new System.Drawing.Point(742, 95);
            this.typeOperLabel.Name = "typeOperLabel";
            this.typeOperLabel.Size = new System.Drawing.Size(79, 24);
            this.typeOperLabel.TabIndex = 17;
            this.typeOperLabel.Text = "Transfer";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(3, 5);
            this.label4.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 15);
            this.label4.TabIndex = 18;
            this.label4.Text = "From :";
            // 
            // SourceAccountLabel
            // 
            this.SourceAccountLabel.AutoSize = true;
            this.SourceAccountLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.SourceAccountLabel.Location = new System.Drawing.Point(93, 5);
            this.SourceAccountLabel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.SourceAccountLabel.Name = "SourceAccountLabel";
            this.SourceAccountLabel.Size = new System.Drawing.Size(103, 15);
            this.SourceAccountLabel.TabIndex = 19;
            this.SourceAccountLabel.Text = "{Source Account}";
            // 
            // NameTextBox
            // 
            this.NameTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NameTextBox.Location = new System.Drawing.Point(93, 64);
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.Size = new System.Drawing.Size(527, 23);
            this.NameTextBox.TabIndex = 4;
            // 
            // ToComboBox
            // 
            this.ToComboBox.Accounts = null;
            this.ToComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ToComboBox.DropDownHeight = 106;
            this.ToComboBox.ExcludedAccounts = new HECMoney.BusinessLayer.Models.Account[0];
            this.ToComboBox.Location = new System.Drawing.Point(93, 35);
            this.ToComboBox.MaximumSize = new System.Drawing.Size(0, 23);
            this.ToComboBox.Name = "ToComboBox";
            this.ToComboBox.SelectedAccount = null;
            this.ToComboBox.SelectedItem = null;
            this.ToComboBox.Size = new System.Drawing.Size(527, 23);
            this.ToComboBox.TabIndex = 2;
            this.ToComboBox.Leave += new System.EventHandler(this.ToComboBox_Leave);
            // 
            // bottomPanel
            // 
            this.bottomPanel.Controls.Add(this.NewButton);
            this.bottomPanel.Controls.Add(this.SaveButton);
            this.bottomPanel.Controls.Add(this.panel1);
            this.bottomPanel.Controls.Add(this.CancelButton);
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Location = new System.Drawing.Point(0, 127);
            this.bottomPanel.Name = "bottomPanel";
            this.bottomPanel.Size = new System.Drawing.Size(858, 28);
            this.bottomPanel.TabIndex = 1;
            // 
            // NewButton
            // 
            this.NewButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.NewButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.NewButton.Image = global::HECMoney.Properties.Resources.plus16;
            this.NewButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NewButton.Location = new System.Drawing.Point(0, 0);
            this.NewButton.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            this.NewButton.MaximumSize = new System.Drawing.Size(0, 30);
            this.NewButton.Name = "NewButton";
            this.NewButton.Size = new System.Drawing.Size(108, 28);
            this.NewButton.TabIndex = 9;
            this.NewButton.Text = "New";
            this.NewButton.UseVisualStyleBackColor = true;
            this.NewButton.Click += new System.EventHandler(this.NewButton_Click);
            // 
            // SaveButton
            // 
            this.SaveButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SaveButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.SaveButton.Image = global::HECMoney.Properties.Resources.save16;
            this.SaveButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SaveButton.Location = new System.Drawing.Point(607, 0);
            this.SaveButton.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            this.SaveButton.MaximumSize = new System.Drawing.Size(0, 30);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(114, 28);
            this.SaveButton.TabIndex = 7;
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(721, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(21, 28);
            this.panel1.TabIndex = 16;
            // 
            // CancelButton
            // 
            this.CancelButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.CancelButton.Image = global::HECMoney.Properties.Resources.cancel16;
            this.CancelButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.CancelButton.Location = new System.Drawing.Point(742, 0);
            this.CancelButton.MaximumSize = new System.Drawing.Size(0, 30);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(116, 28);
            this.CancelButton.TabIndex = 8;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.UseVisualStyleBackColor = true;
            // 
            // EditTransfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.bottomPanel);
            this.Name = "EditTransfer";
            this.Size = new System.Drawing.Size(858, 155);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.bottomPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label NameLabel;
        private Label CategoryLabel;
        private Label NoteLabel;
        private TextBox MemoTextBox;
        private ComboBox numComboBox;
        private DateTimePicker operationDate;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox NameTextBox;
        private CurrencyBox amount;
        private Panel bottomPanel;
        private Button SaveButton;
        private Panel panel1;
        private Button CancelButton;
        private EditCategory Category;
        private Label typeOperLabel;
        private Label label4;
        private Label SourceAccountLabel;
        private Button NewButton;
        private AccountCombobox ToComboBox;
    }
}
