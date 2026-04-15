using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Angle.Models.agente
{
    public class CajaAgente
    {
        private bool _EnEjecucion;

        public int CantidadArchivos
        {
            get;
            set;
        }

        public string CodigoExterno
        {
            get;
            set;
        }

        public string CodigoInterno
        {
            get;
            set;
        }

        public int ConteoExpedientes
        {
            get;
            set;
        }

        public bool EnEjecucion
        {
            get
            {
                return this._EnEjecucion;
            }
            set
            {
                this._EnEjecucion = value;
            }
        }

        public short Estado
        {
            get;
            set;
        }

        public short EstadoCaja
        {
            get;
            set;
        }

        public List<ExpedienteAgente> Expedientes
        {
            get;
            set;
        }

        public DateTime? FechaAsignacion
        {
            get;
            set;
        }

        public int IdCaja
        {
            get;
            set;
        }

        public string IdEmpleado
        {
            get;
            set;
        }

        public int IdEstadoActual
        {
            get;
            set;
        }

        public string IdEtapaProceso
        {
            get;
            set;
        }

        public int IdHistorialProceso
        {
            get;
            set;
        }

        public int IdInstanciaPlugin
        {
            get;
            set;
        }

        public int? IdLote
        {
            get;
            set;
        }

        public string IdPlugin
        {
            get;
            set;
        }

        public string IdProyecto
        {
            get;
            set;
        }

        public string IdSitioLaboral
        {
            get;
            set;
        }

        public string IdTipoLote
        {
            get;
            set;
        }

        public int Indice
        {
            get;
            set;
        }

        public bool ProcesoFinalizado
        {
            get;
            set;
        }

        public string Ruta
        {
            get;
            set;
        }

        public CajaAgente()
        {
            this.Expedientes = new List<ExpedienteAgente>();
        }

        public CajaAgente(Caja c)
        {
            this.Expedientes = new List<ExpedienteAgente>();
            this.IdCaja = c.IdCaja;
            this.IdProyecto = c.IdProyecto;
            this.IdSitioLaboral = c.IdSitioLaboral;
            this.IdLote = c.IdLote;
            this.IdEtapaProceso = c.IdEtapaProceso;
            this.CodigoInterno = c.CodigoInterno;
            this.CodigoExterno = c.CodigoExterno;
            this.Indice = c.Indice;
            this.IdEmpleado = c.IdEmpleado;
            this.FechaAsignacion = c.FechaAsignacion;
            this.ProcesoFinalizado = c.ProcesoFinalizado;
            this.ConteoExpedientes = c.ConteoExpedientes;
            this.EstadoCaja = c.EstadoCaja;
            this.IdTipoLote = c.IdTipoLote;
            this.EnEjecucion = false;
            this.Ruta = c.Ruta;
            this.Estado = c.EstadoCaja;
            this.CantidadArchivos = c.CantidadArchivos;
        }
    }
}