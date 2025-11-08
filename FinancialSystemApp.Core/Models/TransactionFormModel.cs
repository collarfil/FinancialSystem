using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Core.Models
{
   public class TransactionFormModel
    {
        public DateTime Date { get; set; } = DateTime.Today;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = "Debit"; // or "Credit"
        public decimal Amount { get; set; }
        public int AccountId { get; set; }
    }
}
