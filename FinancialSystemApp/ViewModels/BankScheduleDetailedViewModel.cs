using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class BankScheduleDetailedViewModel
    {
        public string EmpNumber { get; set; }
        public string EmployeeName { get; set; }
        public string AccountNumber { get; set; }
        public string BankName { get; set; }
        public decimal GrossPay { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }
        public DateTime Date { get; set; }
    }
}
