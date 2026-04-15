using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel
{
    public class ConfiguracionSistema
    {
        [Required]
        [Key]
        [MaxLength(50)]
        public string Clave { get; set; }

        [Required]
        [MaxLength(50)]
        public string Etiqueta { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        public string Valor { get; set; }


    }
}
