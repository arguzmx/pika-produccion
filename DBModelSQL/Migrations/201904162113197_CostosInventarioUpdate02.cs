namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CostosInventarioUpdate02 : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.CostoInventarioProyecto", "EstadoCostoInventario");
        }
        
        public override void Down()
        {
            AddColumn("dbo.CostoInventarioProyecto", "EstadoCostoInventario", c => c.Int(nullable: false));
        }
    }
}
