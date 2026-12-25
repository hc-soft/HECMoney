using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer
{
  
        public class CommonHelper
        {
            private static char _DecimalChar = '\0';
            private static char _DecimalCharToChange = '\0';
            
        public static char DecimalChar
        {
            get
            {
                if (_DecimalChar == '\0')
                {
                    var defaultProvider = CultureInfo.CurrentCulture;
                    _DecimalChar = defaultProvider.NumberFormat.CurrencyDecimalSeparator[0];
                    if (_DecimalChar == '.') _DecimalCharToChange = ',';
                    else _DecimalCharToChange = '.';
                }
                return _DecimalChar;
            }

        }
        public static char DecimalCharToChange
        {
            get
            {
                if (_DecimalCharToChange == '\0')
                {
                    char c = DecimalChar;
                }
                    
                return _DecimalCharToChange;
            }
        }

            
        
    }
    
}
