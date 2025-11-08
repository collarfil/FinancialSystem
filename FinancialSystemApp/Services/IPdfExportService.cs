using FinancialSystemApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Services
{
    public interface IPdfExportService
    {
        // Task<byte[]> GenerateLoanPdfAsync(DateTime fromDate, DateTime toDate);
        byte[] GenerateCooperativeContributionPdf(List<CooperativeContributionViewModel> contributions, DateTime from, DateTime to);
        Task<byte[]> ExportToPdfAsync<T>(IEnumerable<T> data, string title);
        Task<byte[]> ExportCombinedPayrollToPdf(List<CombinedPayrollViewModel> payrol, DateTime from, DateTime to);
        Task<byte[]> ExportCampusPayrollToPdf(List<CombinedPayrollViewModel> campus, DateTime from, DateTime to);
        Task<byte[]> ExportMonthlyPayslipsToPdf(List<PayslipViewModel> payslips, DateTime month);
        Task<byte[]> ExportLoanReportsToPdf(List<LoanReportViewModel> loanReports, DateTime from, DateTime to);
       // Task<byte[]> ExportBankSchedulesToPdf(IEnumerable<BankScheduleViewModel> data, DateTime period);
        Task<byte[]> ExportCooperativeContributionsToPdf(IEnumerable<CooperativeContributionViewModel> data, DateTime period);
        Task<byte[]> ExportTaxDeductionsToPdf(IEnumerable<TaxDeductionViewModel> data, DateTime fromDate, DateTime toDate);
        

        //Schedule
        Task<List<BankScheduleSimpleViewModel>> GetBankScheduleSimpleAsync(DateTime period, int campusId);
        Task<List<BankScheduleDetailedViewModel>> GetBankScheduleDetailedAsync(DateTime period, int campusId);
        Task<List<CashScheduleSimpleViewModel>> GetCashScheduleSimpleAsync(DateTime period, int campusId);
        Task<List<CashScheduleDetailedViewModel>> GetCashScheduleDetailedAsync(DateTime period, int campusId);

        Task<byte[]> ExportBankScheduleSimpleToPdf(List<BankScheduleSimpleViewModel> data, DateTime period);
        Task<byte[]> ExportBankScheduleDetailedToPdf(List<BankScheduleDetailedViewModel> data, DateTime period);
        Task<byte[]> ExportCashScheduleSimpleToPdf(List<CashScheduleSimpleViewModel> data, DateTime period);
        Task<byte[]> ExportCashScheduleDetailedToPdf(List<CashScheduleDetailedViewModel> data, DateTime period);
        byte[] ExportTaxDeductionsToPdf(List<TaxDeductionViewModel> data, DateTime from, DateTime to);
        //Income & Expenditure
       // Task<byte[]> ExportFinancialSummaryToPdf(FinancialSummaryViewModel data, DateTime from, DateTime to);
        Task<byte[]> ExportFinancialIncomeToPdf(List<FinancialIncomeDetailViewModel> data, DateTime from, DateTime to);
        Task<byte[]> ExportFinancialExpenditureToPdf(List<FinancialExpenditureDetailViewModel> data, DateTime from, DateTime to);
        Task<byte[]> ExportIncomeDetailsToPdfAsync(List<FinancialIncomeDetailViewModel> data, DateTime from, DateTime to);
        Task<byte[]> ExportExpenditureDetailToPdfAsync(List<FinancialExpenditureDetailViewModel> data, DateTime from, DateTime to);
        byte[] GenerateTaxDeductionPdf(List<TaxDeductionViewModel> deductions, DateTime from, DateTime to);
        //Export Financials to Pdf
        byte[] ExportTable<T>(List<T> data, DateTime period, string title, string[] headers, Func<T, object[]> mapRow);
        byte[] ExportIncomeDetailsToPdf(List<FinancialIncomeDetailViewModel> data, DateTime from, DateTime to);
        byte[] ExportExpenditureDetailToPdf(List<FinancialExpenditureDetailViewModel> data, DateTime from, DateTime to);
        byte[] ExportFinancialSummaryToPdf(FinancialSummaryViewModel data, DateTime from, DateTime to);
        
            //byte[] ExportTable<T>(List<T> data, DateTime period, string title, string[] headers, Func<T, object[]> mapRow);
       

    }

}


