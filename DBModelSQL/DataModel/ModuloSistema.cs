namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ModuloSistema")]
    public partial class ModuloSistema
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ModuloSistema()
        {
            ModuloSistema1 = new HashSet<ModuloSistema>();
            PermisoModulo = new HashSet<PermisoModulo>();
        }

        [Key]
        [StringLength(50)]
        public string IdModuloSistema { get; set; }

        [Required]
        [StringLength(200)]
        public string NombreModulo { get; set; }

        public bool DeSistema { get; set; }

        public bool GeneraMenu { get; set; }

        [Required]
        [StringLength(200)]
        public string Area { get; set; }

        [Required]
        [StringLength(200)]
        public string Controlador { get; set; }

        [Required]
        [StringLength(200)]
        public string Accion { get; set; }

        [Required]
        [StringLength(200)]
        public string Icono { get; set; }

        public int Indice { get; set; }

        public bool Activo { get; set; }

        [StringLength(50)]
        public string IdModuloSistemaPadre { get; set; }


        [Required]
        public bool VisibleMenu { get; set; }

        public string Descripcion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ModuloSistema> ModuloSistema1 { get; set; }

        public virtual ModuloSistema ModuloSistema2 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PermisoModulo> PermisoModulo { get; set; }
    }
}
