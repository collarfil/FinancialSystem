using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class LoanReportViewModel
    {
        public string EmployeeName { get; set; }
        public string LoanType { get; set; } // "Loan", "Co-operative"
        public decimal TotalAmount { get; set; }
        public decimal MonthlyPayment { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Balance => TotalAmount - AmountPaid;


    }
}
