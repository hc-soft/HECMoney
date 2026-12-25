using HECMoney.BusinessLayer.Models;
using HECMoney.Controls;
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

namespace HECMoney.Forms
{
    public partial class AllocationForm : Form
    {
        private Operation _Operation=null;
        private Control _EditControl = null;
        
        private List<OperationCategoryItem> _Items = new List<OperationCategoryItem>();
        
        public AllocationForm()
        {
            InitializeComponent();

            //AmountColumn.CellTemplate = new HECMoney.Controls.CurrencyCell();

            //_CategoryCell = new HECMoney.Controls.CategoryCell();
            //CategoryColumn.CellTemplate = _CategoryCell;
            
            //RefreshItems();
        }
        public Operation Operation
        {
            get { return _Operation; }
            set
            {
                _Operation = value;
                _Items.Clear();
                if (_Operation != null)
                {
                    if (_Operation.Category.Items!=null)
                        foreach (var cat in _Operation.Category.Items)
                        {
                            _Items.Add(cat);
                        }
                }
                RefreshItems();
                
            }
        }

        public void RefreshItems()
        {
            int newIndex;
            allocationGrid.Rows.Clear();
            if (_Operation == null) return;
            Currency affected = new Currency(0,_Operation.Account.CurrencyUnit);
            foreach (var item in _Items)
            {
                newIndex = allocationGrid.Rows.Add();
                allocationGrid.Rows[newIndex].Cells[0].Value = item.Category;
                allocationGrid.Rows[newIndex].Cells[1].Value = item.Memo;
                allocationGrid.Rows[newIndex].Cells[2].Value = item.Amount;
                
                affected.Add(item.Amount);

            }
            if (_Operation != null)
            {
                operationAmount.Text = _Operation.Amount.ToString();
                affectedValue.Text = affected.ToString();
                remainingValue.Text = (_Operation.Amount - affected).ToString();
                if (_Operation.Amount.Value > 0)
                    affectedPercentage.Value = Convert.ToInt32((affected.Value * 100) / _Operation.Amount.Value);
                else
                    affectedPercentage.Value = 100;
            }
            else
            {
                operationAmount.Text = "";
                affectedValue.Text = "";
                remainingValue.Text = "";
                affectedPercentage.Value = 0;
            }
        }

        private void allocationGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            switch(e.ColumnIndex)
            {
                case 2:
                    if (e.Value!=null)
                        e.Value = Convert.ToInt32(e.Value).ToCurrencyString("€");
                    break;
            }
        }

        private void allocationGrid_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {

        }

        private void allocationGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            var ex = e.Exception;
        }

        private void AllocationForm_Load(object sender, EventArgs e)
        {
            RefreshItems();
        }

        private void allocationGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            OperationCategoryItem item=null;
            if (e.RowIndex >= _Items.Count)
            {
                while (e.RowIndex >= _Items.Count)
                {
                    item = new OperationCategoryItem();
                    _Items.Add(item);
                }
            }
            else
                item = _Items[e.RowIndex];
            if (item == null) return;
            var row = allocationGrid.Rows[e.RowIndex];
            switch(e.ColumnIndex)
            {
                case 0: // Category
                    var categoryEdit = _EditControl as CategoryEditingControl;
                    if (categoryEdit != null)
                    {
                        item.Category = categoryEdit.SelectedCategory;
                        row.Cells[0].Value = item.Category;
                    }
                    break;
                case 1: // Memo
                    item.Memo = row.Cells[1].EditedFormattedValue.ToString();
                   break;
                case 2: // Amount
                    var currencyEdit = _EditControl as CurrencyEditingControl;
                    if (currencyEdit != null)
                    {
                        item.Amount = currencyEdit.Value;
                        row.Cells[2].Value = item.Amount;
                        RefreshItems();
                    }
                    break;
            }
        }

        private void allocationGrid_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            
        }

        private void allocationGrid_CellLeave(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void allocationGrid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            _EditControl = e.Control;
            if (_EditControl is CurrencyEditingControl cc)
                cc.Unit = _Operation.Account.CurrencyUnit;
        }
    }
}
