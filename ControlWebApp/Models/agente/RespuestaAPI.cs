using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Web;

namespace Angle.Models.agente
{
    public class RespuestaAPI
    {
        public RespuestaAPI() {
            Parametros = new List<DuplaKiosko>();
            Errores = new List<string>();
            TieneErrores = false;
        }

        public double Tiempo { get; set; }

        public List<DuplaKiosko> Parametros { get; set; }

        public bool TieneErrores { get; set; }

        public List<string> Errores { get; set; }

    }
}