using BingoStockManagement.Entities;
using BingoStockManagement.Forms;
using BingoStockManagement.Manager;
using Microsoft.Data.Sqlite;
using QuestPDF.Infrastructure;
using System.Text;

namespace BingoStockManagement;

internal static class Program
{
    public static DatabaseConnection connection = DatabaseConnection.Instance;
    public static IEnumerable<StockInOutSummary> listSummary = default!;
    public static Dictionary<int, StockInOutSummary>? _productLookup = null;
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        DatabaseConnection dbConnection = DatabaseConnection.Instance;
        SqliteConnection Connection = default!;
        Connection = dbConnection.GetConnection();

        // Register code pages for legacy encodings (like windows-1252)
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        QuestPDF.Settings.License = LicenseType.Community;

        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}