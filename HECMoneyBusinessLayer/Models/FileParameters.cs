namespace HECMoney.BusinessLayer.Models
{
    /// <summary>
    /// Parameters stored in the file (table Parameter)
    /// </summary>
    public class FileParameters
    {
        private Dictionary<string, string> _Values = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

        public FileParameters(MoneyFile file)
        {
            var command = file.Connection.CreateCommand();
            command.CommandText = "SELECT Name, Value FROM Parameter";
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    _Values[reader.GetString(0)] = reader.GetString(1);
                }
            }
        }

        /// <summary>
        /// Get Version of the file format (null if unknown)
        /// </summary>
        public Version Version
        {
            get
            {
                return _Values.TryGetValue("File Version", out var value) && Version.TryParse(value, out var version) ? version : null;
            }
        }

        /// <summary>
        /// Get Default currency for new accounts
        /// </summary>
        public CurrencyUnit DefaultCurrencyUnit
        {
            get
            {
                CurrencyUnit unit = null;
                if (_Values.TryGetValue("Default Currency", out var value)) unit = CurrencyUnit.GetCurrency(value);
                return unit ?? CurrencyUnit.GetDefaultCurrency();
            }
        }
    }
}
