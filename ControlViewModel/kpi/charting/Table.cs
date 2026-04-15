using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.charting
{
    public class Table
    {
        public Table() {
            Rows = new List<TableRow>();
        }
        public List<TableRow> Rows { get; set; }
    }
}
