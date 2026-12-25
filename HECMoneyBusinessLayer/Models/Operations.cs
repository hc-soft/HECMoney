using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{
    public class Operations
    {
        private Account _Account = null;
        private Operation _Last = null;
        private Dictionary<int, Operation> _Cache = new Dictionary<int, Operation>();
        private int _CacheOffset = -1;
        private int _CacheSize = 1024;
        private List<OperationColumn> _Conditions = new List<OperationColumn>();
        private List<OperationColumn> _Order = new List<OperationColumn>();
        private int _LastCount = -1;
        public string Order { get; set; }
        
        
        public Operations(Account account)
        {
            _Account = account;
            _Order = new List<OperationColumn> { new OperationColumn() { Name = "Date", Column = "o.Date", Asc = true } };
        
        }

        public async Task<Operation> GetOperationAsync(int index)
        {
            
                if (index >= _LastCount) return null;
                if (!_Cache.ContainsKey(index))
                {
                    int minIndex = 0;
                    if (index > _CacheSize)
                        minIndex = index - _CacheSize / 2;
                    await ReadCacheAsync(minIndex);
                
                }
                return _Cache[index];
           
            
        }

        private string GetWhere(bool and = true)
        {
            if (_Conditions.Count > 0)
                return and ? " AND " : " " + _Conditions.Select(x => $"{x.Column}{x.Value}");
            else
                return "";
        }

        private string GetOrder()
        {
            if (_Order!=null && _Order.Count > 0)
                return "ORDER BY " + String.Join(',',_Order.Select(x => $"{x.Column} {(x.Asc?"Asc":"Desc")}"));
            else
                return "";
        }

        private async Task ReadCacheAsync(int startIndex, string condition = "", int limit = 0)
        {
            int balance = _Account.InitialBalance.Value;
            int index = startIndex;
           
            if (limit == 0) limit = _CacheSize;
            try
            {
                // Calculate Balance at Start index
                if (startIndex > 0)
                {
                    var balanceCommand = _Account.File.Connection.CreateCommand();
                    balanceCommand.CommandText = $"SELECT Sum(Amount) FROM (SELECT Amount FROM Operation o WHERE o.AccountId ={_Account.Id} {GetWhere()} {GetOrder()} LIMIT 0,{startIndex})";
                    var sum =await  balanceCommand.ExecuteScalarAsync();
                    if (sum != null)
                        balance += Convert.ToInt32(sum);
                }
            }catch (Exception err)
            {
                throw new InvalidDataException($"Error calculating balance for start index {startIndex} : {err.Message}");
            }
            Operation op;
            try
            {
                var command = _Account.File.Connection.CreateCommand();

                command.CommandText = $@"SELECT o.Id, o.AccountId, o.Date, o.Num, o.Name, o.Amount, o.CategoryId, o.Memo, o.State, o.RelatedAccountId,
                            '[' || GROUP_CONCAT('{{""CategoryId"":' || oc.CategoryId || ',""Memo"":""' || oc.Memo || '"",""Amount"":' || oc.Amount || '}}',',') || ']' as Detail , 
                            o.TypeOp, o.RelatedOperationId, o.ImportedId, o.Timestamp
                                FROM Operation o LEFT JOIN OperationCategory oc ON o.Id = oc.OperationId AND o.AccountId = oc.AccountId
                                WHERE o.AccountId ={_Account.Id}{GetWhere()}  
                                GROUP BY o.Id, o.AccountId, o.Date, o.Num, o.Name, o.Amount, o.CategoryId, o.Memo, o.State, o.RelatedAccountId, o.TypeOp
                                {GetOrder()}
                                LIMIT {startIndex},{limit}";
                var reader = await command.ExecuteReaderAsync(System.Data.CommandBehavior.Default, _Account.CurrencyUnit);
                
                while (await reader.ReadAsync())
                {
                    op = await Operation.CreateAsync(_Account, reader);
                    _Cache[index] = op;
                    balance+=op.Amount.Value;
                    op.Balance = new Currency(balance, _Account.CurrencyUnit);
                    index++;
                }
            }
            catch(Exception err)
            {
                throw new InvalidDataException($"Error while reading operations : {err.Message}");
            }
        }

       

        public async Task<int> GetCountAsync()
        {
            
            var command = _Account.File.Connection.CreateCommand();

            command.CommandText = $"SELECT Count(*) FROM Operation o WHERE AccountId={_Account.Id}{GetWhere()}";
            var nb = await command.ExecuteScalarAsync();
            _LastCount = Convert.ToInt32(nb);
            return _LastCount;
            
        }



        public void Add(Operation item)
        {

        }

        public void Clear()
        {
            _Cache.Clear();
        }

        public async Task<Operation> GetOneAsync(long id)
        {
            if (_Last!=null && _Last.Id == id) return _Last;
            var command = _Account.File.Connection.CreateCommand();
            command.CommandText = $@"SELECT o.Id, o.AccountId, o.Date, o.Type, o.Name, o.Amount, o.CategoryId, o.Memo, o.State, o.DestinationAccount,
                            '[' || GROUP_CONCAT('{{""CategoryId"":' || oc.CategoryId || ',""Memo"":""' || oc.Memo || '"",""Amount"":""' || oc.Amount || '""}}',',') || ']' as Detail 
                                FROM Operation o LEFT JOIN OperationCategory oc ON o.Id = oc.OperationId AND o.AccountId = oc.AccountId
                                GROUP BY o.Id, o.AccountId, o.Date, o.Type, o.Name, o.Amount, o.CategoryId, o.Memo, o.State, o.DestinationAccount
                                WHERE o.AccountId ={_Account.Id} AND o.Id={id}";
            var reader = await command.ExecuteReaderAsync( System.Data.CommandBehavior.Default);
            if (await reader.ReadAsync())
                return await Operation.CreateAsync(_Account, reader);
            else
                return null;
        }



        public async Task<bool> ContainsAsync(Operation item)
        {
            _Last = await GetOneAsync(item.Id);
            return (_Last != null);
        }

 
        public async Task<bool> RemoveAsync(Operation item)
        {
            var command = _Account.File.Connection.CreateCommand();
            command.AddParameter("Item", System.Data.DbType.Int64, item.Id);
            command.AddParameter("Account", System.Data.DbType.Int64, item.Account.Id);
            
            command.CommandText = $"DELETE FROM OperationCategory WHERE OperationId=? AND AccountId=?";
            await command.ExecuteNonQueryAsync();
            command.CommandText = $"DELETE FROM Operation WHERE Id=? AND AccountId=?";
            int ret = await command.ExecuteNonQueryAsync();
            return ret == 1;
        }

        /// <summary>
        /// Delete several operations
        /// </summary>
        /// <returns>Number of operations deleted</returns>
        public async Task<int> RemoveAsync(IEnumerable<Operation> items)
        {
            int count = 0;
            foreach (var item in items)
            {
                if (await RemoveAsync(item)) count++;
            }
            Clear();
            return count;
        }



        
    }
}
