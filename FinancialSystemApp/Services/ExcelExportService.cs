// Services/ExcelExportService.cs

using ClosedXML.Excel;
using FinancialSystemApp.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace FinancialSystemApp.Services
{
    

    public class ExcelExportService : IExcelExportService
    {
        // public Task<byte[]> ExportBankScheduleSimpleToExcelAsync(List<BankScheduleSimpleViewModel>
        private byte[] BuildExcel<T>(List<T> data, DateTime period, string sheetName, string[] headers, Func<T, object[]> rowData)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add(sheetName);

            // Add headers
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            // Add rows
            int r = 2;
            foreach (var item in data)
            {
                var row = rowData(item);
                for (int c = 0; c < row.Length; c++)
                {
                    // Safely convert each cell value to string
                    ws.Cell(r, c + 1).Value = row[c]?.ToString();
                }
                r++;
            }

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }
        public Task<byte[]> ExportBankScheduleDetailedToExcelAsync(List<BankScheduleDetailedViewModel> data, DateTime period)
        {
            var headers = new[] { "Emp No", "Name", "Acct #", "Bank", "Gross", "Deductions", "Net Pay", "Date" };
            return Task.FromResult(BuildExcel(data, period, "Bank Detailed", headers,
                x => new object[]{
                x.EmpNumber, x.EmployeeName, x.AccountNumber, x.BankName,
                x.GrossPay, x.Deductions, x.NetPay, x.Date.ToString("MMM yyyy")
                }));
        }

        public Task<byte[]> ExportBankScheduleSimpleToExcelAsync(List<BankScheduleSimpleViewModel> data, DateTime period)
        {
            var headers = new[] { "Emp No", "Name", "Acct #", "Bank", "Net Pay", "Date" };
            return Task.FromResult(BuildExcel(data, period, "Bank Simple", headers,
                x => new object[]{
                x.EmpNumber, x.EmployeeName, x.AccountNumber, x.BankName,
                x.NetPay, x.Date.ToString("MMM yyyy")
                }));
        }

        public Task<byte[]> ExportCashScheduleDetailedToExcelAsync(List<CashScheduleDetailedViewModel> data, DateTime period)
        {
            var headers = new[] { "Emp No", "Name", "Acct #", "Bank", "Gross", "Deductions", "Net Pay", "Date" };
            return Task.FromResult(BuildExcel(data, period, "Bank Detailed", headers,
                x => new object[]{
                x.EmpNumber, x.EmployeeName,
                x.GrossPay, x.Deductions, x.NetPay, x.Date.ToString("MMM yyyy")
                }));
        }

        public Task<byte[]> ExportCashScheduleSimpleToExcelAsync(List<CashScheduleSimpleViewModel> data, DateTime period)
        {
            var headers = new[] { "Emp No", "Name", "Net Pay", "Date" };
            return Task.FromResult(BuildExcel(data, period, "Cash Simple", headers,
                x => new object[]{
                x.EmpNumber, x.EmployeeName, x.NetPay, x.Date.ToString("MMM yyyy")
                }));
        }

        public async Task<byte[]> ExportToExcelAsync<T>(IEnumerable<T> data, string sheetName)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            for (int i = 0; i < props.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = props[i].Name;
                worksheet.Cell(1, i + 1).Style.Font.Bold = true;
            }

            int row = 2;
            foreach (var item in data)
            {
                for (int col = 0; col < props.Length; col++)
                {
                    var prop = props[col];
                    var value = prop.GetValue(item);
                    worksheet.Cell(row, col + 1).Value = value?.ToString() ?? "";
                }
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return await Task.FromResult(stream.ToArray());
        }

        public Task<byte[]> GenerateScheduleExcelAsync(string paymentMode, string viewType, DateTime period, int campusId)
        {
            throw new NotImplementedException();
        }
    }
}
