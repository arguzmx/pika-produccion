using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion.Lotes
{
    public class CajaTableRow
    {
        public CajaTableRow() {
            Filtered = false;
        }

        public int IdCaja { get; set; }
        public string CodigoInterno { get; set; }

        public bool Filtered { get; set; }
    }
}
