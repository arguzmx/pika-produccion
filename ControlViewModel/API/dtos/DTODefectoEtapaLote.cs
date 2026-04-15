using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class DTODefectoEtapaLote
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public int TipoElemento { get; set; }

        public string IdTipoLote { get; set; }

        public string IdEtapaProceso { get; set; }
    }
}
