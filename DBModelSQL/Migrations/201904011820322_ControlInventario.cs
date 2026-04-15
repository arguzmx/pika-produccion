namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ControlInventario : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ActivoInventario",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CategoriaInventarioId = c.String(nullable: false, maxLength: 128),
                        TipoActivoInventarioId = c.Int(),
                        NoSerie = c.String(maxLength: 50),
                        CodigoBarras = c.String(maxLength: 50),
                        Descripcion = c.String(maxLength: 50),
                        Desechable = c.Boolean(nullable: false),
                        Costeable = c.Boolean(nullable: false),
                        RequiereGarantia = c.Boolean(nullable: false),
                        RequiereMantenimiento = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CategoriaInventario", t => t.CategoriaInventarioId, cascadeDelete: true)
                .ForeignKey("dbo.TipoActivoInventario", t => t.TipoActivoInventarioId)
                .Index(t => t.CategoriaInventarioId)
                .Index(t => t.TipoActivoInventarioId);
            
            CreateTable(
                "dbo.CategoriaInventario",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Nombre = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TipoActivoInventario",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.InventarioProyecto",
                c => new
                    {
                        IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                        ActivoInventarioId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.IdProyecto, t.ActivoInventarioId })
                .ForeignKey("dbo.ActivoInventario", t => t.ActivoInventarioId, cascadeDelete: true)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto, cascadeDelete: true)
                .Index(t => t.IdProyecto)
                .Index(t => t.ActivoInventarioId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.InventarioProyecto", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.InventarioProyecto", "ActivoInventarioId", "dbo.ActivoInventario");
            DropForeignKey("dbo.ActivoInventario", "TipoActivoInventarioId", "dbo.TipoActivoInventario");
            DropForeignKey("dbo.ActivoInventario", "CategoriaInventarioId", "dbo.CategoriaInventario");
            DropIndex("dbo.InventarioProyecto", new[] { "ActivoInventarioId" });
            DropIndex("dbo.InventarioProyecto", new[] { "IdProyecto" });
            DropIndex("dbo.ActivoInventario", new[] { "TipoActivoInventarioId" });
            DropIndex("dbo.ActivoInventario", new[] { "CategoriaInventarioId" });
            DropTable("dbo.InventarioProyecto");
            DropTable("dbo.TipoActivoInventario");
            DropTable("dbo.CategoriaInventario");
            DropTable("dbo.ActivoInventario");
        }
    }
}
