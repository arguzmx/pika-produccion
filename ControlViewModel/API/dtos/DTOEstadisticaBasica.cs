using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class DTOEstadisticaBasica
    {

        public DTOEstadisticaBasica() {
            ObjetosUnicos = new List<DTOObjetoEstadistica>();
        }
        public string Etiqueta { get; set; }
        public decimal Valor { get; set; }

        public List<DTOObjetoEstadistica> ObjetosUnicos { get; set; }

    }


    public class DTOObjetoEstadistica {
        public string Etiqueta { get; set; }
        public DateTime Fecha { get; set; }

    }
}
