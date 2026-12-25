using HECMoney.BusinessLayer;
using HECMoney.BusinessLayer.Models;
using HECMoney.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using TreeView = System.Windows.Forms.TreeView;

namespace HECMoney.Forms
{
    public partial class CategoriesForm : Form, IChildWindow
    {
        private MoneyFile _File;

        public ToolStrip ToolStrip => categoryToolStrip;

        public CategoriesForm(MoneyFile file)
        {
            _File = file;
            InitializeComponent();
        }

        private async void Categories_Load(object sender, EventArgs e)
        {
            await RefreshListAsync();
        }

        private void AddSubNodes(TreeNode parentNode, Category parentCategory, int imageIndex)
        {
            foreach(var cat in parentCategory.Childs)
            {
                var newNode = parentNode.Nodes.Add(cat.Id.ToString(), cat.Name, imageIndex,imageIndex);
                newNode.Tag = cat;
            }
        }

        public bool IsSelected
        {
            get
            {
                if (categoryTypeTabControl.SelectedIndex == 0)
                    return revenuCategoryTreeView.SelectedNode != null;
                else
                    return expenseCategoryTreeView.SelectedNode != null;
            }
        }

        private TreeNode SelectedNode
        {
            get
            {
                if (categoryTypeTabControl.SelectedIndex == 0)
                    return revenuCategoryTreeView.SelectedNode;
                else
                    return expenseCategoryTreeView.SelectedNode;
            }
        }


        private TreeView SelectedTreeview { 
            get
            {
                if (categoryTypeTabControl.SelectedIndex == 0)
                    return revenuCategoryTreeView;
                else
                    return expenseCategoryTreeView;
            } 
        }
        private int SelectedImageIndex
        {
            get
            {
                if (categoryTypeTabControl.SelectedIndex == 0)
                    return 1;
                else
                    return 2;
            }
        }

        private CategoryType SelectedCategoryType
        {
            get
            {
                if (categoryTypeTabControl.SelectedIndex == 0)
                    return CategoryType.credit;
                else
                    return CategoryType.debit;
            }
        }
        private void EnableControls()
        {
            removeCategoryToolStripButton.Enabled = IsSelected;
        }
        private async Task RefreshListAsync(BusinessLayer.Models.CategoryType? type=null, bool keepSelection=true)
        {

            

            if (type == null)
            {
                await RefreshListAsync(CategoryType.debit);
                await RefreshListAsync(CategoryType.credit);
            }
            else
            {
                

                TreeView treeView = null;
                int imageIndex = -1;
                switch(type)
                {
                    case CategoryType.credit:
                        treeView = revenuCategoryTreeView;
                        imageIndex = 1;
                        break;
                    case CategoryType.debit:
                        treeView = expenseCategoryTreeView;
                        imageIndex = 2;
                        break;
                }
                if (treeView != null)
                {
                    var selected = treeView.SelectedNode;
                    
                    treeView.Nodes.Clear();
                    foreach (var cat in await _File.Categories.GetParentCategoriesAsync(type))
                    {
                        var newNode = treeView.Nodes.Add(cat.Id.ToString(), cat.Name, imageIndex, imageIndex) ;
                        newNode.Tag = cat;
                        if (cat.Childs.Count > 0)
                            AddSubNodes(newNode, cat, imageIndex);
                    }
                    treeView.ExpandAll();
                    if (keepSelection) treeView.SelectedNode = selected;
                }
            }
        }

        private void addCategoryToolStripButton_Click(object sender, EventArgs e)
        {
            var newNode = SelectedTreeview.Nodes.Add("","New Category", SelectedImageIndex, SelectedImageIndex);
            SelectedTreeview.SelectedNode = newNode;
            newNode.BeginEdit();

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if(SelectedNode != null)
            {
                
                
                var newNode = SelectedNode.Nodes.Add("", "New Category", SelectedImageIndex, SelectedImageIndex);
                SelectedTreeview.SelectedNode = newNode;
                newNode.BeginEdit();
            }
        }

        private async  void removeCategoryToolStripButton_Click(object sender, EventArgs e)
        {
            await DeleteCategory();
        }
        private async Task DeleteCategory()
        {
            if (SelectedNode != null && SelectedNode.Tag is Category cat)
            {
                DialogResult = DialogResult.Cancel;
                string message = $"Do you want to delete Category {cat.Name}?";
                if (cat.Childs.Count == 1)
                    message = $"Do you want to delete Category {cat.Name} and his {cat.Childs.Count} Child category?";
                else if (cat.Childs.Count > 1)
                    message = $"Do you want to delete Category {cat.Name} and his {cat.Childs.Count} Child categories?";
                if (MessageBox.Show(message, "Remove Category", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    await _File.Categories.DeleteAsync(cat, true);
                    await RefreshListAsync(SelectedCategoryType);
                }

            }
        }
        private async void expenseCategoryTreeView_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if (e.Label != null)
                await UpdateCategory(e.Node, e.Label);
        }
        private async Task UpdateCategory(TreeNode node, string label)
        {
            try
            {
                if (node.Tag is Category cat)
                {
                    cat.Name = label;
                }
                else
                {
                    Category parent = null;
                    if (node.Parent != null)
                    {
                        parent = node.Parent.Tag as Category;
                    }
                    cat = await _File.Categories.AddAsync(label, SelectedCategoryType, parent);
                }

                await cat.SaveAsync();
            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message, "Error adding/updating category", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            await RefreshListAsync(SelectedCategoryType);
            SelectedTreeview.SelectedNode = node;
        }
        private async void revenuCategoryTreeView_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if (e.Label!=null)
                await UpdateCategory(e.Node, e.Label);
        }

        private async void refreshToolStripButton_Click(object sender, EventArgs e)
        {
            await RefreshListAsync();
        }
    }
}
