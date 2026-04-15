using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.AnalisisModel
{
    public class OperacionUnitaria
    {
        public DateTime Fecha { get; set; }

        public string Etapa { get; set; }
        public string EtapaId { get; set; }
        public int Total { get; set; }

    }
}
