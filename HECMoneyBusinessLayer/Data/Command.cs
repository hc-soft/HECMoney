using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using HECMoney.BusinessLayer.Data;
using HECMoney.BusinessLayer.Models;

namespace HECMoney.BusinessLayer.Data
{
    public interface ICommand : IDbCommand
    {
        public Task<object?> ExecuteScalarAsync();
        public IDbDataParameter CreateParameter(string name, DbType type, object value = null);
        public IDbDataParameter AddParameter(string name, DbType type, object value = null);

        public Task<int> ExecuteNonQueryAsync();

        public Task<IReader> ExecuteReaderAsync(CommandBehavior behavior, CurrencyUnit defaultCurrencyUnit=null);

        public Task PrepareAsync();
        public IDbDataParameter AddParameter(IDbDataParameter parameter);


        public Task<int> ExecuteScalarIntAsync();

        public Task<string> ExecuteScalarStringAsync();
        public Task<decimal> ExecuteScalarDecimalAsync();

    }
    public class Command :  ICommand
    {
        private SQLiteCommand _Command = null;
        private Connection _Connection = null;
        public Command(Connection connection,string commandText, IParameters parameters=null)
        {
            _Connection = connection;
            _Command = new SQLiteCommand(connection.BaseConnection);
            _Command.CommandText = commandText;
            if (_Connection.Transaction != null)
                _Command.Transaction = _Connection.Transaction;
            if(parameters!=null)
                foreach(var param in parameters)
                {
                    _Command.Parameters.Add(param);
                }
        }

        public string CommandText { get { return _Command.CommandText; } set { _Command.CommandText = value; } }
        public int CommandTimeout { get { return _Command.CommandTimeout; } set { _Command.CommandTimeout = value; } }
        public CommandType CommandType { get { return _Command.CommandType; } set { _Command.CommandType = value; } }
        public IDbConnection? Connection { get { return _Connection; } set { _Connection = (Connection)value; } }

        public IDataParameterCollection Parameters { get { return _Command.Parameters; } }

        public IDbTransaction? Transaction { get { return _Command.Transaction; } set { _Command.Transaction = (SQLiteTransaction)value; } }
        public UpdateRowSource UpdatedRowSource { get => _Command.UpdatedRowSource; set => _Command.UpdatedRowSource=value; }

        public void Cancel()
        {
            _Command.Cancel();
            
        }

        public IDbDataParameter CreateParameter()
        {
            return _Command.CreateParameter();
        }

        public IDbDataParameter CreateParameter(string name, DbType type , object value=null)
        {
            SQLiteParameter param = _Command.CreateParameter();
            param.ParameterName = name;
            param.DbType = type;
            param.Value = value;
            return param;
        }
        public IDbDataParameter AddParameter(string name, DbType type, object value = null)
        {
            SQLiteParameter param = _Command.CreateParameter();
            param.ParameterName = name;
            param.DbType = type;
            param.Value = value;
            _Command.Parameters.Add(param);
            return param;
        }

        public IDbDataParameter AddParameter(IDbDataParameter parameter)
        {
            
            _Command.Parameters.Add(parameter);
            return parameter;
        }

        public void Dispose()
        {
            _Command.Dispose();
        }

        public int ExecuteNonQuery()
        {
            return _Command.ExecuteNonQuery();
            
        }

        public async Task<int> ExecuteNonQueryAsync()
        {
            return await _Command.ExecuteNonQueryAsync();
            
        }


        public IReader ExecuteReader()
        {
            return new Reader( _Command.ExecuteReader());
        }

        public async Task<IReader> ExecuteReaderAsync()
        {
            var reader = await _Command.ExecuteReaderAsync();
            return new Reader(reader as SQLiteDataReader);
        }

        public IDataReader ExecuteReader(CommandBehavior behavior)
        {
            return new Reader( _Command.ExecuteReader(behavior));
        }

        public async Task<IReader> ExecuteReaderAsync(CommandBehavior behavior, CurrencyUnit defaultCurrencyUnit = null)
        {
            var reader= await _Command.ExecuteReaderAsync(behavior);
            return new Reader(reader as SQLiteDataReader,defaultCurrencyUnit);
        }



        public object? ExecuteScalar()
        {
            return _Command.ExecuteScalar();
        }

        


        public async Task<object?> ExecuteScalarAsync()
        {
            return await _Command.ExecuteScalarAsync();
        }

        public async Task<int> ExecuteScalarIntAsync() 
        {
            var obj = await _Command.ExecuteScalarAsync();
            return int.Parse(obj.ToString());
        }

        public async Task<string> ExecuteScalarStringAsync()
        {
            var obj = await _Command.ExecuteScalarAsync();
            return obj.ToString();
        }
        public async Task<decimal> ExecuteScalarDecimalAsync()
        {
            var obj = await _Command.ExecuteScalarAsync();
            if (obj is decimal) return (decimal)obj;
            return decimal.Parse(obj.ToString());
        }



        public void Prepare()
        {
            _Command.Prepare();
        }

        public async Task PrepareAsync()
        {
            _Command.PrepareAsync();
        }

        IDataReader IDbCommand.ExecuteReader()
        {
            return new Reader(_Command.ExecuteReader());
        }
    }
}
