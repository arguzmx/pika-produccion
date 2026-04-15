namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CostoDefaultRol : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Rol", "PeriodoPagoId", c => c.String(maxLength: 5, defaultValue:"P30"));
            AddColumn("dbo.Rol", "MonedaId", c => c.String(nullable: false, maxLength: 5, defaultValue: "MXP"));
            AddColumn("dbo.Rol", "Costo", c => c.Decimal(nullable: false, storeType: "money", defaultValue:0));
            CreateIndex("dbo.Rol", "PeriodoPagoId");
            CreateIndex("dbo.Rol", "MonedaId");
            AddForeignKey("dbo.Rol", "MonedaId", "dbo.Moneda", "Id", cascadeDelete: false);
            AddForeignKey("dbo.Rol", "PeriodoPagoId", "dbo.PeriodoPago", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Rol", "PeriodoPagoId", "dbo.PeriodoPago");
            DropForeignKey("dbo.Rol", "MonedaId", "dbo.Moneda");
            DropIndex("dbo.Rol", new[] { "MonedaId" });
            DropIndex("dbo.Rol", new[] { "PeriodoPagoId" });
            DropColumn("dbo.Rol", "Costo");
            DropColumn("dbo.Rol", "MonedaId");
            DropColumn("dbo.Rol", "PeriodoPagoId");
        }
    }
}
