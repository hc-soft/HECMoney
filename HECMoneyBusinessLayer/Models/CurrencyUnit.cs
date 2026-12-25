using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{
    public class CurrencyUnit : IComparable
    {
        private static Dictionary<string, CurrencyUnit> _List = null;
        private static CurrencyUnit _Default = null;
        public int Id { get; set; }
        public string Symbol { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public static void Init()
        {
            if (_List==null)
            {
                _List = new Dictionary<string, CurrencyUnit>(StringComparer.InvariantCultureIgnoreCase);
                _List.Add("EUR",new CurrencyUnit() { Id = 978, Code = "EUR", Name = "Euro", Symbol = "€" });
                _Default = _List["eur"];
                _List.Add("USD", new CurrencyUnit() { Id = 840, Code = "USD", Name = "Dollar", Symbol = "$" });
            }
        }
        public static CurrencyUnit[] List { 
            get 
            {
                Init();
                return _List.Values.ToArray();
            } 
        }

        public static CurrencyUnit GetCurrencyFromSymbole(string symbol)
        {
            Init();
            var found = _List.Values.FirstOrDefault(x => string.Compare(x.Symbol, symbol, true) == 0);
            return found;
        }

        public static CurrencyUnit GetCurrency(string code)
        {
            Init();
            if (_List.ContainsKey(code)) return _List[code];
            else return null;
        }
        public static CurrencyUnit GetDefaultCurrency()
        {
            if (_Default != null) return _Default;
            Init();
            return _Default;
        }

        

        public int CompareTo(object? obj)
        {
            var other = obj as CurrencyUnit;
            if (other == null) return 1;
            return this.Id.CompareTo(other.Id);
        }

        public override string ToString()
        {
            return Code;
        }
    }
}
