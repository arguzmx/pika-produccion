using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecargaSEG.infra
{
    public class EventInfo: EventArgs
    {
        public string Texto { get; set; }
        public DateTime Fecha { get; set; }
        public object Data { get; set; }

        public TipoInfo Tipo { get; set; }

        public string  ThreadId { get; set; }

    }


    public class EventCambioEstado : EventArgs
    {
        public EstadoImportacion Estado { get; set; }
        public DateTime Fecha { get; set; }
        public object Data { get; set; }
        public string Descripcion { get; set; }
        public string ThreadId { get; set; }

    }
}
