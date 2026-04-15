namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CotosInvetarioUpdate01 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CostoInventarioProyecto", "ActivoInventarioId", c => c.Int(nullable: false));
            AddColumn("dbo.CostoInventarioProyecto", "FechaInicio", c => c.DateTime(nullable: false));
            AddColumn("dbo.CostoInventarioProyecto", "FechaFin", c => c.DateTime());
            AddColumn("dbo.CostoInventarioProyecto", "Activo", c => c.Boolean(nullable: false));
            AddColumn("dbo.CostoInventarioProyecto", "EstadoCostoInventario", c => c.Int(nullable: false));
            CreateIndex("dbo.CostoInventarioProyecto", "ActivoInventarioId");
            AddForeignKey("dbo.CostoInventarioProyecto", "ActivoInventarioId", "dbo.ActivoInventario", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CostoInventarioProyecto", "ActivoInventarioId", "dbo.ActivoInventario");
            DropIndex("dbo.CostoInventarioProyecto", new[] { "ActivoInventarioId" });
            DropColumn("dbo.CostoInventarioProyecto", "EstadoCostoInventario");
            DropColumn("dbo.CostoInventarioProyecto", "Activo");
            DropColumn("dbo.CostoInventarioProyecto", "FechaFin");
            DropColumn("dbo.CostoInventarioProyecto", "FechaInicio");
            DropColumn("dbo.CostoInventarioProyecto", "ActivoInventarioId");
        }
    }
}
