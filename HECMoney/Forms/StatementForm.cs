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

namespace HECMoney
{
    public partial class StatementForm : Form, IChildWindow
    {
        private Account _Account = null;
        private Button HideButton = null;
        private Operation _Selected = null;
        public StatementForm(Account account)
        {
            _Account = account;
            InitializeComponent();
            
            foreach (DataGridViewColumn c in operationView.Columns)
            {

                if (c.CellType.Name == "CurrencyCell" )
                {
                    var cc = (c as CurrencyColumn);
                    cc.Unit = _Account.CurrencyUnit;
                    //ccolumn.Unit= _Account.CurrencyUnit;
                }
            }

            debitOperation.Account = _Account;
            creditOperation.Account = _Account;
            transferOperation.Account = _Account;
        }

        private void HideButton_Click(object? sender, EventArgs e)
        {
            operationPanel.Visible = false;
        }

        public async Task RefreshContent()
        {
            await _Account.File.Categories.GetCategoriesAsync();
            int rowCount = await _Account.Operations.GetCountAsync();
            if(rowCount>0)
                operationView.RowCount = rowCount;
            debitOperation.Categories = _Account.File.Categories;

            debitOperation.Account = _Account;
            debitOperation.Save += Operation_Save;
            debitOperation.Create += Operation_Create;

            creditOperation.Categories = _Account.File.Categories;
            creditOperation.Account = _Account;
            creditOperation.Save += Operation_Save;
            creditOperation.Create += Operation_Create;
            transferOperation.Save += Operation_Save;
            transferOperation.Account = _Account;
            transferOperation.Create += Operation_Create;
        }

        private void Operation_Create(OperationType type)
        {
            var operation = new Operation(_Account)
            {
                OperationType = type
            };
            creditOperation.Operation = operation;
            debitOperation.Operation = operation;
            transferOperation.Operation = operation;
            _Selected = operation;
            switch (type.EnumValue)
            {
                case OperationType.Enum.credit:
                    
                    tabControl1.SelectedIndex = 1;
                    break;
                case OperationType.Enum.debit:
                    
                    tabControl1.SelectedIndex = 0;
                    break;
                case OperationType.Enum.transferto:
                    
                    tabControl1.SelectedIndex = 2;
                    break;

            }
            
            operationPanel.Visible = true;
        }

        public Account Account {  get {  return _Account; } }

        public ToolStrip ToolStrip => statementToolStrip;

