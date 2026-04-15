using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.Tables
{
    public class TableDefinition
    {
        public List<TableColumn> Columns { get; set; }
        public string DefaultSortColumn { get; set; }
        public string DefaultSortOrder { get; set; }

        public string Caption { get; set; }

    }
}
