namespace HECMoney.Controls
{
    partial class AccountCombobox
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountCombobox));
            this.AccountCombo = new System.Windows.Forms.ComboBox();
            this.sortButton = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // AccountCombo
            // 
            this.AccountCombo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AccountCombo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.AccountCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AccountCombo.FormattingEnabled = true;
            this.AccountCombo.Location = new System.Drawing.Point(0, 0);
            this.AccountCombo.Name = "AccountCombo";
            this.AccountCombo.Size = new System.Drawing.Size(444, 24);
            this.AccountCombo.TabIndex = 0;
            this.AccountCombo.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.AccountCombo_DrawItem);
            this.AccountCombo.SelectedIndexChanged += new System.EventHandler(this.AccountCombo_SelectedIndexChanged);
            this.AccountCombo.SelectedValueChanged += new System.EventHandler(this.AccountCombo_SelectedValueChanged);
            // 
            // sortButton
            // 
            this.sortButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.sortButton.ImageIndex = 1;
            this.sortButton.ImageList = this.imageList1;
            this.sortButton.Location = new System.Drawing.Point(444, 0);
            this.sortButton.Name = "sortButton";
            this.sortButton.Size = new System.Drawing.Size(36, 23);
            this.sortButton.TabIndex = 1;
            this.sortButton.UseVisualStyleBackColor = true;
            this.sortButton.Click += new System.EventHandler(this.sortButton_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "grouplist_16.png");
            this.imageList1.Images.SetKeyName(1, "flatlist_16.png");
            // 
            // AccountCombobox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.AccountCombo);
            this.Controls.Add(this.sortButton);
            this.MaximumSize = new System.Drawing.Size(0, 24);
            this.Name = "AccountCombobox";
            this.Size = new System.Drawing.Size(480, 23);
            this.ResumeLayout(false);

        }

        #endregion

        private ComboBox AccountCombo;
        private Button sortButton;
        private ImageList imageList1;
    }
}
