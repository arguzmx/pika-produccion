using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.API.model
{
    public class APIEventoAsistenciaResponse
    {
        public short Resultado { get; set; }
        public DateTime Fecha { get; set; }
        public string Error { get; set; }
    }
}