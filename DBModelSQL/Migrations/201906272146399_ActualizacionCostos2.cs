namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActualizacionCostos2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CostoProyecto", "Cantidad", c => c.Decimal(nullable: false, precision: 18, scale: 2, defaultValue:1));
        }
        
        public override void Down()
        {
            DropColumn("dbo.CostoProyecto", "Cantidad");
        }
    }
}
