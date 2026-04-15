using ControlViewModel.kpi.charting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.ConfigModels
{
    public class OperacionesUnitariasConfigModel
    {
        public OperacionesUnitariasConfigModel() {
            Series = new List<SerieUI>();
        }

        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public List<SerieUI> Series { get; set; }

       


    }


    

}
