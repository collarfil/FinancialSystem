using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.IO;
using FinancialSystemApp.Models;
using Colors = QuestPDF.Helpers.Colors;

namespace FinancialSystemApp.Services
{
   public class PdfService
    {
        public async Task<string> GeneratePaySlipAsync(Payroll payroll)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.Content().Column(column =>
                    {
                        column.Item().Text($"Pay Slip for {payroll.Employee.Name}").FontSize(20);
                        column.Item().Text($"Month: {payroll.Month}");
                        column.Item().Text($"Basic Salary: {payroll.BasicSalary:C}");
                       
                        column.Item().Text($"Tax: {payroll.Tax:C}");
                        column.Item().Text($"Loan: {payroll.LoanPayment:C}");
                        column.Item().Text($"School Fee: {payroll.SchoolFee:C}");
                        column.Item().Text($"Net Pay: {payroll.NetPay:C}");
                    });
                });
            });

            var fileName = $"PaySlip_{payroll.Employee.Name}_{payroll.Month}.pdf";
            var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            using (var stream = File.Create(filePath))
            {
                document.GeneratePdf(stream);
            }

            return filePath; 
        }

    }
}


