namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProcessErrUPdate02 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ErrorProceso",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        HistorialProcesoId = c.Int(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        IdEmpleado = c.String(nullable: false, maxLength: 50),
                        Error = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.HistorialProceso", t => t.HistorialProcesoId, cascadeDelete: true)
                .Index(t => t.HistorialProcesoId);
            
            AddColumn("dbo.ConfiguracionWFPlugin", "ValorDefault", c => c.String());
            AddColumn("dbo.EstadoActualObjeto", "Reintentos", c => c.Int(nullable: false));
            AddColumn("dbo.EstadoActualObjeto", "UltimoIntento", c => c.DateTime(nullable: false));
            AddColumn("dbo.EstadoActualObjeto", "SiguienteIntento", c => c.DateTime(nullable: false));
            AddColumn("dbo.EstadoActualObjeto", "EsperaReintento", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ErrorProceso", "HistorialProcesoId", "dbo.HistorialProceso");
            DropIndex("dbo.ErrorProceso", new[] { "HistorialProcesoId" });
            DropColumn("dbo.EstadoActualObjeto", "EsperaReintento");
            DropColumn("dbo.EstadoActualObjeto", "SiguienteIntento");
            DropColumn("dbo.EstadoActualObjeto", "UltimoIntento");
            DropColumn("dbo.EstadoActualObjeto", "Reintentos");
            DropColumn("dbo.ConfiguracionWFPlugin", "ValorDefault");
            DropTable("dbo.ErrorProceso");
        }
    }
}
