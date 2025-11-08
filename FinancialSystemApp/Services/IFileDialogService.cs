using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Services
{
    public interface IFileDialogService
    {
        Task<string> ShowSaveFileDialogAsync(string defaultFileName, string filter, string title);
    }

}
