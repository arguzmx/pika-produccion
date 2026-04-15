using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.charting
{
    public class TableRow
    {
        public TableRow() {
            Cells = new List<TableCell>();
            IsHeader = false;
        }

        public List<TableCell> Cells { get; set; }

        public bool IsHeader { get; set; }
    }
}
