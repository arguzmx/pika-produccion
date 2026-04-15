using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DBModelSQL.DataModel.Costos
{

    [Table("TipoCosto")]
    public class TipoCosto
    {
        public TipoCosto()
        {
             
        }

        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [Required]
        [MaxLength(128)]
        [Index]
        public string CategoriaCostoId { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual CategoriaCosto CategoriaCosto { get; set; }
 
    }
}
