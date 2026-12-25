namespace HECMoney.Forms
{
    partial class FilePropertyForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FilePropertyForm));
            this.versionPanel = new System.Windows.Forms.Panel();
            this.changePasswordButton = new System.Windows.Forms.Button();
            this.versionValue = new System.Windows.Forms.Label();
            this.versionLabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.unitComboBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.accountCountPanel = new System.Windows.Forms.Panel();
            this.accountCountValue = new System.Windows.Forms.Label();
            this.accountCountLabel = new System.Windows.Forms.Label();
            this.ButtonPanel = new System.Windows.Forms.Panel();
            this.okButton = new System.Windows.Forms.Button();
            this.filenamePanel = new System.Windows.Forms.Panel();
            this.filenameValue = new System.Windows.Forms.Label();
            this.filenameLabel = new System.Windows.Forms.Label();
            this.versionPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.accountCountPanel.SuspendLayout();
            this.ButtonPanel.SuspendLayout();
            this.filenamePanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // versionPanel
            // 
            this.versionPanel.Controls.Add(this.changePasswordButton);
            this.versionPanel.Controls.Add(this.versionValue);
            this.versionPanel.Controls.Add(this.versionLabel);
            this.versionPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.versionPanel.Location = new System.Drawing.Point(0, 40);
            this.versionPanel.Name = "versionPanel";
            this.versionPanel.Padding = new System.Windows.Forms.Padding(10, 10, 10, 0);
            this.versionPanel.Size = new System.Drawing.Size(746, 40);
            this.versionPanel.TabIndex = 0;
            // 
            // changePasswordButton
            // 
            this.changePasswordButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.changePasswordButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.changePasswordButton.Image = global::HECMoney.Properties.Resources.refresh_16;
            this.changePasswordButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.changePasswordButton.Location = new System.Drawing.Point(557, 10);
            this.changePasswordButton.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.changePasswordButton.Name = "changePasswordButton";
            this.changePasswordButton.Size = new System.Drawing.Size(179, 30);
            this.changePasswordButton.TabIndex = 5;
            this.changePasswordButton.Text = "Change Password";
            this.changePasswordButton.UseVisualStyleBackColor = true;
            this.changePasswordButton.Click += new System.EventHandler(this.changePasswordButton_Click);
            // 
            // versionValue
            // 
            this.versionValue.Dock = System.Windows.Forms.DockStyle.Left;
            this.versionValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.versionValue.Location = new System.Drawing.Point(156, 10);
            this.versionValue.Name = "versionValue";
            this.versionValue.Size = new System.Drawing.Size(100, 30);
            this.versionValue.TabIndex = 1;
            this.versionValue.Text = "0.0.0";
            // 
            // versionLabel
            // 
            this.versionLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.versionLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.versionLabel.Location = new System.Drawing.Point(10, 10);
            this.versionLabel.Name = "versionLabel";
            this.versionLabel.Size = new System.Drawing.Size(146, 30);
            this.versionLabel.TabIndex = 0;
            this.versionLabel.Text = "Version :";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.unitComboBox);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 80);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(10, 10, 10, 0);
            this.panel1.Size = new System.Drawing.Size(746, 40);
            this.panel1.TabIndex = 1;
            // 
            // unitComboBox
            // 
            this.unitComboBox.Dock = System.Windows.Forms.DockStyle.Left;
            this.unitComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.unitComboBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.unitComboBox.FormattingEnabled = true;
            this.unitComboBox.Location = new System.Drawing.Point(156, 10);
            this.unitComboBox.Name = "unitComboBox";
            this.unitComboBox.Size = new System.Drawing.Size(233, 29);
            this.unitComboBox.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Left;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(10, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 30);
            this.label2.TabIndex = 0;
            this.label2.Text = "Default Currency Unit :";
            // 
            // accountCountPanel
            // 
            this.accountCountPanel.Controls.Add(this.accountCountValue);
            this.accountCountPanel.Controls.Add(this.accountCountLabel);
            this.accountCountPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.accountCountPanel.Location = new System.Drawing.Point(0, 120);
            this.accountCountPanel.Name = "accountCountPanel";
            this.accountCountPanel.Padding = new System.Windows.Forms.Padding(10, 10, 10, 0);
            this.accountCountPanel.Size = new System.Drawing.Size(746, 40);
            this.accountCountPanel.TabIndex = 2;
            // 
            // accountCountValue
            // 
            this.accountCountValue.Dock = System.Windows.Forms.DockStyle.Left;
            this.accountCountValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.accountCountValue.Location = new System.Drawing.Point(156, 10);
            this.accountCountValue.Name = "accountCountValue";
            this.accountCountValue.Size = new System.Drawing.Size(220, 30);
            this.accountCountValue.TabIndex = 1;
            this.accountCountValue.Text = "0 account";
            // 
            // accountCountLabel
            // 
            this.accountCountLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.accountCountLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.accountCountLabel.Location = new System.Drawing.Point(10, 10);
            this.accountCountLabel.Name = "accountCountLabel";
            this.accountCountLabel.Size = new System.Drawing.Size(146, 30);
            this.accountCountLabel.TabIndex = 0;
            this.accountCountLabel.Text = "Number of Account :";
            // 
            // ButtonPanel
            // 
            this.ButtonPanel.Controls.Add(this.okButton);
            this.ButtonPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonPanel.Location = new System.Drawing.Point(0, 211);
            this.ButtonPanel.Name = "ButtonPanel";
            this.ButtonPanel.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.ButtonPanel.Size = new System.Drawing.Size(746, 59);
            this.ButtonPanel.TabIndex = 3;
            // 
            // okButton
            // 
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.okButton.Image = global::HECMoney.Properties.Resources.ok_32;
            this.okButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.okButton.Location = new System.Drawing.Point(310, 9);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(105, 43);
            this.okButton.TabIndex = 0;
            this.okButton.Text = "  &Ok";
            this.okButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.okButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.okButton.UseVisualStyleBackColor = true;
            // 
            // filenamePanel
            // 
            this.filenamePanel.Controls.Add(this.filenameValue);
            this.filenamePanel.Controls.Add(this.filenameLabel);
            this.filenamePanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filenamePanel.Location = new System.Drawing.Point(0, 0);
            this.filenamePanel.Name = "filenamePanel";
            this.filenamePanel.Padding = new System.Windows.Forms.Padding(10, 10, 10, 0);
            this.filenamePanel.Size = new System.Drawing.Size(746, 40);
            this.filenamePanel.TabIndex = 4;
            // 
            // filenameValue
            // 
            this.filenameValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filenameValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.filenameValue.Location = new System.Drawing.Point(156, 10);
            this.filenameValue.Name = "filenameValue";
            this.filenameValue.Size = new System.Drawing.Size(580, 30);
            this.filenameValue.TabIndex = 1;
            // 
            // filenameLabel
            // 
            this.filenameLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.filenameLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.filenameLabel.Location = new System.Drawing.Point(10, 10);
            this.filenameLabel.Name = "filenameLabel";
            this.filenameLabel.Size = new System.Drawing.Size(146, 30);
            this.filenameLabel.TabIndex = 0;
            this.filenameLabel.Text = "File name :";
            // 
            // FilePropertyForm
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(746, 270);
            this.ControlBox = false;
            this.Controls.Add(this.ButtonPanel);
            this.Controls.Add(this.accountCountPanel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.versionPanel);
            this.Controls.Add(this.filenamePanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FilePropertyForm";
            this.Text = "Property of the File";
            this.Load += new System.EventHandler(this.FilePropertyForm_Load);
            this.versionPanel.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.accountCountPanel.ResumeLayout(false);
            this.ButtonPanel.ResumeLayout(false);
            this.filenamePanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel versionPanel;
        private Label versionValue;
        private Label versionLabel;
        private Panel panel1;
        private ComboBox unitComboBox;
        private Label label2;
        private Panel accountCountPanel;
        private Label accountCountValue;
        private Label accountCountLabel;
        private Button changePasswordButton;
        private Panel ButtonPanel;
        private Panel filenamePanel;
        private Label filenameValue;
        private Label filenameLabel;
        private Button okButton;
    }
}