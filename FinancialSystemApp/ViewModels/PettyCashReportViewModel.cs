using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class PettyCashReportViewModel
    {
        public string Purpose { get; set; }
        public decimal Amount { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime DateSpent { get; set; }
    }
}
