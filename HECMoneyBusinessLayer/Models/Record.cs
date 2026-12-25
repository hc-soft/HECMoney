using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HECMoney.BusinessLayer.Data;

namespace HECMoney.BusinessLayer.Models
{
    public class Record : INotifyPropertyChanged
    {
        
        public RecordStates RecordState { get; protected set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnChange(string propertyName)
        {
            // Keep the need_clearcache flag, and keep a new record as new
            if ((RecordState & RecordStates.new_record) == 0)
            {
                RecordState = RecordStates.updated_record | (RecordState & RecordStates.need_clearcache);
            }
            if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        public string FormatString(string str)
        {
            return str == null ? "NULL" : $"'{(str.Replace("'", "''"))}'";
        }
        public string FormatInt(int? val)
        {
            return val == null ? "NULL" : val.Value.ToString();
        }
        public string FormatDate(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("yyyyMMdd") : "NULL";
        }
        public string FormatDecimal(decimal? val)
        {
            return val == null ? "NULL" : val.Value.ToString();
        }

        public string FormatCurrency(Currency? val)
        {
            return val == null ? "NULL" : val.Value.ToString();
        }

        public DateTime DateFromInt(int dateInt)
        {
            int year = dateInt / 10000;
            dateInt -= (year * 10000);
            int month = dateInt / 100;
            int day = dateInt % 100;

            return new DateTime(year, month, day);
        }

        public virtual async Task SaveAsync() { throw new NotImplementedException(); }


        public virtual async Task FillFromReader(IReader reader) { throw new NotImplementedException(); }

        
    }
}
