using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel.kpi
{
    public class IndicatorType
    {
        public IndicatorType() {
            this.Indicators = new HashSet<Indicator>();
        }

        [MaxLength(128)]
        public string Id { get; set; }

        [MaxLength(128)]
        [Required]
        public string Name { get; set; }

        public virtual ICollection<Indicator> Indicators { get; set; }
    }
}
