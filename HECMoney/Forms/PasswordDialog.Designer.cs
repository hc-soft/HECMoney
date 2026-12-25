namespace HECMoney.Forms
{
    partial class PasswordDialog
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.passwordTextbox = new System.Windows.Forms.TextBox();
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.cancelButton = new System.Windows.Forms.Button();
            this.okButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.confirmPasswordPanel = new System.Windows.Forms.Panel();
            this.confirmPasswordTextBox = new System.Windows.Forms.TextBox();
            this.confirmLabelPanel = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.confirmPasswordPanel.SuspendLayout();
            this.confirmLabelPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.titleLabel.Location = new System.Drawing.Point(15, 0);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(3, 20, 3, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(466, 38);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Password";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // passwordTextbox
            // 
            this.passwordTextbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.passwordTextbox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.passwordTextbox.Location = new System.Drawing.Point(40, 15);
            this.passwordTextbox.Name = "passwordTextbox";
            this.passwordTextbox.PasswordChar = '*';
            this.passwordTextbox.Size = new System.Drawing.Size(386, 29);
            this.passwordTextbox.TabIndex = 1;
            // 
            // buttonPanel
            // 
            this.buttonPanel.Controls.Add(this.cancelButton);
            this.buttonPanel.Controls.Add(this.okButton);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonPanel.Location = new System.Drawing.Point(15, 176);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(466, 49);
            this.buttonPanel.TabIndex = 2;
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(274, 14);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 23);
            this.cancelButton.TabIndex = 1;
            this.cancelButton.Text = "&Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // okButton
            // 
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(99, 14);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(75, 23);
            this.okButton.TabIndex = 0;
            this.okButton.Text = "&Ok";
            this.okButton.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.passwordTextbox);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(15, 38);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(40, 15, 40, 10);
            this.panel1.Size = new System.Drawing.Size(466, 49);
            this.panel1.TabIndex = 3;
            // 
            // confirmPasswordPanel
            // 
            this.confirmPasswordPanel.Controls.Add(this.confirmPasswordTextBox);
            this.confirmPasswordPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.confirmPasswordPanel.Location = new System.Drawing.Point(15, 130);
            this.confirmPasswordPanel.Name = "confirmPasswordPanel";
            this.confirmPasswordPanel.Padding = new System.Windows.Forms.Padding(40, 15, 40, 10);
            this.confirmPasswordPanel.Size = new System.Drawing.Size(466, 49);
            this.confirmPasswordPanel.TabIndex = 4;
            this.confirmPasswordPanel.Visible = false;
            // 
            // confirmPasswordTextBox
            // 
            this.confirmPasswordTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.confirmPasswordTextBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.confirmPasswordTextBox.Location = new System.Drawing.Point(40, 15);
            this.confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            this.confirmPasswordTextBox.PasswordChar = '*';
            this.confirmPasswordTextBox.Size = new System.Drawing.Size(386, 29);
            this.confirmPasswordTextBox.TabIndex = 1;
            // 
            // confirmLabelPanel
            // 
            this.confirmLabelPanel.Controls.Add(this.label2);
            this.confirmLabelPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.confirmLabelPanel.Location = new System.Drawing.Point(15, 87);
            this.confirmLabelPanel.Name = "confirmLabelPanel";
            this.confirmLabelPanel.Padding = new System.Windows.Forms.Padding(40, 10, 40, 10);
            this.confirmLabelPanel.Size = new System.Drawing.Size(466, 43);
            this.confirmLabelPanel.TabIndex = 5;
            this.confirmLabelPanel.Visible = false;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(40, 10);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(386, 38);
            this.label2.TabIndex = 1;
            this.label2.Text = "Confirm Password";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PasswordDialog
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(496, 225);
            this.ControlBox = false;
            this.Controls.Add(this.confirmPasswordPanel);
            this.Controls.Add(this.confirmLabelPanel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.buttonPanel);
            this.Controls.Add(this.titleLabel);
            this.Name = "PasswordDialog";
            this.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Enter Password";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PasswordDialog_FormClosing);
            this.Load += new System.EventHandler(this.PasswordDialog_Load);
            this.buttonPanel.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.confirmPasswordPanel.ResumeLayout(false);
            this.confirmPasswordPanel.PerformLayout();
            this.confirmLabelPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Label titleLabel;
        private TextBox passwordTextbox;
        private Panel buttonPanel;
        private Button cancelButton;
        private Button okButton;
        private Panel panel1;
        private Panel confirmPasswordPanel;
        private TextBox confirmPasswordTextBox;
        private Panel confirmLabelPanel;
        private Label label2;
    }
}