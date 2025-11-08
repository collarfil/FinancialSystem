using FinancialSystemApp.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinancialSystemApp.Core.Models
{
    
    public class Voucher
    {
        public int Id { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string RefNumber { get; set; }

        [Required]
        public string ApprovedBy { get; set; }
    }

}
