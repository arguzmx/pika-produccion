using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;


namespace DBModelSQL.DataModel
{

    [Table("SeleccionQA")]
    public class SeleccionQA
    {

        public SeleccionQA() {
            ProgramadaAutomatica = false;
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(250)]
        public string Nombre { get; set; }

        [Required]
        [Index]
        public DateTime FechaCreacion { get; set; }

        public DateTime FechaCierre { get; set; }

        [Required]
        [Index]
        public EstadoProcesamiento Estado { get; set; }

        [Required]
        [Index]
        public TipoObjetoEtapa TipoElemento { get; set; }

        [Required]
        [DefaultValue(0)]
        public int Total { get; set; }

        [Required]
        [DefaultValue(0)]
        public int Muestra { get; set; }

        [Required]
        [DefaultValue(0)]
        public decimal NivelConfianza { get; set; }

        [Required]
        [DefaultValue(0)]
        public decimal ErrorEsperado { get; set; }

        [Required]
        [DefaultValue(0)]
        public decimal ExitoEsperado { get; set; }

        [Required]
        [DefaultValue(0)]
        public decimal Precision { get; set; }


        [Required]
        [DefaultValue(0.05)]
        public decimal LimiteError { get; set; }


        

        [Required]
        [StringLength(50)]
        [Index]
        public string IdEtapaProceso { get; set; }

 

        [Required]
        [StringLength(50)]
        [Index]
        public string IdProyecto { get; set; }


        [Required]
        [Index]
        public int IdLote { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [Required]
        [DefaultValue(false)]
        [Index]
        public bool ProgramadaAutomatica { get; set; }

        [JsonIgnore]
        public virtual Lote Lote { get; set; }

        [JsonIgnore]
        public virtual Empleado Empleado { get; set; }

        [JsonIgnore]
        public virtual EtapaProceso EtapaProceso { get; set; }

        [JsonIgnore]
        public virtual ICollection<ElementoSeleccionQA> ElementosSeleccionQA { get; set; }

    }
}
