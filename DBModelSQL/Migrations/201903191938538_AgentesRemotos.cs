namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgentesRemotos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AgenteRemoto",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FingerPrint = c.String(nullable: false, maxLength: 128),
                        Nombre = c.String(nullable: false, maxLength: 50),
                        Activo = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PluginAgenteRemoto",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PluginId = c.String(nullable: false, maxLength: 50),
                        AgenteRemotoId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgenteRemoto", t => t.AgenteRemotoId, cascadeDelete: true)
                .ForeignKey("dbo.WFPlugin", t => t.PluginId, cascadeDelete: true)
                .Index(t => t.PluginId)
                .Index(t => t.AgenteRemotoId);
            
            CreateTable(
                "dbo.ConfiguracionPluginAgente",
                c => new
                    {
                        PluginAgenteRemotoId = c.Int(nullable: false),
                        Key = c.String(nullable: false, maxLength: 128),
                        Value = c.String(nullable: false),
                    })
                .PrimaryKey(t => new { t.PluginAgenteRemotoId, t.Key })
                .ForeignKey("dbo.PluginAgenteRemoto", t => t.PluginAgenteRemotoId, cascadeDelete: true)
                .Index(t => t.PluginAgenteRemotoId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PluginAgenteRemoto", "PluginId", "dbo.WFPlugin");
            DropForeignKey("dbo.ConfiguracionPluginAgente", "PluginAgenteRemotoId", "dbo.PluginAgenteRemoto");
            DropForeignKey("dbo.PluginAgenteRemoto", "AgenteRemotoId", "dbo.AgenteRemoto");
            DropIndex("dbo.ConfiguracionPluginAgente", new[] { "PluginAgenteRemotoId" });
            DropIndex("dbo.PluginAgenteRemoto", new[] { "AgenteRemotoId" });
            DropIndex("dbo.PluginAgenteRemoto", new[] { "PluginId" });
            DropTable("dbo.ConfiguracionPluginAgente");
            DropTable("dbo.PluginAgenteRemoto");
            DropTable("dbo.AgenteRemoto");
        }
    }
}
