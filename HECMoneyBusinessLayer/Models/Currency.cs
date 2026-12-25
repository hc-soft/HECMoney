using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Models
{
    public class Currency :IComparable, IConvertible
    {
        private int _Value = 0;
        private CurrencyUnit _Unit = CurrencyUnit.GetCurrency("EUR");
        private static Regex _ParseRegex = new Regex(@"(?<entier>[-|\d]\d*)[.|,](?<dec>\d*)(?<unit>.*)|[.|,](?<dec>\d*)(?<unit>.*)");
        
        public Currency()
        {
            _Value = 0;
        }
    

        public Currency(Currency source)
        {
            if (source is null)
            {
                _Value = 0;
            }
            else
            {
                _Value = source.Value;
                _Unit = source.Unit;

            }
        }
        public Currency (int value, CurrencyUnit unit)
        {
            _Value = value;
            _Unit = unit;
        }

        public Currency(float value, CurrencyUnit unit)
        {
            _Value = Convert.ToInt32( value*100);
            _Unit = unit;
        }

        public double DoubleValue { get 
            { 
                return _Value / 100.0; 
            } 
            set { 
                _Value = Convert.ToInt32(value * 100); 
            } 
        }
        public int Value {  get { return _Value; } set { _Value = value; } }
        public CurrencyUnit Unit { get { return _Unit; } set { _Unit = value; } }
        public bool IsPositive {  get { return _Value >= 0; } }
        public bool IsNegative {  get { return _Value < 0; } }
        
        public Currency Add(Currency value)
        {
            if (_Unit.CompareTo(value._Unit) != 0) throw new ApplicationException("Can't do opertion, Not same Currency unit");
            _Value += value.Value;

            return this;
        }
        public Currency Substract(Currency value)
        {
            if (_Unit.CompareTo(value._Unit) != 0) throw new ApplicationException("Can't do opertion, Not same Currency unit");
            _Value -= value.Value;

            return this;
        }
        public Currency FromString(string str)
        {
            var m = _ParseRegex.Match(str);
            if (m.Success)
            {
                var entier = int.Parse(m.Groups["entier"].Value);
                var dec = m.Groups["dec"].Value;
                if (dec.Length > 2) dec = dec.Substring(2);
                else if (dec.Length == 1) dec = dec + "0";
                int v = int.Parse($"{entier}{dec}");
                
                Value=v;
            }
            throw new FormatException($"String '{str}' has not good format for Currency (ex : 1.23 or 1.23€ )");
            return this;
        }
        public static Currency Parse(string str, CurrencyUnit unit=null, bool abs=false)
        {
            try
            {
                var m = _ParseRegex.Match(str);
                if (m.Success)
                {
                    var entier = int.Parse(m.Groups["entier"].Value);
                    var dec = m.Groups["dec"].Value;
                    if (dec.Length > 2) dec = dec.Substring(2);
                    else if (dec.Length == 1) dec = dec + "0";
                    int v = int.Parse($"{entier}{dec}");
                    if (unit == null && m.Groups["unit"].Value != "")
                        unit = CurrencyUnit.GetCurrencyFromSymbole(m.Groups["unit"].Value);
                    
                    return new Currency(abs ? Math.Abs(v) : v, unit);
                }
                throw new FormatException($"String '{str}' has not good format for Currency (ex : 1.23 or 1.23€ )");
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Get a null amount
        /// </summary>
        public static Currency Zero(CurrencyUnit unit)
        {
            return new Currency(0, unit);
        }

        public override string ToString()
        {
            return DoubleValue.ToString("0.00 "+_Unit.Symbol);
        }
        #region Operators Overload
        public static Currency operator / (Currency me, Currency other)
        {
            if (me._Unit.CompareTo(other._Unit) != 0) throw new ApplicationException("Can't do opertion, Not same Currency unit");
            return new Currency(Convert.ToInt32(me.Value / other.Value), me._Unit);
        }

        public static Currency operator /(Currency me, double other)
        {
            
            return new Currency(Convert.ToInt32(me.Value / other), me._Unit);
        }
        public static Currency operator /(Currency me, int other)
        {

            return new Currency(Convert.ToInt32(me.Value / other), me._Unit);
        }
        public static Currency operator *(Currency me, Currency other)
        {
            if (me._Unit.CompareTo(other._Unit) != 0) throw new ApplicationException("Can't do opertion, Not same Currency unit");
            return new Currency(Convert.ToInt32(me.Value * other.Value), me._Unit);
        }

        public static Currency operator *(Currency me, double other)
        {

            return new Currency(Convert.ToInt32(me.Value * other), me._Unit);
        }
        public static Currency operator *(Currency me, int other)
        {

            return new Currency(Convert.ToInt32(me.Value * other), me._Unit);
        }
        public static Currency operator +(Currency me, Currency other)
        {
            if (me._Unit.CompareTo(other._Unit) != 0) throw new ApplicationException("Can't do opertion, Not same Currency unit");
            return new Currency(me.Value + other.Value, me._Unit);
        }

       


        public static Currency operator +(Currency me, double other)
        {

            return new Currency(Convert.ToInt32(me.Value + (other*100)), me._Unit);
        }
        public static Currency operator +(Currency me, int other)
        {

            return new Currency(Convert.ToInt32(me.Value + (other*100)), me._Unit);
        }

        public static Currency operator -(Currency me, Currency other)
        {
            if (me._Unit.CompareTo(other._Unit) != 0) throw new ApplicationException("Can't do opertion, Not same Currency unit");
            return new Currency(me.Value - other.Value, me._Unit);
        }

        public static Currency operator -(Currency me, double other)
        {

            return new Currency(Convert.ToInt32(me.Value - (other * 100)), me._Unit);
        }
        public static Currency operator -(Currency me, int other)
        {

            return new Currency(Convert.ToInt32(me.Value - (other * 100)), me._Unit);
        }
        public static bool operator ==(Currency me, Currency other)
        {
            if (me is null)
            {
                if (other is null) return true;
                else return false;
            }
            return me.Equals(other);
        }
        public static bool operator !=(Currency me, Currency other)
        {
            if (me is null)
            {
                if (other is null) return false;
                else return true;
            }
            return !me.Equals(other);
        }
        public static bool operator <(Currency me, Currency other)
        {

            return me.CompareTo(other)<0;
        }

        public static bool operator >(Currency me, Currency other)
        {

            return me.CompareTo(other) > 0;
        }
        public static bool operator <=(Currency me, Currency other)
        {

            return me.CompareTo(other) <= 0;
        }
        public static bool operator >=(Currency me, Currency other)
        {

            return me.CompareTo(other) >= 0;
        }

        #endregion
        public override bool Equals(object? obj)
        {
            if (!(obj is Currency)) return false;
            var other = obj as Currency;
            
            if (this.Unit.CompareTo(other.Unit) != 0) return false;
            return this.Value.Equals(other.Value);
        }
       
        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        public int CompareTo(object? obj)
        {
            if (obj is Currency)
            {
                var other = obj as Currency;
                var unitComp = Unit.CompareTo(other);
                if (unitComp == 0)
                    return Value.CompareTo(other.Value);
                else
                    return unitComp;
            }
            else return 1;
        }

        public TypeCode GetTypeCode()
        {
            return TypeCode.Object;
        }

        public bool ToBoolean(IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public byte ToByte(IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public char ToChar(IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public DateTime ToDateTime(IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public decimal ToDecimal(IFormatProvider? provider)
        {
            return Convert.ToDecimal(DoubleValue);
        }

        public double ToDouble(IFormatProvider? provider)
        {
            return DoubleValue;
        }

        public short ToInt16(IFormatProvider? provider)
        {
            return Convert.ToInt16(Value/100);
        }

        public int ToInt32(IFormatProvider? provider)
        {
            return Convert.ToInt32(Value / 100);
        }

        public long ToInt64(IFormatProvider? provider)
        {
            return Convert.ToInt64(Value / 100);
        }

        public sbyte ToSByte(IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public float ToSingle(IFormatProvider? provider)
        {
            return Convert.ToSingle(DoubleValue);
        }

        public string ToString(IFormatProvider? provider)
        {
            return ToString();
        }

        public object ToType(Type conversionType, IFormatProvider? provider)
        {
           
            throw new NotImplementedException();
        }

        public ushort ToUInt16(IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public uint ToUInt32(IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public ulong ToUInt64(IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }
    }

}
