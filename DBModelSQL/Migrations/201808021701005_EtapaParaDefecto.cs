namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EtapaParaDefecto : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DefectoEtapaLote", "IdEtapaProceso", c => c.String(maxLength: 50, unicode: false));
            CreateIndex("dbo.DefectoEtapaLote", "IdEtapaProceso");
            AddForeignKey("dbo.DefectoEtapaLote", "IdEtapaProceso", "dbo.EtapaProceso", "IdEtapaProceso");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DefectoEtapaLote", "IdEtapaProceso", "dbo.EtapaProceso");
            DropIndex("dbo.DefectoEtapaLote", new[] { "IdEtapaProceso" });
            DropColumn("dbo.DefectoEtapaLote", "IdEtapaProceso");
        }
    }
}
