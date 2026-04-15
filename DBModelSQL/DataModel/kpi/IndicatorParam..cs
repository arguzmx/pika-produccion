using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel.kpi
{
    public class IndicatorParam
    {
        [Required]
        [MaxLength(128)]
        [Key]
        [Column(Order = 1)]
        public string IndicatorId { get; set; }

        [Required]
        [MaxLength(128)]
        [Key]
        [Column(Order = 2)]
        public string ParamName { get; set; }


        [MaxLength(128)]
         public string DefaultValue { get; set; }


    }
}
