using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DBModelSQL.DataModel.WF.Security
{

    [Table("WFClient")]
    public class WFClient
    {

        public WFClient() {
            this.Etapas = new HashSet<EtapaProceso>();
            this.TiposLote = new HashSet<TipoLote>();

        }


        /// <summary>
        /// Indetificador único del dispositivo de workflow
        /// </summary>

        ///         [Required]
        [Required]
        [StringLength(50)]
        public string Id { get; set; }

        /// <summary>
        /// NOmbre del dispositivo
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        public OSTarget Target { get; set; }

        /// <summary>
        /// Identificador único del hasrdware
        /// </summary>
        [StringLength(100)]
        public string Fingerprint { get; set; }


        /// <summary>
        /// Estado de registro del cliente
        /// </summary>
        [Required]
        public WFClientStatus WFClientStatus { get; set; }


        public virtual ICollection<TipoLote> TiposLote { get; set; }

        public virtual ICollection<EtapaProceso> Etapas { get; set; }


    }
}
