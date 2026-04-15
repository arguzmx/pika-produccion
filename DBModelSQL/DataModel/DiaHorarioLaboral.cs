namespace DBModelSQL.DataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiaHorarioLaboral")]
    public partial class DiaHorarioLaboral
    {
        [Key]
        public int IdDiaHorarioLaboral { get; set; }

        public short Dia { get; set; }

        public DateTime HoraInicio { get; set; }

        public DateTime HoraFinal { get; set; }

        public bool Transdia { get; set; }

        public int? IdHorarioLaboral { get; set; }

        public int? IdTurnoHorarioLaboral { get; set; }

        public virtual HorarioLaboral HorarioLaboral { get; set; }

        public virtual TurnoHorarioLaboral TurnoHorarioLaboral { get; set; }
    }
}
