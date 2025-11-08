using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Services
{
    public interface IBackupRestoreService
    {
        Task<string> CreateBackupAsync(string filePath); // changed to return string
        Task RestoreBackupAsync(string filePath);
        Task<string[]> GetBackupFilesAsync(string directoryPath);
    }
}
