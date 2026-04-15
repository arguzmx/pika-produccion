namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class wfCLIENTS001 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.WFClient",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 50),
                        Name = c.String(nullable: false, maxLength: 50),
                        Target = c.Int(nullable: false),
                        Fingerprint = c.String(maxLength: 100),
                        WFClientStatus = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.WFEtapasCliente",
                c => new
                    {
                        WFClientId = c.String(nullable: false, maxLength: 50),
                        IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                    })
                .PrimaryKey(t => new { t.WFClientId, t.IdEtapaProceso })
                .ForeignKey("dbo.WFClient", t => t.WFClientId, cascadeDelete: true)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso, cascadeDelete: true)
                .Index(t => t.WFClientId)
                .Index(t => t.IdEtapaProceso);
            
            CreateTable(
                "dbo.WFTiposLoteCliente",
                c => new
                    {
                        WFClientId = c.String(nullable: false, maxLength: 50),
                        IdTipoLote = c.String(nullable: false, maxLength: 50, unicode: false),
                    })
                .PrimaryKey(t => new { t.WFClientId, t.IdTipoLote })
                .ForeignKey("dbo.WFClient", t => t.WFClientId, cascadeDelete: true)
                .ForeignKey("dbo.TipoLote", t => t.IdTipoLote, cascadeDelete: true)
                .Index(t => t.WFClientId)
                .Index(t => t.IdTipoLote);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.WFTiposLoteCliente", "IdTipoLote", "dbo.TipoLote");
            DropForeignKey("dbo.WFTiposLoteCliente", "WFClientId", "dbo.WFClient");
            DropForeignKey("dbo.WFEtapasCliente", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.WFEtapasCliente", "WFClientId", "dbo.WFClient");
            DropIndex("dbo.WFTiposLoteCliente", new[] { "IdTipoLote" });
            DropIndex("dbo.WFTiposLoteCliente", new[] { "WFClientId" });
            DropIndex("dbo.WFEtapasCliente", new[] { "IdEtapaProceso" });
            DropIndex("dbo.WFEtapasCliente", new[] { "WFClientId" });
            DropTable("dbo.WFTiposLoteCliente");
            DropTable("dbo.WFEtapasCliente");
            DropTable("dbo.WFClient");
        }
    }
}
