namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AttrEtapaProcesoEliminada : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.EtapaProceso", "Elminada", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.EtapaProceso", "Elminada");
        }
    }
}
