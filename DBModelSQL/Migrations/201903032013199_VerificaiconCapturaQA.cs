namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class VerificaiconCapturaQA : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.VerificacionCaptura",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdObjetoAsociado = c.Int(nullable: false),
                        IdHistorialProceso = c.Int(nullable: false),
                        Indice = c.Int(nullable: false),
                        MetadatosId = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.HistorialProceso", t => t.IdHistorialProceso, cascadeDelete: true)
                .Index(t => t.IdObjetoAsociado)
                .Index(t => t.IdHistorialProceso)
                .Index(t => t.MetadatosId);
            
            CreateTable(
                "dbo.VerificacionCapturaItem",
                c => new
                    {
                        VerificacionCapturaId = c.Int(nullable: false),
                        IdCampo = c.String(nullable: false, maxLength: 128),
                        Updated = c.Boolean(nullable: false),
                        Value = c.String(),
                    })
                .PrimaryKey(t => new { t.VerificacionCapturaId, t.IdCampo })
                .ForeignKey("dbo.VerificacionCaptura", t => t.VerificacionCapturaId, cascadeDelete: true)
                .Index(t => t.VerificacionCapturaId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.VerificacionCapturaItem", "VerificacionCapturaId", "dbo.VerificacionCaptura");
            DropForeignKey("dbo.VerificacionCaptura", "IdHistorialProceso", "dbo.HistorialProceso");
            DropIndex("dbo.VerificacionCapturaItem", new[] { "VerificacionCapturaId" });
            DropIndex("dbo.VerificacionCaptura", new[] { "MetadatosId" });
            DropIndex("dbo.VerificacionCaptura", new[] { "IdHistorialProceso" });
            DropIndex("dbo.VerificacionCaptura", new[] { "IdObjetoAsociado" });
            DropTable("dbo.VerificacionCapturaItem");
            DropTable("dbo.VerificacionCaptura");
        }
    }
}
