using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Horarios
{
    public class HorarioTableRow
    {
        public HorarioTableRow() {
            Dias = new List<DiaLaboralTableRow>();
        }

        public int Id { get; set; }
        public string Nombre { get; set; }

        public List<DiaLaboralTableRow> Dias { get; set; }

    }
}
