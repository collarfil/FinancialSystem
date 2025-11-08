using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

using Microsoft.EntityFrameworkCore;

namespace FinancialSystemApp.Models
{
   public class LedgerEntry
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;
        [Required]
        public string Description { get; set; } = "";

        [Required]
        public decimal Amount { get; set; }

        // Foreign key
        public int AccountHeadId { get; set; }

        // Navigation
        [ForeignKey("AccountHeadId")]
        public virtual AccountHead? AccountHead { get; set; }
    }
}
