using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.ViewModels
{
    public class FinancialSummaryViewModel
    {
        public string CampusName { get; set; } = "All Campuses"; // default if 0 is selected
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenditure { get; set; }
        public decimal Surplus { get; set; }
        public decimal Deficit { get; set; }
    }

}
