using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DBModelSQL.DataModel.WF.Plugin
{

    [Table("WFPlugin")]

    /// <summary>
    /// Identificador de plugin PIKA
    /// </summary>
    public class Plugin
    {

        public Plugin() {
            this._Id = System.Guid.NewGuid().ToString();
            this.Version = 1;
            this.Status = PluginStatus.Development;
            this.Target = OSTarget.None;
        }


        /// <summary>
        /// Target de aplicacion destino
        /// </summary>
        public OSTarget Target { get; set; }


        /// <summary>
        /// Estado actual del plugin
        /// </summary>
        public PluginStatus Status { get; set; }

        /// <summary>
        /// Identificador único del desarrollador
        /// </summary>
        public string DeveloperId { get; set; }

        [Required]
        [DefaultValue(TipoActorEtapaProceso.ninguno)]
        public TipoActorEtapaProceso ActorType { get; set; }

        /// <summary>
        /// Fecha de publicación del plugin
        /// </summary>
        public DateTime PublishingDate { get; set; }

        /// <summary>
        /// Nombre del plugin
        /// </summary>
        public string Name { get; set; }


        /// <summary>
        /// Descripción del plugin
        /// </summary>
        public string Description { get; set; }


        private string _Id;
        /// <summary>
        /// Identificador único del plugin
        /// </summary>
        /// 
        [StringLength(50)]
        public string Id
        {
            get { return _Id; }
            set { _Id = value; }
        }


        /// <summary>
        /// Versión del plugin
        /// </summary>
        public int Version { get; set; }



    }
}
