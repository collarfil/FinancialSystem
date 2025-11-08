using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Models
{
    public class BankSchedule
    {
        public int Id { get; set; }
        public string Campus { get; set; }
        public DateTime Month { get; set; }
        public List<Payroll> Payrolls { get; set; } = new();
    }
}
