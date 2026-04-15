using DBModelSQL.DataModel.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Inventory
{
    public class InventoryTableRowUI: ActivoInventario
    {
        public string Categoria { get; set; }
        public string Tipo { get; set; }
        public string Proyecto { get; set; }
        public string Sitio { get; set; }

        public string IdProyecto { get; set; }
    }
}
