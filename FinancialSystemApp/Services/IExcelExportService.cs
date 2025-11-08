using FinancialSystemApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Services
{
    public interface IExcelExportService
    {
        Task<byte[]> ExportToExcelAsync<T>(IEnumerable<T> data, string sheetName);
        Task<byte[]> GenerateScheduleExcelAsync(string paymentMode, string viewType, DateTime period, int campusId);
        Task<byte[]> ExportBankScheduleSimpleToExcelAsync(List<BankScheduleSimpleViewModel> data, DateTime period);
        Task<byte[]> ExportBankScheduleDetailedToExcelAsync(List<BankScheduleDetailedViewModel> data, DateTime period);
        Task<byte[]> ExportCashScheduleSimpleToExcelAsync(List<CashScheduleSimpleViewModel> data, DateTime period);
        Task<byte[]> ExportCashScheduleDetailedToExcelAsync(List<CashScheduleDetailedViewModel> data, DateTime period);

    }
}
