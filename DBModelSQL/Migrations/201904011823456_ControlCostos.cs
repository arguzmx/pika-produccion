namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ControlCostos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CostoRolProyecto",
                c => new
                    {
                        IdRol = c.String(nullable: false, maxLength: 50, unicode: false),
                        IdProyecto = c.String(nullable: false, maxLength: 50, unicode: false),
                        PeriodoPagoId = c.String(maxLength: 5),
                        MonedaId = c.String(nullable: false, maxLength: 5),
                        Costo = c.Decimal(nullable: false, storeType: "money"),
                    })
                .PrimaryKey(t => new { t.IdRol, t.IdProyecto })
                .ForeignKey("dbo.Moneda", t => t.MonedaId, cascadeDelete: true)
                .ForeignKey("dbo.PeriodoPago", t => t.PeriodoPagoId)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto, cascadeDelete: true)
                .ForeignKey("dbo.Rol", t => t.IdRol, cascadeDelete: true)
                .Index(t => t.IdRol)
                .Index(t => t.IdProyecto)
                .Index(t => t.PeriodoPagoId)
                .Index(t => t.MonedaId);
            
            CreateTable(
                "dbo.Moneda",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 5),
                        Nombre = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PeriodoPago",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 5),
                        Nombre = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.CostoInventarioProyecto",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdProyecto = c.String(maxLength: 50, unicode: false),
                        PeriodoPagoId = c.String(maxLength: 5),
                        MonedaId = c.String(nullable: false, maxLength: 5),
                        Costo = c.Decimal(nullable: false, storeType: "money"),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Moneda", t => t.MonedaId, cascadeDelete: true)
                .ForeignKey("dbo.PeriodoPago", t => t.PeriodoPagoId)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .Index(t => t.IdProyecto)
                .Index(t => t.PeriodoPagoId)
                .Index(t => t.MonedaId);
            
            CreateTable(
                "dbo.CostoProyecto",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdProyecto = c.String(maxLength: 50, unicode: false),
                        Fecha = c.DateTime(nullable: false),
                        MonedaId = c.String(nullable: false, maxLength: 5),
                        Costo = c.Decimal(nullable: false, storeType: "money"),
                        Descripcion = c.String(nullable: false),
                        Desechable = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Moneda", t => t.MonedaId, cascadeDelete: true)
                .ForeignKey("dbo.Proyecto", t => t.IdProyecto)
                .Index(t => t.IdProyecto)
                .Index(t => t.Fecha)
                .Index(t => t.MonedaId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CostoProyecto", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.CostoProyecto", "MonedaId", "dbo.Moneda");
            DropForeignKey("dbo.CostoInventarioProyecto", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.CostoInventarioProyecto", "PeriodoPagoId", "dbo.PeriodoPago");
            DropForeignKey("dbo.CostoInventarioProyecto", "MonedaId", "dbo.Moneda");
            DropForeignKey("dbo.CostoRolProyecto", "IdRol", "dbo.Rol");
            DropForeignKey("dbo.CostoRolProyecto", "IdProyecto", "dbo.Proyecto");
            DropForeignKey("dbo.CostoRolProyecto", "PeriodoPagoId", "dbo.PeriodoPago");
            DropForeignKey("dbo.CostoRolProyecto", "MonedaId", "dbo.Moneda");
            DropIndex("dbo.CostoProyecto", new[] { "MonedaId" });
            DropIndex("dbo.CostoProyecto", new[] { "Fecha" });
            DropIndex("dbo.CostoProyecto", new[] { "IdProyecto" });
            DropIndex("dbo.CostoInventarioProyecto", new[] { "MonedaId" });
            DropIndex("dbo.CostoInventarioProyecto", new[] { "PeriodoPagoId" });
            DropIndex("dbo.CostoInventarioProyecto", new[] { "IdProyecto" });
            DropIndex("dbo.CostoRolProyecto", new[] { "MonedaId" });
            DropIndex("dbo.CostoRolProyecto", new[] { "PeriodoPagoId" });
            DropIndex("dbo.CostoRolProyecto", new[] { "IdProyecto" });
            DropIndex("dbo.CostoRolProyecto", new[] { "IdRol" });
            DropTable("dbo.CostoProyecto");
            DropTable("dbo.CostoInventarioProyecto");
            DropTable("dbo.PeriodoPago");
            DropTable("dbo.Moneda");
            DropTable("dbo.CostoRolProyecto");
        }
    }
}
