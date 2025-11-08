using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class VoucherReportViewModel
    {
        public string VoucherNumber { get; set; }
        public DateTime DateIssued { get; set; }
        public string IssuedBy { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }
    }
}
