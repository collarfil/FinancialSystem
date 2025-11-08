using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class MonthlyPaymentReportViewModel
    {
        public string? EmployeeId { get; set; }
        public string? Department { get; set; }
        public string? Month { get; set; }
        public decimal Basic { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal Tax { get; set; }
        public decimal NetPay { get; set; }
        public DateTime PayDate { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public decimal GrossPay { get; set; }
        public decimal TotalDeductions { get; set; }
    }
}
