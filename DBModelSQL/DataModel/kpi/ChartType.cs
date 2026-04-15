using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel.kpi
{
    public class ChartType {

        public const string LABELS = "labels";
        public const string KNOBS = "knobs";
        public const string BARS_STACKED= "bars-stacked";
        public const string BARS_CATEGORIES= "bars-categories";
        public const string LINES = "lines";
        public const string PIE = "pie";
        public const string DOUGHNUT = "doughnut";
        public const string TABLE = "table";
        public const string PIVOT = "pivot";

        [MaxLength(50)]
        public string Id { get; set; }

        [MaxLength(128)]
        [Required]
        public string Name { get; set; }
    }
}
