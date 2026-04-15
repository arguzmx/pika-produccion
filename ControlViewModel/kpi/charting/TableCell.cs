using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.charting
{
    public class TableCell
    {
        public const string ALIGN_LEFT = "left";
        public const string ALIGN_RIGHT = "right";
        public const string ALIGN_CENTER = "center";

        public string Content { get; set; }
        public string Align { get; set; }
    }
}
