using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel.kpi
{
    public class UserDashboardKPI
    {

        public int Id { get; set; }

        [Required]
        [MaxLength(128)]
        public string IndicatorId { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        public int Height { get; set; }

        public int Width { get; set; }

        public int X { get; set; }

        public int Y { get; set; }
        public string Title { get; set; }
        public string Params { get; set; }

        public string CachedChart { get; set; }
        public string CachedTable { get; set; }

        public Empleado Empleado { get; set; }

        public Proyecto Proyecto { get; set; }
        public Indicator Indicator { get; set; }

    }
}
