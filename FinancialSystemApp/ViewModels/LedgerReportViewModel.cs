using FinancialSystemApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
    public class LedgerReportViewModel
    {
        public string AccountName { get; set; } = "";
        public AccountType AccountType { get; set; }
        public List<LedgerEntryViewModel> Entries { get; set; } = new();
        public decimal TotalDebit => Entries.Sum(e => e.Debit);
        public decimal TotalCredit => Entries.Sum(e => e.Credit);
        // Balance calculation
        public decimal Balance => AccountType == AccountType.Income
            ? TotalCredit - TotalDebit
            : TotalDebit - TotalCredit;
    }
}
