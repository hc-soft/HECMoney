using HECMoney.BusinessLayer.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Data
{
    public interface IConnection : IDbConnection
    {

        public Task OpenAsync();
        public Task CreateAsync();
        public IDbConnection BaseConnection { get; }

        public Task<int> ExecuteNonQueryAsync(string commandText, IParameters parameters = null);
        public Task<IDataReader> ExecuteReaderAsync(string commandText, IParameters parameters = null, CommandBehavior behavior = CommandBehavior.Default);
        public Task<IDbTransaction> BeginTransactionAsync();
        public Task CommitTransactionAsync();
        public Task RollbackTransactionAsync();
        public long LastInsertRowId { get; }
    }

    

    public class Connection : IConnection
    {
        private SQLiteConnection _Connection = null;
        private string _Filename = "";
        private string _Password = "";
        private SQLiteTransaction _Transaction = null;
        private string GetConnectionString()
        {
            string baseConnectionString = $"Data Source={_Filename};Version=3;datetimeformat=CurrentCulture;";
            if (!string.IsNullOrEmpty(_Password))
                baseConnectionString+=$"Password={_Password}";

            return baseConnectionString;

        }
        public Connection(string filename, string password="")
        {
            _Filename = filename;
            _Password = password;
            _Connection = new SQLiteConnection(GetConnectionString());
            _Connection.SetPassword(_Password);
        }
        /// <summary>
        /// Change password of the opened file (empty to remove it)
        /// </summary>
        /// <param name="password">New password</param>
        public void ChangePassword(string password)
        {
            _Connection.ChangePassword(password);
            _Password = password;
        }
        public async Task CreateAsync()
        {
            if (File.Exists(_Filename)) throw new ApplicationException($"File {_Filename} already exists");
            
            await _Connection.OpenAsync();
        }
        public SQLiteConnection BaseConnection {  get { return _Connection; } }

        public string ConnectionString { get { return _Connection.ConnectionString; } set { _Connection.ConnectionString = value; } }

        public int ConnectionTimeout { get { return _Connection.ConnectionTimeout; }  }

        public string Database { get { return _Connection.Database; }}

        public ConnectionState State { get { return _Connection.State; } }

        IDbConnection IConnection.BaseConnection => _Connection;

        public async Task OpenAsync()
        {
            await _Connection.OpenAsync();
        }

        public ICommand CreateCommand(string commandText=null, IParameters parameters=null)
        {
            var command = new Command(this, commandText,parameters);
            return command;
        }

        public IDbTransaction BeginTransaction()
        {
            _Transaction = _Connection.BeginTransaction();
            return _Transaction;
        }
        public async Task<IDbTransaction> BeginTransactionAsync()
        {
            _Transaction = (SQLiteTransaction) await _Connection.BeginTransactionAsync();
            return _Transaction;
        }
        public IDbTransaction BeginTransaction(IsolationLevel il)
        {
            _Transaction = _Connection.BeginTransaction(il);
            return _Transaction;
        }

        public void ChangeDatabase(string databaseName)
        {
            throw new NotImplementedException();
        }

        public void Close()
        {
            _Connection.Close();
        }

        

        public void Open()
        {
            _Connection.Open();
        }

        public void Dispose()
        {
            _Connection.Dispose();
        }

        public ICommand CreateCommand()
        {
            return CreateCommand("");
        }

        public async Task<int> ExecuteNonQueryAsync(string commandText, IParameters parameters = null)
        {
            var command = CreateCommand(commandText, parameters) as Command;
            int ret = await command.ExecuteNonQueryAsync();

            return ret;
        }

        public async Task<IDataReader> ExecuteReaderAsync(string commandText, IParameters parameters = null, CommandBehavior behavior= CommandBehavior.Default)
        {
            var command = CreateCommand(commandText,parameters) as Command;
            var ret = await command.ExecuteReaderAsync(behavior);

            return ret;
        }
        public async Task CommitTransactionAsync()
        {
            if (_Transaction!=null)
            {
                await _Transaction.CommitAsync();
                
            }
            _Transaction = null;
        }

        public async Task RollbackTransactionAsync()
        {
            if (_Transaction != null)
            {
                await _Transaction.RollbackAsync();

            }
            _Transaction = null;
        }

        IDbCommand IDbConnection.CreateCommand()
        {
            return CreateCommand("");
        }

    

        public SQLiteTransaction Transaction => _Transaction;

        public long LastInsertRowId
        {
            get
            {
                return _Connection.LastInsertRowId;
            }
        }
    }
}
