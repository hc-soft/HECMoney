using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{
    /// <summary>
    /// Manage Accounts
    /// </summary>
    public class Accounts : IEnumerable<Account>
    {
        /// <summary>
        /// Money File
        /// </summary>
        private MoneyFile _File = null;
        /// <summary>
        /// List of Accounts
        /// </summary>
        private Dictionary<int, Account> _Accounts = null;

        public Accounts(MoneyFile file)
        {
            _File = file;
        }
        public List<Account> GetAccounts(bool refresh=false)
        {
            var task = GetAccountsAsync(refresh);
            task.Wait();
            return task.Result;
        }
        public async Task<List<Account>> GetAccountsAsync(bool refresh = false)
        {
            int id;
            string name = "", bankName = "";
            AccountType type;
            Currency balance, initialBalance, reconciledBalance;
            CurrencyUnit currencyUnit = null, defaultUnit= CurrencyUnit.GetDefaultCurrency();
            if (_Accounts == null)
            {
                _Accounts = new Dictionary<int, Account>();
                var command = _File.Connection.CreateCommand();
                command.CommandText = "SELECT Id, Name, AccountTypeId, BankName,Balance, InitialBalance,  ReconciledBalance, CurrencyUnit FROM Account";
                using (var reader = await command.ExecuteReaderAsync( System.Data.CommandBehavior.Default))
                {
                    while (reader.Read())
                    {
                        id = reader.GetInt32(0);
                        name = reader.GetString(1);
                        if (reader.IsDBNull(7))
                            currencyUnit = defaultUnit;
                        else
                            currencyUnit = CurrencyUnit.GetCurrency(reader.GetString(7));
                        type = _File.AccountTypes[reader.GetInt32(2)];
                        if (reader.IsDBNull(3))
                            bankName = reader["BankName"].ToString();
                        else
                            bankName = "";
                        
                        balance = reader.GetCurrency(4,0,currencyUnit);
                        
                        initialBalance = reader.GetCurrency(5,0, currencyUnit);
                        reconciledBalance = reader.GetCurrency(6,0,currencyUnit);
                       
                        var newItem = new Account { Id = id, Name = name, BankName = bankName, Type = type, Balance = balance, File = _File, InitialBalance = initialBalance, ReconciledBalance = reconciledBalance, CurrencyUnit=currencyUnit };

                        _Accounts.Add(id, newItem);
                    }
                }
            }
            return _Accounts.Values.ToList<Account>();
        }
        public Account this[int id]
        {
            get
            {
                if (_Accounts.ContainsKey(id))
                    return _Accounts[id];
                else
                    return null;
            }
        }

        public Account this[string name]
        {
            get
            {
                var found = _Accounts.Values.FirstOrDefault(x => string.Compare(x.Name, name, true) == 0);
                return found;
            }
        }

        public IEnumerator<Account> GetEnumerator()
        {
            if (_Accounts == null)  GetAccounts();
            return _Accounts.Values.GetEnumerator();
        }

        public async Task<IEnumerator<Account>> GetEnumeratorAsync()
        {
            if (_Accounts == null) await GetAccountsAsync();
            return _Accounts.Values.GetEnumerator();
        }


        IEnumerator IEnumerable.GetEnumerator()
        {
            if (_Accounts == null) GetAccounts();
            return _Accounts.Values.GetEnumerator();
        }
        public enum AccountSortOrder
        {
            name, type
        }
        public Account[] GetSortedList(AccountSortOrder order)
        {
            if (order == AccountSortOrder.type)
                return (from entry in _Accounts orderby entry.Value.Type.Id ascending, entry.Value.Name ascending select entry.Value).ToArray();
            else
                return (from entry in _Accounts orderby entry.Value.Name ascending select entry.Value).ToArray();
        }

        public async Task Add(Account account)
        {
            await account.SaveAsync();
            _Accounts.Add(account.Id, account);
        }

        /// <summary>
        /// Delete an account and all its operations
        /// </summary>
        public async Task DeleteAsync(Account account)
        {
            var connection = _File.Connection;
            await connection.BeginTransactionAsync();
            try
            {
                foreach (var query in new string[] { "DELETE FROM OperationCategory WHERE AccountId=?",
                                                     "DELETE FROM Operation WHERE AccountId=?",
                                                     "DELETE FROM Account WHERE Id=?" })
                {
                    await connection.ExecuteNonQueryAsync(query, new Data.Parameters().Add("Id", System.Data.DbType.Int32, account.Id));
                }
                await connection.CommitTransactionAsync();
            }
            catch
            {
                await connection.RollbackTransactionAsync();
                throw;
            }
            if (_Accounts != null) _Accounts.Remove(account.Id);
        }
    }
}
