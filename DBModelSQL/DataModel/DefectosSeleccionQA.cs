using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;

namespace DBModelSQL.DataModel
{

    [Table("DefectosSeleccionQA")]
    public class DefectosSeleccionQA
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Index]
        public int SeleccionQAId { get; set; }

        [Required]
        [Index]
        public int ElementoSeleccionQAId { get; set; }

        [Index]
        public int? DefectoEtapaLoteId { get; set; }

        [MaxLength(500)]
        public string OtroDefecto { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

         public virtual Empleado Empleado { get; set; }

        public virtual DefectoEtapaLote DefectoEtapaLote { get; set; }
        public virtual SeleccionQA SeleccionQA { get; set; }
        public virtual ElementoSeleccionQA ElementoSeleccionQA { get; set; }

    }
}
