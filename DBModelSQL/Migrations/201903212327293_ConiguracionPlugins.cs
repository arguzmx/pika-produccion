namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ConiguracionPlugins : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.ConfiguracionPluginAgente");
            CreateTable(
                "dbo.ConfiguracionWFPlugin",
                c => new
                    {
                        PluginId = c.String(nullable: false, maxLength: 50),
                        Propiedad = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false),
                        Instrucciones = c.String(nullable: false),
                    })
                .PrimaryKey(t => new { t.PluginId, t.Propiedad })
                .ForeignKey("dbo.WFPlugin", t => t.PluginId, cascadeDelete: false)
                .Index(t => t.PluginId);
            
            AddColumn("dbo.ConfiguracionPluginAgente", "PluginId", c => c.String(nullable: false, maxLength: 50));
            AddColumn("dbo.ConfiguracionPluginAgente", "Propiedad", c => c.String(nullable: false, maxLength: 50));
            AddPrimaryKey("dbo.ConfiguracionPluginAgente", new[] { "PluginAgenteRemotoId", "PluginId", "Propiedad" });
            CreateIndex("dbo.ConfiguracionPluginAgente", new[] { "PluginId", "Propiedad" });
            AddForeignKey("dbo.ConfiguracionPluginAgente", new[] { "PluginId", "Propiedad" }, "dbo.ConfiguracionWFPlugin", new[] { "PluginId", "Propiedad" }, cascadeDelete: true);
            DropColumn("dbo.ConfiguracionPluginAgente", "Key");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ConfiguracionPluginAgente", "Key", c => c.String(nullable: false, maxLength: 128));
            DropForeignKey("dbo.ConfiguracionPluginAgente", new[] { "PluginId", "Propiedad" }, "dbo.ConfiguracionWFPlugin");
            DropForeignKey("dbo.ConfiguracionWFPlugin", "PluginId", "dbo.WFPlugin");
            DropIndex("dbo.ConfiguracionWFPlugin", new[] { "PluginId" });
            DropIndex("dbo.ConfiguracionPluginAgente", new[] { "PluginId", "Propiedad" });
            DropPrimaryKey("dbo.ConfiguracionPluginAgente");
            DropColumn("dbo.ConfiguracionPluginAgente", "Propiedad");
            DropColumn("dbo.ConfiguracionPluginAgente", "PluginId");
            DropTable("dbo.ConfiguracionWFPlugin");
            AddPrimaryKey("dbo.ConfiguracionPluginAgente", new[] { "PluginAgenteRemotoId", "Key" });
        }
    }
}
