using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Data
{
    public interface IParameters :IEnumerable<IDbDataParameter>
    {
        public IParameters Add(string name, DbType type, object value);
    }
    public class Parameters : IParameters
    {
        private List<SQLiteParameter> _Parameters=new List<SQLiteParameter>();
        
        public IParameters Add(string name, DbType type, object value)
        {
            var param = new SQLiteParameter() { ParameterName = name, DbType = type, Value = value };
            _Parameters.Add(param);
            return this;
        }

        public IEnumerator<IDbDataParameter> GetEnumerator()
        {
            return _Parameters.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _Parameters.GetEnumerator();
        }

        public IDbDataParameter this[int index]
        {
            get
            {
                if (index >= 0 && index < _Parameters.Count)
                    return _Parameters[index];
                else
                    return null;
            }
        }
        public IDbDataParameter this[string name]
        {
            get
            {
                return _Parameters.FirstOrDefault(x => string.Compare(x.ParameterName, name, true) == 0);
                    
            }
        }
    }
}
