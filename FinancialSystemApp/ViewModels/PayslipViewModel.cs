using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class PayslipViewModel
    {
        
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int CampusId { get; set; }
        public string CampusName { get; set; } = null!;
        public string Department { get; set; }
        public decimal Basic { get; set; }
        public decimal PtaBonus { get; set; }
        public decimal ChristmasBonus { get; set; }
        public decimal AdditionalPay { get; set; }
        public decimal Allowances { get; set; }
        public decimal GrossPay { get; set; }
        public decimal Tax { get; set; }
        public decimal LoanPayment { get; set; }
        public decimal Cooperative { get; set; }
        public decimal NHIS { get; set; }
        public decimal Welfare { get; set; }
        public decimal SchoolFee { get; set; }
        public decimal OtherCharges { get; set; }
        public DateTime PayDate { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }
        public string MonthYear { get; set; } = null!;
    }
}
