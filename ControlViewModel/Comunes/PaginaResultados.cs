using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Comunes
{
    public class PaginaResultados<T>
    {
        public PaginaResultados(string CampoOrd, string DirOrd)
        {
            Resultados = new List<T>();
            ConteoFiltro = 0;
            ConteoTotal = 0;
            TamanoPagina = 0;
            PaginaActual = 0;
            DirecionOrdenamiento = DirOrd;
            CampoOrdenamiento = CampoOrd;
            Columnas = new List<string>();
        }

        public string DirecionOrdenamiento { get; set; }

        public string CampoOrdenamiento { get; set; }

        public List<string> Columnas { get; set; }

        public List<T> Resultados { get; set; }
        public int ConteoTotal { get; set; }
        public int ConteoFiltro { get; set; }
        public int TamanoPagina { get; set; }

        public int PaginaActual { get; set; }

        public int Paginas
        {
            get
            {
                if (TamanoPagina == 0)
                {
                    return 0;
                }
                else
                {
                    return (int)Math.Ceiling(((decimal)ConteoTotal / (decimal)TamanoPagina));
                }
            }
        }

    }
}
