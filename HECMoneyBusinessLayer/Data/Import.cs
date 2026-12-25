using HECMoney.BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HECMoney.BusinessLayer.Data
{
    public class QIFImport
    {
        public enum QIFItemType
        {
            Date, TotalAmount, Reconcil, Memo, Number, Payee, Category, EOR
        }
        public class QIFRecord
        {

            public QIFRecord()
            {
                Detail = new List<QIFRecordDetail>();
                Memo = "";
                Payee = "";
                Reconciliation=  OperationState.not_pointed;
            }
            public class QIFRecordDetail
            {
                public QIFRecordDetail()
                {
                    Category = "";
                    Memo = "";
                    Amount = null;
                }
                public string Category { get; set; }
                public Currency Amount { get; set; }
                public string Memo { get; set; }
            }

            public DateTime Date { get; set; }
            public OperationState Reconciliation { get; set; }
            public Currency TotalAmount { get; set; }
            public string Memo { get; set; }
            public string Payee { get; set; }
            public string Category { get; set; }

            public string Num { get; set; }
            public List<QIFRecordDetail> Detail { get; private set; }
        }


        private string _Filename = "";
        private string _Section = "";
        private StreamReader _Stream = null;
        private static Regex _DateRegex = new Regex(@"(?<day>\d\d)/(?<month>\d\d)'(?<year>\d\d\d\d)");
        private static Regex _CurrencyRegex = new Regex(@"(?<v>\d+).(?<d>\d+)|(?<v>\d+)");
        public string Type { get; internal set; }
        private CurrencyUnit _CurrencyUnit = null;
        public QIFImport(string filename, CurrencyUnit currencyUnit)
        {
            _Filename = filename;
            _CurrencyUnit = currencyUnit;
        }
        private DateTime GetDate(string str)
        {
            var m = _DateRegex.Match(str);
            if (m.Success)
            {
                return new DateTime(int.Parse(m.Groups["year"].Value), int.Parse(m.Groups["month"].Value), int.Parse(m.Groups["day"].Value));
            }
            else
            {
                throw new FormatException($"Bad date ormat for '{str}'");
            }
        }

        private Currency GetCurrency(string data)
        {
            int coef = data.StartsWith("-") ? -1 : 1;
            var m = _CurrencyRegex.Match(data.Replace(",", ""));
            if (m.Success)
            {
                int v = int.Parse(m.Groups["v"].Value);
                int d;
                if (m.Groups["d"].Value.Length == 1)
                    d = int.Parse(m.Groups["d"].Value + "0");
                else
                    d = int.Parse(m.Groups["d"].Value);
                return new Currency(coef*(v * 100 + d),_CurrencyUnit);
            }
            else
                throw new FormatException($"Bad currency format");
        }
        private async Task<QIFRecord> ReadRecordAsync()
        {
            QIFRecord record=null;
            QIFRecord.QIFRecordDetail detail = null;
            char type; string data;
            if (_Stream == null) throw new ApplicationException($"No file opened");
            string row;
            while (!_Stream.EndOfStream)
            {
                row = await _Stream.ReadLineAsync();

                if (row.StartsWith("!Type:"))
                    _Section = row.Substring(6);
                else if (row == "^")
                    
                    break;
                else
                {
                    if (record == null) record = new QIFRecord();
                    type = row[0];
                    data = row.Length>1?row.Substring(1):"";
                    switch(type)
                    {
                        case 'D': // Date
                            record.Date = GetDate(data);
                            break;
                        case 'T': // Amount
                            record.TotalAmount = GetCurrency(data);
                            break;
                        case 'C': // State
                            switch(data.ToLower())
                            {
                                case "x":
                                    record.Reconciliation = OperationState.reconciled;
                                    break;
                                case "*":
                                    record.Reconciliation = OperationState.pointed;
                                    break;
                                default:
                                    record.Reconciliation = OperationState.not_pointed;
                                    break;
                            }
                            break;
                        case 'P': // Payee
                            record.Payee = data;
                            break;
                        case 'L': // Category
                            record.Category = data;
                            break;
                        case 'N': // Num
                            record.Num = data;
                            break;
                        case 'M': // Memo
                            record.Memo = data;
                            break;
                        case 'S': // Detail - Category
                            detail = new QIFRecord.QIFRecordDetail() { Category = data };
                            record.Detail.Add(detail);
                            break;
                        case 'E':
                            detail.Memo = data;
                            break;
                        case '$':
                            detail.Amount = GetCurrency(data);
                            break;
                    }
                }



            }

            return record;
        }
        public async Task<int> Import(Account account)
        {
            QIFRecord record;
            Categories categories = account.File.Categories;
            Operation op;
            List<Operation> buffer = new List<Operation>(500);
            int importedCount = 0;
            
            string importId = DateTime.Now.ToString("yyyyMMddHHmmss");

            _Stream = new StreamReader(File.OpenRead(_Filename),Encoding.Latin1);
            await account.File.Connection.BeginTransactionAsync();
            try
            {
                while ((record = await ReadRecordAsync()) != null)
                {

                    op = new Operation(account);
                    op.Name = record.Payee;
                    op.Memo = record.Memo;
                    op.Num = record.Num;
                    op.OperationType = record.TotalAmount.IsNegative ? OperationType.debit : OperationType.credit;
                    op.Amount = record.TotalAmount;
                    op.Date = record.Date;
                    op.State = record.Reconciliation;
                    op.ImportedId = $"{importId}-{importedCount+1}";
                    if (record.Detail.Count > 0)
                    {
                        op.Category = new Models.OperationCategory(op);
                        foreach (var d in record.Detail)
                        {
                            Category cat = await categories.GetCategoryAsync(d.Category);
                            if (cat == null)  // New Category
                            {
                                CategoryType categoryType = record.TotalAmount.IsNegative ? CategoryType.debit : CategoryType.credit;
                                cat = await categories.CreateRecurseAsync(d.Category, categoryType);
                            }
                            op.Category.AddDetail(cat, d.Amount, d.Memo);
                        }
                        
                    }
                    else
                    {
                        Category cat = await categories.GetCategoryAsync(record.Category);
                        if (cat == null)  // New Category
                        {
                            CategoryType categoryType = record.TotalAmount.IsNegative ? CategoryType.debit : CategoryType.credit;
                            cat = await categories.CreateRecurseAsync(record.Category, categoryType);
                        }
                        op.Category = new Models.OperationCategory(op, cat);
                    }
                    buffer.Add(op);
                    importedCount++;

                    if (buffer.Count >= 500)
                    {
                        await account.InsertAsync(buffer);
                        buffer.Clear();
                    }

                }
                if (buffer.Count >= 0)
                {
                    await account.InsertAsync(buffer);
                    buffer.Clear();
                }
                await account.File.Connection.CommitTransactionAsync();
                return importedCount;
            }
            catch(Exception err)
            {
                await account.File.Connection.RollbackTransactionAsync();
                throw err;
            }
        }
    }
}
