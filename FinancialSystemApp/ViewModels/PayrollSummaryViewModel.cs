using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
    public class PayrollSummaryViewModel
    {
        public string CampusName { get; set; } = "";
        public decimal TotalGrossPay { get; set; }
        public decimal TotalDeduction { get; set; }
        public decimal TotalNetPay { get; set; }
    }



}
