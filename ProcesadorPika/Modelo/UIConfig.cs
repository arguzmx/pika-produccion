using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcesadorPika.Modelo
{
    public class UIConfig
    {

        public UIConfig() {
            ProyectoId = "";
            TipoLoteId = "";
            LoteId = "";
            EtapaProcesoId = "";
            DistanciaSplitListaExpedientes = 0;
            DistanciaSplitMiniaturas = 0;
            DistanciaSplitPrincipal = 0;
       }

        public string UserName { get; set; }

        public string ProyectoId { get; set; }

        public string TipoLoteId { get; set; }

        public string LoteId { get; set; }

        public string EtapaProcesoId { get; set; }

        public int DistanciaSplitPrincipal { get; set; }

        public int DistanciaSplitListaExpedientes { get; set; }

        public int DistanciaSplitMiniaturas { get; set; }


    }
}
