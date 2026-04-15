using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class DTOResultadoOperacionBase    {

        public DTOResultadoOperacionBase() {
            Mensaje = "";
            Resultado = ResultadoOperacionBase.ninguno;
            Fecha = DateTime.MinValue;
        }
        public ResultadoOperacionBase Resultado { get; set; }
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; }
    }
}
