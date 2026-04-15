namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EstadoActualObjeto")]
    public partial class EstadoActualObjeto
    {
    
        public EstadoActualObjeto() {
            UltimoIntento = DateTime.Now;
            Reintentos = 0;
            EsperaReintento = false;
        }

        public int EstadoActualObjetoId { get; set; }

        public int TipoObjetoAplicable { get; set; }

        public int IdObjetoAsociado { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        public DateTime FechaAsignacionEstado { get; set; }

        public short EstadoProceso { get; set; }


        [DefaultValue(0)]
        public int Reintentos { get; set; }

        
        public DateTime? UltimoIntento { get; set; }

        
        public DateTime? SiguienteIntento { get; set; }


        public string Error { get; set; }

        [Required]
        public bool EsperaReintento { get; set; }

        [StringLength(50)]
        public string IdEmpleado { get; set; }

        public virtual EtapaProceso EtapaProceso { get; set; }

        

    }
}
