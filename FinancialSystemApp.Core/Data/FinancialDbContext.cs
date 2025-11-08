using FinancialSystemApp.Core.Models;
using FinancialSystemApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Data
{
    public class FinancialDbContext:DbContext
    {
        public FinancialDbContext(DbContextOptions<FinancialDbContext>options):base(options)
        {
            
        }
        public DbSet<AccountHead> AccountHeads { get; set; }
        public DbSet<LedgerEntry> LedgerEntries { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Campus> Campuses { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        public DbSet<PettyCash> PettyCashes { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<LoanRecord> LoanRecords { get; set; }
        public DbSet<CooperativeRecord> CooperativeRecords { get; set; }
        public DbSet<LoanPayment> LoanPayments { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Financial> Financials { get; set; }
        public DbSet<Organization> Organizations { get; set; }
    }
}
