namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ReconfiguracionHorarios : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.HorarioProyectoes",
                c => new
                    {
                        IdHorarioLaboral = c.Int(nullable: false),
                        IdProyecto = c.String(nullable: false, maxLength: 50),
                        IdSitioLaboral = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => new { t.IdHorarioLaboral, t.IdProyecto });
            
        }
        
        public override void Down()
        {
            DropTable("dbo.HorarioProyectoes");
        }
    }
}
