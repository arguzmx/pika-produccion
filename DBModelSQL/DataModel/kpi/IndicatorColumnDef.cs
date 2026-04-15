using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel.kpi
{
    public class IndicatorColumnDef
    {

        public IndicatorColumnDef() {
            IsCurrency = false;
            IsDate = false;
            IsKey = false;
            IsSearchable = false;
            IsVisible = false;
            Format = "";
            IsDefaultSort = false;
            IsXDimension = false;
            IsYDimension = false;
            IsAggregate = false;
            AggregateIndex = 0;
            DimensionIndex = 0;
            SortType = "";
        }
  

        [Required]
        [MaxLength(128)]
        [Key]
        [Column(Order = 1)]
        public string IndicatorId { get; set; }

        [Required]
        [MaxLength(128)]
        [Key]
        [Column(Order = 2)]
        public string ColumnName { get; set; }

        public string Format { get; set; }

        [Required]
        public bool IsVisible { get; set; }

        [Required]
        public bool IsSearchable { get; set; }

        [Required]
        public bool IsKey { get; set; }

        public bool IsDefaultSort  { get; set; }

        [MaxLength(10)]
        public string  SortDirection { get; set; }

        [Required]
        public bool IsDate { get; set; }

        [Required]
        public bool IsCurrency { get; set; }

        [Required]
        public bool IsXDimension { get; set; }

        [Required]
        public bool IsYDimension { get; set; }


        [Required]
        public bool IsAggregate { get; set; }

        public string AggregateOp { get; set; }

        [Required]
        public int AggregateIndex { get; set; }

        [Required]
        public int DimensionIndex { get; set; }
        public Indicator Indicator { get; set; }

        public string SortType { get; set; }

    }
}
