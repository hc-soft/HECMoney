using HECMoney.BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Data
{
    public interface IReader : IDataReader
    {
        public Task DisposeAsync();
        public Task<bool> NextResultAsync();

        public Task<bool> ReadAsync();

        public Task<bool> IsDBNullAsync(int i);

        public bool HasRows { get; }
        public TextReader GetTextReader(int ordinal);

        public Task CloasAsync();

        public Currency GetCurrency(int index, float defaultValue ,CurrencyUnit unit=null);

        public Currency GetCurrency(int index, int defaultValue = 0, CurrencyUnit unit = null);

    }
    public class Reader : IReader
    {
        SQLiteDataReader _Reader = null;
        private CurrencyUnit _DefaultCurrencyUnit = null;
        public Reader(SQLiteDataReader reader, CurrencyUnit defaultCurrencyUnit=null)
        {
            _Reader = reader;
            _DefaultCurrencyUnit = defaultCurrencyUnit;
        }
        public  CurrencyUnit DefaultCurrencyUnit { get { return _DefaultCurrencyUnit; }set { _DefaultCurrencyUnit = value; } }
        public async Task CloasAsync()
        {
            if (_Reader != null) await _Reader.CloseAsync();
        }
        public TextReader GetTextReader(int ordinal)
        {
            return _Reader.GetTextReader(ordinal);
        }

        public bool HasRows => _Reader.HasRows;
        public object this[int i] => _Reader[i];

        public object this[string name] => _Reader[name];

        public int Depth => _Reader.Depth;

        public bool IsClosed => _Reader.IsClosed;

        public int RecordsAffected => _Reader.RecordsAffected;

        

        public int FieldCount => _Reader.FieldCount;

        public void Close()
        {
           _Reader.Close();
        }

        public void Dispose()
        {
            var task = _Reader.DisposeAsync();
            task.AsTask().Wait();
        }

        public async Task DisposeAsync()
        {
            await _Reader.DisposeAsync();
        }

        public bool GetBoolean(int i)
        {
            return _Reader.GetBoolean(i);
        }

        public byte GetByte(int i)
        {
            return _Reader.GetByte(i);
        }

        public long GetBytes(int i, long fieldOffset, byte[]? buffer, int bufferoffset, int length)
        {
            return _Reader.GetBytes(i, fieldOffset, buffer, bufferoffset, length);
        }

        public char GetChar(int i)
        {
            return _Reader.GetChar(i);
        }

        public long GetChars(int i, long fieldoffset, char[]? buffer, int bufferoffset, int length)
        {
            return GetChars(i, fieldoffset, buffer, bufferoffset, length);
        }

        public IDataReader GetData(int i)
        {
            throw new NotImplementedException();
        }

        public string GetDataTypeName(int i)
        {
            return _Reader.GetDataTypeName(i);
        }

        public DateTime GetDateTime(int i)
        {
            return _Reader.GetDateTime(i);
        }

        public decimal GetDecimal(int i)
        {
            return _Reader.GetDecimal(i);
        }

        public double GetDouble(int i)
        {
            return _Reader.GetDouble(i);
        }

        [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.PublicProperties)]
        public Type GetFieldType(int i)
        {
            return _Reader.GetFieldType(i);
        }

        public float GetFloat(int i)
        {
            return _Reader.GetFloat(i);
        }

        public Guid GetGuid(int i)
        {
            return _Reader.GetGuid(i);
        }

        public short GetInt16(int i)
        {
            return _Reader.GetInt16(i);
        }

        public int GetInt32(int i)
        {
            return _Reader.GetInt32(i);
        }

        public long GetInt64(int i)
        {
            return _Reader.GetInt64(i);
        }

        public string GetName(int i)
        {
            return _Reader.GetName(i);
        }

        public int GetOrdinal(string name)
        {
            return _Reader.GetOrdinal(name);
        }

        public DataTable? GetSchemaTable()
        {
            return _Reader.GetSchemaTable();
        }

        public string GetString(int i)
        {
            return _Reader.GetString(i);
        }

        public object GetValue(int i)
        {
            return _Reader.GetValue(i);
        }

        public int GetValues(object[] values)
        {
            return _Reader.GetValues(values);
        }

        public bool IsDBNull(int i)
        {
            return _Reader.IsDBNull(i);
        }

        public async Task<bool> IsDBNullAsync(int i)
        {
            return await _Reader.IsDBNullAsync(i);
        }

        public bool NextResult()
        {
            return _Reader.NextResult();
        }
        public async Task<bool> NextResultAsync()
        {
            return await _Reader.NextResultAsync();
        }
        public bool Read()
        {
            return _Reader.Read();
        }
        public async Task<bool> ReadAsync()
        {
            return await _Reader.ReadAsync();
        }

        public Currency GetCurrency(int index, float defaultValue = 0,CurrencyUnit unit=null)
        {
            if (unit == null) unit = _DefaultCurrencyUnit;
            if (IsDBNull(index)) return new Currency(defaultValue, unit);
            int v = GetInt32(index);
            return new Currency(v, unit);
        }

        public Currency GetCurrency(int index, int defaultValue = 0, CurrencyUnit unit = null)
        {
            if (unit == null) unit = _DefaultCurrencyUnit;
            if (IsDBNull(index)) return new Currency(defaultValue, unit);
            int v = GetInt32(index);
            return new Currency(v, unit);
        }
    }
}
