using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Core.Models
{

    public class TableColumn<TItem>
    {
        public string Header { get; set; } = "";
        public Func<TItem, object> Render { get; set; } = _ => "";
    }
}

