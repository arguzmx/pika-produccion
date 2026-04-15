namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActualizacionHorarios : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.TurnoHorarioLaboral", "IdHorarioLaboral", "dbo.HorarioLaboral");
            DropIndex("dbo.HorarioLaboral", new[] { "IdProyecto" });
            AlterColumn("dbo.HorarioLaboral", "IdProyecto", c => c.String(maxLength: 50, unicode: false));
            CreateIndex("dbo.HorarioLaboral", "IdProyecto");
            AddForeignKey("dbo.TurnoHorarioLaboral", "IdHorarioLaboral", "dbo.HorarioLaboral", "IdHorarioLaboral", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TurnoHorarioLaboral", "IdHorarioLaboral", "dbo.HorarioLaboral");
            DropIndex("dbo.HorarioLaboral", new[] { "IdProyecto" });
            AlterColumn("dbo.HorarioLaboral", "IdProyecto", c => c.String(nullable: false, maxLength: 50, unicode: false));
            CreateIndex("dbo.HorarioLaboral", "IdProyecto");
            AddForeignKey("dbo.TurnoHorarioLaboral", "IdHorarioLaboral", "dbo.HorarioLaboral", "IdHorarioLaboral");
        }
    }
}
