using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Models
{
   public class PettyCash
    {
        public int Id { get; set; }
        public string Purpose { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateSpent { get; set; }
        public string IssuedBy { get; set; }
    }
}
