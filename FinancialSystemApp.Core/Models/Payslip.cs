using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Models
{
   public class Payslip
    {
        public int Id { get; set; }
        public int PayrollId { get; set; }
        public Payroll Payroll { get; set; }
        public string Details { get; set; }
    }
}
