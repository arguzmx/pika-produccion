using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.API.model
{
    public class APIEventoAsistencia
    {
        public string  ProyectoId { get; set; }
        public string SitioLaboralId { get; set; }
        public bool Entrada { get; set; }
    }
}