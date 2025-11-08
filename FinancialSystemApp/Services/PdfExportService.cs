using FinancialSystemApp.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Colors = QuestPDF.Helpers.Colors;
using IContainer = QuestPDF.Infrastructure.IContainer;
using QContainer = QuestPDF.Infrastructure.IContainer;

namespace FinancialSystemApp.Services
{
    public class PdfExportService : IPdfExportService
    {
        private void RenderTable<T>(IContainer container, IEnumerable<T> data, string[] headers, Func<T, object[]> rowSelector)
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
                    foreach (var headerText in headers)
                        header.Cell().Border(1).Padding(5).Text(headerText).Bold();
                });

                foreach (var item in data)
                {
                    foreach (var value in rowSelector(item))
                        table.Cell().Border(1).Padding(5).Text(value?.ToString() ?? string.Empty);
                }
            });
        }
        
        public Task<byte[]> ExportFinancialIncomeToPdf(List<FinancialIncomeDetailViewModel> data, DateTime from, DateTime to)
        {
            var title = $"Income Details from {from:dd MMM yyyy} to {to:dd MMM yyyy}";

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Text(title).SemiBold().FontSize(14).AlignCenter();

                    page.Content().PaddingVertical(1, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn(); // Date
                            cols.RelativeColumn(); // Narration
                            cols.RelativeColumn(); // Amount
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Date").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Narration").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Amount").Bold().AlignRight();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Padding(5).Text(item.DateofTransaction.ToString("dd MMM yyyy"));
                            table.Cell().Padding(5).Text(item.Naration ?? "-");
                            table.Cell().Padding(5).Text(item.Amount.ToString("C")).AlignRight();
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page "); x.CurrentPageNumber(); x.Span(" of "); x.TotalPages();
                    });
                });
            });

            using var ms = new MemoryStream();
            document.GeneratePdf(ms);
            return Task.FromResult(ms.ToArray());
        }
        public Task<byte[]> ExportFinancialExpenditureToPdf(List<FinancialExpenditureDetailViewModel> data, DateTime from, DateTime to)
        {
            var title = $"Expenditure Details from {from:dd MMM yyyy} to {to:dd MMM yyyy}";

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Text(title).SemiBold().FontSize(14).AlignCenter();

                    page.Content().PaddingVertical(1, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn(); // Date
                            cols.RelativeColumn(); // Narration
                            cols.RelativeColumn(); // Amount
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Date").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Narration").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Amount").Bold().AlignRight();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Padding(5).Text(item.DateofTransaction.ToString("dd MMM yyyy"));
                            table.Cell().Padding(5).Text(item.Naration ?? "-");
                            table.Cell().Padding(5).Text(item.Amount.ToString("C")).AlignRight();
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page "); x.CurrentPageNumber(); x.Span(" of "); x.TotalPages();
                    });
                });
            });

            using var ms = new MemoryStream();
            document.GeneratePdf(ms);
            return Task.FromResult(ms.ToArray());
        }

        private QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
        {
            return container.Padding(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
        }
        public byte[] ExportTaxDeductionsToPdf(List<TaxDeductionViewModel> data, DateTime from, DateTime to)
        {
            var title = $"Tax Deduction Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}";

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text(title).SemiBold().FontSize(18).AlignCenter();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(); // Employee Name
                            columns.RelativeColumn(); // Tax Amount
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Employee Name").Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Tax Amount").Bold().AlignRight();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Padding(5).Text(item.EmployeeName);
                            table.Cell().Padding(5).Text(item.TaxAmount.ToString("C")).AlignRight();
                        }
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

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return stream.ToArray();
        }
        

        public byte[] GenerateCooperativeContributionPdf(List<CooperativeContributionViewModel> contributions, DateTime from, DateTime to)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text($"Cooperative Contribution Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}")
                        .FontSize(16).Bold().AlignCenter();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3); // Name
                            columns.RelativeColumn(2); // Contribution Amount
                        });

                        table.Header(header =>
                        {
                            header.Cell().Border(1).Padding(5).Text("Name").Bold();
                            header.Cell().Border(1).Padding(5).Text("Contribution Amount").Bold();
                        });

                        foreach (var item in contributions)
                        {
                            table.Cell().Border(1).Padding(5).Text(item.EmployeeName);
                            table.Cell().Border(1).Padding(5).Text(item.ContributionAmount.ToString("C"));
                        }
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }
        public byte[] ExportIncomeDetailsToPdf(List<FinancialIncomeDetailViewModel> data, DateTime from, DateTime to)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text($"Tax Deduction Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}")
                        .FontSize(16).Bold().AlignCenter();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3); // Name
                            columns.RelativeColumn(2); // Tax Amount
                        });

                        table.Header(header =>
                        {
                            header.Cell().Border(1).Padding(5).Text("Name").Bold();
                            header.Cell().Border(1).Padding(5).Text("Tax Amount").Bold();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Border(1).Padding(5).Text(item.CampusName);
                            table.Cell().Border(1).Padding(5).Text(item.Naration);
                            table.Cell().Border(1).Padding(5).Text(item.Amount.ToString("C"));
                            table.Cell().Border(1).Padding(5).Text(item.DateofTransaction);
                            
                        }
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }
        public byte[] ExportExpenditureDetailToPdf(List<FinancialExpenditureDetailViewModel> data, DateTime from, DateTime to)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text($"Tax Deduction Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}")
                        .FontSize(16).Bold().AlignCenter();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3); // Name
                            columns.RelativeColumn(2); // Tax Amount
                        });

                        table.Header(header =>
                        {
                            header.Cell().Border(1).Padding(5).Text("Name").Bold();
                            header.Cell().Border(1).Padding(5).Text("Tax Amount").Bold();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Border(1).Padding(5).Text(item.CampusName);
                            table.Cell().Border(1).Padding(5).Text(item.Naration);
                            table.Cell().Border(1).Padding(5).Text(item.Amount.ToString("C"));
                            table.Cell().Border(1).Padding(5).Text(item.DateofTransaction);
                        }
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateTaxDeductionPdf(List<TaxDeductionViewModel> deductions, DateTime from, DateTime to)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text($"Tax Deduction Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}")
                        .FontSize(16).Bold().AlignCenter();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3); // Name
                            columns.RelativeColumn(2); // Tax Amount
                        });

                        table.Header(header =>
                        {
                            header.Cell().Border(1).Padding(5).Text("Name").Bold();
                            header.Cell().Border(1).Padding(5).Text("Tax Amount").Bold();
                        });

                        foreach (var item in deductions)
                        {
                            table.Cell().Border(1).Padding(5).Text(item.EmployeeName);
                            table.Cell().Border(1).Padding(5).Text(item.TaxAmount.ToString("C"));
                        }
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }

        public async Task<byte[]> ExportToPdfAsync<T>(IEnumerable<T> data, string title)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));
                    page.Header().Text(title).SemiBold().FontSize(20);
                    page.Content().Table(table =>
                    {
                        var props = typeof(T).GetProperties();
                        table.ColumnsDefinition(columns =>
                        {
                            foreach (var _ in props) columns.RelativeColumn();
                        });
                        table.Header(header =>
                        {
                            foreach (var prop in props)
                                header.Cell().Text(prop.Name).Bold();
                        });
                        foreach (var item in data)
                        {
                            foreach (var prop in props)
                                table.Cell().Text(prop.GetValue(item)?.ToString() ?? "");
                        }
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

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return await Task.FromResult(stream.ToArray());
        }
        public async Task<byte[]> ExportCombinedPayrollToPdf(List<CombinedPayrollViewModel> payrol, DateTime from, DateTime to)
        {
            var title = $"Combined Payroll Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}";
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));
                    page.Header().Text(title).SemiBold().FontSize(20);
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(); // Employee ID
                            columns.RelativeColumn(); // Name
                            columns.RelativeColumn(); // Campus Name
                            columns.RelativeColumn(); // Basic
                            columns.RelativeColumn(); // Allowances
                            columns.RelativeColumn(); // Gross
                            columns.RelativeColumn(); // Deductions
                            columns.RelativeColumn(); // Net Pay
                            columns.RelativeColumn(); // Pay Date
                        });

                        table.Header(header =>
                        {
                           
                            header.Cell().Text("Name").Bold();
                            header.Cell().Text("Campus Name").Bold();
                            header.Cell().Text("Basic").Bold();
                            header.Cell().Text("Allowances").Bold();
                            header.Cell().Text("Gross").Bold();
                            header.Cell().Text("Deductions").Bold();
                            header.Cell().Text("Net Pay").Bold();
                            header.Cell().Text("Pay Date").Bold();
                        });

                        foreach (var item in payrol)
                        {
                            
                            table.Cell().Text(item.Name ?? "");
                            table.Cell().Text(item.CampusName ?? "");
                            table.Cell().Text(item.Basic.ToString("C"));
                            table.Cell().Text(item.Allowances.ToString("C"));
                            table.Cell().Text(item.Gross.ToString("C"));
                            table.Cell().Text(item.Deductions.ToString("C"));
                            table.Cell().Text(item.NetPay.ToString("C"));
                            
                        }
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

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return await Task.FromResult(stream.ToArray());
        }

        public async Task<byte[]> ExportCampusPayrollToPdf(List<CombinedPayrollViewModel> campus, DateTime from, DateTime to)
        {
            var title = $"Campus Payroll Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}";
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));
                    page.Header().Text(title).SemiBold().FontSize(20);
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(); // Employee ID
                            columns.RelativeColumn(); // Name
                            columns.RelativeColumn(); // Campus Name
                            columns.RelativeColumn(); // Basic
                            columns.RelativeColumn(); // Allowances
                            columns.RelativeColumn(); // Gross
                            columns.RelativeColumn(); // Deductions
                            columns.RelativeColumn(); // Net Pay
                            columns.RelativeColumn(); // Pay Date
                        });

                        table.Header(header =>
                        {
                            
                            header.Cell().Text("Name").Bold();
                            header.Cell().Text("Campus Name").Bold();
                            header.Cell().Text("Basic").Bold();
                            header.Cell().Text("Allowances").Bold();
                            header.Cell().Text("Gross").Bold();
                            header.Cell().Text("Deductions").Bold();
                            header.Cell().Text("Net Pay").Bold();
                            header.Cell().Text("Pay Date").Bold();
                        });

                        foreach (var item in campus)
                        {
                            
                            table.Cell().Text(item.Name ?? "");
                            table.Cell().Text(item.CampusName ?? "");
                            table.Cell().Text(item.Basic.ToString("C"));
                            table.Cell().Text(item.Allowances.ToString("C"));
                            table.Cell().Text(item.Gross.ToString("C"));
                            table.Cell().Text(item.Deductions.ToString("C"));
                            table.Cell().Text(item.NetPay.ToString("C"));
                            
                        }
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

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return await Task.FromResult(stream.ToArray());
        }
        //PDF BankSchedule Export
        private byte[] ExportTable<T>(List<T> data, DateTime period, string title, string[] headers, Func<T, object[]> mapRow)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Title
                    page.Header().Text(title).SemiBold().FontSize(16).AlignCenter();

                    page.Content().Table(table =>
                    {
                        // Define columns
                        table.ColumnsDefinition(columns =>
                        {
                            foreach (var _ in headers)
                                columns.RelativeColumn();
                        });

                        // Table header
                        table.Header(header =>
                        {
                            foreach (var h in headers)
                            {
                                header.Cell()
                                      .Background(Colors.Grey.Lighten3)
                                      .Padding(5)
                                      .Text(h)
                                      .Bold();
                            }
                        });

                        // Table rows
                        foreach (var item in data)
                        {
                            var values = mapRow(item);
                            foreach (var value in values)
                            {
                                table.Cell()
                                     .Padding(5)
                                     .Text(value?.ToString() ?? "");
                            }
                        }
                    });

                    // Footer (optional)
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





        public Task<byte[]> ExportBankScheduleSimpleToPdf(List<BankScheduleSimpleViewModel> data, DateTime period)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // Header
                    page.Header().AlignCenter().Column(col =>
                    {
                        col.Item().Text("ISOLOG GROUP OF SCHOOLS").Bold().FontSize(14).AlignCenter();
                        col.Item().Text($"Bank Schedule (Simple)").Bold().FontSize(13).AlignCenter();
                        col.Item().Text($"Period: {period:MMMM yyyy}").FontSize(12).AlignCenter();
                    });

                    // Table
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(80);   // Emp No
                            cols.RelativeColumn();     // Name
                            cols.ConstantColumn(100);  // Acct #
                            cols.ConstantColumn(80);   // Bank
                            cols.ConstantColumn(100);  // Net Pay
                            cols.ConstantColumn(80);   // Date
                        });

                        // Header Row
                        table.Header(header =>
                        {
                            header.Cell().Text("Emp No").Bold();
                            header.Cell().Text("Name").Bold();
                            header.Cell().Text("Acct #").Bold();
                            header.Cell().Text("Bank").Bold();
                            header.Cell().AlignRight().Text("Net Pay").Bold();
                            header.Cell().AlignRight().Text("Date").Bold();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Text(item.EmpNumber);
                            table.Cell().Text(item.EmployeeName);
                            table.Cell().Text(item.AccountNumber);
                            table.Cell().Text(item.BankName);
                            table.Cell().AlignRight().Text(item.NetPay.ToString("N2"));
                            table.Cell().AlignRight().Text(item.Date.ToString("MMM yyyy"));
                        }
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


        public Task<byte[]> ExportBankScheduleDetailedToPdf(List<BankScheduleDetailedViewModel> data, DateTime period)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // Header
                    page.Header().AlignCenter().Column(col =>
                    {
                        col.Item().Text("ISOLOG GROUP OF SCHOOLS").Bold().FontSize(14).AlignCenter();
                        col.Item().Text($"Bank Schedule (Simple)").Bold().FontSize(13).AlignCenter();
                        col.Item().Text($"Period: {period:MMMM yyyy}").FontSize(12).AlignCenter();
                    });

                    // Table
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(80);   // Emp No
                            cols.RelativeColumn();     // Name
                            cols.ConstantColumn(100);  // Acct #
                            cols.ConstantColumn(80);   // Bank
                            cols.ConstantColumn(80); // Gross Pay
                            cols.ConstantColumn(80); // Deductions
                            cols.ConstantColumn(100);  // Net Pay
                            cols.ConstantColumn(80);   // Date
                            
                           
                        });

                        // Header Row
                        table.Header(header =>
                        {
                            header.Cell().Text("Emp No").Bold();
                            header.Cell().Text("Name").Bold();
                            header.Cell().Text("Acct #").Bold();
                            header.Cell().Text("Bank").Bold();
                            header.Cell().Text("Gross Pay").Bold();
                            header.Cell().Text("Deductions").Bold();
                            header.Cell().AlignRight().Text("Net Pay").Bold();
                            header.Cell().AlignRight().Text("Date").Bold();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Text(item.EmpNumber);
                            table.Cell().Text(item.EmployeeName);
                            table.Cell().Text(item.AccountNumber);
                            table.Cell().Text(item.BankName);
                            table.Cell().AlignRight().Text(item.GrossPay.ToString("N2"));
                            table.Cell().AlignRight().Text(item.Deductions.ToString("N2"));
                            table.Cell().AlignRight().Text(item.NetPay.ToString("N2"));
                            table.Cell().AlignRight().Text(item.Date.ToString("MMM yyyy"));
                        }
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

        public Task<byte[]> ExportCashScheduleSimpleToPdf(List<CashScheduleSimpleViewModel> data, DateTime period)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // Header
                    page.Header().AlignCenter().Column(col =>
                    {
                        col.Item().Text("ISOLOG GROUP OF SCHOOLS").Bold().FontSize(14).AlignCenter();
                        col.Item().Text($"Bank Schedule (Simple)").Bold().FontSize(13).AlignCenter();
                        col.Item().Text($"Period: {period:MMMM yyyy}").FontSize(12).AlignCenter();
                    });

                    // Table
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(80);   // Emp No
                            cols.RelativeColumn();     // Name
                            //cols.ConstantColumn(100);  // Acct #
                            //cols.ConstantColumn(80);   // Bank
                            cols.ConstantColumn(100);  // Net Pay
                            cols.ConstantColumn(80);   // Date
                        });

                        // Header Row
                        table.Header(header =>
                        {
                            header.Cell().Text("Emp No").Bold();
                            header.Cell().Text("Name").Bold();
                            //header.Cell().Text("Acct #").Bold();
                            //header.Cell().Text("Bank").Bold();
                            header.Cell().AlignRight().Text("Net Pay").Bold();
                            header.Cell().AlignRight().Text("Date").Bold();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Text(item.EmpNumber);
                            table.Cell().Text(item.EmployeeName);
                            //table.Cell().Text(item.AccountNumber);
                            //table.Cell().Text(item.BankName);
                            table.Cell().AlignRight().Text(item.NetPay.ToString("N2"));
                            table.Cell().AlignRight().Text(item.Date.ToString("MMM yyyy"));
                        }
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

        public Task<byte[]> ExportCashScheduleDetailedToPdf(List<CashScheduleDetailedViewModel> data, DateTime period)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // Header
                    page.Header().AlignCenter().Column(col =>
                    {
                        col.Item().Text("ISOLOG GROUP OF SCHOOLS").Bold().FontSize(14).AlignCenter();
                        col.Item().Text($"Bank Schedule (Simple)").Bold().FontSize(13).AlignCenter();
                        col.Item().Text($"Period: {period:MMMM yyyy}").FontSize(12).AlignCenter();
                    });

                    // Table
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(80);   // Emp No
                            cols.RelativeColumn();     // Name
                            //cols.ConstantColumn(100);  // Acct #
                            //cols.ConstantColumn(80);   // Bank
                            cols.ConstantColumn(80); // Gross Pay
                            cols.ConstantColumn(80); // Deductions
                            cols.ConstantColumn(100);  // Net Pay
                            cols.ConstantColumn(80);   // Date


                        });

                        // Header Row
                        table.Header(header =>
                        {
                            header.Cell().Text("Emp No").Bold();
                            header.Cell().Text("Name").Bold();
                            //header.Cell().Text("Acct #").Bold();
                            //header.Cell().Text("Bank").Bold();
                            header.Cell().Text("Gross Pay").Bold();
                            header.Cell().Text("Deductions").Bold();
                            header.Cell().AlignRight().Text("Net Pay").Bold();
                            header.Cell().AlignRight().Text("Date").Bold();
                        });

                        foreach (var item in data)
                        {
                            table.Cell().Text(item.EmpNumber);
                            table.Cell().Text(item.EmployeeName);
                            //table.Cell().Text(item.AccountNumber);
                            //table.Cell().Text(item.BankName);
                            table.Cell().AlignRight().Text(item.GrossPay.ToString("N2"));
                            table.Cell().AlignRight().Text(item.Deductions.ToString("N2"));
                            table.Cell().AlignRight().Text(item.NetPay.ToString("N2"));
                            table.Cell().AlignRight().Text(item.Date.ToString("MMM yyyy"));
                        }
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


        public async Task<byte[]> ExportMonthlyPayslipsToPdf(List<PayslipViewModel> payslips, DateTime month)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Payslips for {month:MMMM yyyy}").Bold().FontSize(16);
                        foreach (var slip in payslips)
                        {
                            col.Item().Text($"Employee: {slip.EmployeeName}, Net Pay: {slip.NetPay:C}");
                        }
                    });
                });
            });

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            var pdfBytes = stream.ToArray();

            // Save to file system (optional for MAUI)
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

        public async Task<byte[]> ExportLoanReportsToPdf(List<LoanReportViewModel> loanReports, DateTime from, DateTime to)
        {
            var title = $"Loan Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}";
            return await ExportToPdfAsync(loanReports, title);
        }

       

        public async Task<byte[]> ExportCooperativeContributionsToPdf(IEnumerable<CooperativeContributionViewModel> data, DateTime period)
        {
            var title = $"Cooperative Contributions - {period:MMMM yyyy}";
            return await ExportToPdfAsync(data, title);
        }

        public async Task<byte[]> ExportTaxDeductionsToPdf(IEnumerable<TaxDeductionViewModel> data, DateTime fromDate, DateTime toDate)
        {
            var title = $"Tax Deductions - {fromDate:dd MMM yyyy} to {toDate:dd MMM yyyy}";
            return await ExportToPdfAsync(data, title);
        }
        

        public Task<byte[]> ExportCashScheduleDetailedToPdf(IEnumerable<CashScheduleDetailedViewModel> data, DateTime period)
        {
            throw new NotImplementedException();
        }

        public Task<List<BankScheduleSimpleViewModel>> GetBankScheduleSimpleAsync(DateTime period, int campusId)
        {
            throw new NotImplementedException();
        }

        public Task<List<BankScheduleDetailedViewModel>> GetBankScheduleDetailedAsync(DateTime period, int campusId)
        {
            throw new NotImplementedException();
        }

        public Task<List<CashScheduleSimpleViewModel>> GetCashScheduleSimpleAsync(DateTime period, int campusId)
        {
            throw new NotImplementedException();
        }

        public Task<List<CashScheduleDetailedViewModel>> GetCashScheduleDetailedAsync(DateTime period, int campusId)
        {
            throw new NotImplementedException();
        }

        public Task<byte[]> ExportIncomeDetailsToPdfAsync(List<FinancialIncomeDetailViewModel> data, DateTime from, DateTime to)
        {
            throw new NotImplementedException();
        }

        public Task<byte[]> ExportExpenditureDetailToPdfAsync(List<FinancialExpenditureDetailViewModel> data, DateTime from, DateTime to)
        {
            throw new NotImplementedException();
        }

        byte[] IPdfExportService.ExportTable<T>(List<T> data, DateTime period, string title, string[] headers, Func<T, object[]> mapRow)
        {
            throw new NotImplementedException();
        }

       

        public byte[] ExportFinancialSummaryToPdf(FinancialSummaryViewModel data, DateTime from, DateTime to)
        {
            var title = $"Financial Summary from {from:dd MMM yyyy} to {to:dd MMM yyyy}";

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text(title).SemiBold().FontSize(16).AlignCenter();

                    page.Content().Column(col =>
                    {
                        void AddRow(string label, string value)
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Padding(5).Text(label).Bold();
                                row.RelativeItem().Padding(5).Text(value);
                            });
                        }

                        AddRow("Campus", data.CampusName);
                        AddRow("Total Income", data.TotalIncome.ToString("C"));
                        AddRow("Total Expenditure", data.TotalExpenditure.ToString("C"));
                        AddRow("Surplus", data.Surplus.ToString("C"));
                        AddRow("Deficit", data.Deficit.ToString("C"));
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

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return stream.ToArray();
        }
        public byte[] ExportFinancialSummary(FinancialSummaryViewModel summary, DateTime from, DateTime to)
        {
            var title = $"Financial Summary Report from {from:dd MMM yyyy} to {to:dd MMM yyyy}";

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text(title).SemiBold().FontSize(16).AlignCenter();

                    page.Content().Column(column =>
                    {
                        void AddRow(string label, string value)
                        {
                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Padding(5).Text(label).Bold();
                                row.RelativeItem().Padding(5).Text(value);
                            });
                        }

                        AddRow("Total Income", summary.TotalIncome.ToString("C"));
                        AddRow("Total Expenditure", summary.TotalExpenditure.ToString("C"));

                        var balance = summary.TotalIncome - summary.TotalExpenditure;
                        AddRow("Surplus/Deficit", balance.ToString("C"));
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

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return stream.ToArray();
        }

    }
}


