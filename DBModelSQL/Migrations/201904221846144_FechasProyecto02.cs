namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FechasProyecto02 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CostoRolProyecto", "PeriodoProyecto", c => c.Boolean(nullable: false));
            AddColumn("dbo.CostoInventarioProyecto", "PeriodoProyecto", c => c.Boolean(nullable: false));
            AlterColumn("dbo.CostoInventarioProyecto", "FechaInicio", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.CostoInventarioProyecto", "FechaInicio", c => c.DateTime(nullable: false));
            DropColumn("dbo.CostoInventarioProyecto", "PeriodoProyecto");
            DropColumn("dbo.CostoRolProyecto", "PeriodoProyecto");
        }
    }
}
