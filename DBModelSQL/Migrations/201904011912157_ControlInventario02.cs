namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ControlInventario02 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TipoActivoInventario", "CategoriaInventarioId", c => c.String(nullable: false, maxLength: 128));
            CreateIndex("dbo.TipoActivoInventario", "CategoriaInventarioId");
            AddForeignKey("dbo.TipoActivoInventario", "CategoriaInventarioId", "dbo.CategoriaInventario", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TipoActivoInventario", "CategoriaInventarioId", "dbo.CategoriaInventario");
            DropIndex("dbo.TipoActivoInventario", new[] { "CategoriaInventarioId" });
            DropColumn("dbo.TipoActivoInventario", "CategoriaInventarioId");
        }
    }
}
