using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class POSTDefectoFull
    {
        public int DefectoEtapaLoteId { get; set; }

        public string IdEmpleado { get; set; }

        public string IdProyecto { get; set; }

        public string IdSitioLaboral { get; set; }

        public string IdEtapaProceso { get; set; }

        public int TipoElemento { get; set; }

        public int IdObjetoAsociado { get; set; }

        public string CodigoExterno { get; set; }

        public string IdReportadoPor { get; set; }
 

    }
}
