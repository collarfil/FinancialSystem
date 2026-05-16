using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinancialSystemApp.Core.Models;
using FinancialSystemApp.Data;
using FinancialSystemApp.Models;
using Microsoft.EntityFrameworkCore;
using FinancialSystemApp.ViewModels;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Colors = QuestPDF.Helpers.Colors;
using Microsoft.Extensions.Logging;
using System.Globalization;
using DocumentFormat.OpenXml.Spreadsheet;
using IContainer = QuestPDF.Infrastructure.IContainer;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinancialSystemApp.Services
{
    public class ReportService : IReportService

    {



        private readonly FinancialDbContext _Db;
        private readonly IPdfExportService _pdfExportService;
        private readonly IExcelExportService _excelExportService;
        private readonly ILogger<ReportService> _logger;
        public ReportService(FinancialDbContext Db, IPdfExportService pdfExportService, IExcelExportService excelExportService, ILogger<ReportService> logger)
        {
            _Db = Db;
            _pdfExportService = pdfExportService;
            _excelExportService = excelExportService;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
           
        }

        // Add these methods to your ReportService class

        public async Task<List<BankScheduleSimpleViewModel>> GetBankScheduleSimpleAsync(DateTime month, int campusId = 0)
        {
            try
            {
                var startDate = new DateTime(month.Year, month.Month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                var query = _Db.Payrolls
                    .Include(p => p.Employee)
                    .Include(p => p.Campus)
                    .Where(p => p.Month >= startDate && p.Month <= endDate)
                    .Where(p => p.Employee.ModeOfPay == "Bank");

                if (campusId > 0)
                {
                    query = query.Where(p => p.CampusId == campusId);
                }

                var payrolls = await query.ToListAsync();

                return payrolls
                    .Where(p => p.Employee != null)
                    .Select(p => new BankScheduleSimpleViewModel
                    {
                        EmpNumber = p.Employee.EmpNumber ?? "",
                        EmployeeName = p.Employee.Name ?? "",
                        AccountNumber = p.Employee.AccountNumber ?? "",
                        BankName = p.Employee.BankName ?? "",
                        NetPay = p.NetPay,
                        Date = p.Month
                    })
                    .OrderBy(p => p.EmployeeName)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetBankScheduleSimpleAsync");
                return new List<BankScheduleSimpleViewModel>();
            }
        }

        public async Task<List<BankScheduleDetailedViewModel>> GetBankScheduleDetailedAsync(DateTime month, int campusId = 0)
        {
            try
            {
                var startDate = new DateTime(month.Year, month.Month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                var query = _Db.Payrolls
                    .Include(p => p.Employee)
                    .Include(p => p.Campus)
                    .Where(p => p.Month >= startDate && p.Month <= endDate)
                    .Where(p => p.Employee.ModeOfPay == "Bank");

                if (campusId > 0)
                {
                    query = query.Where(p => p.CampusId == campusId);
                }

                var payrolls = await query.ToListAsync();

                return payrolls
                    .Where(p => p.Employee != null)
                    .Select(p => new BankScheduleDetailedViewModel
                    {
                        EmpNumber = p.Employee.EmpNumber ?? "",
                        EmployeeName = p.Employee.Name ?? "",
                        AccountNumber = p.Employee.AccountNumber ?? "",
                        BankName = p.Employee.BankName ?? "",
                        GrossPay = p.GrossPay,
                        Deductions = p.Deductions,
                        NetPay = p.NetPay,
                        Date = p.Month
                    })
                    .OrderBy(p => p.EmployeeName)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetBankScheduleDetailedAsync");
                return new List<BankScheduleDetailedViewModel>();
            }
        }

        public async Task<List<CashScheduleSimpleViewModel>> GetCashScheduleSimpleAsync(DateTime month, int campusId = 0)
        {
            try
            {
                var startDate = new DateTime(month.Year, month.Month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                var query = _Db.Payrolls
                    .Include(p => p.Employee)
                    .Include(p => p.Campus)
                    .Where(p => p.Month >= startDate && p.Month <= endDate)
                    .Where(p => p.Employee.ModeOfPay == "Cash");

                if (campusId > 0)
                {
                    query = query.Where(p => p.CampusId == campusId);
                }

                var payrolls = await query.ToListAsync();

                return payrolls
                    .Where(p => p.Employee != null)
                    .Select(p => new CashScheduleSimpleViewModel
                    {
                        EmpNumber = p.Employee.EmpNumber ?? "",
                        EmployeeName = p.Employee.Name ?? "",
                        NetPay = p.NetPay,
                        Date = p.Month
                    })
                    .OrderBy(p => p.EmployeeName)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCashScheduleSimpleAsync");
                return new List<CashScheduleSimpleViewModel>();
            }
        }

        public async Task<List<CashScheduleDetailedViewModel>> GetCashScheduleDetailedAsync(DateTime month, int campusId = 0)
        {
            try
            {
                var startDate = new DateTime(month.Year, month.Month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                var query = _Db.Payrolls
                    .Include(p => p.Employee)
                    .Include(p => p.Campus)
                    .Where(p => p.Month >= startDate && p.Month <= endDate)
                    .Where(p => p.Employee.ModeOfPay == "Cash");

                if (campusId > 0)
                {
                    query = query.Where(p => p.CampusId == campusId);
                }

                var payrolls = await query.ToListAsync();

                return payrolls
                    .Where(p => p.Employee != null)
                    .Select(p => new CashScheduleDetailedViewModel
                    {
                        EmpNumber = p.Employee.EmpNumber ?? "",
                        EmployeeName = p.Employee.Name ?? "",
                        GrossPay = p.GrossPay,
                        Deductions = p.Deductions,
                        NetPay = p.NetPay,
                        Date = p.Month
                    })
                    .OrderBy(p => p.EmployeeName)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCashScheduleDetailedAsync");
                return new List<CashScheduleDetailedViewModel>();
            }
        }

        public async Task<byte[]> ExportPaymentScheduleToPdfAsync(string paymentMode, string viewType, DateTime month, int campusId = 0)
        {
            try
            {
                if (paymentMode == "Bank" && viewType == "Simple")
                {
                    var data = await GetBankScheduleSimpleAsync(month, campusId);
                    return GeneratePaymentSchedulePdf(data, month, campusId, paymentMode, viewType);
                }
                else if (paymentMode == "Bank" && viewType == "Detailed")
                {
                    var data = await GetBankScheduleDetailedAsync(month, campusId);
                    return GeneratePaymentSchedulePdf(data, month, campusId, paymentMode, viewType);
                }
                else if (paymentMode == "Cash" && viewType == "Simple")
                {
                    var data = await GetCashScheduleSimpleAsync(month, campusId);
                    return GeneratePaymentSchedulePdf(data, month, campusId, paymentMode, viewType);
                }
                else if (paymentMode == "Cash" && viewType == "Detailed")
                {
                    var data = await GetCashScheduleDetailedAsync(month, campusId);
                    return GeneratePaymentSchedulePdf(data, month, campusId, paymentMode, viewType);
                }

                return Array.Empty<byte>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ExportPaymentScheduleToPdfAsync");
                throw;
            }
        }

        private byte[] GeneratePaymentSchedulePdf(object data, DateTime month, int campusId, string paymentMode, string viewType)
        {
            var campusName = GetCampusName(campusId);
            var title = $"{paymentMode.ToUpper()} PAYMENT SCHEDULE - {viewType.ToUpper()} VIEW";

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    // Combined header - only call Header() once
                    page.Header().AlignCenter().Column(headerCol =>
                    {
                        headerCol.Item().Text($"ISOLOG GROUP OF SCHOOLS").FontSize(14).Bold();
                        headerCol.Item().Text(title).FontSize(12).Bold();
                        headerCol.Item().Text($"{campusName} - {month:MMMM yyyy}").FontSize(10);
                    });

                    page.Content().PaddingTop(1, Unit.Centimetre).Table(table =>
                    {
                        if (data is List<BankScheduleSimpleViewModel> bankSimple)
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1.5f);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Emp No.").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Employee Name").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Bank Name").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Account Number").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Net Pay (₦)").Bold().AlignRight();
                            });

                            decimal totalNet = 0;
                            foreach (var item in bankSimple)
                            {
                                table.Cell().Border(0.5f).Padding(5).Text(item.EmpNumber);
                                table.Cell().Border(0.5f).Padding(5).Text(item.EmployeeName);
                                table.Cell().Border(0.5f).Padding(5).Text(item.BankName);
                                table.Cell().Border(0.5f).Padding(5).Text(item.AccountNumber);
                                table.Cell().Border(0.5f).Padding(5).Text(item.NetPay.ToString("N2")).AlignRight();
                                totalNet += item.NetPay;
                            }

                            table.Cell().ColumnSpan(4).Border(0.5f).Padding(5).Text("TOTAL:").Bold().AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(totalNet.ToString("N2")).Bold().AlignRight();
                        }
                        else if (data is List<BankScheduleDetailedViewModel> bankDetailed)
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(1.5f);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Emp No.").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Employee Name").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Bank Name").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Account Number").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Gross Pay (₦)").Bold().AlignRight();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Deductions (₦)").Bold().AlignRight();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Net Pay (₦)").Bold().AlignRight();
                            });

                            decimal totalGross = 0, totalDeductions = 0, totalNet = 0;
                            foreach (var item in bankDetailed)
                            {
                                table.Cell().Border(0.5f).Padding(5).Text(item.EmpNumber);
                                table.Cell().Border(0.5f).Padding(5).Text(item.EmployeeName);
                                table.Cell().Border(0.5f).Padding(5).Text(item.BankName);
                                table.Cell().Border(0.5f).Padding(5).Text(item.AccountNumber);
                                table.Cell().Border(0.5f).Padding(5).Text(item.GrossPay.ToString("N2")).AlignRight();
                                table.Cell().Border(0.5f).Padding(5).Text(item.Deductions.ToString("N2")).AlignRight();
                                table.Cell().Border(0.5f).Padding(5).Text(item.NetPay.ToString("N2")).AlignRight();

                                totalGross += item.GrossPay;
                                totalDeductions += item.Deductions;
                                totalNet += item.NetPay;
                            }

                            table.Cell().ColumnSpan(4).Border(0.5f).Padding(5).Text("TOTAL:").Bold().AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(totalGross.ToString("N2")).Bold().AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(totalDeductions.ToString("N2")).Bold().AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(totalNet.ToString("N2")).Bold().AlignRight();
                        }
                        else if (data is List<CashScheduleSimpleViewModel> cashSimple)
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1.5f);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Emp No.").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Employee Name").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Net Pay (₦)").Bold().AlignRight();
                            });

                            decimal totalNet = 0;
                            foreach (var item in cashSimple)
                            {
                                table.Cell().Border(0.5f).Padding(5).Text(item.EmpNumber);
                                table.Cell().Border(0.5f).Padding(5).Text(item.EmployeeName);
                                table.Cell().Border(0.5f).Padding(5).Text(item.NetPay.ToString("N2")).AlignRight();
                                totalNet += item.NetPay;
                            }

                            table.Cell().ColumnSpan(2).Border(0.5f).Padding(5).Text("TOTAL:").Bold().AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(totalNet.ToString("N2")).Bold().AlignRight();
                        }
                        else if (data is List<CashScheduleDetailedViewModel> cashDetailed)
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(1.5f);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Emp No.").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Employee Name").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Gross Pay (₦)").Bold().AlignRight();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Deductions (₦)").Bold().AlignRight();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Net Pay (₦)").Bold().AlignRight();
                            });

                            decimal totalGross = 0, totalDeductions = 0, totalNet = 0;
                            foreach (var item in cashDetailed)
                            {
                                table.Cell().Border(0.5f).Padding(5).Text(item.EmpNumber);
                                table.Cell().Border(0.5f).Padding(5).Text(item.EmployeeName);
                                table.Cell().Border(0.5f).Padding(5).Text(item.GrossPay.ToString("N2")).AlignRight();
                                table.Cell().Border(0.5f).Padding(5).Text(item.Deductions.ToString("N2")).AlignRight();
                                table.Cell().Border(0.5f).Padding(5).Text(item.NetPay.ToString("N2")).AlignRight();

                                totalGross += item.GrossPay;
                                totalDeductions += item.Deductions;
                                totalNet += item.NetPay;
                            }

                            table.Cell().ColumnSpan(2).Border(0.5f).Padding(5).Text("TOTAL:").Bold().AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(totalGross.ToString("N2")).Bold().AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(totalDeductions.ToString("N2")).Bold().AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(totalNet.ToString("N2")).Bold().AlignRight();
                        }
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Generated on: ").FontSize(8);
                        t.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm")).FontSize(8);
                        t.Span(" | Page ").FontSize(8);
                        t.CurrentPageNumber().FontSize(8);
                        t.Span(" of ").FontSize(8);
                        t.TotalPages().FontSize(8);
                    });
                });
            }).GeneratePdf();
        }

        public async Task<byte[]> ExportPaymentScheduleToExcelAsync(string paymentMode, string viewType, DateTime month, int campusId = 0)
        {
            try
            {
                using var workbook = new XLWorkbook();

                if (paymentMode == "Bank" && viewType == "Simple")
                {
                    var data = await GetBankScheduleSimpleAsync(month, campusId);
                    GeneratePaymentScheduleExcel(data, month, campusId, workbook, paymentMode, viewType);
                }
                else if (paymentMode == "Bank" && viewType == "Detailed")
                {
                    var data = await GetBankScheduleDetailedAsync(month, campusId);
                    GeneratePaymentScheduleExcel(data, month, campusId, workbook, paymentMode, viewType);
                }
                else if (paymentMode == "Cash" && viewType == "Simple")
                {
                    var data = await GetCashScheduleSimpleAsync(month, campusId);
                    GeneratePaymentScheduleExcel(data, month, campusId, workbook, paymentMode, viewType);
                }
                else if (paymentMode == "Cash" && viewType == "Detailed")
                {
                    var data = await GetCashScheduleDetailedAsync(month, campusId);
                    GeneratePaymentScheduleExcel(data, month, campusId, workbook, paymentMode, viewType);
                }

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ExportPaymentScheduleToExcelAsync");
                throw;
            }
        }

        private void GeneratePaymentScheduleExcel(object data, DateTime month, int campusId, XLWorkbook workbook, string paymentMode, string viewType)
        {
            var campusName = GetCampusName(campusId);
            var sheetName = $"{paymentMode} {viewType}";
            var worksheet = workbook.Worksheets.Add(sheetName);

            int currentRow = 1;

            // Title
            worksheet.Cell(currentRow, 1).Value = "ISOLOG GROUP OF SCHOOLS";
            worksheet.Range(currentRow, 1, currentRow, 5).Merge().Style
                .Font.SetBold()
                .Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = $"{paymentMode.ToUpper()} PAYMENT SCHEDULE - {viewType.ToUpper()} VIEW";
            worksheet.Range(currentRow, 1, currentRow, 5).Merge().Style
                .Font.SetBold()
                .Font.SetFontSize(12)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = $"{campusName} - {month:MMMM yyyy}";
            worksheet.Range(currentRow, 1, currentRow, 5).Merge().Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            currentRow += 2;

            if (data is List<BankScheduleSimpleViewModel> bankSimple)
            {
                // Headers
                worksheet.Cell(currentRow, 1).Value = "Emp No.";
                worksheet.Cell(currentRow, 2).Value = "Employee Name";
                worksheet.Cell(currentRow, 3).Value = "Bank Name";
                worksheet.Cell(currentRow, 4).Value = "Account Number";
                worksheet.Cell(currentRow, 5).Value = "Net Pay (₦)";
                worksheet.Range(currentRow, 1, currentRow, 5).Style.Font.SetBold();
                worksheet.Range(currentRow, 1, currentRow, 5).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                currentRow++;

                // Data
                decimal totalNet = 0;
                foreach (var item in bankSimple)
                {
                    worksheet.Cell(currentRow, 1).Value = item.EmpNumber;
                    worksheet.Cell(currentRow, 2).Value = item.EmployeeName;
                    worksheet.Cell(currentRow, 3).Value = item.BankName;
                    worksheet.Cell(currentRow, 4).Value = item.AccountNumber;
                    worksheet.Cell(currentRow, 5).Value = item.NetPay;
                    worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    totalNet += item.NetPay;
                    currentRow++;
                }

                // Total
                worksheet.Cell(currentRow, 4).Value = "TOTAL:";
                worksheet.Cell(currentRow, 4).Style.Font.SetBold();
                worksheet.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Cell(currentRow, 5).Value = totalNet;
                worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(currentRow, 5).Style.Font.SetBold();
                worksheet.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            }
            else if (data is List<BankScheduleDetailedViewModel> bankDetailed)
            {
                // Headers
                worksheet.Cell(currentRow, 1).Value = "Emp No.";
                worksheet.Cell(currentRow, 2).Value = "Employee Name";
                worksheet.Cell(currentRow, 3).Value = "Bank Name";
                worksheet.Cell(currentRow, 4).Value = "Account Number";
                worksheet.Cell(currentRow, 5).Value = "Gross Pay (₦)";
                worksheet.Cell(currentRow, 6).Value = "Deductions (₦)";
                worksheet.Cell(currentRow, 7).Value = "Net Pay (₦)";
                worksheet.Range(currentRow, 1, currentRow, 7).Style.Font.SetBold();
                worksheet.Range(currentRow, 1, currentRow, 7).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                currentRow++;

                // Data
                decimal totalGross = 0, totalDeductions = 0, totalNet = 0;
                foreach (var item in bankDetailed)
                {
                    worksheet.Cell(currentRow, 1).Value = item.EmpNumber;
                    worksheet.Cell(currentRow, 2).Value = item.EmployeeName;
                    worksheet.Cell(currentRow, 3).Value = item.BankName;
                    worksheet.Cell(currentRow, 4).Value = item.AccountNumber;
                    worksheet.Cell(currentRow, 5).Value = item.GrossPay;
                    worksheet.Cell(currentRow, 6).Value = item.Deductions;
                    worksheet.Cell(currentRow, 7).Value = item.NetPay;

                    worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(currentRow, 6).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(currentRow, 7).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    worksheet.Cell(currentRow, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    worksheet.Cell(currentRow, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                    totalGross += item.GrossPay;
                    totalDeductions += item.Deductions;
                    totalNet += item.NetPay;
                    currentRow++;
                }

                // Total
                worksheet.Cell(currentRow, 4).Value = "TOTAL:";
                worksheet.Cell(currentRow, 4).Style.Font.SetBold();
                worksheet.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Cell(currentRow, 5).Value = totalGross;
                worksheet.Cell(currentRow, 6).Value = totalDeductions;
                worksheet.Cell(currentRow, 7).Value = totalNet;

                worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(currentRow, 6).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(currentRow, 7).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(currentRow, 5).Style.Font.SetBold();
                worksheet.Cell(currentRow, 6).Style.Font.SetBold();
                worksheet.Cell(currentRow, 7).Style.Font.SetBold();
                worksheet.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Cell(currentRow, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Cell(currentRow, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            }
            else if (data is List<CashScheduleSimpleViewModel> cashSimple)
            {
                // Headers
                worksheet.Cell(currentRow, 1).Value = "Emp No.";
                worksheet.Cell(currentRow, 2).Value = "Employee Name";
                worksheet.Cell(currentRow, 3).Value = "Net Pay (₦)";
                worksheet.Range(currentRow, 1, currentRow, 3).Style.Font.SetBold();
                worksheet.Range(currentRow, 1, currentRow, 3).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                currentRow++;

                // Data
                decimal totalNet = 0;
                foreach (var item in cashSimple)
                {
                    worksheet.Cell(currentRow, 1).Value = item.EmpNumber;
                    worksheet.Cell(currentRow, 2).Value = item.EmployeeName;
                    worksheet.Cell(currentRow, 3).Value = item.NetPay;
                    worksheet.Cell(currentRow, 3).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    totalNet += item.NetPay;
                    currentRow++;
                }

                // Total
                worksheet.Cell(currentRow, 2).Value = "TOTAL:";
                worksheet.Cell(currentRow, 2).Style.Font.SetBold();
                worksheet.Cell(currentRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Cell(currentRow, 3).Value = totalNet;
                worksheet.Cell(currentRow, 3).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(currentRow, 3).Style.Font.SetBold();
                worksheet.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            }
            else if (data is List<CashScheduleDetailedViewModel> cashDetailed)
            {
                // Headers
                worksheet.Cell(currentRow, 1).Value = "Emp No.";
                worksheet.Cell(currentRow, 2).Value = "Employee Name";
                worksheet.Cell(currentRow, 3).Value = "Gross Pay (₦)";
                worksheet.Cell(currentRow, 4).Value = "Deductions (₦)";
                worksheet.Cell(currentRow, 5).Value = "Net Pay (₦)";
                worksheet.Range(currentRow, 1, currentRow, 5).Style.Font.SetBold();
                worksheet.Range(currentRow, 1, currentRow, 5).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                currentRow++;

                // Data
                decimal totalGross = 0, totalDeductions = 0, totalNet = 0;
                foreach (var item in cashDetailed)
                {
                    worksheet.Cell(currentRow, 1).Value = item.EmpNumber;
                    worksheet.Cell(currentRow, 2).Value = item.EmployeeName;
                    worksheet.Cell(currentRow, 3).Value = item.GrossPay;
                    worksheet.Cell(currentRow, 4).Value = item.Deductions;
                    worksheet.Cell(currentRow, 5).Value = item.NetPay;

                    worksheet.Cell(currentRow, 3).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(currentRow, 4).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0.00";
                    worksheet.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    worksheet.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    worksheet.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                    totalGross += item.GrossPay;
                    totalDeductions += item.Deductions;
                    totalNet += item.NetPay;
                    currentRow++;
                }

                // Total
                worksheet.Cell(currentRow, 2).Value = "TOTAL:";
                worksheet.Cell(currentRow, 2).Style.Font.SetBold();
                worksheet.Cell(currentRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Cell(currentRow, 3).Value = totalGross;
                worksheet.Cell(currentRow, 4).Value = totalDeductions;
                worksheet.Cell(currentRow, 5).Value = totalNet;

                worksheet.Cell(currentRow, 3).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(currentRow, 4).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(currentRow, 3).Style.Font.SetBold();
                worksheet.Cell(currentRow, 4).Style.Font.SetBold();
                worksheet.Cell(currentRow, 5).Style.Font.SetBold();
                worksheet.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            }

            worksheet.Columns().AdjustToContents();
        }

        private string GetCampusName(int campusId)
        {
            if (campusId == 0) return "ALL CAMPUSES";

            var campus = _Db.Campuses.FirstOrDefault(c => c.Id == campusId);
            return campus?.Name?.ToUpper() ?? "SELECTED CAMPUS";
        }



        public async Task<List<IncomeExpenditureAnalysisViewModel>> GetIncomeExpenditureAnalysisAsync(int campusId, DateTime start, DateTime end)
        {
            var query = await _Db.Financials
                .Where(f => f.CampusId == campusId && f.DateofTranscationn >= start && f.DateofTranscationn <= end)
                .Include(f => f.Campus)
                .ToListAsync();

            return query.Select(f => new IncomeExpenditureAnalysisViewModel
            {
                CampusId = f.CampusId,
                CampusName = f.Campus.Name,
                Narration = f.Naration,
                Type = f.Type,
                Amount = f.Amount,
                DateofTransaction = f.DateofTranscationn
            }).ToList();
        }
        public Task<byte[]> ExportIncomeExpenditureAnalysisToPdfAsync(List<IncomeExpenditureAnalysisViewModel> data, DateTime start, DateTime end)
        {
            var campusName = data.FirstOrDefault()?.CampusName ?? "Unknown";
            var title = $"ISOLOG GROUP OF SCHOOLS\n{campusName}\nINCOME AND EXPENDITURE DETAILED ANALYSIS REPORT\nFrom {start:dd MMMM yyyy} to {end:dd MMMM yyyy}";

            var incomeList = data.Where(x => x.Type == "Income").OrderBy(x => x.DateofTransaction).ToList();
            var expenseList = data.Where(x => x.Type == "Expenditure").OrderBy(x => x.DateofTransaction).ToList();

            var totalIncome = incomeList.Sum(i => i.Amount);
            var totalExpenditure = expenseList.Sum(e => e.Amount);
            var surplus = totalIncome - totalExpenditure;

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text(title)
                        .FontSize(14)
                        .Bold()
                        .AlignCenter();

                    page.Content().Column(col =>
                    {
                        // INCOME SECTION (Header Row)
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(130); // Date
                                columns.RelativeColumn();    // Description
                                columns.ConstantColumn(100); // Amount
                            });

                            // Inline header: Date of Transaction | INCOME | ₦
                            table.Cell().Text("Date of Transaction").Bold();
                            table.Cell().Text("INCOME").Bold();
                            table.Cell().AlignRight().Text("₦").Bold();

                            foreach (var item in incomeList)
                            {
                                table.Cell().Text(item.DateofTransaction.ToString("dd/MM/yyyy"));
                                table.Cell().Text(item.Narration);
                                table.Cell().AlignRight().Text(item.Amount.ToString("N2"));
                            }

                            // Total Income Row
                            table.Cell().Text("");
                            table.Cell().Element(cell => cell.BorderTop(1).PaddingTop(2).Text("Total Income").Bold());
                            table.Cell().Element(cell => cell.BorderTop(1).PaddingTop(2).AlignRight().Text(totalIncome.ToString("N2")).Bold());
                        });

                        // Spacer
                        col.Item().PaddingVertical(10).Text("");

                        // EXPENDITURE SECTION (Header Row)
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(130); // Date
                                columns.RelativeColumn();    // Description
                                columns.ConstantColumn(100); // Amount
                            });

                            // Inline header: Date of Transaction | EXPENDITURE | ₦
                            table.Cell().Text("Date of Transaction").Bold();
                            table.Cell().Text("EXPENDITURE").Bold();
                            table.Cell().AlignRight().Text("₦").Bold();

                            foreach (var item in expenseList)
                            {
                                table.Cell().Text(item.DateofTransaction.ToString("dd/MM/yyyy"));
                                table.Cell().Text(item.Narration);
                                table.Cell().AlignRight().Text(item.Amount.ToString("N2"));
                            }

                            // Total Expenditure Row
                            table.Cell().Text("");
                            table.Cell().Element(cell => cell.BorderTop(1).PaddingTop(2).Text("Total Expenditure").Bold());
                            table.Cell().Element(cell => cell.BorderTop(1).PaddingTop(2).AlignRight().Text(totalExpenditure.ToString("N2")).Bold());
                        });

                        // Surplus / Deficit Row
                        col.Item().AlignRight().PaddingTop(10).Row(row =>
                        {
                            row.RelativeColumn().Text("Surplus / Deficit").Bold();
                            row.ConstantColumn(100).Text(surplus.ToString("N2")).Bold().AlignRight();
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });

            using var ms = new MemoryStream();
            doc.GeneratePdf(ms);
            return Task.FromResult(ms.ToArray());
        }



        public Task<byte[]> ExportIncomeExpenditureAnalysisToExcelAsync(List<IncomeExpenditureAnalysisViewModel> data, DateTime start, DateTime end)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("IncomeExpenditure");

            int row = 1;

            var campusName = data.FirstOrDefault()?.CampusName ?? "Unknown";
            var title = $"ISOLOG GROUP OF SCHOOLS - {campusName}\nINCOME AND EXPENDITURE DETAILED ANALYSIS REPORT\nFrom {start:dd MMMM yyyy} to {end:dd MMMM yyyy}";

            worksheet.Cell(row, 1).Value = title;
            worksheet.Range(row, 1, row + 2, 3).Merge().Style
                .Font.SetBold().Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            row += 4;

            // Income Section
            worksheet.Cell(row, 1).Value = "Date of Transaction";
            worksheet.Cell(row, 2).Value = "INCOME";
            worksheet.Cell(row, 3).Value = "₦";
            worksheet.Range(row, 1, row, 3).Style.Font.SetBold();
            row++;

            var incomeList = data.Where(x => x.Type == "Income").OrderBy(x => x.DateofTransaction).ToList();
            int incomeStartRow = row;

            foreach (var item in incomeList)
            {
                worksheet.Cell(row, 1).Value = item.DateofTransaction.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 2).Value = item.Narration;
                worksheet.Cell(row, 3).Value = item.Amount;
                worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
                row++;
            }

            worksheet.Cell(row, 2).Value = "Total Income";
            worksheet.Cell(row, 3).FormulaA1 = $"=SUM(C{incomeStartRow}:C{row - 1})";
            worksheet.Range(row, 2, row, 3).Style.Font.SetBold();
            row += 2;

            // Expenditure Section
            worksheet.Cell(row, 1).Value = "Date of Transaction";
            worksheet.Cell(row, 2).Value = "EXPENDITURE";
            worksheet.Cell(row, 3).Value = "₦";
            worksheet.Range(row, 1, row, 3).Style.Font.SetBold();
            row++;

            var expenseList = data.Where(x => x.Type == "Expenditure").OrderBy(x => x.DateofTransaction).ToList();
            int expStartRow = row;

            foreach (var item in expenseList)
            {
                worksheet.Cell(row, 1).Value = item.DateofTransaction.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 2).Value = item.Narration;
                worksheet.Cell(row, 3).Value = item.Amount;
                worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
                row++;
            }

            worksheet.Cell(row, 2).Value = "Total Expenditure";
            worksheet.Cell(row, 3).FormulaA1 = $"=SUM(C{expStartRow}:C{row - 1})";
            worksheet.Range(row, 2, row, 3).Style.Font.SetBold();
            row += 2;

            // Surplus / Deficit
            worksheet.Cell(row, 2).Value = "Surplus / Deficit";
            worksheet.Cell(row, 3).FormulaA1 = $"=C{incomeStartRow + incomeList.Count}-C{expStartRow + expenseList.Count}";
            worksheet.Range(row, 2, row, 3).Style.Font.SetBold();

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }



        public async Task<List<TaxDeductionViewModel>> GetTaxDeductionsAsync(DateTime from, DateTime to, int campusId1, int campusId2)
        {
            return await _Db.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.Campus)
                .Where(p =>
                    p.Month >= from && p.Month <= to &&
                    (p.CampusId == campusId1 || p.CampusId == campusId2))
                .Select(p => new TaxDeductionViewModel
                {
                    EmployeeName = p.Employee.Name,
                    TaxAmount = p.Tax
                })
                .OrderBy(p => p.EmployeeName)
            .ToListAsync();
        }

        public async Task<byte[]> ExportIncomeDetailsToPdfAsync(List<FinancialIncomeDetailViewModel> data, DateTime from, DateTime to)
        {
            return await _pdfExportService.ExportFinancialIncomeToPdf(data, from, to);
        }

        public async Task<byte[]> ExportExpenditureDetailToPdfAsync(List<FinancialExpenditureDetailViewModel> data, DateTime from, DateTime to)
        {
            return await _pdfExportService.ExportFinancialExpenditureToPdf(data, from, to);
        }



        public async Task<byte[]> GenerateTaxDeductionPdfAsync(DateTime from, DateTime to, int campusId1, int campusId2)
        {
            var data = await GetTaxDeductionsAsync(from, to, campusId1, campusId2);
            return _pdfExportService.ExportTaxDeductionsToPdf(data, from, to);
        }

        public async Task<List<PayrollSummaryViewModel>> GetPayrollSummaryAsync(DateTime month, int campusId = 0)
        {
            var query = _Db.Payrolls
                .Include(p => p.Campus)
                .Where(p => p.Month.Month == month.Month && p.Month.Year == month.Year);

            if (campusId > 0)
            {
                query = query.Where(p => p.CampusId == campusId);
            }

            var data = await query
                .Select(p => new
                {
                    p.CampusId,
                    CampusName = p.Campus.Name,
                    p.GrossPay,
                    p.NetPay,
                    p.Deductions
                })
                .ToListAsync();

            return data
                .GroupBy(p => new { p.CampusId, p.CampusName })
                .Select(g => new PayrollSummaryViewModel
                {
                    CampusName = g.Key.CampusName,
                    TotalGrossPay = g.Sum(p => p.GrossPay),
                    TotalDeduction = g.Sum(p => p.Deductions),
                    TotalNetPay = g.Sum(p => p.NetPay)
                })
                .OrderBy(p => p.CampusName)
                .ToList();
        }


        public async Task<byte[]> GeneratePayrollSummaryPdfAsync(DateTime month, int campusId = 0)
        {
            var payrolls = await GetPayrollSummaryAsync(month, campusId);
            return ExportPayrollSummaryToPdf(payrolls, month);
        }

        private byte[] ExportPayrollSummaryToPdf(List<PayrollSummaryViewModel> payrolls, DateTime month)
        {
            var totalGross = payrolls.Sum(x => x.TotalGrossPay);
            var totalDeduction = payrolls.Sum(x => x.TotalDeduction);
            var totalNet = payrolls.Sum(x => x.TotalNetPay);

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Text($"ISOLOG GROUP OF SCHOOLS\nPayroll Summary Report - {month:MMMM yyyy}")
                        .FontSize(14).Bold().AlignCenter();

                    page.Content().PaddingTop(1, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();   // Campus
                            columns.ConstantColumn(100); // Gross
                            columns.ConstantColumn(100); // Deductions
                            columns.ConstantColumn(100); // Net
                        });

                        // Header
                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Campus Name").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Gross Pay").Bold().AlignRight();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Deductions").Bold().AlignRight();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Net Pay").Bold().AlignRight();
                        });

                        // Body
                        foreach (var item in payrolls)
                        {
                            table.Cell().Border(0.5f).Padding(5).Text(item.CampusName);
                            table.Cell().Border(0.5f).Padding(5).Text(item.TotalGrossPay.ToString("C")).AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(item.TotalDeduction.ToString("C")).AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(item.TotalNetPay.ToString("C")).AlignRight();
                        }

                        // Footer Row (Totals)
                        table.Cell().BorderTop(1).Padding(5).Text("TOTAL").Bold();
                        table.Cell().BorderTop(1).Padding(5).Text(totalGross.ToString("C")).AlignRight().Bold();
                        table.Cell().BorderTop(1).Padding(5).Text(totalDeduction.ToString("C")).AlignRight().Bold();
                        table.Cell().BorderTop(1).Padding(5).Text(totalNet.ToString("C")).AlignRight().Bold();
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Page ");
                        t.CurrentPageNumber();
                        t.Span(" of ");
                        t.TotalPages();
                    });
                });
            }).GeneratePdf();
        }

        public async Task<byte[]> ExportPayrollSummaryToExcelAsync(DateTime month, int campusId = 0)
        {
            var payrolls = await GetPayrollSummaryAsync(month, campusId);

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Payroll Summary");

            int row = 1;

            // Title
            worksheet.Cell(row, 1).Value = $"ISOLOG GROUP OF SCHOOLS - Payroll Summary Report";
            worksheet.Range(row, 1, row, 4).Merge().Style
                .Font.SetBold()
                .Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            row++;

            worksheet.Cell(row, 1).Value = $"Month: {month:MMMM yyyy}";
            worksheet.Range(row, 1, row, 4).Merge().Style
                .Font.SetItalic()
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            row += 2;

            // Header
            worksheet.Cell(row, 1).Value = "Campus";
            worksheet.Cell(row, 2).Value = "Gross Pay";
            worksheet.Cell(row, 3).Value = "Deductions";
            worksheet.Cell(row, 4).Value = "Net Pay";
            worksheet.Range(row, 1, row, 4).Style
                .Font.SetBold()
                .Fill.SetBackgroundColor(XLColor.LightGray);
            row++;

            // Data Rows
            foreach (var p in payrolls)
            {
                worksheet.Cell(row, 1).Value = p.CampusName;
                worksheet.Cell(row, 2).Value = p.TotalGrossPay;
                worksheet.Cell(row, 3).Value = p.TotalDeduction;
                worksheet.Cell(row, 4).Value = p.TotalNetPay;

                worksheet.Cell(row, 2).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00";

                row++;
            }

            // Footer Totals
            worksheet.Cell(row, 1).Value = "TOTAL";
            worksheet.Cell(row, 2).FormulaA1 = $"=SUM(B4:B{row - 1})";
            worksheet.Cell(row, 3).FormulaA1 = $"=SUM(C4:C{row - 1})";
            worksheet.Cell(row, 4).FormulaA1 = $"=SUM(D4:D{row - 1})";
            worksheet.Range(row, 1, row, 4).Style.Font.SetBold();
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }


        public async Task<List<AccountHead>> GetAllAccountsAsync()
        {
            return await _Db.AccountHeads.ToListAsync();
        }
        public async Task<LedgerReportViewModel> GetLedgerAsync(int accountHeadId, DateTime start, DateTime end)
        {
            var account = await _Db.AccountHeads.FindAsync(accountHeadId)
                ?? throw new Exception("Account not found");

            var transactions = await _Db.Transactions
    .Include(t => t.JournalEntry)
    .Where(t => t.AccountHeadId == accountHeadId
                && t.JournalEntry.Date >= start
                && t.JournalEntry.Date <= end)
    .OrderBy(t => t.JournalEntry.Date)
    .ToListAsync();

            var entries = transactions.Select(tx => new LedgerEntryViewModel
            {
                Date = tx.JournalEntry.Date,
                JournalDescription = tx.JournalEntry.Description,
                Debit = tx.Debit,
                Credit = tx.Credit
            }).ToList();

            return new LedgerReportViewModel
            {
                AccountName = account.Name,
                AccountType = account.Type,
                Entries = entries
            };
        }


        public async Task<List<CombinedPayrollViewModel>> GetCombinedPayrollAsync(DateTime from, DateTime to)
        {
            var data = await _Db.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.Campus)
                .Where(p => p.Month >= from && p.Month <= to)
                .ToListAsync();

            return data.Select(p => new CombinedPayrollViewModel
            {
                Name = p.Employee.Name,
                CampusName = p.Campus.Name,
                Basic = p.BasicSalary,
                
                Gross = p.GrossPay,
                Deductions = p.Deductions,
                NetPay = p.NetPay
            }).OrderBy(p => p.CampusName).ThenBy(p => p.Name).ToList();
        }

        public async Task<byte[]> GenerateCombinedPayrollPdfAsync(DateTime from, DateTime to)
        {
            var payroll = await GetCombinedPayrollAsync(from, to);
            return ExportCombinedPayrollToPdf(payroll, from, to);
        }

        private byte[] ExportCombinedPayrollToPdf(List<CombinedPayrollViewModel> payroll, DateTime from, DateTime to)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Text($"Combined Payroll Report from {from:dd MMMM yyyy} to {to:dd MMMM yyyy}")
                        .FontSize(14).Bold().AlignCenter();

                    page.Content().PaddingTop(1, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Name").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Campus Name").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Basic").Bold().AlignRight();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Allowance").Bold().AlignRight();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Gross Pay").Bold().AlignRight();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Deductions").Bold().AlignRight();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Net Pay").Bold().AlignRight();
                        });

                        foreach (var item in payroll)
                        {
                            table.Cell().Border(0.5f).Padding(5).Text(item.Name);
                            table.Cell().Border(0.5f).Padding(5).Text(item.CampusName);
                            table.Cell().Border(0.5f).Padding(5).Text(item.Basic.ToString("C")).AlignRight();
                            
                            table.Cell().Border(0.5f).Padding(5).Text(item.Gross.ToString("C")).AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(item.Deductions.ToString("C")).AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(item.NetPay.ToString("C")).AlignRight();
                        }
                    });
                });
            }).GeneratePdf();
        }



        public async Task<List<PayslipViewModel>> GetPayslipsAsync(int month, int year)
        {
            return await GetPayslipsByMonthAsync(new DateTime(year, month, 1), 0);
        }

        public async Task<List<PayslipViewModel>> GetPayslipsByMonthAsync(DateTime month, int campusId)
        {
            var query = _Db.Payrolls
                .Include(p => p.Campus)
                .Include(p => p.Employee)
                .Where(p => p.Month.Year == month.Year && p.Month.Month == month.Month);

            if (campusId > 0)
            {
                query = query.Where(p => p.CampusId == campusId);
            }

            return await query
                .Select(p => new PayslipViewModel
                {
                    CampusName = p.Campus.Name,
                    EmployeeId = p.EmployeeId.ToString(),
                    EmployeeName = p.Employee.Name,
                    Basic = p.BasicSalary,
                    PtaBonus = p.PtaBonus,
                    ChristmasBonus = p.ChristmasBonus,
                    AdditionalPay = p.AdditionalPay,
                    GrossPay = p.GrossPay,
                    Tax = p.Tax,
                    LoanPayment = p.LoanPayment,
                    Cooperative = p.Cooperative,
                    Welfare = p.SocialWelfare,
                    SchoolFee = p.SchoolFee,
                    OtherCharges = p.OtherCharges,
                    Deductions = p.Deductions,
                    NetPay = p.NetPay,
                    MonthYear = p.Month.ToString("MMMM yyyy")
                })
                .OrderBy(p => p.CampusName)
                .ThenBy(p => p.EmployeeName)
                .ToListAsync();
        }

        public async Task<byte[]> GeneratePayslipPdfAsync(DateTime month, int campusId)
        {
            var payslips = await GetPayslipsByMonthAsync(month, campusId);
            return await ExportMonthlyPayslipsToPdf(payslips, month, campusId);
        }

        public async Task<byte[]> ExportMonthlyPayslipsToPdf(List<PayslipViewModel> payslips, DateTime month, int campusId)
        {
            return Document.Create(container =>
            {
                var groupedPayslips = payslips
                    .GroupBy(p => p.CampusName)
                    .OrderBy(g => g.Key)
                    .ToList();

                foreach (var campusGroup in groupedPayslips)
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(1, Unit.Centimetre);
                        page.Header().Text($"{campusGroup.Key} Payslips - {month:MMMM yyyy}").FontSize(12).Bold();
                        page.DefaultTextStyle(x => x.FontSize(8));

                        var payslipChunks = campusGroup.Chunk(6).ToList();

                        foreach (var chunk in payslipChunks)
                        {
                            page.Content().Grid(grid =>
                            {
                                grid.Columns(2);
                                grid.Spacing(5);

                                foreach (var slip in chunk)
                                {
                                    grid.Item().Border(0.5f).Padding(5).Column(col =>
                                    {
                                        col.Item().Text(slip.MonthYear).FontSize(9).Bold();
                                        col.Item().Text($"Name: {slip.EmployeeName}").FontSize(8);
                                        col.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);

                                        col.Item().Table(table =>
                                        {
                                            table.ColumnsDefinition(columns =>
                                            {
                                                columns.ConstantColumn(80);
                                                columns.RelativeColumn();
                                            });

                                            table.Cell().Text("Basic").Bold();
                                            table.Cell().AlignRight().Text(slip.Basic.ToString("N2"));

                                            table.Cell().Text("Christmas Bonus").Bold();
                                            table.Cell().AlignRight().Text(slip.ChristmasBonus.ToString("N2"));

                                            table.Cell().Text("PTA").Bold();
                                            table.Cell().AlignRight().Text(slip.PtaBonus.ToString("N2"));

                                            table.Cell().Text("Additional").Bold();
                                            table.Cell().AlignRight().Text(slip.AdditionalPay.ToString("N2"));

                                            table.Cell().Text("Gross Pay").Bold();
                                            table.Cell().AlignRight().Text(slip.GrossPay.ToString("N2"));
                                        });

                                        col.Item().PaddingVertical(5);

                                        col.Item().Table(table =>
                                        {
                                            table.ColumnsDefinition(columns =>
                                            {
                                                columns.ConstantColumn(80);
                                                columns.RelativeColumn();
                                            });

                                            table.Cell().Text("Tax").Bold();
                                            table.Cell().AlignRight().Text(slip.Tax.ToString("N2"));

                                            table.Cell().Text("Loan").Bold();
                                            table.Cell().AlignRight().Text(slip.LoanPayment.ToString("N2"));

                                            table.Cell().Text("Co-operative").Bold();
                                            table.Cell().AlignRight().Text(slip.Cooperative.ToString("N2"));



                                            table.Cell().Text("Welfare").Bold();
                                            table.Cell().AlignRight().Text(slip.Welfare.ToString("N2"));

                                            table.Cell().Text("School Fee").Bold();
                                            table.Cell().AlignRight().Text(slip.SchoolFee.ToString("N2"));

                                            table.Cell().Text("Other Charges").Bold();
                                            table.Cell().AlignRight().Text(slip.OtherCharges.ToString("N2"));

                                            table.Cell().Text("Total").Bold();
                                            table.Cell().AlignRight().Text(slip.Deductions.ToString("N2"));
                                        });

                                        col.Item().Text($"Net Pay: {slip.NetPay:N2}").FontSize(8).Bold();
                                    });
                                }
                            });

                            if (payslipChunks.IndexOf(chunk) < payslipChunks.Count - 1)
                            {
                                page.Content().PageBreak();
                            }
                        }
                    });
                }
            }).GeneratePdf();
        }




        public async Task<byte[]> ExportMonthlyPayslipsToPdf(List<PayslipViewModel> payslips, DateTime month)
        {
            var document = Document.Create(container =>
            {
                // Group payslips into chunks of 6
                var payslipChunks = payslips.Chunk(6).ToList();

                foreach (var chunk in payslipChunks)
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(1, Unit.Centimetre);
                        page.DefaultTextStyle(x => x.FontSize(8));

                        page.Content().Grid(grid =>
                        {
                            grid.Columns(2);
                            grid.Spacing(5);

                            foreach (var slip in chunk)
                            {
                                grid.Item().Border(0.5f).Padding(5).Column(col =>
                                {
                                    col.Item().Text(slip.MonthYear).FontSize(9).Bold();
                                    col.Item().Text($"Name: {slip.EmployeeName}").FontSize(8);
                                    col.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);

                                    col.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.ConstantColumn(80);
                                            columns.RelativeColumn();
                                        });

                                        table.Cell().Text("Basic").Bold();
                                        table.Cell().AlignRight().Text(slip.Basic.ToString("N2"));

                                        table.Cell().Text("Christmas Bonus").Bold();
                                        table.Cell().AlignRight().Text(slip.ChristmasBonus.ToString("N2"));

                                        table.Cell().Text("PTA").Bold();
                                        table.Cell().AlignRight().Text(slip.PtaBonus.ToString("N2"));

                                        table.Cell().Text("Additional").Bold();
                                        table.Cell().AlignRight().Text(slip.AdditionalPay.ToString("N2"));

                                        table.Cell().Text("Gross Pay").Bold();
                                        table.Cell().AlignRight().Text(slip.GrossPay.ToString("N2"));
                                    });

                                    col.Item().PaddingVertical(5);

                                    col.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.ConstantColumn(80);
                                            columns.RelativeColumn();
                                        });

                                        table.Cell().Text("Tax").Bold();
                                        table.Cell().AlignRight().Text(slip.Tax.ToString("N2"));

                                        table.Cell().Text("Loan").Bold();
                                        table.Cell().AlignRight().Text(slip.LoanPayment.ToString("N2"));

                                        table.Cell().Text("Co-operative").Bold();
                                        table.Cell().AlignRight().Text(slip.Cooperative.ToString("N2"));

                                        table.Cell().Text("NHIS").Bold();
                                        table.Cell().AlignRight().Text(slip.NHIS.ToString("N2"));

                                        table.Cell().Text("Welfare").Bold();
                                        table.Cell().AlignRight().Text(slip.Welfare.ToString("N2"));

                                        table.Cell().Text("School Fee").Bold();
                                        table.Cell().AlignRight().Text(slip.SchoolFee.ToString("N2"));

                                        table.Cell().Text("Other Charges").Bold();
                                        table.Cell().AlignRight().Text(slip.OtherCharges.ToString("N2"));

                                        table.Cell().Text("Total").Bold();
                                        table.Cell().AlignRight().Text(slip.Deductions.ToString("N2"));
                                    });

                                    col.Item().Text($"Net Pay: {slip.NetPay:N2}").FontSize(8).Bold();
                                });
                            }

                            // Fill remaining grid slots with empty containers if less than 6 payslips
                            for (int i = chunk.Length; i < 6; i++)
                            {
                                grid.Item().Border(0.5f).Padding(5).Text("");
                            }
                        });
                    });
                }
            });

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            var pdfBytes = stream.ToArray();

            try
            {
                var fileName = $"Payslips_{month:yyyyMM}.pdf";
                var outputDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Payslips");
                if (!Directory.Exists(outputDirectory))
                {
                    Directory.CreateDirectory(outputDirectory);
                }
                var filePath = Path.Combine(outputDirectory, fileName);
                await File.WriteAllBytesAsync(filePath, pdfBytes);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Failed to save PDF: {ex.Message}");
            }

            return await Task.FromResult(pdfBytes);
        }

        public async Task<List<LoanReportViewModel>> GetLoanReportsAsync(int month, int year, int campusId = 0)
        {
            try
            {
                var startOfMonth = new DateTime(year, month, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddTicks(-1);

                var query = _Db.LoanRecords
                    .Include(lr => lr.Employee)
                    .Include(lr => lr.LoanPayments)
                    .Include(lr => lr.Campus)
                    .Where(lr => lr.StartDate <= endOfMonth && lr.StartDate.AddMonths(lr.NumberOfMonths) >= startOfMonth);

                if (campusId > 0)
                {
                    query = query.Where(lr => lr.CampusId == campusId);
                }

                var loanRecords = await query.ToListAsync();
                _logger.LogInformation($"Fetched {loanRecords.Count} loan records for {startOfMonth:MMMM yyyy}, CampusId: {campusId}");

                var loanReports = loanRecords.Select(lr =>
                {
                    decimal amountPaid = lr.LoanPayments
                        .Where(lp => lp.PaymentDate <= endOfMonth)
                        .Sum(lp => lp.Amount);
                    return new LoanReportViewModel
                    {
                        EmployeeName = lr.Employee?.Name ?? "Unknown",
                        LoanType = lr.LoanType ?? "Loan",
                        TotalAmount = lr.LoanAmount,
                        MonthlyPayment = lr.MonthlyPayment,
                        AmountPaid = amountPaid,
                        // Balance = lr.LoanAmount - amountPaid
                    };
                }).OrderBy(lr => lr.EmployeeName).ToList();

                return loanReports;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching loan reports for {month}/{year}, CampusId: {campusId}");
                throw;
            }
        }

        public async Task<byte[]> GenerateLoanPdfAsync(int month, int year, int campusId = 0)
        {
            var loans = await GetLoanReportsAsync(month, year, campusId);
            return ExportLoanReportsToPdf(loans, month, year);
        }

        private byte[] ExportLoanReportsToPdf(List<LoanReportViewModel> loans, int month, int year)
        {
            var monthDate = new DateTime(year, month, 1);
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Text($"Employee Loan Report - {monthDate:MMMM yyyy}")
                        .FontSize(14).Bold().AlignCenter();

                    page.Content().PaddingTop(1, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Employee Name").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Loan Type").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Total Amount").Bold().AlignRight();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Monthly Payment").Bold().AlignRight();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Amount Paid").Bold().AlignRight();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Balance").Bold().AlignRight();
                        });

                        foreach (var loan in loans)
                        {
                            table.Cell().Border(0.5f).Padding(5).Text(loan.EmployeeName);
                            table.Cell().Border(0.5f).Padding(5).Text(loan.LoanType);
                            table.Cell().Border(0.5f).Padding(5).Text(loan.TotalAmount.ToString("C")).AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(loan.MonthlyPayment.ToString("C")).AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(loan.AmountPaid.ToString("C")).AlignRight();
                            table.Cell().Border(0.5f).Padding(5).Text(loan.Balance.ToString("C")).AlignRight();
                        }
                    });
                });
            }).GeneratePdf();
        }



        public async Task<List<Payroll>> GetPayrollSummaryAsync(int month, int year) =>
            await _Db.Payrolls
                .Where(p => p.Month.Month == month && p.Month.Year == year)
                .ToListAsync();




        // Bank and Cash Schedules
    //    public async Task<List<BankScheduleSimpleViewModel>> GetBankScheduleSimpleAsync(DateTime period, int campusId)
    //    {
    //        var query = _Db.Payrolls
    //    .Include(p => p.Employee)
    //    .Where(p =>
    //        p.Month.Year == period.Year &&
    //        p.Month.Month == period.Month &&
    //        p.Employee.IsActive &&
    //        p.Employee.ModeOfPay == "Bank");

    //        if (campusId > 0)
    //            query = query.Where(p => p.CampusId == campusId);

    //        return await query.Select(p => new BankScheduleSimpleViewModel
    //        {
    //            EmpNumber = p.Employee.EmpNumber,
    //            EmployeeName = p.Employee.Name,
    //            AccountNumber = p.Employee.AccountNumber,
    //            BankName = p.Employee.BankName,
    //            NetPay = p.NetPay,
    //            Date = period
    //        }).ToListAsync();
    //    }




    //    public async Task<List<BankScheduleDetailedViewModel>> GetBankScheduleDetailedAsync(DateTime period, int campusId)
    //    {
    //        var query = _Db.Payrolls
    //   .Include(p => p.Employee)
    //   .Where(p =>
    //       p.Month.Year == period.Year &&
    //       p.Month.Month == period.Month &&
    //       p.Employee.IsActive &&
    //       p.Employee.ModeOfPay == "Bank");

    //        if (campusId > 0)
    //            query = query.Where(p => p.CampusId == campusId);

    //        return await query.Select(p => new BankScheduleDetailedViewModel
    //        {
    //            EmpNumber = p.Employee.EmpNumber,
    //            EmployeeName = p.Employee.Name,
    //            AccountNumber = p.Employee.AccountNumber,
    //            BankName = p.Employee.BankName,
    //            GrossPay = p.GrossPay,
    //            Deductions = p.Deductions,
    //            NetPay = p.NetPay,
    //            Date = period
    //        }).ToListAsync();
    //    }


    //    public async Task<List<CashScheduleSimpleViewModel>> GetCashScheduleSimpleAsync(DateTime period, int campusId)
    //    {
    //        var query = _Db.Payrolls
    //   .Include(p => p.Employee)
    //   .Where(p =>
    //       p.Month.Year == period.Year &&
    //       p.Month.Month == period.Month &&
    //       p.Employee.IsActive &&
    //       p.Employee.ModeOfPay == "Cash");

    //        if (campusId > 0)
    //            query = query.Where(p => p.CampusId == campusId);

    //        return await query.Select(p => new CashScheduleSimpleViewModel
    //        {
    //            EmpNumber = p.Employee.EmpNumber,
    //            EmployeeName = p.Employee.Name,
    //            NetPay = p.NetPay,
    //            Date = period
    //        }).ToListAsync();
    //    }



    //    public async Task<List<CashScheduleDetailedViewModel>> GetCashScheduleDetailedAsync(DateTime period, int campusId)
    //    {
    //        var query = _Db.Payrolls
    //   .Include(p => p.Employee)
    //   .Where(p =>
    //       p.Month.Year == period.Year &&
    //       p.Month.Month == period.Month &&
    //       p.Employee.IsActive &&
    //       p.Employee.ModeOfPay == "Cash");

    //        if (campusId > 0)
    //            query = query.Where(p => p.CampusId == campusId);

    //        return await query.Select(p => new CashScheduleDetailedViewModel
    //        {
    //            EmpNumber = p.Employee.EmpNumber,
    //            EmployeeName = p.Employee.Name,
    //            GrossPay = p.GrossPay,
    //            Deductions = p.Deductions,
    //            NetPay = p.NetPay,
    //            Date = period
    //        }).ToListAsync();
    //    }


    //    //Bank and Cash Schedule Export PDF & EXCEL

    //    private string[] GetReportHeader(string campusName, string reportTitle, DateTime period)
    //    {
    //        return new[]
    //            {
    //        "ISOLOG GROUP OF SCHOOLS",
    //        $"Campus: {campusName}",
    //        reportTitle,
    //        $"Month: {period:MMMM yyyy}"
    //};
    //    }

    //    public async Task<byte[]> GenerateBankSchedulePdfAsync(DateTime period, int campusId, bool isDetailed)
    //    {
    //        // You can still get campus name here if you want to log it, or pass it in another way.
    //        var campusName = campusId == 0
    //            ? "All Campuses"
    //            : (await _Db.Campuses.FirstOrDefaultAsync(c => c.Id == campusId))?.Name ?? "Unknown";

    //        if (isDetailed)
    //        {
    //            var detailedData = await GetBankScheduleDetailedAsync(period, campusId);
    //            return await _pdfExportService.ExportBankScheduleDetailedToPdf(detailedData, period); // ✅ Only 2 arguments
    //        }
    //        else
    //        {
    //            var simpleData = await GetBankScheduleSimpleAsync(period, campusId);
    //            return await _pdfExportService.ExportBankScheduleSimpleToPdf(simpleData, period); // ✅ Only 2 arguments
    //        }
    //    }

    //    // Add this to your PdfExportService.cs
    //    // Add this to your PdfExportService.cs
    //    public byte[] ExportBankScheduleDetailedToPdfSimple(List<BankScheduleDetailedViewModel> data, DateTime period, string campusName)
    //    {
    //        QuestPDF.Settings.License = LicenseType.Community;

    //        return Document.Create(container =>
    //        {
    //            container.Page(page =>
    //            {
    //                page.Size(PageSizes.A4.Landscape());
    //                page.Margin(0.5f, Unit.Centimetre);

    //                // Header
    //                page.Header().AlignCenter().Text(text =>
    //                {
    //                    text.Span("ISOLOG GROUP OF SCHOOLS").FontSize(12).Bold();
    //                    text.Span(Environment.NewLine);
    //                    text.Span($"{campusName} Campus - Bank Payment Schedule (Detailed)").FontSize(10).Bold();
    //                    text.Span(Environment.NewLine);
    //                    text.Span($"Period: {period:MMMM yyyy}").FontSize(9);
    //                });

    //                // Content
    //                page.Content().PaddingTop(10).Table(table =>
    //                {
    //                    // Define columns
    //                    table.ColumnsDefinition(columns =>
    //                    {
    //                        columns.ConstantColumn(30);  // S/N
    //                        columns.ConstantColumn(50);  // Emp No
    //                        columns.RelativeColumn(2);   // Name
    //                        columns.RelativeColumn(1);   // Bank Name
    //                        columns.ConstantColumn(70);  // Acct #
    //                        columns.ConstantColumn(60);  // Gross
    //                        columns.ConstantColumn(60);  // Deductions
    //                        columns.ConstantColumn(60);  // Net Pay
    //                        columns.ConstantColumn(50);  // Date
    //                    });

    //                    // Header row
    //                    table.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("#").Bold().AlignCenter();
    //                    table.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Emp No").Bold().AlignCenter();
    //                    table.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Employee Name").Bold();
    //                    table.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Bank Name").Bold();
    //                    table.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Acct #").Bold();
    //                    table.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Gross (₦)").Bold().AlignRight();
    //                    table.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Deductions (₦)").Bold().AlignRight();
    //                    table.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Net Pay (₦)").Bold().AlignRight();
    //                    table.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Date").Bold().AlignCenter();

    //                    // Data rows
    //                    int sn = 1;
    //                    decimal totalGross = 0, totalDeductions = 0, totalNet = 0;

    //                    foreach (var item in data)
    //                    {
    //                        table.Cell().Border(0.3f).Padding(2).Text(sn.ToString()).AlignCenter();
    //                        table.Cell().Border(0.3f).Padding(2).Text(item.EmpNumber).AlignCenter();
    //                        table.Cell().Border(0.3f).Padding(2).Text(item.EmployeeName);
    //                        table.Cell().Border(0.3f).Padding(2).Text(item.BankName);
    //                        table.Cell().Border(0.3f).Padding(2).Text(item.AccountNumber);
    //                        table.Cell().Border(0.3f).Padding(2).Text(item.GrossPay.ToString("N0")).AlignRight();
    //                        table.Cell().Border(0.3f).Padding(2).Text(item.Deductions.ToString("N0")).AlignRight();
    //                        table.Cell().Border(0.3f).Padding(2).Text(item.NetPay.ToString("N0")).AlignRight();
    //                        table.Cell().Border(0.3f).Padding(2).Text(period.ToString("MMM yyyy")).AlignCenter();

    //                        totalGross += item.GrossPay;
    //                        totalDeductions += item.Deductions;
    //                        totalNet += item.NetPay;
    //                        sn++;
    //                    }

    //                    // Footer - TOTAL row
    //                    // Add empty cells for first 5 columns
    //                    table.Cell().BorderTop(0.5f).Padding(3).Text("TOTAL").Bold();
    //                    table.Cell().BorderTop(0.5f).Padding(3).Text("");
    //                    table.Cell().BorderTop(0.5f).Padding(3).Text("");
    //                    table.Cell().BorderTop(0.5f).Padding(3).Text("");
    //                    table.Cell().BorderTop(0.5f).Padding(3).Text("");
    //                    table.Cell().BorderTop(0.5f).Padding(3).Text(totalGross.ToString("N0")).AlignRight().Bold();
    //                    table.Cell().BorderTop(0.5f).Padding(3).Text(totalDeductions.ToString("N0")).AlignRight().Bold();
    //                    table.Cell().BorderTop(0.5f).Padding(3).Text(totalNet.ToString("N0")).AlignRight().Bold();
    //                    table.Cell().BorderTop(0.5f).Padding(3).Text("");
    //                });

    //                // Footer
    //                page.Footer().AlignCenter().Text(text =>
    //                {
    //                    text.Span("Page ").FontSize(8);
    //                    text.CurrentPageNumber().FontSize(8);
    //                    text.Span(" of ").FontSize(8);
    //                    text.TotalPages().FontSize(8);
    //                    text.Span("    Generated: ").FontSize(8);
    //                    text.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm")).FontSize(8);
    //                });
    //            });
    //        }).GeneratePdf();
    //    }

    //    public async Task<byte[]> GenerateBankScheduleExcelAsync(DateTime period, int campusId, bool detailed)
    //    {
    //        return detailed
    //            ? await _excelExportService.ExportBankScheduleDetailedToExcelAsync(await GetBankScheduleDetailedAsync(period, campusId), period)
    //            : await _excelExportService.ExportBankScheduleSimpleToExcelAsync(await GetBankScheduleSimpleAsync(period, campusId), period);
    //    }

    //    public async Task<byte[]> GenerateCashSchedulePdfAsync(DateTime period, int campusId, bool isDetailed)
    //    {
    //        // You can still get campus name here if you want to log it, or pass it in another way.
    //        var campusName = campusId == 0
    //            ? "All Campuses"
    //            : (await _Db.Campuses.FirstOrDefaultAsync(c => c.Id == campusId))?.Name ?? "Unknown";

    //        if (isDetailed)
    //        {
    //            var detailedData = await GetCashScheduleDetailedAsync(period, campusId);
    //            return await _pdfExportService.ExportCashScheduleDetailedToPdf(detailedData, period); // ✅ Only 2 arguments
    //        }
    //        else
    //        {
    //            var simpleData = await GetCashScheduleSimpleAsync(period, campusId);
    //            return await _pdfExportService.ExportCashScheduleSimpleToPdf(simpleData, period); // ✅ Only 2 arguments
    //        }
    //    }

    //    public async Task<byte[]> GenerateCashScheduleExcelAsync(DateTime period, int campusId, bool detailed)
    //    {
    //        return detailed
    //            ? await _excelExportService.ExportCashScheduleDetailedToExcelAsync(await GetCashScheduleDetailedAsync(period, campusId), period)
    //            : await _excelExportService.ExportCashScheduleSimpleToExcelAsync(await GetCashScheduleSimpleAsync(period, campusId), period);
    //    }



        // PDF/Excel Export routing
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


        public Task<byte[]> ExportBankScheduleSimpleToExcelAsync(List<BankScheduleSimpleViewModel> d, DateTime period)
        {
            var headers = new[] { "Emp No", "Name", "Acct #", "Bank", "Net Pay", "Date" };
            return Task.FromResult(BuildExcel(d, period, "Bank Simple", headers,
                x => new object[]{
                x.EmpNumber, x.EmployeeName, x.AccountNumber, x.BankName,
                x.NetPay, x.Date.ToString("MMM yyyy")
                }));
        }

        public Task<byte[]> ExportBankScheduleDetailedToExcelAsync(List<BankScheduleDetailedViewModel> d, DateTime period)
        {
            var headers = new[] { "Emp No", "Name", "Acct #", "Bank", "Gross", "Deductions", "Net Pay", "Date" };
            return Task.FromResult(BuildExcel(d, period, "Bank Detailed", headers,
                x => new object[]{
                x.EmpNumber, x.EmployeeName, x.AccountNumber, x.BankName,
                x.GrossPay, x.Deductions, x.NetPay, x.Date.ToString("MMM yyyy")
                }));
        }

        public Task<byte[]> ExportCashScheduleSimpleToExcelAsync(List<CashScheduleSimpleViewModel> d, DateTime period)
        {
            var headers = new[] { "Emp No", "Name", "Net Pay", "Date" };
            return Task.FromResult(BuildExcel(d, period, "Cash Simple", headers,
                x => new object[]{
                x.EmpNumber, x.EmployeeName, x.NetPay, x.Date.ToString("MMM yyyy")
                }));
        }

        public Task<byte[]> ExportCashScheduleDetailedToExcelAsync(List<CashScheduleDetailedViewModel> d, DateTime period)
        {
            var headers = new[] { "Emp No", "Name", "Gross", "Deductions", "Net Pay", "Date" };
            return Task.FromResult(BuildExcel(d, period, "Cash Detailed", headers,
                x => new object[]{
                x.EmpNumber, x.EmployeeName, x.GrossPay, x.Deductions, x.NetPay, x.Date.ToString("MMM yyyy")
                }));
        }



        public async Task<List<EmployeeSalaryReportViewModel>> GetEmployeeSalaryReportAsync(int month, int year)
        {
            var data = await _Db.Payrolls
                .Include(p => p.Employee)
                .Where(p => p.Month.Month == month && p.Month.Year == year)
                .ToListAsync();

            return data.Select(p => new EmployeeSalaryReportViewModel
            {
                EmployeeId = p.Employee.Id.ToString(),
                Name = p.Employee.Name,
                Department = p.Employee.Department,
                BasicSalary = p.BasicSalary,
                Allowances = p.PtaBonus + p.ChristmasBonus + p.AdditionalPay,
                Deductions = p.Tax + p.LoanPayment + p.Cooperative + p.SchoolFee + p.SocialWelfare + p.OtherCharges,
                NetPay = p.NetPay,
                PayDate = p.Month
            }).ToList();
        }

        public async Task<List<CampusPayrollReportViewModel>> GetCampusPayrollReportAsync(int month, int year)
        {
            var data = await _Db.Payrolls
                .Include(p => p.Employee)
                .ThenInclude(e => e.Campus)
                .Where(p => p.Month.Month == month && p.Month.Year == year)
                .ToListAsync();

            return data.GroupBy(p => p.Employee.Campus.Name)
                .Select(g => new CampusPayrollReportViewModel
                {
                    CampusName = g.Key,
                    TotalBasicSalary = g.Sum(x => x.BasicSalary),
                    
                    TotalDeductions = g.Sum(x => x.Tax + x.LoanPayment + x.Cooperative + x.SchoolFee + x.SocialWelfare + x.OtherCharges),
                    NetPay = g.Sum(x => x.NetPay)
                }).ToList();
        }

        public async Task<List<DeductionBreakdownReportViewModel>> GetDeductionBreakdownReportAsync(int month, int year)
        {
            var data = await _Db.Payrolls
                .Include(p => p.Employee)
                .Where(p => p.Month.Month == month && p.Month.Year == year)
                .ToListAsync();

            return data.Select(p => new DeductionBreakdownReportViewModel
            {
                EmployeeId = p.Employee.Id.ToString(),
                Name = p.Employee.Name,
                Tax = p.Tax,
                Loan = p.LoanPayment,
                Cooperative = p.Cooperative,
                SchoolFee = p.SchoolFee,
                SocialWelfare = p.SocialWelfare,
                OtherCharges = p.OtherCharges,
                TotalDeductions = p.Tax + p.LoanPayment + p.Cooperative + p.SchoolFee + p.SocialWelfare + p.OtherCharges
            }).ToList();
        }


        // 1. All cooperative contributions from Payrolls
        public async Task<List<CooperativeContributionViewModel>> GetCooperativeContributionsAsync(DateTime from, DateTime to)
        {
            var data = await _Db.Payrolls
                .AsNoTracking()
                .Include(p => p.Employee)
                .Include(p => p.Campus) // ← Add this line!
                .Where(p => p.Month >= from && p.Month <= to && p.Cooperative > 0)
                .ToListAsync();

            return data.Select(p => new CooperativeContributionViewModel
            {
                EmployeeName = p.Employee.Name,
                Campus = p.Campus.Name,
                ContributionAmount = p.Cooperative,
                ContributionDate = p.Month
            }).ToList();
        }


        public async Task<List<CooperativeContributionViewModel>> GetAllCooperativeContributionsAsync()
        {
            var data = await _Db.Payrolls
                .AsNoTracking()
                .Include(p => p.Employee)
                .Include(p => p.Campus) // ← Add this line!
                .Where(p => p.Cooperative > 0)
                .ToListAsync();

            return data.Select(p => new CooperativeContributionViewModel
            {
                EmployeeName = p.Employee.Name,
                Campus = p.Campus.Name,
                ContributionAmount = p.Cooperative,
                ContributionDate = p.Month
            }).ToList();
        }


        public async Task<List<CooperativeContributionViewModel>> GetCooperativeContributionsByMonthAsync(DateTime selectedMonth)
        {
            int year = selectedMonth.Year;
            int month = selectedMonth.Month;

            var data = await _Db.Payrolls
                .AsNoTracking()
                .Include(p => p.Employee)
                .Include(p => p.Campus) // ← Required!
                .Where(p => p.Month.Year == year && p.Month.Month == month && p.Cooperative > 0)
                .ToListAsync();

            return data.Select(p => new CooperativeContributionViewModel
            {
                EmployeeName = p.Employee.Name,
                Campus = p.Campus.Name,
                ContributionAmount = p.Cooperative,
                ContributionDate = p.Month
            }).ToList();
        }



        public async Task<List<CampusPayrollReportViewModel>> GetCampusPayrollReportAsync(DateTime from, DateTime to)
        {
            // Example: Group Payrolls by Campus
            return await _Db.Payrolls
                .Where(p => p.Month >= from && p.Month <= to)
                .GroupBy(p => p.Employee.Name)  // assuming Employee has CampusName
                .Select(g => new CampusPayrollReportViewModel
                {
                    CampusName = g.Key,
                    TotalBasicSalary = g.Sum(x => x.BasicSalary),
                    
                    TotalDeductions = g.Sum(x => x.Deductions),
                    NetPay = g.Sum(x => x.NetPay)
                }).ToListAsync();
        }



        public async Task<List<DeductionBreakdownReportViewModel>> GetDeductionBreakdownReportAsync(DateTime from, DateTime to)
        {
            return await _Db.Payrolls
                .Where(p => p.Month >= from && p.Month <= to)
                .Select(p => new DeductionBreakdownReportViewModel
                {
                    EmployeeId = p.Employee.Id.ToString(),
                    Name = p.Employee.Name,
                    Tax = p.Tax,
                    Loan = p.LoanPayment,                // adjust property names
                    Cooperative = p.Cooperative,
                    SchoolFee = p.SchoolFee,
                    SocialWelfare = p.SocialWelfare,
                    OtherCharges = p.OtherCharges,
                    TotalDeductions = p.Deductions
                }).ToListAsync();
        }


        public async Task<List<PettyCashReportViewModel>> GetPettyCashReportAsync(DateTime from, DateTime to)
        {
            // Assuming PettyCash table exists in your context
            return await _Db.PettyCashes
                .Where(p => p.DateSpent >= from && p.DateSpent <= to)
                .Select(p => new PettyCashReportViewModel
                {
                    Purpose = p.Purpose,
                    Amount = p.Amount,
                    ApprovedBy = p.IssuedBy,
                    DateSpent = p.DateSpent
                }).ToListAsync();
        }

        public async Task<List<VoucherReportViewModel>> GetVoucherReportAsync(DateTime from, DateTime to)
        {
            // Assuming Voucher table exists in your context
            return await _Db.Vouchers
                .Where(v => v.Date >= from && v.Date <= to)
                .Select(v => new VoucherReportViewModel
                {
                    VoucherNumber = v.Id.ToString(),
                    DateIssued = v.Date,
                    IssuedBy = v.ApprovedBy,
                    Description = v.Description,
                    Amount = v.Amount,
                    Type = v.Type
                }).ToListAsync();
        }

        public Task<byte[]> GenerateCampusPayrolPdfAsync(DateTime month)
        {
            throw new NotImplementedException();
        }

        public Task<int> CleanDuplicatePayrollsAsync()
        {
            throw new NotImplementedException();
        }



        public Task<byte[]> GenerateLoanPdfAsync(DateTime fromDate, DateTime toDate)
        {
            throw new NotImplementedException();
        }


        private void RenderTable<T>(
        IContainer container,
        IEnumerable<T> data,
        string[] headers,
        Func<T, object[]> mapRow)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    foreach (var _ in headers)
                        columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    foreach (var h in headers)
                        header.Cell().Element(CellStyle).Text(h).Bold();
                });

                foreach (var row in data)
                {
                    foreach (var value in mapRow(row))
                        table.Cell().Element(CellStyle).Text(value?.ToString() ?? string.Empty);
                }
            });
        }

        private IContainer CellStyle(IContainer container)
        {
            return container
                .PaddingVertical(5)
                .PaddingHorizontal(2)
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2);
        }


        public Task<byte[]> GenerateBankScheduleSimpleExcelAsync(List<BankScheduleSimpleViewModel> schedules, DateTime month) =>
        GenerateExcelAsync(
            schedules,
            "Bank Schedule (Simple)",
            month,
            new[] { "Emp No", "Name", "Bank", "Acct No", "Net Pay", "Date" },
            x => new object[]
            {
                x.EmpNumber,
                x.EmployeeName,
                x.BankName,
                x.AccountNumber,
                x.NetPay.ToString("C", CultureInfo.CurrentCulture),
                x.Date.ToString("MMM yyyy")
            });

        public Task<byte[]> GenerateBankScheduleDetailedExcelAsync(List<BankScheduleDetailedViewModel> schedules, DateTime month) =>
            GenerateExcelAsync(
                schedules,
                "Bank Schedule (Detailed)",
                month,
                new[] { "Emp No", "Name", "Bank", "Acct No", "Gross", "Deductions", "Net Pay", "Date" },
                x => new object[]
                {
                x.EmpNumber,
                x.EmployeeName,
                x.BankName,
                x.AccountNumber,
                x.GrossPay.ToString("C"),
                x.Deductions.ToString("C"),
                x.NetPay.ToString("C"),
                x.Date.ToString("MMM yyyy")
                });

        public Task<byte[]> GenerateCashScheduleSimpleExcelAsync(List<CashScheduleSimpleViewModel> schedules, DateTime month) =>
            GenerateExcelAsync(
                schedules,
                "Cash Schedule (Simple)",
                month,
                new[] { "Emp No", "Name", "Net Pay", "Date" },
                x => new object[]
                {
                x.EmpNumber,
                x.EmployeeName,
                x.NetPay.ToString("C"),
                x.Date.ToString("MMM yyyy")
                });

        public Task<byte[]> GenerateCashScheduleDetailedExcelAsync(List<CashScheduleDetailedViewModel> schedules, DateTime month) =>
            GenerateExcelAsync(
                schedules,
                "Cash Schedule (Detailed)",
                month,
                new[] { "Emp No", "Name", "Gross", "Deductions", "Net Pay", "Date" },
                x => new object[]
                {
                x.EmpNumber,
                x.EmployeeName,
                x.GrossPay.ToString("C"),
                x.Deductions.ToString("C"),
                x.NetPay.ToString("C"),
                x.Date.ToString("MMM yyyy")
                });

        // Reusable method that generates the Excel sheet
        private Task<byte[]> GenerateExcelAsync<T>(
            List<T> data,
            string title,
            DateTime period,
            string[] headers,
            Func<T, object[]> mapRow)
        {
            // Your Excel export logic here (e.g., using ClosedXML or EPPlus)
            // For now, just return an empty byte array as placeholder
            return Task.FromResult(Array.Empty<byte>());
        }

        //public async Task<byte[]> ExportBankScheduleExcelAsync(DateTime period, int campusId, bool detailed)
        //{
        //    return await GenerateBankScheduleExcelAsync(period, campusId, detailed);
        //}

        //public async Task<byte[]> ExportCashScheduleExcelAsync(DateTime period, int campusId, bool detailed)
        //{
        //    return await GenerateCashScheduleExcelAsync(period, campusId, detailed);
        //}

        public Task<List<TaxDeductionViewModel>> GetTaxDeductionsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<TaxDeductionViewModel>> GetTaxDeductionsAsync(DateTime fromDate, DateTime toDate)
        {
            throw new NotImplementedException();
        }
        public async Task<List<FinancialIncomeDetailViewModel>> GetIncomeDetailsAsync(DateTime from, DateTime to, int campusId)
        {
            return await _Db.Financials
                .Where(f => f.Type == "Income" && f.CampusId == campusId && f.DateofTranscationn >= from && f.DateofTranscationn <= to)
                .Select(f => new FinancialIncomeDetailViewModel
                {
                    CampusName = f.Campus.Name,
                    Naration = f.Naration,
                    Amount = f.Amount,
                    DateofTransaction = f.DateofTranscationn
                }).ToListAsync();
        }

        public async Task<List<FinancialExpenditureDetailViewModel>> GetExpenditureDetailsAsync(DateTime from, DateTime to, int campusId)
        {
            return await _Db.Financials
                .Where(f => f.Type == "Expenditure" && f.CampusId == campusId && f.DateofTranscationn >= from && f.DateofTranscationn <= to)
                .Select(f => new FinancialExpenditureDetailViewModel
                {
                    CampusName = f.Campus.Name,
                    Naration = f.Naration,
                    Amount = f.Amount,
                    DateofTransaction = f.DateofTranscationn
                }).ToListAsync();
        }

        public async Task<FinancialSummaryViewModel> GetFinancialSummaryAsync(DateTime from, DateTime to, int campusId)
        {
            var query = _Db.Financials.Where(f => f.DateofTranscationn >= from && f.DateofTranscationn <= to);

            if (campusId > 0)
                query = query.Where(f => f.CampusId == campusId);

            var data = await query.ToListAsync();

            var totalIncome = data.Where(x => x.Type == "Income").Sum(x => x.Amount);
            var totalExpenditure = data.Where(x => x.Type == "Expenditure").Sum(x => x.Amount);
            var surplus = totalIncome - totalExpenditure;

            return new FinancialSummaryViewModel
            {
                CampusName = campusId == 0 ? "All Campuses" : _Db.Campuses.FirstOrDefault(x => x.Id == campusId)?.Name ?? "",
                FromDate = from,
                ToDate = to,
                TotalIncome = totalIncome,
                TotalExpenditure = totalExpenditure,
                Surplus = surplus > 0 ? surplus : 0,
                Deficit = surplus < 0 ? Math.Abs(surplus) : 0
            };
        }


        public async Task<byte[]> ExportIncomeDetailsToPdfAsync(DateTime from, DateTime to, int campusId)
        {
            var data = await GetIncomeDetailsAsync(from, to, campusId);
            var title = $"Income Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}";
            var headers = new[] { "Campus", "Narration", "Amount", "Date" };

            return _pdfExportService.ExportTable(data, to, title, headers, x =>
                new object[]
                {
            x.CampusName,
            x.Naration,
            x.Amount.ToString("C"),
            x.DateofTransaction.ToString("dd MMM yyyy")
                });
        }

        public async Task<byte[]> ExportExpenditureDetailToPdfAsync(DateTime from, DateTime to, int campusId)
        {
            var data = await GetExpenditureDetailsAsync(from, to, campusId);
            var title = $"Expenditure Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}";
            var headers = new[] { "Campus", "Narration", "Amount", "Date" };

            return _pdfExportService.ExportTable(data, to, title, headers, x =>
                new object[]
                {
            x.CampusName,
            x.Naration,
            x.Amount.ToString("C"),
            x.DateofTransaction.ToString("dd MMM yyyy")
                });
        }


        public Task<byte[]> ExportFinancialSummaryToPdf(FinancialSummaryViewModel data, DateTime from, DateTime to)
        {
            var title = $"Financial Summary for {data.CampusName} from {from:dd MMM yyyy} to {to:dd MMM yyyy}";

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));
                    page.Header().Text(title).SemiBold().FontSize(16).AlignCenter();
                    page.Content().PaddingTop(1, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(150); cols.RelativeColumn();
                        });

                        void AddRow(string label, string value)
                        {
                            table.Cell().Element(x => x.Padding(5)).Text(label).Bold();
                            table.Cell().Element(x => x.Padding(5)).Text(value);
                        }

                        AddRow("Total Income:", data.TotalIncome.ToString("C"));
                        AddRow("Total Expenditure:", data.TotalExpenditure.ToString("C"));
                        AddRow("Surplus:", data.Surplus.ToString("C"));
                        AddRow("Deficit:", data.Deficit.ToString("C"));
                    });
                });
            });

            using var ms = new MemoryStream();
            document.GeneratePdf(ms);
            return Task.FromResult(ms.ToArray());
        }
        public async Task<byte[]> ExportFinancialSummaryToPdfAsync(DateTime from, DateTime to, int campusId)
        {
            var summary = await GetFinancialSummaryAsync(from, to, campusId);
            var titleLines = new[]
            {
                "ISOLOG GROUP OF SCHOOLS",
                $"Campus: {summary.CampusName}",
                "INCOME AND EXPENDITURE SUMMARY REPORT",
                $"Period: {from:dd MMM yyyy} to {to:dd MMM yyyy}"
            };

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Centered Header Block
                    page.Header().Column(header =>
                    {
                        foreach (var line in titleLines)
                        {
                            header.Item().AlignCenter().Text(line).FontSize(14).SemiBold();
                        }
                    });

                    // Summary Table
                    page.Content().PaddingTop(20).Column(col =>
                    {
                        void AddRow(string label, decimal value)
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().AlignLeft().Text(label).Bold();
                                row.ConstantItem(100).AlignRight().Text(value.ToString("N2"));
                            });
                        }

                        AddRow("Total Income", summary.TotalIncome);
                        AddRow("Total Expenditure", summary.TotalExpenditure);
                        AddRow("Surplus / Deficit", summary.Surplus > 0 ? summary.Surplus : summary.Deficit);
                    });

                    // Footer
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return stream.ToArray();
        }


        public Task<byte[]> ExportFinancialSummaryToExcelAsync(FinancialSummaryViewModel data)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Summary");

            // Title Block (Center aligned)
            ws.Cell(1, 1).Value = "ISOLOG GROUP OF SCHOOLS";
            ws.Range("A1:B1").Merge().Style
                .Font.SetBold().Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell(2, 1).Value = $"Campus: {data.CampusName}";
            ws.Range("A2:B2").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell(3, 1).Value = $"INCOME AND EXPENDITURE SUMMARY REPORT";
            ws.Range("A3:B3").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell(4, 1).Value = $"Period: {data.FromDate:dd MMM yyyy} to {data.ToDate:dd MMM yyyy}";
            ws.Range("A4:B4").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            // Summary Data - left/right aligned
            ws.Cell(6, 1).Value = "Total Income";
            ws.Cell(6, 2).Value = data.TotalIncome;

            ws.Cell(7, 1).Value = "Total Expenditure";
            ws.Cell(7, 2).Value = data.TotalExpenditure;

            ws.Cell(8, 1).Value = "Surplus / Deficit";
            ws.Cell(8, 2).Value = data.Surplus > 0 ? data.Surplus : data.Deficit;

            for (int r = 6; r <= 8; r++)
            {
                ws.Cell(r, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                ws.Cell(r, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws.Cell(r, 2).Style.NumberFormat.Format = "#,##0.00";
                ws.Row(r).Style.Font.SetBold();
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }
        //public async Task<byte[]> ExportPaymentScheduleToPdfAsync(string mode, string viewType, DateTime period, int campusId)
        //{
        //    var campusName = campusId == 0 ? "All Campuses"
        //        : (await _Db.Campuses.FirstOrDefaultAsync(c => c.Id == campusId))?.Name ?? "Unknown";

        //    string title = $"ISOLOG GROUP OF SCHOOLS\n{campusName}\n{mode} Schedule ({viewType})\nPeriod: {period:MMMM yyyy}";

        //    var isBank = mode.Equals("Bank", StringComparison.OrdinalIgnoreCase);
        //    var isSimple = viewType.Equals("Simple", StringComparison.OrdinalIgnoreCase);

        //    var data = isBank
        //        ? isSimple
        //            ? await GetBankScheduleSimpleAsync(period, campusId)
        //            : (object)await GetBankScheduleDetailedAsync(period, campusId)
        //        : isSimple
        //            ? await GetCashScheduleSimpleAsync(period, campusId)
        //            : (object)await GetCashScheduleDetailedAsync(period, campusId);

        //    var doc = Document.Create(container =>
        //    {
        //        container.Page(page =>
        //        {
        //            page.Size(PageSizes.A4);
        //            page.Margin(2, Unit.Centimetre);
        //            page.DefaultTextStyle(x => x.FontSize(11));

        //            // Header
        //            page.Header().Text(title)
        //                .FontSize(14)
        //                .Bold()
        //                .AlignCenter();

        //            page.Content().PaddingTop(10).Table(table =>
        //            {
        //                // Column definitions
        //                if (isBank && isSimple)
        //                {
        //                    var list = (List<BankScheduleSimpleViewModel>)data;

        //                    table.ColumnsDefinition(cols =>
        //                    {
        //                        cols.ConstantColumn(70);  // Emp No
        //                        cols.RelativeColumn();    // Name
        //                        cols.ConstantColumn(100); // Acct #
        //                        cols.ConstantColumn(90);  // Bank
        //                        cols.ConstantColumn(90);  // Net Pay
        //                        cols.ConstantColumn(80);  // Date
        //                    });

        //                    // Header Row
        //                    table.Header(header =>
        //                    {
        //                        string[] headers = { "Emp No", "Name", "Acct #", "Bank", "Net Pay", "Date" };
        //                        foreach (var h in headers)
        //                            header.Cell().Background(Colors.Grey.Lighten3).Border(0.5f).Padding(5).Text(h).Bold();
        //                    });

        //                    foreach (var item in list)
        //                    {
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.EmpNumber);
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.EmployeeName);
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.AccountNumber);
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.BankName);
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.NetPay.ToString("N2"));
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.Date.ToString("MMM yyyy"));
        //                    }
        //                }
        //                else if (isBank && !isSimple)
        //                {
        //                    var list = (List<BankScheduleDetailedViewModel>)data;

        //                    table.ColumnsDefinition(cols =>
        //                    {
        //                        cols.ConstantColumn(70);  // Emp No
        //                        cols.RelativeColumn();    // Name
        //                        cols.ConstantColumn(100); // Acct #
        //                        cols.ConstantColumn(90);  // Bank
        //                        cols.ConstantColumn(80);  // Gross
        //                        cols.ConstantColumn(80);  // Deductions
        //                        cols.ConstantColumn(90);  // Net Pay
        //                        cols.ConstantColumn(80);  // Date
        //                    });

        //                    table.Header(header =>
        //                    {
        //                        string[] headers = { "Emp No", "Name", "Acct #", "Bank", "Gross", "Deductions", "Net Pay", "Date" };
        //                        foreach (var h in headers)
        //                            header.Cell().Background(Colors.Grey.Lighten3).Border(0.5f).Padding(5).Text(h).Bold();
        //                    });

        //                    foreach (var item in list)
        //                    {
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.EmpNumber);
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.EmployeeName);
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.AccountNumber);
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.BankName);
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.GrossPay.ToString("N2"));
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.Deductions.ToString("N2"));
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.NetPay.ToString("N2"));
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.Date.ToString("MMM yyyy"));
        //                    }
        //                }
        //                else if (!isBank && isSimple)
        //                {
        //                    var list = (List<CashScheduleSimpleViewModel>)data;

        //                    table.ColumnsDefinition(cols =>
        //                    {
        //                        cols.ConstantColumn(70);  // Emp No
        //                        cols.RelativeColumn();    // Name
        //                        cols.ConstantColumn(90);  // Net Pay
        //                        cols.ConstantColumn(80);  // Date
        //                    });

        //                    table.Header(header =>
        //                    {
        //                        string[] headers = { "Emp No", "Name", "Net Pay", "Date" };
        //                        foreach (var h in headers)
        //                            header.Cell().Background(Colors.Grey.Lighten3).Border(0.5f).Padding(5).Text(h).Bold();
        //                    });

        //                    foreach (var item in list)
        //                    {
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.EmpNumber);
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.EmployeeName);
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.NetPay.ToString("N2"));
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.Date.ToString("MMM yyyy"));
        //                    }
        //                }
        //                else
        //                {
        //                    var list = (List<CashScheduleDetailedViewModel>)data;

        //                    table.ColumnsDefinition(cols =>
        //                    {
        //                        cols.ConstantColumn(70);  // Emp No
        //                        cols.RelativeColumn();    // Name
        //                        cols.ConstantColumn(80);  // Gross
        //                        cols.ConstantColumn(80);  // Deductions
        //                        cols.ConstantColumn(90);  // Net Pay
        //                        cols.ConstantColumn(80);  // Date
        //                    });

        //                    table.Header(header =>
        //                    {
        //                        string[] headers = { "Emp No", "Name", "Gross", "Deductions", "Net Pay", "Date" };
        //                        foreach (var h in headers)
        //                            header.Cell().Background(Colors.Grey.Lighten3).Border(0.5f).Padding(5).Text(h).Bold();
        //                    });

        //                    foreach (var item in list)
        //                    {
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.EmpNumber);
        //                        table.Cell().Border(0.5f).Padding(5).Text(item.EmployeeName);
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.GrossPay.ToString("N2"));
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.Deductions.ToString("N2"));
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.NetPay.ToString("N2"));
        //                        table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.Date.ToString("MMM yyyy"));
        //                    }
        //                }
        //            });

        //            page.Footer().AlignCenter().Text(t =>
        //            {
        //                t.Span("Page ");
        //                t.CurrentPageNumber();
        //                t.Span(" of ");
        //                t.TotalPages();
        //            });
        //        });
        //    });

        //    using var ms = new MemoryStream();
        //    doc.GeneratePdf(ms);
        //    return ms.ToArray();
        //}

        //public async Task<byte[]> ExportPaymentScheduleToExcelAsync(string mode, string viewType, DateTime period, int campusId)
        //{
        //    var campusName = campusId == 0
        //        ? "All Campuses"
        //        : (await _Db.Campuses.FirstOrDefaultAsync(c => c.Id == campusId))?.Name ?? "Unknown";

        //    var title = $"ISOLOG GROUP OF SCHOOLS - {campusName}\n{mode} Schedule ({viewType})\nPeriod: {period:MMMM yyyy}";

        //    var isBank = mode.Equals("Bank", StringComparison.OrdinalIgnoreCase);
        //    var isSimple = viewType.Equals("Simple", StringComparison.OrdinalIgnoreCase);

        //    using var workbook = new XLWorkbook();
        //    var sheet = workbook.Worksheets.Add("PaymentSchedule");

        //    // Add title
        //    sheet.Cell(1, 1).Value = title;
        //    sheet.Range(1, 1, 3, 8).Merge().Style
        //        .Font.SetBold().Font.SetFontSize(14)
        //        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //    int row = 5;

        //    if (isBank)
        //    {
        //        if (isSimple)
        //        {
        //            var data = await GetBankScheduleSimpleAsync(period, campusId);

        //            string[] headers = { "Emp No", "Name", "Acct #", "Bank", "Net Pay", "Date" };
        //            for (int i = 0; i < headers.Length; i++)
        //                sheet.Cell(row, i + 1).Value = headers[i];

        //            sheet.Range(row, 1, row, headers.Length).Style.Font.SetBold();
        //            row++;

        //            foreach (var item in data)
        //            {
        //                sheet.Cell(row, 1).Value = item.EmpNumber;
        //                sheet.Cell(row, 2).Value = item.EmployeeName;
        //                sheet.Cell(row, 3).Value = item.AccountNumber;
        //                sheet.Cell(row, 4).Value = item.BankName;
        //                sheet.Cell(row, 5).Value = item.NetPay;
        //                sheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
        //                sheet.Cell(row, 6).Value = item.Date.ToString("MMM yyyy");
        //                row++;
        //            }
        //        }
        //        else
        //        {
        //            var data = await GetBankScheduleDetailedAsync(period, campusId);

        //            string[] headers = { "Emp No", "Name", "Acct #", "Bank", "Gross", "Deductions", "Net Pay", "Date" };
        //            for (int i = 0; i < headers.Length; i++)
        //                sheet.Cell(row, i + 1).Value = headers[i];

        //            sheet.Range(row, 1, row, headers.Length).Style.Font.SetBold();
        //            row++;

        //            foreach (var item in data)
        //            {
        //                sheet.Cell(row, 1).Value = item.EmpNumber;
        //                sheet.Cell(row, 2).Value = item.EmployeeName;
        //                sheet.Cell(row, 3).Value = item.AccountNumber;
        //                sheet.Cell(row, 4).Value = item.BankName;
        //                sheet.Cell(row, 5).Value = item.GrossPay;
        //                sheet.Cell(row, 6).Value = item.Deductions;
        //                sheet.Cell(row, 7).Value = item.NetPay;

        //                sheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
        //                sheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
        //                sheet.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00";

        //                sheet.Cell(row, 8).Value = item.Date.ToString("MMM yyyy");
        //                row++;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        if (isSimple)
        //        {
        //            var data = await GetCashScheduleSimpleAsync(period, campusId);

        //            string[] headers = { "Emp No", "Name", "Net Pay", "Date" };
        //            for (int i = 0; i < headers.Length; i++)
        //                sheet.Cell(row, i + 1).Value = headers[i];

        //            sheet.Range(row, 1, row, headers.Length).Style.Font.SetBold();
        //            row++;

        //            foreach (var item in data)
        //            {
        //                sheet.Cell(row, 1).Value = item.EmpNumber;
        //                sheet.Cell(row, 2).Value = item.EmployeeName;
        //                sheet.Cell(row, 3).Value = item.NetPay;
        //                sheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
        //                sheet.Cell(row, 4).Value = item.Date.ToString("MMM yyyy");
        //                row++;
        //            }
        //        }
        //        else
        //        {
        //            var data = await GetCashScheduleDetailedAsync(period, campusId);

        //            string[] headers = { "Emp No", "Name", "Gross", "Deductions", "Net Pay", "Date" };
        //            for (int i = 0; i < headers.Length; i++)
        //                sheet.Cell(row, i + 1).Value = headers[i];

        //            sheet.Range(row, 1, row, headers.Length).Style.Font.SetBold();
        //            row++;

        //            foreach (var item in data)
        //            {
        //                sheet.Cell(row, 1).Value = item.EmpNumber;
        //                sheet.Cell(row, 2).Value = item.EmployeeName;
        //                sheet.Cell(row, 3).Value = item.GrossPay;
        //                sheet.Cell(row, 4).Value = item.Deductions;
        //                sheet.Cell(row, 5).Value = item.NetPay;

        //                sheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
        //                sheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00";
        //                sheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";

        //                sheet.Cell(row, 6).Value = item.Date.ToString("MMM yyyy");
        //                row++;
        //            }
        //        }
        //    }

        //    sheet.Columns().AdjustToContents();

        //    using var stream = new MemoryStream();
        //    workbook.SaveAs(stream);
        //    return stream.ToArray();
        //}

        public Task<byte[]> ExportCooperativeContributionToPdfAsync(List<CooperativeContributionViewModel> data, DateTime start, DateTime end)
        {
            var totalAmount = data.Sum(x => x.ContributionAmount);

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    // Header
                    page.Header().Text($"ISOLOG GROUP OF SCHOOLS\nCOOPERATIVE CONTRIBUTION REPORT\nPeriod: {start:dd MMM yyyy} - {end:dd MMM yyyy}")
                        .FontSize(14).Bold().AlignCenter();

                    page.Content().PaddingTop(1, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();      // Name
                            columns.RelativeColumn();      // Campus
                            columns.ConstantColumn(100);   // Amount
                            columns.ConstantColumn(100);   // Date
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Employee").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Campus").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Amount").Bold().AlignRight();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Date").Bold().AlignRight();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Border(0.5f).Padding(5).Text(item.EmployeeName);
                            table.Cell().Border(0.5f).Padding(5).Text(item.Campus);
                            table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.ContributionAmount.ToString("C"));
                            table.Cell().Border(0.5f).Padding(5).AlignRight().Text(item.ContributionDate.ToString("dd/MM/yyyy"));
                        }

                        // Footer total row
                        table.Cell().BorderTop(1).Padding(5).Text("TOTAL").Bold();
                        table.Cell().Text(""); // Empty
                        table.Cell().BorderTop(1).Padding(5).AlignRight().Text(totalAmount.ToString("C")).Bold();
                        table.Cell().Text(""); // Empty
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Page ");
                        t.CurrentPageNumber();
                        t.Span(" of ");
                        t.TotalPages();
                    });
                });
            });

            using var ms = new MemoryStream();
            doc.GeneratePdf(ms);
            return Task.FromResult(ms.ToArray());
        }

        public Task<byte[]> ExportCooperativeContributionsToExcelAsync(IEnumerable<CooperativeContributionViewModel> data, DateTime from, DateTime to)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Cooperative Contributions");

            var title = $"ISOLOG GROUP OF SCHOOLS\nCOOPERATIVE CONTRIBUTION REPORT\nPeriod: {from:dd MMM yyyy} - {to:dd MMM yyyy}";
            ws.Cell(1, 1).Value = title;
            ws.Range(1, 1, 3, 4).Merge().Style
                .Font.SetBold().Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            int row = 5;

            // Headers
            ws.Cell(row, 1).Value = "Employee";
            ws.Cell(row, 2).Value = "Campus";
            ws.Cell(row, 3).Value = "Amount";
            ws.Cell(row, 4).Value = "Date";
            ws.Range(row, 1, row, 4).Style.Font.SetBold();
            row++;

            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = item.EmployeeName;
                ws.Cell(row, 2).Value = item.Campus; // or CampusName
                ws.Cell(row, 3).Value = item.ContributionAmount;
                ws.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(row, 4).Value = item.ContributionDate.ToString("dd/MM/yyyy");
                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }
        public Task<byte[]> ExportCooperativeContributionToExcelAsync(List<CooperativeContributionViewModel> data, DateTime start, DateTime end)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Cooperative Contributions");

            // Title
            var title = $"ISOLOG GROUP OF SCHOOLS\nCOOPERATIVE CONTRIBUTION REPORT\nPeriod: {start:dd MMM yyyy} - {end:dd MMM yyyy}";
            ws.Cell(1, 1).Value = title;
            ws.Range(1, 1, 3, 4).Merge().Style
                .Font.SetBold().Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            int row = 5;

            // Headers
            ws.Cell(row, 1).Value = "Employee";
            ws.Cell(row, 2).Value = "Campus";
            ws.Cell(row, 3).Value = "Amount";
            ws.Cell(row, 4).Value = "Date";
            ws.Range(row, 1, row, 4).Style.Font.SetBold();
            row++;

            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = item.EmployeeName;
                ws.Cell(row, 2).Value = item.Campus;
                ws.Cell(row, 3).Value = item.ContributionAmount;
                ws.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(row, 4).Value = item.ContributionDate.ToString("dd/MM/yyyy");
                row++;
            }

            // Total Row
            ws.Cell(row, 2).Value = "TOTAL";
            ws.Cell(row, 3).FormulaA1 = $"=SUM(C6:C{row - 1})";
            ws.Range(row, 2, row, 3).Style.Font.SetBold();

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }
      

        public byte[] ExportTaxDeductionsToPdf(List<TaxDeductionViewModel> data, DateTime from, DateTime to, string campus1Name, string campus2Name)
        {
            var title = $"ISOLOG GROUP OF SCHOOLS\nTax Deduction Report\nFrom {from:dd MMM yyyy} to {to:dd MMM yyyy}\n{campus1Name} & {campus2Name}";

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Text(title).SemiBold().FontSize(14).AlignCenter();

                    page.Content().PaddingTop(1, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn(); // Employee
                            cols.ConstantColumn(100); // Amount
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Employee Name").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Tax Amount").Bold().AlignRight();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Border(0.5f).Padding(5).Text(item.EmployeeName);
                            table.Cell().Border(0.5f).Padding(5).Text(item.TaxAmount.ToString("N2")).AlignRight();
                        }

                        // Totals
                        table.Cell().ColumnSpan(1).BorderTop(1).Padding(5).Text("TOTAL").Bold();
                        table.Cell().BorderTop(1).Padding(5).Text(data.Sum(x => x.TaxAmount).ToString("N2")).AlignRight().Bold();
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Page ");
                        t.CurrentPageNumber();
                        t.Span(" of ");
                        t.TotalPages();
                    });
                });
            }).GeneratePdf();
        }

        public Task<byte[]> ExportTaxDeductionsToExcelAsync(List<TaxDeductionViewModel> data, DateTime from, DateTime to, string campus1Name, string campus2Name)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Tax Deductions");

            int row = 1;

            // Title
            worksheet.Cell(row++, 1).Value = "ISOLOG GROUP OF SCHOOLS";
            worksheet.Cell(row++, 1).Value = "TAX DEDUCTION REPORT";
            worksheet.Cell(row++, 1).Value = $"Period: {from:dd MMM yyyy} to {to:dd MMM yyyy}";
            worksheet.Cell(row++, 1).Value = $"Campus: {campus1Name} & {campus2Name}";

            // Merge and style the title rows
            worksheet.Range(1, 1, 4, 2).Merge().Style
                .Font.SetBold()
                .Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

            row++; // Spacer row

            // Table headers
            worksheet.Cell(row, 1).Value = "Employee Name";
            worksheet.Cell(row, 2).Value = "Tax Amount";
            worksheet.Range(row, 1, row, 2).Style.Font.SetBold();
            row++;

            decimal total = 0;
            foreach (var item in data)
            {
                worksheet.Cell(row, 1).Value = item.EmployeeName;
                worksheet.Cell(row, 2).Value = item.TaxAmount;
                worksheet.Cell(row, 2).Style.NumberFormat.Format = "#,##0.00";
                total += item.TaxAmount;
                row++;
            }

            // Total row
            worksheet.Cell(row, 1).Value = "TOTAL";
            worksheet.Cell(row, 2).Value = total;
            worksheet.Range(row, 1, row, 2).Style.Font.SetBold();

            // Auto-fit
            worksheet.Columns().AdjustToContents();

            // Return the stream
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }
        // Combined and Campus Payroll
        // Combined Payroll Report Implementation
        public async Task<List<CombinedPayrollViewModel>> GetCombinedPayrollReportAsync(DateTime month, int campusId = 0)
        {
            var query = _Db.Payrolls
                .Include(p => p.Campus)
                .Include(p => p.Employee)
                .Where(p => p.Month.Month == month.Month && p.Month.Year == month.Year);

            if (campusId > 0)
            {
                query = query.Where(p => p.CampusId == campusId);
            }

            var data = await query
                .Select(p => new CombinedPayrollViewModel
                {
                    CampusName = p.Campus.Name,
                    Name = p.Employee.Name,
                    EmpNumber = p.Employee.EmpNumber,
                    Department = p.Employee.Department,
                    Position = p.Employee.Position,
                    Basic = p.BasicSalary,
                    PtaBonus = p.PtaBonus,
                    ChristmasBonus = p.ChristmasBonus,
                    AdditionalPay = p.AdditionalPay,
                    Tax = p.Tax,
                    LoanPayment = p.LoanPayment,
                    SchoolFee = p.SchoolFee,
                    SocialWelfare = p.SocialWelfare,
                    Cooperative = p.Cooperative,
                    OtherCharges = p.OtherCharges,
                     Gross = p.GrossPay,
                    Deductions = p.Deductions,
                    NetPay = p.NetPay
                })
                .OrderBy(p => p.CampusName)
                .ThenBy(p => p.Name)
                .ToListAsync();

            return data;
        }

        public async Task<byte[]> GenerateCombinedPayrollPdfAsync(DateTime month, int campusId = 0)
        {
            var payrolls = await GetCombinedPayrollReportAsync(month, campusId);
            return ExportCombinedPayrollToPdf(payrolls, month);
        }

        private byte[] ExportCombinedPayrollToPdf(List<CombinedPayrollViewModel> payrolls, DateTime month)
        {
            var totalGross = payrolls.Sum(x => x.Gross);
            var totalDeductions = payrolls.Sum(x => x.Deductions);
            var totalNet = payrolls.Sum(x => x.NetPay);

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(0.75f, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(8));

                    // Header - Fixed syntax
                    page.Header().AlignCenter().Text(text =>
                    {
                        text.Span("ISOLOG GROUP OF SCHOOLS").FontSize(12).Bold();
                        text.Span(Environment.NewLine);
                        text.Span($"Combined Payroll Report - {month:MMMM yyyy}").FontSize(10).Bold();
                    });

                    // Content
                    page.Content().PaddingTop(0.5f, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(25);   // S/N
                            columns.ConstantColumn(40);   // Campus
                            columns.ConstantColumn(65);   // Name
                            columns.ConstantColumn(35);   // Emp No
                            columns.ConstantColumn(40);   // Dept
                            columns.ConstantColumn(45);   // Position
                            columns.ConstantColumn(45);   // Basic
                            columns.ConstantColumn(30);   // PTA
                            columns.ConstantColumn(35);   // Xmas
                            columns.ConstantColumn(35);   // Add Pay
                            columns.ConstantColumn(35);   // Tax
                            columns.ConstantColumn(35);   // Loan
                            columns.ConstantColumn(35);   // Sch Fee
                            columns.ConstantColumn(35);   // Soc Wel
                            columns.ConstantColumn(35);   // Coop
                            columns.ConstantColumn(35);   // Oth Chg
                            columns.ConstantColumn(50);   // Gross
                            columns.ConstantColumn(50);   // Deductions
                            columns.ConstantColumn(50);   // Net Pay
                        });

                        // Header
                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("#").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Campus").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Employee Name").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Emp No").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Dept").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Position").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Basic").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("PTA").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Xmas").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Add Pay").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Tax").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Loan").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Sch Fee").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Soc Wel").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Coop").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Oth Chg").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Gross").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Deductions").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Net Pay").Bold().AlignCenter();
                        });

                        // Body rows
                        int serialNo = 1;
                        foreach (var item in payrolls)
                        {
                            table.Cell().Border(0.3f).Padding(2).Text(serialNo.ToString()).AlignCenter();
                            table.Cell().Border(0.3f).Padding(2).Text(AbbreviateCampus(item.CampusName)).FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(TruncateText(item.Name, 22)).FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.EmpNumber).FontSize(7).AlignCenter();
                            table.Cell().Border(0.3f).Padding(2).Text(AbbreviateDepartment(item.Department)).FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(TruncateText(item.Position, 18)).FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.Basic.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.PtaBonus.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.ChristmasBonus.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.AdditionalPay.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.Tax.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.LoanPayment.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.SchoolFee.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.SocialWelfare.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.Cooperative.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.OtherCharges.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.Gross.ToString("N0")).AlignRight().FontSize(7).Bold();
                            table.Cell().Border(0.3f).Padding(2).Text(item.Deductions.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.NetPay.ToString("N0")).AlignRight().FontSize(7).Bold();
                            serialNo++;
                        }

                        // Footer Totals
                        table.Cell().BorderTop(0.5f).Padding(3).Text("TOTAL").Bold();
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text(totalGross.ToString("N0")).AlignRight().Bold().FontSize(8);
                        table.Cell().BorderTop(0.5f).Padding(3).Text(totalDeductions.ToString("N0")).AlignRight().Bold().FontSize(8);
                        table.Cell().BorderTop(0.5f).Padding(3).Text(totalNet.ToString("N0")).AlignRight().Bold().FontSize(8);
                    });

                    // Footer
                    // Corrected Footer - Option 1 (Recommended)
                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Page ").FontSize(7);
                        t.CurrentPageNumber().FontSize(7);
                        t.Span(" of ").FontSize(7);
                        t.TotalPages().FontSize(7);
                        t.Span("   |   Generated: ").FontSize(7);
                        t.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm")).FontSize(7);
                    });
                });
            }).GeneratePdf();
        }

        // Helper methods for abbreviation
        private string AbbreviateCampus(string campusName)
        {
            if (string.IsNullOrEmpty(campusName)) return "";

            if (campusName.Contains("Alagbole Primary")) return "Alag Prim";
            if (campusName.Contains("Alagbole Secondary")) return "Alag Sec";
            if (campusName.Contains("Morgan Campus")) return "Morgan";
            if (campusName.Contains("Nursery")) return "Nursery";

            // Truncate to 12 characters if no match
            return campusName.Length > 12 ? campusName.Substring(0, 10) + ".." : campusName;
        }

        private string AbbreviateDepartment(string department)
        {
            if (string.IsNullOrEmpty(department)) return "";

            if (department.Contains("Teaching")) return "Tch";
            if (department.Contains("Non-Teaching")) return "Non-Tch";
            if (department.Contains("Account")) return "Acct";
            if (department.Contains("Security")) return "Sec";
            if (department.Contains("Driver")) return "Drv";
            if (department.Contains("Admin")) return "Admin";

            return department.Length > 8 ? department.Substring(0, 6) + ".." : department;
        }

        private string TruncateText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Length > maxLength ? text.Substring(0, maxLength - 2) + ".." : text;
        }

        public async Task<byte[]> ExportCombinedPayrollToExcelAsync(DateTime month, int campusId = 0)
        {
            var payrolls = await GetCombinedPayrollReportAsync(month, campusId);

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Combined Payroll");

            int row = 1;

            // Title
            var campusName = campusId > 0 ? payrolls.FirstOrDefault()?.CampusName ?? "Selected Campus" : "All Campuses";
            worksheet.Cell(row, 1).Value = $"ISOLOG GROUP OF SCHOOLS - Combined Payroll Report";
            worksheet.Range(row, 1, row, 11).Merge().Style
                .Font.SetBold()
                .Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            row++;

            worksheet.Cell(row, 1).Value = $"Month: {month:MMMM yyyy} | Campus: {campusName}";
            worksheet.Range(row, 1, row, 11).Merge().Style
                .Font.SetItalic()
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            row += 2;

            // Header
            worksheet.Cell(row, 1).Value = "Campus";
            worksheet.Cell(row, 2).Value = "Name";
            worksheet.Cell(row, 3).Value = "Emp Number";
            worksheet.Cell(row, 4).Value = "Department";
            worksheet.Cell(row, 5).Value = "Position";
            worksheet.Cell(row, 6).Value = "Basic";
            worksheet.Cell(row, 7).Value = "PTA Bonus";
            worksheet.Cell(row, 8).Value = "Christmas Bonus";
            worksheet.Cell(row, 9).Value = "Additional Pay";
            worksheet.Cell(row, 10).Value = "Tax";
            worksheet.Cell(row, 11).Value = "Loan Payment";
            worksheet.Cell(row, 12).Value = "School Fee";
            worksheet.Cell(row, 13).Value = "Social Welfare";
            worksheet.Cell(row, 14).Value = "Cooperative";
            worksheet.Cell(row, 15).Value = "Other Charges";
            worksheet.Cell(row, 16).Value = "Allowances";
            worksheet.Cell(row, 17).Value = "Gross";
            worksheet.Cell(row, 18).Value = "Deductions";
            worksheet.Cell(row, 19).Value = "Net Pay";

            worksheet.Range(row, 1, row, 19).Style
                .Font.SetBold()
                .Fill.SetBackgroundColor(XLColor.LightGray);
            row++;

            // Data Rows
            foreach (var p in payrolls)
            {
                worksheet.Cell(row, 1).Value = p.CampusName;
                worksheet.Cell(row, 2).Value = p.Name;
                worksheet.Cell(row, 3).Value = p.EmpNumber;
                worksheet.Cell(row, 4).Value = p.Department;
                worksheet.Cell(row, 5).Value = p.Position;
                worksheet.Cell(row, 6).Value = p.Basic;
                worksheet.Cell(row, 7).Value = p.PtaBonus;
                worksheet.Cell(row, 8).Value = p.ChristmasBonus;
                worksheet.Cell(row, 9).Value = p.AdditionalPay;
                worksheet.Cell(row, 10).Value = p.Tax;
                worksheet.Cell(row, 11).Value = p.LoanPayment;
                worksheet.Cell(row, 12).Value = p.SchoolFee;
                worksheet.Cell(row, 13).Value = p.SocialWelfare;
                worksheet.Cell(row, 14).Value = p.Cooperative;
                worksheet.Cell(row, 15).Value = p.OtherCharges;
                
                worksheet.Cell(row, 17).Value = p.Gross;
                worksheet.Cell(row, 18).Value = p.Deductions;
                worksheet.Cell(row, 19).Value = p.NetPay;

                // Apply number formats
                for (int col = 6; col <= 19; col++)
                {
                    worksheet.Cell(row, col).Style.NumberFormat.Format = "#,##0.00";
                }

                row++;
            }

            // Footer Totals
            worksheet.Cell(row, 1).Value = "TOTAL";
            worksheet.Cell(row, 16).FormulaA1 = $"=SUM(Q{row - payrolls.Count}:Q{row - 1})";
            worksheet.Cell(row, 17).FormulaA1 = $"=SUM(R{row - payrolls.Count}:R{row - 1})";
            worksheet.Cell(row, 18).FormulaA1 = $"=SUM(S{row - payrolls.Count}:S{row - 1})";
            worksheet.Cell(row, 19).FormulaA1 = $"=SUM(T{row - payrolls.Count}:T{row - 1})";

            worksheet.Range(row, 1, row, 19).Style.Font.SetBold();
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        // Campus Payroll Report Implementation
        public async Task<List<CampusPayrollReportViewModel>> GetCampusPayrollReportAsync(DateTime month, int campusId)
        {
            var query = _Db.Payrolls
                .Include(p => p.Campus)
                .Include(p => p.Employee)
                .Where(p => p.Month.Month == month.Month && p.Month.Year == month.Year && p.CampusId == campusId);

            var data = await query
                .Select(p => new CampusPayrollReportViewModel
                {
                    CampusName = p.Campus.Name,
                    Name = p.Employee.Name,
                    EmpNumber = p.Employee.EmpNumber,
                    Department = p.Employee.Department,
                    Position = p.Employee.Position,
                    Basic = p.BasicSalary,
                    PtaBonus = p.PtaBonus,
                    ChristmasBonus = p.ChristmasBonus,
                    AdditionalPay = p.AdditionalPay,
                    Tax = p.Tax,
                    LoanPayment = p.LoanPayment,
                    SchoolFee = p.SchoolFee,
                    SocialWelfare = p.SocialWelfare,
                    Cooperative = p.Cooperative,
                    OtherCharges = p.OtherCharges,
                    
                    Gross = p.GrossPay,
                    Deductions = p.Deductions,
                    TotalBasicSalary = 0, // Will calculate after
                    
                    TotalDeductions = 0,
                    NetPay = p.NetPay
                })
                .OrderBy(p => p.Name)
                .ToListAsync();

            // Calculate totals
            if (data.Any())
            {
                var totalBasic = data.Sum(x => x.Basic);
                var totalAllowances = data.Sum(x => x.Allowances);
                var totalDeductions = data.Sum(x => x.Deductions);
                var totalNet = data.Sum(x => x.NetPay);

                foreach (var item in data)
                {
                    item.TotalBasicSalary = totalBasic;
                    
                    item.TotalDeductions = totalDeductions;
                    item.NetPay = totalNet;
                }
            }

            return data;
        }

        public async Task<byte[]> GenerateCampusPayrollPdfAsync(DateTime month, int campusId)
        {
            var payrolls = await GetCampusPayrollReportAsync(month, campusId);
            return ExportCampusPayrollToPdf(payrolls, month);
        }

        private byte[] ExportCampusPayrollToPdf(List<CampusPayrollReportViewModel> payrolls, DateTime month)
        {
            var totalBasic = payrolls.FirstOrDefault()?.TotalBasicSalary ?? 0;
            var totalDeductions = payrolls.FirstOrDefault()?.TotalDeductions ?? 0;
            var totalNet = payrolls.FirstOrDefault()?.NetPay ?? 0;
            var campusName = payrolls.FirstOrDefault()?.CampusName ?? "";

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(0.75f, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(8));

                    // Header
                    page.Header().AlignCenter().Text(text =>
                    {
                        text.Span("ISOLOG GROUP OF SCHOOLS").FontSize(12).Bold();
                        text.Span(Environment.NewLine);
                        text.Span($"{campusName} Campus - Payroll Report").FontSize(10).Bold();
                        text.Span(Environment.NewLine);
                        text.Span($"{month:MMMM yyyy}").FontSize(9);
                    });

                    page.Content().PaddingTop(0.5f, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(25);   // S/N
                            columns.ConstantColumn(75);   // Name
                            columns.ConstantColumn(35);   // Emp No
                            columns.ConstantColumn(45);   // Dept
                            columns.ConstantColumn(45);   // Position
                            columns.ConstantColumn(45);   // Basic
                            columns.ConstantColumn(30);   // PTA
                            columns.ConstantColumn(35);   // Xmas
                            columns.ConstantColumn(35);   // Add Pay
                            columns.ConstantColumn(35);   // Tax
                            columns.ConstantColumn(35);   // Loan
                            columns.ConstantColumn(35);   // Sch Fee
                            columns.ConstantColumn(35);   // Soc Wel
                            columns.ConstantColumn(35);   // Coop
                            columns.ConstantColumn(35);   // Oth Chg
                            columns.ConstantColumn(50);   // Gross
                            columns.ConstantColumn(50);   // Deductions
                            columns.ConstantColumn(50);   // Net Pay
                        });

                        // Header
                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("#").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Employee Name").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Emp No").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Department").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Position").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Basic").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("PTA").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Xmas").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Add Pay").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Tax").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Loan").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Sch Fee").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Soc Wel").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Coop").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Oth Chg").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Gross").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Deductions").Bold().AlignCenter();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(2).Text("Net Pay").Bold().AlignCenter();
                        });

                        // Body rows
                        int serialNo = 1;
                        foreach (var item in payrolls)
                        {
                            table.Cell().Border(0.3f).Padding(2).Text(serialNo.ToString()).AlignCenter();
                            table.Cell().Border(0.3f).Padding(2).Text(TruncateText(item.Name, 24)).FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.EmpNumber).FontSize(7).AlignCenter();
                            table.Cell().Border(0.3f).Padding(2).Text(AbbreviateDepartment(item.Department)).FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(TruncateText(item.Position, 18)).FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.Basic.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.PtaBonus.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.ChristmasBonus.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.AdditionalPay.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.Tax.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.LoanPayment.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.SchoolFee.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.SocialWelfare.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.Cooperative.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.OtherCharges.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.Gross.ToString("N0")).AlignRight().FontSize(7).Bold();
                            table.Cell().Border(0.3f).Padding(2).Text(item.Deductions.ToString("N0")).AlignRight().FontSize(7);
                            table.Cell().Border(0.3f).Padding(2).Text(item.NetPay.ToString("N0")).AlignRight().FontSize(7).Bold();
                            serialNo++;
                        }

                        // Footer Totals
                        table.Cell().BorderTop(0.5f).Padding(3).Text("TOTAL").Bold();
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text(totalBasic.ToString("N0")).AlignRight().Bold().FontSize(8);
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text("");
                        table.Cell().BorderTop(0.5f).Padding(3).Text(totalDeductions.ToString("N0")).AlignRight().Bold().FontSize(8);
                        table.Cell().BorderTop(0.5f).Padding(3).Text(totalNet.ToString("N0")).AlignRight().Bold().FontSize(8);
                    });

                    // Footer
                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Page ").FontSize(7);
                        t.CurrentPageNumber().FontSize(7);
                        t.Span(" of ").FontSize(7);
                        t.TotalPages().FontSize(7);
                        t.Span("   |   Generated: ").FontSize(7);
                        t.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm")).FontSize(7);
                    });
                });
            }).GeneratePdf();
        }

        public async Task<byte[]> ExportCampusPayrollToExcelAsync(DateTime month, int campusId)
        {
            var payrolls = await GetCampusPayrollReportAsync(month, campusId);
            var campusName = payrolls.FirstOrDefault()?.CampusName ?? "";

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add($"{campusName} Payroll");

            int row = 1;

            // Title
            worksheet.Cell(row, 1).Value = $"ISOLOG GROUP OF SCHOOLS - {campusName} Campus Payroll Report";
            worksheet.Range(row, 1, row, 14).Merge().Style
                .Font.SetBold()
                .Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            row++;

            worksheet.Cell(row, 1).Value = $"Month: {month:MMMM yyyy}";
            worksheet.Range(row, 1, row, 14).Merge().Style
                .Font.SetItalic()
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            row += 2;

            // Header
            worksheet.Cell(row, 1).Value = "Name";
            worksheet.Cell(row, 2).Value = "Emp Number";
            worksheet.Cell(row, 3).Value = "Department";
            worksheet.Cell(row, 4).Value = "Position";
            worksheet.Cell(row, 5).Value = "Basic";
            worksheet.Cell(row, 6).Value = "PTA Bonus";
            worksheet.Cell(row, 7).Value = "Christmas Bonus";
            worksheet.Cell(row, 8).Value = "Additional Pay";
            worksheet.Cell(row, 9).Value = "Tax";
            worksheet.Cell(row, 10).Value = "Loan Payment";
            worksheet.Cell(row, 11).Value = "School Fee";
            worksheet.Cell(row, 12).Value = "Social Welfare";
            worksheet.Cell(row, 13).Value = "Cooperative";
            worksheet.Cell(row, 14).Value = "Other Charges";
            worksheet.Cell(row, 15).Value = "Allowances";
            worksheet.Cell(row, 16).Value = "Gross";
            worksheet.Cell(row, 17).Value = "Deductions";
            worksheet.Cell(row, 18).Value = "Net Pay";

            worksheet.Range(row, 1, row, 18).Style
                .Font.SetBold()
                .Fill.SetBackgroundColor(XLColor.LightGray);
            row++;

            // Data Rows
            foreach (var p in payrolls)
            {
                worksheet.Cell(row, 1).Value = p.Name;
                worksheet.Cell(row, 2).Value = p.EmpNumber;
                worksheet.Cell(row, 3).Value = p.Department;
                worksheet.Cell(row, 4).Value = p.Position;
                worksheet.Cell(row, 5).Value = p.Basic;
                worksheet.Cell(row, 6).Value = p.PtaBonus;
                worksheet.Cell(row, 7).Value = p.ChristmasBonus;
                worksheet.Cell(row, 8).Value = p.AdditionalPay;
                worksheet.Cell(row, 9).Value = p.Tax;
                worksheet.Cell(row, 10).Value = p.LoanPayment;
                worksheet.Cell(row, 11).Value = p.SchoolFee;
                worksheet.Cell(row, 12).Value = p.SocialWelfare;
                worksheet.Cell(row, 13).Value = p.Cooperative;
                worksheet.Cell(row, 14).Value = p.OtherCharges;
                worksheet.Cell(row, 15).Value = p.Allowances;
                worksheet.Cell(row, 16).Value = p.Gross;
                worksheet.Cell(row, 17).Value = p.Deductions;
                worksheet.Cell(row, 18).Value = p.NetPay;

                // Apply number formats
                for (int col = 5; col <= 18; col++)
                {
                    worksheet.Cell(row, col).Style.NumberFormat.Format = "#,##0.00";
                }

                row++;
            }

            // Footer Totals
            if (payrolls.Any())
            {
                worksheet.Cell(row, 1).Value = "TOTAL";
                worksheet.Cell(row, 15).FormulaA1 = $"=SUM(O{row - payrolls.Count}:O{row - 1})";
                worksheet.Cell(row, 16).FormulaA1 = $"=SUM(P{row - payrolls.Count}:P{row - 1})";
                worksheet.Cell(row, 17).FormulaA1 = $"=SUM(Q{row - payrolls.Count}:Q{row - 1})";
                worksheet.Cell(row, 18).FormulaA1 = $"=SUM(R{row - payrolls.Count}:R{row - 1})";
                worksheet.Range(row, 1, row, 18).Style.Font.SetBold();
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

    }
}





