namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DashboardTiposIndicadorCorreccion : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.UserDashboardKPIs", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.UserDashboardKPIs", "Indicator_Id", "dbo.Indicators");
            DropIndex("dbo.UserDashboardKPIs", new[] { "IdEmpleado" });
            DropIndex("dbo.UserDashboardKPIs", new[] { "Indicator_Id" });
            DropColumn("dbo.UserDashboardKPIs", "IndicatorId");
            RenameColumn(table: "dbo.UserDashboardKPIs", name: "Indicator_Id", newName: "IndicatorId");
            AlterColumn("dbo.UserDashboardKPIs", "IndicatorId", c => c.String(nullable: false, maxLength: 128));
            AlterColumn("dbo.UserDashboardKPIs", "IdEmpleado", c => c.String(nullable: false, maxLength: 50, unicode: false));
            AlterColumn("dbo.UserDashboardKPIs", "IndicatorId", c => c.String(nullable: false, maxLength: 128));
            CreateIndex("dbo.UserDashboardKPIs", "IndicatorId");
            CreateIndex("dbo.UserDashboardKPIs", "IdEmpleado");
            AddForeignKey("dbo.UserDashboardKPIs", "IdEmpleado", "dbo.Empleado", "IdEmpleado", cascadeDelete: true);
            AddForeignKey("dbo.UserDashboardKPIs", "IndicatorId", "dbo.Indicators", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.UserDashboardKPIs", "IndicatorId", "dbo.Indicators");
            DropForeignKey("dbo.UserDashboardKPIs", "IdEmpleado", "dbo.Empleado");
            DropIndex("dbo.UserDashboardKPIs", new[] { "IdEmpleado" });
            DropIndex("dbo.UserDashboardKPIs", new[] { "IndicatorId" });
            AlterColumn("dbo.UserDashboardKPIs", "IndicatorId", c => c.String(maxLength: 128));
            AlterColumn("dbo.UserDashboardKPIs", "IdEmpleado", c => c.String(maxLength: 50, unicode: false));
            AlterColumn("dbo.UserDashboardKPIs", "IndicatorId", c => c.Int(nullable: false));
            RenameColumn(table: "dbo.UserDashboardKPIs", name: "IndicatorId", newName: "Indicator_Id");
            AddColumn("dbo.UserDashboardKPIs", "IndicatorId", c => c.Int(nullable: false));
            CreateIndex("dbo.UserDashboardKPIs", "Indicator_Id");
            CreateIndex("dbo.UserDashboardKPIs", "IdEmpleado");
            AddForeignKey("dbo.UserDashboardKPIs", "Indicator_Id", "dbo.Indicators", "Id");
            AddForeignKey("dbo.UserDashboardKPIs", "IdEmpleado", "dbo.Empleado", "IdEmpleado");
        }
    }
}
