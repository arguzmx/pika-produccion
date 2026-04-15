namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActualizacionCostos : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.CostoProyecto", "CostoInventarioProyectoId", "dbo.CostoInventarioProyecto");
            DropIndex("dbo.CostoProyecto", new[] { "CostoInventarioProyectoId" });
            AddColumn("dbo.CostoProyecto", "EsRecurrente", c => c.Boolean(nullable: false));
            AddColumn("dbo.CostoProyecto", "PeriodoPagoId", c => c.String(maxLength: 5));
            CreateIndex("dbo.CostoProyecto", "PeriodoPagoId");
            AddForeignKey("dbo.CostoProyecto", "PeriodoPagoId", "dbo.PeriodoPago", "Id");
            DropColumn("dbo.CostoProyecto", "TipoCostoId");
            DropColumn("dbo.CostoProyecto", "CostoInventarioProyectoId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.CostoProyecto", "CostoInventarioProyectoId", c => c.Int());
            AddColumn("dbo.CostoProyecto", "TipoCostoId", c => c.Int());
            DropForeignKey("dbo.CostoProyecto", "PeriodoPagoId", "dbo.PeriodoPago");
            DropIndex("dbo.CostoProyecto", new[] { "PeriodoPagoId" });
            DropColumn("dbo.CostoProyecto", "PeriodoPagoId");
            DropColumn("dbo.CostoProyecto", "EsRecurrente");
            CreateIndex("dbo.CostoProyecto", "CostoInventarioProyectoId");
            AddForeignKey("dbo.CostoProyecto", "CostoInventarioProyectoId", "dbo.CostoInventarioProyecto", "Id");
        }
    }
}
