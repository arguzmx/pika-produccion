using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class DTOEtapaProceso
    {

        public string IdTipoLote { get; set; }
        public string IdEtapaProceso { get; set; }

        public string Etapa { get; set; }

        public int Indice { get; set; }
        public short TipoObjetoAplicable { get; set; }

    }
}
