using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Core.Models
{
   public class LoanPayment
    {
        public int Id { get; set; }

        public int LoanRecordId { get; set; }
        public LoanRecord LoanRecord { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
    }
}
