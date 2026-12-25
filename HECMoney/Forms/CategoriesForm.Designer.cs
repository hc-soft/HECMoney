namespace HECMoney.Forms
{
    partial class CategoriesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CategoriesForm));
            this.categoryToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.categoryToolStrip = new System.Windows.Forms.ToolStrip();
            this.addCategoryToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.addChildToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.removeCategoryToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.revenuCategoryTreeView = new System.Windows.Forms.TreeView();
            this.categoryImageList = new System.Windows.Forms.ImageList(this.components);
            this.categoryTypeTabControl = new System.Windows.Forms.TabControl();
            this.revenusPage = new System.Windows.Forms.TabPage();
            this.ExpensePage = new System.Windows.Forms.TabPage();
            this.expenseCategoryTreeView = new System.Windows.Forms.TreeView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.refreshToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.categoryToolStrip.SuspendLayout();
            this.categoryTypeTabControl.SuspendLayout();
            this.revenusPage.SuspendLayout();
            this.ExpensePage.SuspendLayout();
            this.SuspendLayout();
            // 
            // categoryToolStrip
            // 
            this.categoryToolStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.categoryToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addCategoryToolStripButton,
            this.addChildToolStripButton,
            this.removeCategoryToolStripButton,
            this.refreshToolStripButton});
            this.categoryToolStrip.Location = new System.Drawing.Point(0, 0);
            this.categoryToolStrip.MinimumSize = new System.Drawing.Size(0, 55);
            this.categoryToolStrip.Name = "categoryToolStrip";
            this.categoryToolStrip.Size = new System.Drawing.Size(1152, 55);
            this.categoryToolStrip.TabIndex = 0;
            this.categoryToolStrip.Text = "categoryToolStrip";
            // 
            // addCategoryToolStripButton
            // 
            this.addCategoryToolStripButton.Image = global::HECMoney.Properties.Resources.plus32;
            this.addCategoryToolStripButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.addCategoryToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addCategoryToolStripButton.Name = "addCategoryToolStripButton";
            this.addCategoryToolStripButton.Size = new System.Drawing.Size(84, 52);
            this.addCategoryToolStripButton.Text = "Add Category";
            this.addCategoryToolStripButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.addCategoryToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.addCategoryToolStripButton.ToolTipText = "Add a new category";
            this.addCategoryToolStripButton.Click += new System.EventHandler(this.addCategoryToolStripButton_Click);
            // 
            // addChildToolStripButton
            // 
            this.addChildToolStripButton.Image = global::HECMoney.Properties.Resources.plus32;
            this.addChildToolStripButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.addChildToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addChildToolStripButton.Name = "addChildToolStripButton";
            this.addChildToolStripButton.Size = new System.Drawing.Size(88, 52);
            this.addChildToolStripButton.Text = "Add Child Cat.";
            this.addChildToolStripButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.addChildToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.addChildToolStripButton.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // removeCategoryToolStripButton
            // 
            this.removeCategoryToolStripButton.Image = global::HECMoney.Properties.Resources.remove_32;
            this.removeCategoryToolStripButton.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.removeCategoryToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.removeCategoryToolStripButton.Name = "removeCategoryToolStripButton";
            this.removeCategoryToolStripButton.Size = new System.Drawing.Size(78, 52);
            this.removeCategoryToolStripButton.Text = "Remove Cat.";
            this.removeCategoryToolStripButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.removeCategoryToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.removeCategoryToolStripButton.ToolTipText = "Remove selected category";
            this.removeCategoryToolStripButton.Click += new System.EventHandler(this.removeCategoryToolStripButton_Click);
            // 
            // revenuCategoryTreeView
            // 
            this.revenuCategoryTreeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.revenuCategoryTreeView.ImageIndex = 0;
            this.revenuCategoryTreeView.ImageList = this.categoryImageList;
            this.revenuCategoryTreeView.LabelEdit = true;
            this.revenuCategoryTreeView.Location = new System.Drawing.Point(3, 3);
            this.revenuCategoryTreeView.Name = "revenuCategoryTreeView";
            this.revenuCategoryTreeView.SelectedImageIndex = 0;
            this.revenuCategoryTreeView.Size = new System.Drawing.Size(1138, 468);
            this.revenuCategoryTreeView.TabIndex = 1;
            this.revenuCategoryTreeView.AfterLabelEdit += new System.Windows.Forms.NodeLabelEditEventHandler(this.revenuCategoryTreeView_AfterLabelEdit);
            // 
            // categoryImageList
            // 
            this.categoryImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.categoryImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("categoryImageList.ImageStream")));
            this.categoryImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.categoryImageList.Images.SetKeyName(0, "virement_16.png");
            this.categoryImageList.Images.SetKeyName(1, "expense_16.png");
            this.categoryImageList.Images.SetKeyName(2, "revenu_16.png");
            // 
            // categoryTypeTabControl
            // 
            this.categoryTypeTabControl.Controls.Add(this.revenusPage);
            this.categoryTypeTabControl.Controls.Add(this.ExpensePage);
            this.categoryTypeTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.categoryTypeTabControl.ImageList = this.categoryImageList;
            this.categoryTypeTabControl.Location = new System.Drawing.Point(0, 78);
            this.categoryTypeTabControl.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.categoryTypeTabControl.Name = "categoryTypeTabControl";
            this.categoryTypeTabControl.SelectedIndex = 0;
            this.categoryTypeTabControl.ShowToolTips = true;
            this.categoryTypeTabControl.Size = new System.Drawing.Size(1152, 502);
            this.categoryTypeTabControl.TabIndex = 2;
            // 
            // revenusPage
            // 
            this.revenusPage.Controls.Add(this.revenuCategoryTreeView);
            this.revenusPage.ImageIndex = 2;
            this.revenusPage.Location = new System.Drawing.Point(4, 24);
            this.revenusPage.Name = "revenusPage";
            this.revenusPage.Padding = new System.Windows.Forms.Padding(3);
            this.revenusPage.Size = new System.Drawing.Size(1144, 474);
            this.revenusPage.TabIndex = 0;
            this.revenusPage.Text = "Revenus";
            this.revenusPage.UseVisualStyleBackColor = true;
            // 
            // ExpensePage
            // 
            this.ExpensePage.Controls.Add(this.expenseCategoryTreeView);
            this.ExpensePage.ImageIndex = 1;
            this.ExpensePage.Location = new System.Drawing.Point(4, 24);
            this.ExpensePage.Name = "ExpensePage";
            this.ExpensePage.Padding = new System.Windows.Forms.Padding(3);
            this.ExpensePage.Size = new System.Drawing.Size(1144, 474);
            this.ExpensePage.TabIndex = 1;
            this.ExpensePage.Text = "Expenses";
            this.ExpensePage.UseVisualStyleBackColor = true;
            // 
            // expenseCategoryTreeView
            // 
            this.expenseCategoryTreeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.expenseCategoryTreeView.ImageIndex = 0;
            this.expenseCategoryTreeView.ImageList = this.categoryImageList;
            this.expenseCategoryTreeView.LabelEdit = true;
            this.expenseCategoryTreeView.Location = new System.Drawing.Point(3, 3);
            this.expenseCategoryTreeView.Name = "expenseCategoryTreeView";
            this.expenseCategoryTreeView.SelectedImageIndex = 0;
            this.expenseCategoryTreeView.Size = new System.Drawing.Size(1138, 468);
            this.expenseCategoryTreeView.TabIndex = 2;
            this.expenseCategoryTreeView.AfterLabelEdit += new System.Windows.Forms.NodeLabelEditEventHandler(this.expenseCategoryTreeView_AfterLabelEdit);
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 55);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1152, 23);
            this.panel1.TabIndex = 3;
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
            this.refreshToolStripButton.Click += new System.EventHandler(this.refreshToolStripButton_Click);
            // 
            // CategoriesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1152, 580);
            this.Controls.Add(this.categoryTypeTabControl);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.categoryToolStrip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CategoriesForm";
            this.Text = "Categories";
            this.Load += new System.EventHandler(this.Categories_Load);
            this.categoryToolStrip.ResumeLayout(false);
            this.categoryToolStrip.PerformLayout();
            this.categoryTypeTabControl.ResumeLayout(false);
            this.revenusPage.ResumeLayout(false);
            this.ExpensePage.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ToolTip categoryToolTip;
        private ToolStrip categoryToolStrip;
        private ToolStripButton addCategoryToolStripButton;
        private ToolStripButton removeCategoryToolStripButton;
        private TreeView revenuCategoryTreeView;
        private ImageList categoryImageList;
        private TabControl categoryTypeTabControl;
        private TabPage revenusPage;
        private TabPage ExpensePage;
        private TreeView expenseCategoryTreeView;
        private Panel panel1;
        private ToolStripButton addChildToolStripButton;
        private ToolStripButton refreshToolStripButton;
    }
}