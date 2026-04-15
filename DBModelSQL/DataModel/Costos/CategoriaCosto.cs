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

    [Table("CategoriaCosto")]
    public class CategoriaCosto
    {
        public CategoriaCosto()
        {
            Id = System.Guid.NewGuid().ToString();
            this.Tipos = new HashSet<TipoCosto>();
        }

        [MaxLength(128)]
        public string Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
 

        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<TipoCosto> Tipos { get; set; }
    }
}
