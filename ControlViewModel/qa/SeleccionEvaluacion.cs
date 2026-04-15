using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.qa
{
    public class SeleccionEvaluacion
    {
        
        public SeleccionEvaluacion() {
            Defectos = new List<DefectosSeleccionQA>();
      
        }

        public int Id { get; set; }

        public int IdCaja { get; set; }

        public int IdExpediente { get; set; }

        public string Caja { get; set; }

        public string Expediente { get; set; }

        public bool Defecto { get; set; }

        public bool Finalizado { get; set; }

        [MaxLength(500)]
        public string Comentario { get; set; }

        public List<DefectosSeleccionQA> Defectos { get; set; }
    }
}
