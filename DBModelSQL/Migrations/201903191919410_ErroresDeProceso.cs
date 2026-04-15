namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ErroresDeProceso : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ErrorProcesoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        HistorialProcesoId = c.Int(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        IdEmpleado = c.String(nullable: false, maxLength: 50),
                        Error = c.String(nullable: false),
                        HistorialProceso_IdHistorialProceso = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.HistorialProceso", t => t.HistorialProceso_IdHistorialProceso)
                .Index(t => t.HistorialProceso_IdHistorialProceso);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ErrorProcesoes", "HistorialProceso_IdHistorialProceso", "dbo.HistorialProceso");
            DropIndex("dbo.ErrorProcesoes", new[] { "HistorialProceso_IdHistorialProceso" });
            DropTable("dbo.ErrorProcesoes");
        }
    }
}
