namespace HECMoney.Controls
{
    partial class CurrencyBox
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
            this.unitLabel = new System.Windows.Forms.Label();
            this.valueTextBox = new System.Windows.Forms.TextBox();
            this.operLabel = new System.Windows.Forms.Label();
            this.LeftLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // unitLabel
            // 
            this.unitLabel.BackColor = System.Drawing.SystemColors.Window;
            this.unitLabel.Dock = System.Windows.Forms.DockStyle.Right;
            this.unitLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.unitLabel.Location = new System.Drawing.Point(447, 0);
            this.unitLabel.Margin = new System.Windows.Forms.Padding(10, 10, 5, 0);
            this.unitLabel.Name = "unitLabel";
            this.unitLabel.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.unitLabel.Size = new System.Drawing.Size(24, 19);
            this.unitLabel.TabIndex = 0;
            this.unitLabel.Text = "€";
            // 
            // valueTextBox
            // 
            this.valueTextBox.AcceptsTab = true;
            this.valueTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.valueTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.valueTextBox.Location = new System.Drawing.Point(10, 0);
            this.valueTextBox.Margin = new System.Windows.Forms.Padding(10, 5, 3, 3);
            this.valueTextBox.MaxLength = 15;
            this.valueTextBox.MinimumSize = new System.Drawing.Size(0, 20);
            this.valueTextBox.Name = "valueTextBox";
            this.valueTextBox.Size = new System.Drawing.Size(424, 20);
            this.valueTextBox.TabIndex = 1;
            this.valueTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.valueTextBox_KeyPress);
            // 
            // operLabel
            // 
            this.operLabel.AutoSize = true;
            this.operLabel.BackColor = System.Drawing.SystemColors.Window;
            this.operLabel.Dock = System.Windows.Forms.DockStyle.Right;
            this.operLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.operLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.operLabel.Location = new System.Drawing.Point(434, 0);
            this.operLabel.Margin = new System.Windows.Forms.Padding(10, 10, 5, 0);
            this.operLabel.Name = "operLabel";
            this.operLabel.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.operLabel.Size = new System.Drawing.Size(13, 18);
            this.operLabel.TabIndex = 2;
            this.operLabel.Text = " .";
            // 
            // LeftLabel
            // 
            this.LeftLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.LeftLabel.Location = new System.Drawing.Point(0, 0);
            this.LeftLabel.Name = "LeftLabel";
            this.LeftLabel.Size = new System.Drawing.Size(10, 19);
            this.LeftLabel.TabIndex = 3;
            // 
            // CurrencyBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Controls.Add(this.valueTextBox);
            this.Controls.Add(this.LeftLabel);
            this.Controls.Add(this.operLabel);
            this.Controls.Add(this.unitLabel);
            this.MaximumSize = new System.Drawing.Size(500, 23);
            this.Name = "CurrencyBox";
            this.Size = new System.Drawing.Size(471, 19);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label unitLabel;
        private TextBox valueTextBox;
        private Label operLabel;
        private Label LeftLabel;
    }
}
