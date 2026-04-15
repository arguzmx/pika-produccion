using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecargaSEG.infra
{
    public class Monitoreable
    {
        public delegate void InfoEventHandler(object sender, EventInfo e);
        public event InfoEventHandler EventInfo;

        public delegate void CambioStatusEventHandler(object sender, EventCambioEstado e);
        public event CambioStatusEventHandler EventCambioEstado;


        public delegate void EventoAvanceEventHandler(object sender, EventoAvance e);
        public event EventoAvanceEventHandler EventEventoAvance;


        protected virtual void RaiseEventInfo(EventInfo e)
        {
            EventInfo?.Invoke(this, e);
        }

        protected virtual void RaiseEventCambioEstado(EventCambioEstado e)
        {
            EventCambioEstado?.Invoke(this, e);
        }


        protected virtual void RaiseEventoAvance(EventoAvance e) {
            EventEventoAvance?.Invoke(this, e);
        }

    }

}
