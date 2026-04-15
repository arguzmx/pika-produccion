namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ControlInventario03 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActivoInventario", "Marca", c => c.String(maxLength: 100));
            AddColumn("dbo.ActivoInventario", "Modelo", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ActivoInventario", "Modelo");
            DropColumn("dbo.ActivoInventario", "Marca");
        }
    }
}