        private async void Operation_Save(Operation operation)
        {
            bool toRefresh = operation.RecordState.HasFlag( RecordStates.new_record);
            if (operation.RecordState == RecordStates.no_change) return;
            var transac = _Account.File.Connection.BeginTransaction();
            try
            {
                
                var result=await operation.SaveAsync(_Account.File.Connection);
                if (operation.RelatedOperation!=null)
                {
                    await operation.RelatedOperation.Operation.SaveAsync(_Account.File.Connection);
                    operation.RelatedOperation.OperationId = operation.RelatedOperation.Operation.Id;
                   
                }
                
                await _Account.File.Connection.CommitTransactionAsync();
                if (toRefresh)
                {
                    _Account.Operations.Clear();
                    operationView.RowCount = await _Account.Operations.GetCountAsync();
                }
                operationView.Invalidate();
                SelectOperation(SelectedOperation);
            }
            catch(Exception err)
            {
                await _Account.File.Connection.RollbackTransactionAsync();
                MessageBox.Show(err.Message, "Save Operation", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void operationView_NewRowNeeded(object sender, DataGridViewRowEventArgs e)
        {
            
        }

        private async void operationView_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            var op = await _Account.Operations.GetOperationAsync(e.RowIndex);
            if (op == null) return;
            switch (e.ColumnIndex)
            {
                case 0:
                    e.Value = op.Num;
                    
                    break;
                case 2:
                    e.Value = op.Name;
                    break;
                case 1:
                    e.Value = op.Date.ToShortDateString();
                    break;
                case 3:
                    if (op.State == OperationState.pointed)
                    {
                        e.Value = listImageList.Images[0];
                        
                    }
                    else if (op.State == OperationState.reconciled)
                    {
                        e.Value = listImageList.Images[1];
                    }
                    break;
                case 4:
                    if (op.Amount.IsNegative)
                    {
                        e.Value = op.Amount.ToString();
                        
                        
                    }
                    else
                    {
                        e.Value = "";
                        
                    }
                    break;
                case 5:
                    if (op.Amount.IsNegative)
                    {
                        e.Value = "";

                    }
                    else
                    {
                        e.Value = op.Amount.ToString();

                    }
                    break;
                case 6:
                    e.Value = op.Balance.ToString();

                    break;

            }
        }

        private async void operationView_SelectionChanged(object sender, EventArgs e)
        {
            operationPanel.Visible = SelectedOperation!=null;
            

        }
        private void SelectOperation(Operation operation)
        {
            if (operation==null)
            {
                operationPanel.Visible = false;
                _Selected = null;
            }
            else
            {
                transferOperation.Operation = operation;
                creditOperation.Operation = operation;
                debitOperation.Operation = operation;
                _Selected= operation;
                if (operation.OperationType.IsTransfer) // Virement
                {
                    
                    tabControl1.SelectedIndex = 2;

                }
                else if (operation.Amount.IsPositive)
                {
                
                    tabControl1.SelectedIndex = 1;
                }
                else
                {
                    
                    tabControl1.SelectedIndex = 0;
                }
                
                operationPanel.Visible = true;
            }
        }
        private async void operationView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var op = await _Account.Operations.GetOperationAsync(e.RowIndex);
            SelectOperation(op);
            if(e.ColumnIndex==3)    // Click on Status column = Change Status
            {
                OperationState state;
                if (op.State == OperationState.not_pointed) state = OperationState.pointed;
                else if (op.State == OperationState.pointed) state = OperationState.reconciled;
                else state = OperationState.not_pointed;
                await op.UpdateStateAsync(state);
                operationView.Invalidate();
            }

        }

        private async Task SelectRow(int rowIndex)
        {
            operationView.ClearSelection();
            if (rowIndex < 0) rowIndex = operationView.Rows.Count + rowIndex;
            operationView.Rows[rowIndex].Selected = true;
            int displayed = operationView.DisplayedRowCount(false);

            operationView.FirstDisplayedScrollingRowIndex = rowIndex; // +1; // - displayed +4;
            var op = await _Account.Operations.GetOperationAsync(rowIndex);
            SelectOperation(op);
            
        }


        private void tabControl1_Resize(object sender, EventArgs e)
        {

        }

        private async Task<bool> CellChanged(int rowIndex,int columnIndex, object value)
        {

            try
            {
                bool clearCache = false;
                bool changed = false;
                var sValue = value == null ? "" : value.ToString();
                Currency cValue;
                var op = await _Account.Operations.GetOperationAsync(rowIndex);
                if (op == null) return false;
                switch (columnIndex)
                {
                    case 0: // Num
                        changed = op.Num != sValue;
                        if (changed) op.Num = sValue;

                        break;
                    case 2:
                        changed = op.Name != sValue;
                        if(changed) op.Name = sValue;
                        break;
                    case 1:
                        try
                        {
                            var dtValue=DateTime.Parse(sValue);
                            changed = op.Date != dtValue;
                            if (changed) op.Date = dtValue;
                        }
                        catch
                        {
                            return false;
                        }
                        break;
                    case 3:

                        break;
                    case 4:
                        try
                        {
                            cValue = Currency.Parse(sValue, _Account.CurrencyUnit);
                            changed = op.Amount != cValue;
                            if (changed)
                            {
                                op.Amount = cValue;
                                clearCache = true;  // Clear cache to recalculate Balance
                            }
                        }
                        catch
                        {
                            return false;
                        }
                        break;
                    case 5:
                        cValue = Currency.Parse(sValue, _Account.CurrencyUnit);
                        changed = op.Amount != cValue;
                        if (changed)
                        {
                            op.Amount = cValue;
                            clearCache = true; // Clear Cache to recalculate Balance
                        }
                        break;
                    case 6:
                        return false;
                        break;

                }
                if (changed) await op.SaveAsync();   // If something changed, Save it
                return true;
            }
            catch(Exception err)
            {
                return false;
            }
        }

        private int SelectedOperationCount {  get { return operationView.SelectedRows.Count; } }

        private Operation[] SelectedOperations { 
            get 
            { 
                var selectedOp = new List<Operation>();
                foreach(DataGridViewRow row in operationView.SelectedRows)
                {
                    if (row.Tag is Operation op)
                        selectedOp.Add(op);
                }
                return selectedOp.ToArray();
            } 
        }
        public Operation SelectedOperation
        {
            get
            {
                if (operationView.SelectedRows.Count == 1)
                    return operationView.SelectedRows[0].Tag as Operation;
                else
                    return null;
            }
        }
        private async Task RefreshGrid(bool clearCache=false)
        {
            if (clearCache)
            {
                _Account.Operations.Clear();
                operationView.RowCount = await _Account.Operations.GetCountAsync();
            }
            operationView.Invalidate();
        }

        private async Task DeleteSelectedOpearationsAsync()
        {
            int selectedCount = SelectedOperationCount;
            if(selectedCount>0)
            {
                if (MessageBox.Show($"Do you want to delete {selectedCount} selected operation(s)?", "Delete operation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)== DialogResult.Yes)
                {
                    int ret = await _Account.Operations.RemoveAsync(SelectedOperations);
                    if (ret > 0)
                    {
                        await RefreshGrid(true);
                    }
                }
            }
        }

        private void operationView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void operationView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void operationView_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.FormattedValue is Currency currency && currency.Unit==null)  currency.Unit = _Account.CurrencyUnit;
            await CellChanged(e.RowIndex, e.ColumnIndex, e.FormattedValue);
        }

        private void debitOperation_Load(object sender, EventArgs e)
        {

        }

        private void operationView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

       

        private async void StatementForm_Load(object sender, EventArgs e)
        {
            await RefreshContent();
            SelectRow(-1);
            
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void addToolStripButton_Click(object sender, EventArgs e)
        {
            OperationType type= OperationType.debit;
            switch (tabControl1.TabIndex)
            {
                case 0:
                    type = OperationType.debit;
                    break;
                case 1:
                    type = OperationType.credit;
                    break;
                case 2:
                    type = OperationType.transferto;
                    break;
            }
            Operation_Create(type);
        }

        private void deleteToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private async void operationView_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            var selected = e.Row.Tag as Operation;
            if (selected == null)
            {
                e.Cancel = true;
                return;
            }
            if (MessageBox.Show($"Do you want to delete selected operation ?", "Delete operation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool ret = await _Account.Operations.RemoveAsync(selected);
                if (ret)
                {
                    RefreshGrid();
                }
            }
            else
                e.Cancel = true;
            
        }
    }
}
