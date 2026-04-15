using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.proyectos
{
    public class ModeloMetaProduccion
    {

        public ModeloMetaProduccion()
        {
            Fin = DateTime.Now.AddDays(30);
            Inicio = DateTime.Now;
            this.Id = 0;
        }

        public ModeloMetaProduccion(string IdProyecto) {
            Fin = DateTime.Now.AddDays(30);
            Inicio = DateTime.Now;
            this.IdProyecto = IdProyecto;
            this.Id = 0;
        }

        public string IdProyecto { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; }

        public DateTime Inicio { get; set; }

        public DateTime Fin { get; set; }

        public short TipoObjeto { get; set; }

        public string TipoObjetoNombre { get; set; }

        public double Cantidad { get; set; }

    }
}
