namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FunionalidadDefectos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DefectoEtapaLote",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false),
                        Severidad = c.Int(nullable: false),
                        IdTipoLote = c.String(maxLength: 50, unicode: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.TipoLote", t => t.IdTipoLote)
                .Index(t => t.IdTipoLote);
            
            CreateTable(
                "dbo.HistorialDefectos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Fecha = c.DateTime(nullable: false),
                        DefectoEtapaLoteId = c.Int(nullable: false),
                        IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                        IdReportadoPor = c.String(nullable: false, maxLength: 50, unicode: false),
                        IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                        IdSitioLaboral = c.String(nullable: false, maxLength: 50, unicode: false),
                        IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                        IdObjetoAsociado = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DefectoEtapaLote", t => t.DefectoEtapaLoteId, cascadeDelete: false)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado, cascadeDelete: false)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso, cascadeDelete: false)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto, cascadeDelete: false)
                .ForeignKey("dbo.Empleado", t => t.IdReportadoPor, cascadeDelete: false)
                .ForeignKey("dbo.SitioLaboral", t => t.IdSitioLaboral, cascadeDelete: false)
                .Index(t => t.DefectoEtapaLoteId)
                .Index(t => t.IdEmpleado)
                .Index(t => t.IdReportadoPor)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdSitioLaboral)
                .Index(t => t.IdEtapaProceso);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.HistorialDefectos", "IdSitioLaboral", "dbo.SitioLaboral");
            DropForeignKey("dbo.HistorialDefectos", "IdReportadoPor", "dbo.Empleado");
            DropForeignKey("dbo.HistorialDefectos", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.HistorialDefectos", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.HistorialDefectos", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.HistorialDefectos", "DefectoEtapaLoteId", "dbo.DefectoEtapaLote");
            DropForeignKey("dbo.DefectoEtapaLote", "IdTipoLote", "dbo.TipoLote");
            DropIndex("dbo.HistorialDefectos", new[] { "IdEtapaProceso" });
            DropIndex("dbo.HistorialDefectos", new[] { "IdSitioLaboral" });
            DropIndex("dbo.HistorialDefectos", new[] { "IdProyecto" });
            DropIndex("dbo.HistorialDefectos", new[] { "IdReportadoPor" });
            DropIndex("dbo.HistorialDefectos", new[] { "IdEmpleado" });
            DropIndex("dbo.HistorialDefectos", new[] { "DefectoEtapaLoteId" });
            DropIndex("dbo.DefectoEtapaLote", new[] { "IdTipoLote" });
            DropTable("dbo.HistorialDefectos");
            DropTable("dbo.DefectoEtapaLote");
        }
    }
}
