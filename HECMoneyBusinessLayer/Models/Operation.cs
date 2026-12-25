

using HECMoney.BusinessLayer.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{
    public class RelatedOperation
    {
        private Operation _Operation=null;
        public RelatedOperation(bool source, Account account, Operation operation)
        {
            Source = source;
            Account = account;
            OperationId = operation.Id;
            _Operation = operation;
        }
        public RelatedOperation(bool source, Account account, long operationId)
        {
            Source = source;
            Account = account;
            OperationId = operationId;
            _Operation = null;
        }
        public bool Source { get; set; }
        public Account Account { get; set; }

        public long OperationId { get; set; }
        public async Task<Operation> GetOperationAsync()
        {
                if (_Operation != null) return _Operation; 
                if(OperationId>=0 && Account!=null)
                {
                    _Operation = await Account.Operations.GetOneAsync(OperationId);
                }
                return _Operation;
            }
        public Operation Operation
        {
            get
            {
                var task = GetOperationAsync();
                task.Wait();
                return task.Result;
            }
            set
            {
                _Operation = value;
                if (value != null) OperationId = value.Id;
                else OperationId = 0;
            }
        }
    }
    
    public class Operation : Record
    {
        
        private static string _Columns = "Id, AccountId, Date, Num, Name, Amount, CategoryId, Memo, State, RelatedAccountId, Detail, TypeOp, RelatedOperationId";
        public long _Id = 0;
        public OperationType _OperationType;
        public DateTime _Date;
        public string _Num;
        public string _Name;
        public OperationCategory _Category;
        public Currency _Amount;
        public string _Memo;
        public OperationState _State;
        public RelatedOperation _RelatedOperation = null;
        public Currency _Balance;
        public bool ChangeNeedClearCache { get; set; }
        public Operation(Account account)
        {
            Account = account;
            Index = -1;
            _Num = "";
            _Name = "";
            _Memo = "";
            _Category = null;
            _RelatedOperation = null;
            _OperationType = OperationType.debit;
            _State = OperationState.not_pointed;
            _Category = new OperationCategory(this);
            _Balance = new Currency(0,account.CurrencyUnit);
            _Amount = new Currency(0, account.CurrencyUnit);
            RecordState = RecordStates.new_record;
            ImportedId = null;
        }
        public long Id { get { return _Id; } set { if (_Id != value) { _Id = value; OnChange("Id"); } } }
        public int Index { get; set; }
        public Account Account { get; internal set; }
        public DateTime Date { 
            get { return _Date; } 
            set { if (_Date != value) 
                { 
                    _Date = value; 
                    OnChange("Date");
                    RecordState |= RecordStates.need_clearcache;
                } 
            } 
        }
        public string Num { get { return _Num; } set { if (_Num != value) { _Num = value; OnChange("Num"); } } }
        public string Name { get { return _Name; } set { if (_Name != value) { _Name = value; OnChange("Name"); } } }
        public OperationCategory Category { get { return _Category; } set { if (_Category != value) { _Category = value; OnChange("Category"); } } }
        public Currency Amount 
        { 
            get {
                if (_Amount == null) _Amount = new Currency();
                return _Amount; 
            } 
            set { 
                if (OperationType == OperationType.debit && value.Value > 0) value *= -1; 
                if (_Amount != value) 
                { 
                    _Amount = value; 
                    OnChange("Amount");
                    RecordState |= RecordStates.need_clearcache;
                } 
            } 
        }
        public string Memo { get { return _Memo; } set { if (_Memo != value) { _Memo = value; OnChange("Memo"); } } }
        public OperationState State { get { return _State; } set { _State = value; } }
        public RelatedOperation RelatedOperation { get {  return _RelatedOperation; } set { if (_RelatedOperation != value) { _RelatedOperation = value; OnChange("RelatedOperation"); } } }
        public OperationType OperationType { get { return _OperationType; } set { if (_OperationType!=value) { _OperationType = value; OnChange("OperationType"); } } }
        public DateTime Timestamp { get; set; }
        public string ImportedId { get; set; }
        public Currency Balance {  get { return _Balance; }set { _Balance = value; } }
        public static string Columns { get { return _Columns; } }

        public static async Task<Operation> CreateAsync(Account account,IReader reader)
        {
            long id = 0;
            try
            {
                Operation obj = new Operation(account);
                obj.RecordState = RecordStates.no_change;
                id=reader.GetInt32(0);
                obj._Id = id;

                obj.Account = account;
                obj._Date = obj.DateFromInt(reader.GetInt32(2));
                if (!reader.IsDBNull(3))
                    obj._Num = reader.GetString(3);

                obj._Name = reader.GetString(4);
                obj._Amount = reader.GetCurrency(5);
                if (reader.IsDBNull(6))
                    obj.Category.Category = null;
                else
                    obj.Category.Category = await account.File.Categories.GetCategoryAsync(reader.GetInt32(6));
                if (reader.IsDBNull(7))
                    obj._Memo = "";
                else
                    obj._Memo = reader.GetString(7);
                obj._State = OperationState.Get(reader.GetInt32(8));
                obj._OperationType = OperationType.Get(reader.GetInt32(11));
                if (reader.IsDBNull(9) || reader.IsDBNull(12))
                {
                    obj._RelatedOperation = null;

                }
                else
                {
                    obj._RelatedOperation = new RelatedOperation(obj._OperationType == OperationType.transferfrom, account.File.Accounts[reader.GetInt32(9)], reader.GetInt32(12));
                }
                obj.Timestamp = DateTime.Now;
                obj.Balance = null;
                if (!reader.IsDBNull(10))
                    await obj.Category.SetItemsAsync(reader.GetString(10));
                if (!reader.IsDBNull(13))
                {
                    obj.ImportedId = reader.GetString(13);
                }
                else
                    obj.ImportedId = null;
                if (reader.IsDBNull(14))
                    obj.Timestamp = DateTime.Now;
                else
                    obj.Timestamp = obj.DateFromInt(reader.GetInt32(14));
                return obj;
            }
            catch(Exception err)
            {
                throw new InvalidDataException($"Error reading Operation {id} : {err.Message}");
            }
        }
        public string InsertValues()
        {
            return $@"({ Account.Id}, { FormatDate(Date)}, { FormatString(Name)}, { FormatCurrency(Amount)}, { (Category.Category == null ? "NULL" : FormatInt(Category.Category.Id))}, 
                        { FormatString(Memo)}, 
                        { FormatInt(State.Id)}, { (RelatedOperation == null ? "NULL" : RelatedOperation.Account.Id)}, { OperationType.Id}, { FormatString(Num)}, {(RelatedOperation == null ? "NULL" : RelatedOperation.OperationId)}, {FormatString(ImportedId)}, {FormatDate(Timestamp)})";
        }

        public string InsertDetailValues()
        {
            
            if (!Category.SingleCategory)
            {
                List<string> values = new List<string>();
                foreach (var c in _Category.Items)
                {
                    values.Add($"({Id}, {Account.Id}, {c.CategoryId}, {FormatString(c.Memo)}, {FormatCurrency(c.Amount)}, {FormatString(ImportedId)})");
                }
                return String.Join(",", values);
            }
            else return "";
        }

        public static string GetInsert()
        {
        
            return @$"INSERT INTO Operation (AccountId, Date, Name, Amount, CategoryId, Memo, State, RelatedAccountId, TypeOp, Num, RelatedOperationId, ImportedId, Timestamp) VALUES ";
        }

    
        public async Task<RecordStates> SaveAsync(Connection connection = null)
        {
            if (connection == null) connection = Account.File.Connection;
            
            if (RecordState == RecordStates.no_change) return RecordStates.no_change;
            var command = connection.CreateCommand();
            bool hasTransac = connection.Transaction != null;
            if (connection.Transaction==null)
            {
                await connection.BeginTransactionAsync();
               
            }
            try
            {
                
                if ((RecordState & RecordStates.new_record) != 0)
                {
                    command.CommandText = GetInsert()+InsertValues();
                    
                }
                else
                    command.CommandText = $@"UPDATE Operation SET AccountId={Account.Id}, Date={FormatDate(Date)}, Name={FormatString(Name)}, 
                    Amount={FormatCurrency(Amount)}, CategoryId={(Category.Category == null ? "NULL" : FormatInt(Category.Category.Id))}, Memo={FormatString(Memo)}, State={FormatInt(State.Id)},
                    RelatedAccountId={(RelatedOperation == null ? "NULL" : RelatedOperation.Account.Id)}, TypeOp={OperationType.Id}, Num={FormatString(Num)}, 
                    RelatedOperationId= {(RelatedOperation == null ? "NULL" : RelatedOperation.OperationId)}, ImportedId={FormatString(ImportedId)},
                    Timestamp={FormatDate(DateTime.Now)}
                    WHERE Id={Id}";
                int result =await  command.ExecuteNonQueryAsync();
                if ((RecordState & RecordStates.new_record) != 0)
                    Id= connection.LastInsertRowId;
                if (result == 1)
                {
                    command.CommandText = $"DELETE FROM OperationCategory WHERE OperationId={Id}";
                    await command.ExecuteNonQueryAsync();
                    if (!_Category.SingleCategory && _Category.Items.Length > 0)
                    {
                        command.CommandText = $@"INSERT INTO OperationCategory (OperationId, AccountId, CategoryId, Memo, Amount, ImportedId) VALUES ";
                        List<string> values = new List<string>();
                        foreach (var c in _Category.Items)
                        {
                            values.Add($"({Id}, {Account.Id}, {c.CategoryId}, {FormatString(c.Memo)}, {FormatCurrency(c.Amount)},{FormatString(ImportedId)})");
                        }
                        command.CommandText += String.Join(",", values);
                        var inserted = await command.ExecuteNonQueryAsync();
                        if (inserted != values.Count)
                        {
                            throw new ApplicationException($"Error inserting Operation Detail : {values.Count} expected, {inserted} inserted");
                        }
                        
                        
                    }

                    


                    if (!hasTransac) await connection.CommitTransactionAsync();
                    
                    if ((RecordState & RecordStates.new_record) != 0)
                        Account.Operations.Add(this);
                    var resultState = RecordState;
                    if ((RecordState & RecordStates.need_clearcache)!=0) Account.Operations.Clear(); // Reset Cache to force Calculate Balance
                    RecordState = RecordStates.no_change;
                    
                    return resultState;
                }
            }
            catch(Exception err)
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
            return RecordStates.no_change;
        }
        public async Task UpdateStateAsync(OperationState state,Connection connection = null)
        {
            _State = state;
            if (Id == 0) return;
            if (connection == null) connection = Account.File.Connection;

            
            var command = connection.CreateCommand();
            command.CommandText= $@"UPDATE Operation SET State = { FormatInt(State.Id) } WHERE Id = { Id }";
            await command.ExecuteNonQueryAsync();
        }
    }

 

    public class OperationColumn
    {
        public string Column { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public bool Asc { get; set; }
    }

 
}
