using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Models
{
   public class Payroll
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }

        public int CampusId { get; set; }
        public Campus Campus { get; set; }

        public DateTime Month { get; set; }

        public decimal BasicSalary { get; set; }
        
        public decimal PtaBonus { get; set; }
        public decimal ChristmasBonus { get; set; }
        public decimal AdditionalPay { get; set; }

        public decimal Tax { get; set; }
        public decimal LoanPayment { get; set; }
        public decimal SchoolFee { get; set; }
        public decimal SocialWelfare { get; set; }
        public decimal Cooperative { get; set; }
        public decimal OtherCharges { get; set; }

        public decimal GrossPay => BasicSalary + PtaBonus + ChristmasBonus + AdditionalPay;
        public decimal Deductions => Tax + LoanPayment + SchoolFee + SocialWelfare + Cooperative + OtherCharges;
        public decimal NetPay => GrossPay - Deductions;
    }
}
