using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.Models.agente
{
    public class ExpedienteAgente
    {
        public ExpedienteAgente() {

        }

        public ExpedienteAgente(Expediente e)
        {
            this.IdExpediente = e.IdExpediente;
            this.IdProyecto = e.IdProyecto;
            this.IdSitioLaboral = e.IdSitioLaboral;
            this.IdCaja = e.IdCaja;
            this.CodigoInterno = e.CodigoInterno;
            this.CodigoExterno = e.CodigoExterno;
            this.IdEtapaProceso = e.IdEtapaProceso;
            this.Indice = e.Indice;
            this.Estado = e.Estado;
            this.Contenido = e.Contenido;
        }


        public int IdExpediente { get; set; }
        public string IdProyecto { get; set; }
        public string IdSitioLaboral { get; set; }
        public int IdCaja { get; set; }
        public string CodigoInterno { get; set; }
        public string CodigoExterno { get; set; }
        public string IdEtapaProceso { get; set; }
        public int Indice { get; set; }
        public short Estado { get; set; }
        public string Contenido { get; set; }

    }
}