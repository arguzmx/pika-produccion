using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.qa
{
    public class POSTSeleccionQA
    {
        public int Id { get; set; }
        public int[] Defectos { get; set; }
        public string Otro { get; set; }
        public bool Finalizado { get; set; }
    }
}
