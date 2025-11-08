using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
   public class CooperativeContributionViewModel
    {
        public string EmployeeName { get; set; }
        public string Campus { get; set; }
        public decimal ContributionAmount { get; set; }
        public DateTime ContributionDate { get; set; }
    }
}
