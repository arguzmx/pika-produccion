using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class POSTDefectoCaja
    {
        public int IdCaja { get; set; }
        public int TipoDefectoId { get; set; }
        public string IdEtapa { get; set; }
    }
}
