namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DashboardInicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Indicators",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 128),
                        Description = c.String(nullable: false, maxLength: 500),
                        Area = c.String(maxLength: 128),
                        Controller = c.String(maxLength: 128),
                        Method = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.UserDashboardKPIs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IndicatorId = c.Int(nullable: false),
                        IdEmpleado = c.String(maxLength: 50, unicode: false),
                        Row = c.Int(nullable: false),
                        Col = c.Int(nullable: false),
                        Span = c.Int(nullable: false),
                        Offset = c.Int(nullable: false),
                        Indicator_Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado)
                .ForeignKey("dbo.Indicators", t => t.Indicator_Id)
                .Index(t => t.IdEmpleado)
                .Index(t => t.Indicator_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.UserDashboardKPIs", "Indicator_Id", "dbo.Indicators");
            DropForeignKey("dbo.UserDashboardKPIs", "IdEmpleado", "dbo.Empleado");
            DropIndex("dbo.UserDashboardKPIs", new[] { "Indicator_Id" });
            DropIndex("dbo.UserDashboardKPIs", new[] { "IdEmpleado" });
            DropTable("dbo.UserDashboardKPIs");
            DropTable("dbo.Indicators");
        }
    }
}
