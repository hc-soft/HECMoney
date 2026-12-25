using HECMoney.BusinessLayer.Data;
using HECMoney.BusinessLayer.Models;
using System.Data;
using System.Data.SQLite;
using System.Reflection;
using System.Text;
namespace HECMoney.BusinessLayer
{
    public class MoneyFile
    {
        private Connection _Connection=null;
        private string _Filename = "";
        private string _Password = "";
        private AccountTypes _AccountTypes = null;
       
        private static MoneyFile _MoneyFile = null;
        private Accounts _Accounts = null;
        private Categories _Categories = null;
        private FileParameters _Parameters = null;
        private MoneyFile(string filename, string password)
        {
            _Filename = filename;
            _Password = password;
        }

        

        public static async Task<MoneyFile> OpenAsync(string filename="", string password="")
        {
            if (!File.Exists(filename)) throw new FileNotFoundException($"File {filename} not found");
            var moneyFile = new MoneyFile(filename, password);
            
            moneyFile._Connection = new Connection(filename,password);
            
            await moneyFile._Connection.OpenAsync();
            _MoneyFile = moneyFile;
            _MoneyFile.Init();
            return moneyFile;

        }

        public static async Task<MoneyFile> CreateAsync(string filename="", string password = "")
        {
            if (File.Exists(filename)) throw new ApplicationException($"File {filename} already exists");
            var moneyFile = new MoneyFile(filename, password);
            
            moneyFile._Connection = new Connection(filename, password);

            _MoneyFile = moneyFile;
            await _MoneyFile._Connection.OpenAsync();
            await _MoneyFile.CreateDatabaseAsync();
            _MoneyFile.Init();
            return moneyFile;
        }
        public Connection Connection {  get { return _Connection; } }
        /// <summary>
        /// Get Path and name of the file
        /// </summary>
        public string Filename { get { return _Filename; } }
        /// <summary>
        /// Get Parameters stored in the file
        /// </summary>
        public FileParameters Parameters
        {
            get
            {
                if (_Parameters == null) _Parameters = new FileParameters(this);
                return _Parameters;
            }
        }

        public static MoneyFile Current { get { return _MoneyFile; } }
        
        public void Init()
        {
            var dummy=OperationState.List;
            var dummy2 = OperationType.List;

        }
        public AccountTypes AccountTypes
        {
            get
            {
                if (_AccountTypes == null) _AccountTypes = new AccountTypes(this);
                return _AccountTypes;
            }
        }
        public Accounts Accounts
        {
            get
            {
                if (_Accounts == null) _Accounts = new Accounts(this);
                return _Accounts;
            }
        }

        public Categories Categories
        {
            get
            {
                if (_Categories == null) _Categories = new Categories(this);
                return _Categories;
            }
        }

        private async Task CreateDatabaseAsync()
        {
            Stream fileStream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"HECMoneyBusinessLayer.Data.DatabaseCreate");
            if (fileStream != null)
            {
                var streamReader = new StreamReader(fileStream);
                string query = await streamReader.ReadToEndAsync();
                int r= await _Connection.ExecuteNonQueryAsync(query);
                var rr = r;
            }
        }

        public Account CreateAccount()
        {
            var account = new Account(this);
            return account;
        }

        public async Task AddAccountAsync(Account account)
        {
            await Accounts.Add(account);
        }
    }
}