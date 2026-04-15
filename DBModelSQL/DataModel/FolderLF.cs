namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FolderLF")]
    public partial class FolderLF
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int tocid { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(512)]
        public string name { get; set; }

        [StringLength(512)]
        public string Path { get; set; }
    }
}
