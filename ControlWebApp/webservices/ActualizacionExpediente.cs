using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.webservices
{
    public class ActualizacionExpediente
    {
         
        public long IdExpediente { get; set; }
        public int Indice { get; set; }
        public string Codigo { get; set; }

        public string Path { get; set; }

        public int filecount { get; set; }

        public string Localizacion { get; set; }

    }
}