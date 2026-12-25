using HECMoney.BusinessLayer.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{
    /// <summary>
    /// Manage Account information
    /// </summary>
    public class Account
    {
        public Account(MoneyFile file=null)
        {
            File = file;
            Id = 0;
        }
        /// <summary>
        /// List of Operations
        /// </summary>
        private Operations _Operations = null;
        /// <summary>
        /// Get or Set Account Name
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Get or Set Bank name
        /// </summary>
        public string BankName { get; set; }
        /// <summary>
        /// Get or Set internal Account Id
        /// </summary>
        public int Id { get; internal set; }
        /// <summary>
        /// Get File object
        /// </summary>
        public MoneyFile File { get; internal set; }
        /// <summary>
        /// Type of Account
        /// </summary>
        public AccountType Type { get; set; }
        /// <summary>
        /// Get or Set Balance
        /// </summary>
        public Currency Balance { get; set; }
        /// <summary>
        /// Get or Set Initial Balance
        /// </summary>
        public Currency InitialBalance { get; set; }
        /// <summary>
        /// Get or Set Reconciled Balance
        /// </summary>
        public Currency ReconciledBalance { get; set; }
        /// <summary>
        /// Get or Set Currency unit for this account
        /// </summary>
        public CurrencyUnit CurrencyUnit { get; set; }
        
        /// <summary>
        /// Get Operations
        /// </summary>
        public Operations Operations
        {
            get
            {
                if (_Operations == null) _Operations = new Operations(this);
                return _Operations;
            }
        }
        public async Task SaveAsync()
        {
            if (Id==0)
            {
                var parameters = new Parameters()
                    .Add("Name", DbType.String, Name)
                    .Add("BankName", DbType.String, BankName)
                    .Add("AccountTypeId", DbType.Int32, Type.Id)
                    .Add("InitialBalance", DbType.Decimal, InitialBalance)
                    .Add("Balance", DbType.Decimal, Balance)
                    .Add("ReconciledBalance", DbType.Decimal, ReconciledBalance)
                    .Add("CurrencyUnit", DbType.String, CurrencyUnit.Code);
                
                var ret=await File.Connection.ExecuteNonQueryAsync(@$"INSERT INTO Account
                            (Name, BankName, AccountTypeId, InitialBalance, Balance, ReconciledBalance, CurrencyUnit)
                            VALUES(?, ?, ?, ?, ?, ?, ?); ",parameters);
                if (ret == 1)
                    Id = Convert.ToInt32(File.Connection.LastInsertRowId);
            }
            else
            {
                var parameters = new Parameters()
                    .Add("Name", DbType.String, Name)
                    .Add("BankName", DbType.String, BankName)
                    .Add("AccountTypeId", DbType.Int32, Type.Id)
                    .Add("InitialBalance", DbType.Int32, InitialBalance)
                    .Add("Balance", DbType.Int32, Balance)
                    .Add("ReconciledBalance", DbType.Int32, ReconciledBalance)
                    .Add("CurrencyUnit", DbType.String, CurrencyUnit.Code)
                    .Add("Id", DbType.Int32, Id);

                var ret = await File.Connection.ExecuteNonQueryAsync(@$"UPDATE Account
                            SET Name=?, BankName=?, AccountTypeId=?, InitialBalance=?, Balance=?, ReconciledBalance=?, CurrencyUnit=? WHERE Id=?", parameters);

            }
        }
        /// <summary>
        /// Calculate current balance : initial balance and all operations
        /// </summary>
        public async Task<Currency> GetBalanceAsync()
        {
            var command = File.Connection.CreateCommand();
            command.CommandText = "SELECT Sum(Amount) FROM Operation WHERE AccountId=?";
            command.AddParameter("AccountId", DbType.Int32, Id);
            var sum = await command.ExecuteScalarAsync();
            int initial = InitialBalance is null ? 0 : InitialBalance.Value;
            Balance = new Currency(initial + (sum == null || sum == DBNull.Value ? 0 : Convert.ToInt32(sum)), CurrencyUnit);
            return Balance;
        }
        public override string ToString()
        {
            return Name;
        }

        public async Task InsertAsync(IEnumerable<Operation> operations)
        {
            var  connection = File.Connection;

            
            var command = connection.CreateCommand();
            bool hasTransac = connection.Transaction != null;
            if (connection.Transaction == null)
            {
                await connection.BeginTransactionAsync();
            }
            try
            {

                command.CommandText = Operation.GetInsert();
                var values = operations.Select(op => $"{op.InsertValues()}");
                command.CommandText += String.Join(",", values);
                
                int result = await command.ExecuteNonQueryAsync();
                if (result == operations.Count())
                {
                    command.CommandText = $@"INSERT INTO OperationCategory (OperationId, AccountId, CategoryId, Memo, Amount, ImportedId) VALUES ";
                    var detvalues = operations.Select(op => op.InsertDetailValues()).Where(v => v != "");
                    if (detvalues.Count() > 0)
                    {
                        command.CommandText += string.Join(",", detvalues);
                        var valCount = operations.Sum(op => op.Category.Items == null ? 0 : op.Category.Items.Count());
                        var inserted = await command.ExecuteNonQueryAsync();
                        if (inserted != valCount)
                        {
                            throw new ApplicationException($"Error inserting Operation Detail : {valCount} expected, {inserted} inserted");
                        }

                        // Affect Operation Ids using ImportedId
                        int updated = await connection.ExecuteNonQueryAsync(@"UPDATE OperationCategory SET OperationId=op.Id, ImportedId=NULL FROM Operation op WHERE OperationCategory.ImportedId=op.ImportedId AND OperationCategory.OperationId=0 AND OperationCategory.ImportedId!='' AND  OperationCategory.ImportedId IS NOT NULL AND op.Id>0");
                    }
                    if (!hasTransac) await connection.CommitTransactionAsync();

                    
                    Operations.Clear();
                    
                }
            }
            catch (Exception err)
            {
                try
                {
                    if (!hasTransac) await connection.RollbackTransactionAsync();
                }
                catch { }
                throw err;
            }
            finally
            {

            }
        }

    }

    


}
