using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenteProcesamiento.foundation
{
    public class ExpedienteDigitalizado
    {

        public ExpedienteDigitalizado() {
            _Documentos = new List<DocumentoDigitalizado>();
        }

        public enum Estado {
            sin_error = 0, no_encontrado = 1, conteo_folders_erroneo = 2, folders_vacios = 3
        }

        public string IdCaja { get; set; }

        public string IdExpediente { get; set; }

        public string Ruta { get; set; }

        public Estado EstadoExpediente { get; set; }


        private int _Indice;

        public int Indice
        {
            get { return _Indice; }
            set { _Indice = value; }
        }


        private List<DocumentoDigitalizado> _Documentos;

        public List<DocumentoDigitalizado> Documentos
        {
            get { return _Documentos; }
            set { _Documentos = value; }
        }


    }

    public class DocumentoDigitalizado{

        public DocumentoDigitalizado() {
            _Paginas = new List<FileInfo>();
        }

        public enum Estado
        {
            sin_error = 0, sin_contenido = 2
        }

        private List<FileInfo> _Paginas;

        public List<FileInfo> Paginas
        {
            get { return _Paginas; }
            set { _Paginas = value; }
        }

        public Estado EstadoDocumento { get; set; }

        public string Ruta { get; set; }

        public string NOmbre { get; set; }

        public int Indice { get; set; }

    }
    

}
