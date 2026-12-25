using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.Helpers
{
    public static class Extenders
    {
        public static string ToCurrencyString(this int val, string unit="")
        {
            return (val / 100.0).ToString("0.00 " + unit);
        }
    }
}
