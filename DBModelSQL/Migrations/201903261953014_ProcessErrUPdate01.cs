namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProcessErrUPdate01 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ErrorProcesoes", "HistorialProceso_IdHistorialProceso", "dbo.HistorialProceso");
            DropIndex("dbo.ErrorProcesoes", new[] { "HistorialProceso_IdHistorialProceso" });
            DropTable("dbo.ErrorProcesoes");
        }
        
        public override void Down()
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
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.ErrorProcesoes", "HistorialProceso_IdHistorialProceso");
            AddForeignKey("dbo.ErrorProcesoes", "HistorialProceso_IdHistorialProceso", "dbo.HistorialProceso", "IdHistorialProceso");
        }
    }
}
