using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel.kpi
{
    public class Indicator
    {

        public Indicator() {
            this.ChartTypeId = ChartType.LABELS;
            this.TableColuns = new HashSet<IndicatorColumnDef>();
            this.QueryParameters = new HashSet<IndicatorParam>();

        }

        [MaxLength(128)]
        public string Id { get; set; }

        [MaxLength(128)]
        [Required]
        public string Name { get; set; }

        [MaxLength(500)]
        [Required]
        public string Description { get; set; }

        [MaxLength(128)]
        public string IndicatorTypeId { get; set; }



        [MaxLength(128)]
        public string Area { get; set; }

        [MaxLength(128)]
        public string Controller { get; set; }

        [MaxLength(128)]
        public string Method { get; set; }


        [Required]
        [DefaultValue(false)]
        public bool RequireJSONData { get; set; }

        [MaxLength(50)]
        public string UILibrary { get; set; }

        public string JSONDataURl { get; set; }

        [MaxLength(50)]
        [DefaultValue(ChartType.LABELS)]
        public string ChartTypeId  { get; set; }



        [Required]
        [DefaultValue(false)]
        public bool RequireUIConfig { get; set; }

        public string UIConfigURL { get; set; }


        public string ViewURL { get; set; }

        public string  SQLQuery { get; set; }

        public string Params { get; set; }

        public virtual ChartType ChartType { get; set; }
        public virtual IndicatorType IndicatorType { get; set; }

        public virtual ICollection<IndicatorColumnDef> TableColuns { get; set; }
        public virtual ICollection<IndicatorParam> QueryParameters { get; set; }
    }
}
