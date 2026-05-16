using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class CampusPayrollReportViewModel
    {
        public string CampusName { get; set; }
        public string Name { get; set; }
        public string EmpNumber { get; set; }
        public string Department { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public decimal Basic { get; set; }
        public decimal PtaBonus { get; set; }
        public decimal ChristmasBonus { get; set; }
        public decimal AdditionalPay { get; set; }
        public decimal Tax { get; set; }
        public decimal LoanPayment { get; set; }
        public decimal SchoolFee { get; set; }
        public decimal SocialWelfare { get; set; }
        public decimal Cooperative { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal Allowances { get; set; }
        public decimal Gross { get; set; }
        public decimal Deductions { get; set; }
        public decimal TotalBasicSalary { get; set; }
                public decimal TotalDeductions { get; set; }
        public decimal NetPay { get; set; }
    }
}
