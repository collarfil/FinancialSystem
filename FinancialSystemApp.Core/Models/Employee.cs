using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string EmpNumber { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; }
        public string Department { get; set; } = string.Empty;
        public DateTime DOE { get; set; }
        public string Qualification { get; set; }
        public string Position { get; set; } = string.Empty;
        public string? ModeOfPay { get; set; }
        public string BankName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;

        public int CampusId { get; set; }
        public Campus Campus { get; set; }

        // Salary Structure Inputs
        public decimal? BasicSalary { get; set; }
        public bool IsActive { get; set; }



    }

}
