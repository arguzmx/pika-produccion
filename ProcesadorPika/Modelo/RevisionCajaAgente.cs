using AgenteProcesamiento.RemotoAgente;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace ProcesadorPika.Modelo
{

    public class VinculoCrudo {

        public VinculoCrudo() {
            IdExpediente = 0;
            CantidadArchivos = 0;
            Path = "";
        }

        

        public int IdExpediente { get; set; }
        public string Path { get; set; }
        public int CantidadArchivos { get; set; }
    }


    public class RevisionCajaAgente: CajaAgente
    {

        public bool Dirty { get; set; }


        public RevisionCajaAgente() {
            Vinculos = new List<VinculoCrudo>();
            Dirty = false;
        }

        [JsonProperty]
        public string LocalPath { get; set; }


        [JsonProperty]
        public List<VinculoCrudo> Vinculos;

        public void AddVinculo(int ExpedienteId, string Path , int CAntidadArchivos ) {

            VinculoCrudo v = Vinculos.Where(x => x.Path.ToUpper() == Path.ToUpper()).SingleOrDefault();

            if (v == null)
            {
                Vinculos.Add(new VinculoCrudo() { CantidadArchivos = CAntidadArchivos, IdExpediente = ExpedienteId, Path = Path });
                Dirty = true;
            }
            else {

                if (v.IdExpediente == 0 && ExpedienteId !=0) {
                    v.IdExpediente = ExpedienteId;
                }
               
                v.CantidadArchivos = CAntidadArchivos;
            }


        }
     

        public RevisionCajaAgente(CajaAgente c)
        {
            Dirty = false;
            Vinculos = new List<VinculoCrudo>();
            base.CodigoExterno = c.CodigoExterno;
            base.CodigoInterno = c.CodigoInterno;
            base.ConteoExpedientes = c.ConteoExpedientes;
            base.EstadoCaja = c.EstadoCaja;
            base.FechaAsignacion = c.FechaAsignacion;
            base.IdCaja = c.IdCaja;
            base.IdEmpleado = c.IdEmpleado;
            base.IdEtapaProceso = c.IdEtapaProceso;
            base.IdLote = c.IdLote;
            base.IdProyecto = c.IdProyecto;
            base.IdSitioLaboral = c.IdSitioLaboral;
            base.IdTipoLote = c.IdTipoLote;
            base.Indice = c.Indice;
            base.ProcesoFinalizado = c.ProcesoFinalizado;
            base.Expedientes = c.Expedientes;
            LocalPath = "";

        }
    }
}
