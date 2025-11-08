using FinancialSystemApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Core.Models
{
   public class Financial
    {
        public int Id { get; set; }
        public int CampusId { get; set; }
        public Campus Campus { get; set; }
        public DateTime DateofTranscationn { get; set; }
        public string? Naration { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }
    }
}
