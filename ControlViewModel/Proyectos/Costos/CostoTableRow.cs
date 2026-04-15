using DBModelSQL.DataModel.Costos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Costos
{
    public class CostoTableRow
    {
        public int Id { get; set; }
        public int TipoEntradaId { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public string Moneda { get; set; }
        public decimal Costo { get; set; }
        public bool Desechable { get; set; }
        public string TipoEntrada { get; set; }
        public string Activo { get; set; }
        public string Empleado { get; set; }
        public string NoSerie { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Rol { get; set; }
        public string CategoriaCosto { get; set; }
        public string TipoCosto { get; set; }
    }
}
