using FinancialSystemApp.Models;
using FinancialSystemApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Services
{
    public interface IReportService
    {

        Task<List<PayrollSummaryViewModel>> GetPayrollSummaryAsync(DateTime month, int campusId = 0);
        Task<byte[]> GeneratePayrollSummaryPdfAsync(DateTime month, int campusId = 0);
        Task<List<AccountHead>> GetAllAccountsAsync();
        Task<LedgerReportViewModel> GetLedgerAsync(int accountHeadId, DateTime start, DateTime end);
        
       
      
        Task<List<PayslipViewModel>> GetPayslipsByMonthAsync(DateTime month, int campusId);
        Task<byte[]> GeneratePayslipPdfAsync(DateTime month, int campusId);
        Task<byte[]> ExportMonthlyPayslipsToPdf(List<PayslipViewModel> payslips, DateTime month, int campusId);
        
        Task<int> CleanDuplicatePayrollsAsync();

        // Loan report is based on view model, not DBSet entity
        Task<List<LoanReportViewModel>> GetLoanReportsAsync(int month, int year, int campusId = 0);
        Task<byte[]> GenerateLoanPdfAsync(int month, int year, int campusId = 0);
                       
        // Cooperative contributions with date range filtering
        Task<List<CooperativeContributionViewModel>> GetCooperativeContributionsAsync(DateTime from, DateTime to);
        Task<List<CooperativeContributionViewModel>> GetAllCooperativeContributionsAsync();
        Task<List<CooperativeContributionViewModel>> GetCooperativeContributionsByMonthAsync(DateTime selectedMonth);

        // Tax deductions with date range filtering
        Task<List<TaxDeductionViewModel>> GetTaxDeductionsAsync();
        Task<List<TaxDeductionViewModel>> GetTaxDeductionsAsync(DateTime fromDate, DateTime toDate);

        // Add other methods as necessary
        Task<List<CampusPayrollReportViewModel>> GetCampusPayrollReportAsync(DateTime from, DateTime to);
       // Task<List<CombinedPayrollViewModel>> GetCombinedPayrollAsync(DateTime from, DateTime to);
        Task<List<DeductionBreakdownReportViewModel>> GetDeductionBreakdownReportAsync(DateTime from, DateTime to);
       
        
        
        Task<List<PettyCashReportViewModel>> GetPettyCashReportAsync(DateTime from, DateTime to);
        Task<List<VoucherReportViewModel>> GetVoucherReportAsync(DateTime from, DateTime to);
        Task<byte[]> GenerateLoanPdfAsync(DateTime fromDate, DateTime toDate);

        //Schedule
        //Task<List<BankScheduleSimpleViewModel>> GetBankScheduleSimpleAsync(DateTime period, int campusId);
        //Task<List<BankScheduleDetailedViewModel>> GetBankScheduleDetailedAsync(DateTime period, int campusId);
        //Task<List<CashScheduleSimpleViewModel>> GetCashScheduleSimpleAsync(DateTime period, int campusId);
        //Task<List<CashScheduleDetailedViewModel>> GetCashScheduleDetailedAsync(DateTime period, int campusId);

        //Task<byte[]> GenerateBankSchedulePdfAsync(DateTime period, int campusId, bool detailed);
        //Task<byte[]> GenerateCashSchedulePdfAsync(DateTime period, int campusId, bool detailed);

        //Task<byte[]> ExportBankScheduleExcelAsync(DateTime period, int campusId, bool detailed);
        //Task<byte[]> ExportCashScheduleExcelAsync(DateTime period, int campusId, bool detailed);
       
        //Task<byte[]> ExportBankScheduleSimpleToExcelAsync(List<BankScheduleSimpleViewModel> data, DateTime period);
        //Task<byte[]> ExportBankScheduleDetailedToExcelAsync(List<BankScheduleDetailedViewModel> data, DateTime period);
        //Task<byte[]> ExportCashScheduleSimpleToExcelAsync(List<CashScheduleSimpleViewModel> data, DateTime period);
        //Task<byte[]> ExportCashScheduleDetailedToExcelAsync(List<CashScheduleDetailedViewModel> data, DateTime period);
        //Tax Deduction
        Task<List<TaxDeductionViewModel>> GetTaxDeductionsAsync(DateTime from, DateTime to, int campusId1, int campusId2);
        Task<byte[]> GenerateTaxDeductionPdfAsync(DateTime from, DateTime to, int campusId1, int campusId2);

        //Financials
        Task<List<FinancialIncomeDetailViewModel>> GetIncomeDetailsAsync(DateTime from, DateTime to, int campusId);
        Task<List<FinancialExpenditureDetailViewModel>> GetExpenditureDetailsAsync(DateTime from, DateTime to, int campusId);
        Task<FinancialSummaryViewModel> GetFinancialSummaryAsync(DateTime from, DateTime to, int campusId);
        
        // Export
        Task<byte[]> ExportIncomeDetailsToPdfAsync(List<FinancialIncomeDetailViewModel> data, DateTime from, DateTime to);
        Task<byte[]> ExportFinancialSummaryToPdfAsync(DateTime from, DateTime to, int campusId); 
        Task<byte[]> ExportExpenditureDetailToPdfAsync(List<FinancialExpenditureDetailViewModel> data, DateTime from, DateTime to);
        //Income & Expenditure
        Task<List<IncomeExpenditureAnalysisViewModel>> GetIncomeExpenditureAnalysisAsync(int campusId, DateTime start, DateTime end);
        Task<byte[]> ExportIncomeExpenditureAnalysisToPdfAsync(List<IncomeExpenditureAnalysisViewModel> data, DateTime start, DateTime end);
        Task<byte[]> ExportIncomeExpenditureAnalysisToExcelAsync(List<IncomeExpenditureAnalysisViewModel> data, DateTime start, DateTime end);
        Task<byte[]> ExportFinancialSummaryToExcelAsync(FinancialSummaryViewModel data);
        //Payment Schedule Logic
        //Task<byte[]> ExportPaymentScheduleToPdfAsync(string mode, string viewType, DateTime period, int campusId);
        //Task<byte[]> ExportPaymentScheduleToExcelAsync(string mode, string viewType, DateTime period, int campusId);
        Task<byte[]> ExportPayrollSummaryToExcelAsync(DateTime month, int campusId = 0);
        //Co-operative Contributions
        Task<byte[]> ExportCooperativeContributionToPdfAsync(List<CooperativeContributionViewModel> data, DateTime start, DateTime end);
        Task<byte[]> ExportCooperativeContributionToExcelAsync(List<CooperativeContributionViewModel> data, DateTime start, DateTime end);
        Task<byte[]> ExportTaxDeductionsToExcelAsync(List<TaxDeductionViewModel> data, DateTime from, DateTime to, string campus1Name, string campus2Name);
        byte[] ExportTaxDeductionsToPdf(List<TaxDeductionViewModel> data, DateTime from, DateTime to, string campus1Name, string campus2Name);
        //Task<byte[]> ExportTaxDeductionsToExcelAsync(List<TaxDeductionViewModel> data, DateTime from, DateTime to, string campus1Name, string campus2Name);


        // Combined and Campus Payroll
      
        // Combined Payroll Report
        Task<List<CombinedPayrollViewModel>> GetCombinedPayrollReportAsync(DateTime month, int campusId = 0);
        Task<byte[]> GenerateCombinedPayrollPdfAsync(DateTime month, int campusId = 0);
        Task<byte[]> ExportCombinedPayrollToExcelAsync(DateTime month, int campusId = 0);

        // Campus Payroll Report
        Task<List<CampusPayrollReportViewModel>> GetCampusPayrollReportAsync(DateTime month, int campusId);
        Task<byte[]> GenerateCampusPayrollPdfAsync(DateTime month, int campusId);
        Task<byte[]> ExportCampusPayrollToExcelAsync(DateTime month, int campusId);

       

        // Payment schedule methods
        Task<List<BankScheduleSimpleViewModel>> GetBankScheduleSimpleAsync(DateTime month, int campusId = 0);
        Task<List<BankScheduleDetailedViewModel>> GetBankScheduleDetailedAsync(DateTime month, int campusId = 0);
        Task<List<CashScheduleSimpleViewModel>> GetCashScheduleSimpleAsync(DateTime month, int campusId = 0);
        Task<List<CashScheduleDetailedViewModel>> GetCashScheduleDetailedAsync(DateTime month, int campusId = 0);

        // Export methods for payment schedules
        Task<byte[]> ExportPaymentScheduleToPdfAsync(string paymentMode, string viewType, DateTime month, int campusId = 0);
        Task<byte[]> ExportPaymentScheduleToExcelAsync(string paymentMode, string viewType, DateTime month, int campusId = 0);
    }

}



