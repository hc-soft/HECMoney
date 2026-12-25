# HEC Money

A Windows desktop application (C#, WinForms, .NET 6) to manage personal accounts. Everything is stored in one local file, a SQLite database, and nothing is sent to an online service.

## Features

- Several accounts per file: standard, savings and credit card, each with an initial balance
- Statement of each account, with debit and credit operations and a running balance
- Operation states: not pointed, pointed, reconciled
- Income and expense categories, with subcategories
- Operations split between several categories, with a check of the remaining amount
- Import of a QIF file into an account, with its categories
- Euro and dollar

## Build

Windows and the .NET SDK (6 or later) are required.

```
dotnet build HECMoney.sln
dotnet run --project HECMoney
```

| Folder | Content |
| --- | --- |
| `HECMoney` | WinForms application: windows, input controls |
| `HECMoneyBusinessLayer` | Accounts, operations, categories, currencies, QIF import, SQLite access |

`HECMoneyBusinessLayer/Data/DatabaseCreate` is the SQL script that creates a new file.

## Known limits

- **Password**: the screens exist, but the free version of `System.Data.SQLite` cannot encrypt a file. A password needs the commercial SQLite Encryption Extension. Leave it empty.
- **Transfers** between two accounts are not finished.
- QIF import only reads dates written as `31/12'2024`.
- There is no automated test.

## Project status

Personal project written in 2022, not finished, published as is. Some methods of the business layer were missing from the original code. They were added for this publication, with the help of Claude Code.

No personal data is stored in this repository.

## License

[Apache 2.0](LICENSE)
