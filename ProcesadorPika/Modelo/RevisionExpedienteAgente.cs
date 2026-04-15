using AgenteProcesamiento.RemotoAgente;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcesadorPika.Modelo
{
    public class RevisionExpedienteAgente : ExpedienteAgente
    {


        public RevisionExpedienteAgente()
        {
        }

        public RevisionExpedienteAgente(ExpedienteAgente expediente)
        {
            base.CodigoExterno = expediente.CodigoExterno;
            base.CodigoInterno = expediente.CodigoExterno;
            base.Contenido = expediente.CodigoExterno;
            base.Estado = expediente.Estado;
            base.IdCaja = expediente.IdCaja;
            base.IdEtapaProceso = expediente.IdEtapaProceso;
            base.IdExpediente = expediente.IdExpediente;
            base.IdProyecto = expediente.IdProyecto;
            base.IdSitioLaboral = expediente.IdSitioLaboral;
            base.Indice = expediente.Indice;
            _NuevoIndice = 0;
            _NuevoCodigoInterno = "";
            _FolderName = "";
            _FolderPath = "";
        }


        private int _NuevoIndice;

        public int NuevoIndice
        {
            get { return _NuevoIndice; }
            set { _NuevoIndice = value; }
        }


        private string _NuevoCodigoInterno;

        public string NuevoCodigoInterno
        {
            get { return _NuevoCodigoInterno; }
            set { _NuevoCodigoInterno = value; }
        }

        private string _FolderName;

        public string FolderName
        {
            get { return _FolderName; }
            set { _FolderName = value; }
        }

        private string _FolderPath;

        public string FolderPath
        {
            get { return _FolderPath; }
            set { _FolderPath = value; }
        }


    }


}
