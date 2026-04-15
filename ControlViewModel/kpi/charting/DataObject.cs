using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.charting
{
    public class ChartDataObject
    {

        public ChartDataObject() {
            Table = new Table();
            Chart = null;
        }

        public Table Table { get; set; }

        public object Chart { get; set; }

    }
}
