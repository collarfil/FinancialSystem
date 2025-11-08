using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class CombinedPayrollViewModel
    {
        public string CampusName { get; set; }
        public string Name { get; set; }
        public decimal Basic { get; set; }
        public decimal Allowances { get; set; }
        public decimal Gross { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }
    }
}
