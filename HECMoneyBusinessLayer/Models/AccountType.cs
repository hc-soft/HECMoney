using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{
    public class AccountType
    {
        /// <summary>
        /// Manage Type of Account
        /// </summary>
        /// <param name="id">Id/Rank</param>
        /// <param name="name">Name</param>
        public AccountType(int id, string name)
        {
            Id = id;
            Name = name;
        }
        /// <summary>
        /// Get Id/Rank of Type
        /// </summary>
        public int Id { get; internal set; }
        /// <summary>
        /// Get or Set Name
        /// </summary>
        public string Name { get; set; }


        
    }
    /// <summary>
    /// Manage list of Account Types
    /// </summary>
    public class AccountTypes : IEnumerable<AccountType>
    {
        private SortedDictionary<int, AccountType> _AccountTypes = null;
        private MoneyFile _File = null;

        public AccountTypes(MoneyFile file)
        {
            _File = file;

        }

        public SortedDictionary<int, AccountType> GetTypes()
        {
            int id;
            string name = "";
            if (_AccountTypes == null)
            {
                _AccountTypes = new SortedDictionary<int, AccountType>();
                var command = _File.Connection.CreateCommand();
                command.CommandText = "SELECT Id, Name FROM AccountType";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        id = reader.GetInt32(0);
                        name = reader.GetString(1);
                        var newItem = new AccountType(id, name);
                        _AccountTypes.Add(id, newItem);
                    }
                }
            }
            return _AccountTypes;
        }

        public AccountType this[int id]
        {
            get
            {
                if (_AccountTypes == null) GetTypes();
                if (_AccountTypes.ContainsKey(id))
                    return _AccountTypes[id];
                else
                    return null;
            }
        }
        public AccountType this[string name]
        {
            get 
            {
                if (_AccountTypes == null) GetTypes();
                var item = _AccountTypes.Values.FirstOrDefault(x => string.Compare(x.Name, name, true) == 0);
                return item;

            }
        }
        public AccountType Add(string name)
        {
            if (_AccountTypes == null) GetTypes();
            var exists = this[name];
            if (exists != null)
                return exists;
            else
            {

                var newItem = new AccountType(0, name);
                return newItem;
            }
        }

        public IEnumerator<AccountType> GetEnumerator()
        {
            if (_AccountTypes == null) GetTypes();
            return _AccountTypes.Values.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            if (_AccountTypes == null) GetTypes();
            return _AccountTypes.Values.GetEnumerator();
        }
    }
}
