using FinancialSystemApp.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Services
{
   public class BackupService:IBackupService
    {
        private readonly string _connectionString;
        public BackupService(string connectionString)
        {
            _connectionString = connectionString;

        }
        public async Task BackupDatabaseAsync(string backupPath)
        {
            try
            {
                // Ensure backup path ends with .bak
                if (!backupPath.EndsWith(".bak", StringComparison.OrdinalIgnoreCase))
                    backupPath += ".bak";

                // SQL Server BACKUP command
                string backupQuery = $"BACKUP DATABASE [FinancialSystemDb] TO DISK = @BackupPath WITH FORMAT, INIT, NAME = 'FinancialSystemDb-Full-Backup-{DateTime.Now:yyyyMMddHHmmss}'";

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                using var command = new SqlCommand(backupQuery, connection);
                command.Parameters.AddWithValue("@BackupPath", backupPath);
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Backup failed: {ex.Message}", ex);
            }
        }
    }

}

