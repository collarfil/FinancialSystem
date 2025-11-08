using FinancialSystemApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Core.Models
{
   public class LoanRecord
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public int CampusId { get; set; }
        public Campus Campus { get; set; }
        public string LoanType { get; set; } = string.Empty;
        public decimal LoanAmount { get; set; }
        public decimal MonthlyPayment { get; set; }
        public int NumberOfMonths { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate => StartDate.AddMonths(NumberOfMonths);
        public ICollection<LoanPayment> LoanPayments { get; set; } = new List<LoanPayment>();

    }
}
