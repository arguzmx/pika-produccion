namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class WFPlugin01 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.WFPlugin",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 50),
                        Target = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        DeveloperId = c.String(),
                        ActorType = c.Int(nullable: false),
                        PublishingDate = c.DateTime(nullable: false),
                        Name = c.String(),
                        Description = c.String(),
                        Version = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.EtapaProceso", "PluginId", c => c.String(maxLength: 50));
            CreateIndex("dbo.EtapaProceso", "PluginId");
            AddForeignKey("dbo.EtapaProceso", "PluginId", "dbo.WFPlugin", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.EtapaProceso", "PluginId", "dbo.WFPlugin");
            DropIndex("dbo.EtapaProceso", new[] { "PluginId" });
            DropColumn("dbo.EtapaProceso", "PluginId");
            DropTable("dbo.WFPlugin");
        }
    }
}
