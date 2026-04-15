namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class QAProyectos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProyectoQAEstapa",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                        IdTipoLote = c.String(maxLength: 50, unicode: false),
                        IdEtapaProceso = c.String(maxLength: 50, unicode: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto, cascadeDelete: true)
                .ForeignKey("dbo.TipoLote", t => t.IdTipoLote)
                .Index(t => t.IdProyecto)
                .Index(t => t.IdTipoLote)
                .Index(t => t.IdEtapaProceso);
            
            CreateTable(
                "dbo.ProyectoQAInfo",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                        HabilitarQA = c.Int(nullable: false),
                        PorcentajeMuestreo = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto, cascadeDelete: true)
                .Index(t => t.IdProyecto);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProyectoQAInfo", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.ProyectoQAEstapa", "IdTipoLote", "dbo.TipoLote");
            DropForeignKey("dbo.ProyectoQAEstapa", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.ProyectoQAEstapa", "IdEtapaProceso", "dbo.EtapaProceso");
            DropIndex("dbo.ProyectoQAInfo", new[] { "IdProyecto" });
            DropIndex("dbo.ProyectoQAEstapa", new[] { "IdEtapaProceso" });
            DropIndex("dbo.ProyectoQAEstapa", new[] { "IdTipoLote" });
            DropIndex("dbo.ProyectoQAEstapa", new[] { "IdProyecto" });
            DropTable("dbo.ProyectoQAInfo");
            DropTable("dbo.ProyectoQAEstapa");
        }
    }
}
