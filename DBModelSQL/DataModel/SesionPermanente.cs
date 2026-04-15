using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel
{
    [Table("SesionPermanente")]
    public class SesionPermanente
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(128)]
        public string UserLogin { get; set; }

        [MaxLength(128)]
        public string UserId { get; set; }

        [MaxLength(128)]
        public string Token { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string DispositivoId { get; set; }

        [Required]
        [DefaultValue(false)]
        public bool Keep { get; set; }

    }
}
