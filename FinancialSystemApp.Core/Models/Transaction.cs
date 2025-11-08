using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Models
{
   public class Transaction
    {
        public int Id { get; set; }
        public int JournalEntryId { get; set; }
        public int AccountHeadId { get; set; }
        public decimal Debit { get; set; }   // Amount debited to this account
        public decimal Credit { get; set; }  // Amount credited to this account

        [ForeignKey("AccountHeadId")]
        public AccountHead? AccountHead { get; set; }

        [ForeignKey("JournalEntryId")]
        public JournalEntry? JournalEntry { get; set; }
    }
}
