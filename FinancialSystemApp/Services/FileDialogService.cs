using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Maui.Storage;

namespace FinancialSystemApp.Services
{
    public class FileDialogService : IFileDialogService
    {
        public async Task<string> ShowSaveFileDialogAsync(string defaultFileName, string filter, string title)
        {
            try
            {
                var memoryStream = new MemoryStream(); // Replace with your actual stream
                var result = await FileSaver.Default.SaveAsync(defaultFileName, memoryStream);

                return result.IsSuccessful ? result.FilePath : null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
