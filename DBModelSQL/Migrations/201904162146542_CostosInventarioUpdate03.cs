namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CostosInventarioUpdate03 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CostoProyecto", "CostoInventarioProyectoId", c => c.Int());
            CreateIndex("dbo.CostoProyecto", "CostoInventarioProyectoId");
            AddForeignKey("dbo.CostoProyecto", "CostoInventarioProyectoId", "dbo.CostoInventarioProyecto", "Id");
            DropColumn("dbo.CostoProyecto", "ActivoInventarioId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.CostoProyecto", "ActivoInventarioId", c => c.Int());
            DropForeignKey("dbo.CostoProyecto", "CostoInventarioProyectoId", "dbo.CostoInventarioProyecto");
            DropIndex("dbo.CostoProyecto", new[] { "CostoInventarioProyectoId" });
            DropColumn("dbo.CostoProyecto", "CostoInventarioProyectoId");
        }
    }
}
