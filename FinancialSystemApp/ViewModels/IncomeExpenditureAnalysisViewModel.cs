using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class IncomeExpenditureAnalysisViewModel
    {
        public int CampusId { get; set; }
        public string CampusName { get; set; }
        public string Narration { get; set; }
        public string Type { get; set; } // "Income" or "Expenditure"
        public decimal Amount { get; set; }
        public DateTime DateofTransaction { get; set; }
    }
}
