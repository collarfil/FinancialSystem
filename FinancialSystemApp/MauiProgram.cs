using CommunityToolkit.Maui;
using FinancialSystemApp.Data;
using FinancialSystemApp.Services;
using KristofferStrube.Blazor.FileSystemAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuestPDF.Infrastructure;
using System;
using System.Globalization;

namespace FinancialSystemApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

        QuestPDF.Settings.License = LicenseType.Community;

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // Connection string (Developer edition)
        var connectionString = "Server=localhost;Database=FinancialDb;Trusted_Connection=True;TrustServerCertificate=True";

        builder.Services.AddDbContext<FinancialDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Register services
        builder.Services.AddScoped<ReportService>();
        builder.Services.AddScoped<IReportService, ReportService>();
        builder.Services.AddScoped<PdfService>();
        builder.Services.AddScoped<IPdfExportService, PdfExportService>();
        builder.Services.AddScoped<IExcelExportService, ExcelExportService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddSingleton<UserService>();
        builder.Services.AddSingleton<CurrentUserService>();
        builder.Services.AddSingleton<ICurrentUserService, CurrentUserService>();
        builder.Services.AddScoped<IBackupRestoreService, BackupRestoreService>();
        builder.Services.AddScoped<IBackupRestoreService>(sp =>
            new BackupRestoreService(
                connectionString,
                sp.GetRequiredService<ILogger<BackupRestoreService>>()));
        builder.Services.AddSingleton<IFileDialogService, FileDialogService>();
        builder.Services.AddFileSystemAccessService();
        builder.Services.AddSingleton<IBackupService>(sp =>
            new BackupService("Server=localhost;Database=FinancialDb;Trusted_Connection=True;TrustServerCertificate=True"));

        builder.Services.AddLogging(logging =>
        {
            logging.AddConsole();
            logging.AddDebug();
            logging.SetMinimumLevel(LogLevel.Information);
        });

        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-NG");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-NG");

        var app = builder.Build();

        // --- Safe DB initialization ---
        Task.Run(async () =>
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<FinancialDbContext>();
                db.Database.EnsureCreated();

                var userService = scope.ServiceProvider.GetRequiredService<UserService>();
                await userService.SeedAdminUserAsync();
            }
            catch (Exception ex)
            {
                var logPath = Path.Combine(AppContext.BaseDirectory, "startup_error.log");
                File.AppendAllText(logPath, $"[{DateTime.Now}] Startup error: {ex}\n");
            }
        });

        return app;
    }
}
