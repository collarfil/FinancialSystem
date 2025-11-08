using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
    public class FinancialExpenditureDetailViewModel
    {
        public string CampusName { get; set; }
        public string Naration { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateofTransaction { get; set; }
    }

}
