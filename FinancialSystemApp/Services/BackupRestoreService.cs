using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace FinancialSystemApp.Services
{
    public class BackupRestoreService : IBackupRestoreService
    {
        private readonly string _connectionString;
        private readonly ILogger<BackupRestoreService> _logger;
        private readonly string _backupDirectory;

        public BackupRestoreService(string connectionString, ILogger<BackupRestoreService> logger)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _backupDirectory = Path.Combine(@"C:\Users\Public", "FinancialSystemApp", "Backups");
            try
            {
                Directory.CreateDirectory(_backupDirectory);
                _logger.LogInformation($"Ensured backup directory exists: {_backupDirectory}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to create backup directory: {_backupDirectory}");
                throw new Exception($"Failed to initialize backup directory: {ex.Message}", ex);
            }
        }

        public async Task<string> CreateBackupAsync(string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                {
                    _logger.LogError("Backup file name is null or empty.");
                    throw new ArgumentException("Backup file name cannot be null or empty.", nameof(fileName));
                }

                // Generate the full backup path
                string backupPath = Path.Combine(_backupDirectory, fileName);

                await Task.Run(() =>
                {
                    using var sqlConnection = new SqlConnection(_connectionString);
                    var serverConnection = new ServerConnection(sqlConnection);
                    var server = new Microsoft.SqlServer.Management.Smo.Server(serverConnection);

                    var backup = new Microsoft.SqlServer.Management.Smo.Backup
                    {
                        Action = Microsoft.SqlServer.Management.Smo.BackupActionType.Database,
                        Database = "FinancialDb",
                        Initialize = true
                    };

                    backup.Devices.AddDevice(backupPath, Microsoft.SqlServer.Management.Smo.DeviceType.File);
                    _logger.LogInformation($"Starting backup to: {backupPath}");
                    backup.SqlBackup(server);
                    _logger.LogInformation($"Backup completed to: {backupPath}");

                    serverConnection.Disconnect();
                });

                // Return the backup path for the caller to handle
                _logger.LogInformation($"Backup created at: {backupPath}");
                return backupPath;
            }
            catch (Microsoft.SqlServer.Management.Smo.SmoException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 3201)
            {
                _logger.LogError(ex, $"Backup failed: Access denied to {fileName}");
                throw new Exception($"Backup failed: Access denied to {fileName}. Ensure the SQL Server service account has write permissions.", ex);
            }
            catch (Microsoft.SqlServer.Management.Smo.SmoException ex)
            {
                _logger.LogError(ex, $"Backup failed due to SMO error");
                throw new Exception($"Backup failed: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Backup failed");
                throw new Exception($"Backup failed: {ex.Message}", ex);
            }
        }

        public async Task RestoreBackupAsync(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    _logger.LogError($"Backup file not found: {filePath}");
                    throw new FileNotFoundException("Backup file not found.", filePath);
                }

                await Task.Run(() =>
                {
                    using var sqlConnection = new SqlConnection(_connectionString);
                    var serverConnection = new ServerConnection(sqlConnection);
                    var server = new Microsoft.SqlServer.Management.Smo.Server(serverConnection);

                    var restore = new Microsoft.SqlServer.Management.Smo.Restore
                    {
                        Action = Microsoft.SqlServer.Management.Smo.RestoreActionType.Database,
                        Database = "FinancialDb",
                        ReplaceDatabase = true,
                        NoRecovery = false
                    };

                    restore.Devices.AddDevice(filePath, Microsoft.SqlServer.Management.Smo.DeviceType.File);
                    _logger.LogInformation($"Starting restore from: {filePath}");
                    restore.SqlRestore(server);
                    _logger.LogInformation($"Restore completed from: {filePath}");

                    serverConnection.Disconnect();
                });
            }
            catch (Microsoft.SqlServer.Management.Smo.SmoException ex)
            {
                _logger.LogError(ex, $"Restore failed due to SMO error");
                throw new Exception($"Restore failed: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Restore failed");
                throw new Exception($"Restore failed: {ex.Message}", ex);
            }
        }

        public async Task<string[]> GetBackupFilesAsync(string directoryPath)
        {
            try
            {
                if (!Directory.Exists(directoryPath))
                {
                    _logger.LogWarning($"Directory not found: {directoryPath}");
                    return Array.Empty<string>();
                }

                var files = await Task.Run(() =>
                    Directory.GetFiles(directoryPath, "*.bak")
                        .Select(Path.GetFileName)
                        .ToArray()
                );
                _logger.LogInformation($"Retrieved {files.Length} backup files from {directoryPath}");
                return files;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving backup files");
                throw new Exception($"Error retrieving backup files: {ex.Message}", ex);
            }
        }
    }
}