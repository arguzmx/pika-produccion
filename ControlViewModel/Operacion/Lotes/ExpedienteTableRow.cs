using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion.Lotes
{
    public class ExpedienteTableRow
    {
        public ExpedienteTableRow() {
            Filtered = false;
        }

        public int IdExpediente { get; set; }
        public string CodigoInterno { get; set; }
        public int? ConteoArchivos { get; set; }
  public string Ruta { get; set; }

  public string IdImportacion { get; set; }

        public int Indice { get; set; }

        public bool Filtered { get; set; }
    }
}
