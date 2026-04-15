using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace DBModelSQL.DataModel
{
    [Table("ElementoSeleccionQA")]
    public class ElementoSeleccionQA
    {
        public ElementoSeleccionQA() {
            Finalizado = false;
            Defecto = false;
            Actualizacion = DateTime.Now;
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [Index]
        public int SeleccionQAId { get; set; }

       
        public int? IdCaja { get; set; }

   
        public int? IdExpediente { get; set; }

        public bool Defecto { get; set; }

        public bool Finalizado { get; set; }

        [MaxLength(500)]
        public string Comentario { get; set; }

        public DateTime Actualizacion { get; set; }

        public virtual SeleccionQA SeleccionQA { get; set; }
    }
}
