using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Services
{
    public interface IBackupService
    {
        Task BackupDatabaseAsync(string backupPath);
    }
}
