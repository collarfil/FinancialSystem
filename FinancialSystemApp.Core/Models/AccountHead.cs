using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Models
{
    
        public enum AccountType { Income, Expenditure }

        public class AccountHead
        {
            public int? Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public AccountType Type { get; set; }
            public List<LedgerEntry> LedgerEntries { get; set; } = new();
        }
    
    
}
