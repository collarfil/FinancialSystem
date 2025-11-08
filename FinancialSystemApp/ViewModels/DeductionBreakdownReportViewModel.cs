using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class DeductionBreakdownReportViewModel
    {
        public string EmployeeId { get; set; }
        public string Name { get; set; }
        public decimal Tax { get; set; }
        public decimal Loan { get; set; }
        public decimal Cooperative { get; set; }
        public decimal SchoolFee { get; set; }
        public decimal SocialWelfare { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal TotalDeductions { get; set; }
    }
}
