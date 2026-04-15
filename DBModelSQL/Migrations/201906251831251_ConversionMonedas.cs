namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ConversionMonedas : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ConversionMonedas",
                c => new
                    {
                        Origen = c.String(nullable: false, maxLength: 5),
                        Destino = c.String(nullable: false, maxLength: 5),
                        Unitario = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => new { t.Origen, t.Destino })
                .ForeignKey("dbo.Moneda", t => t.Destino, cascadeDelete: false)
                .ForeignKey("dbo.Moneda", t => t.Origen, cascadeDelete: false)
                .Index(t => t.Origen)
                .Index(t => t.Destino);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ConversionMonedas", "Origen", "dbo.Moneda");
            DropForeignKey("dbo.ConversionMonedas", "Destino", "dbo.Moneda");
            DropIndex("dbo.ConversionMonedas", new[] { "Destino" });
            DropIndex("dbo.ConversionMonedas", new[] { "Origen" });
            DropTable("dbo.ConversionMonedas");
        }
    }
}
