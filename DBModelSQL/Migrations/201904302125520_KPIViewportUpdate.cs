namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KPIViewportUpdate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UserDashboardKPIs", "IdProyecto", c => c.String(nullable: false, maxLength: 50, unicode: false));
            AddColumn("dbo.UserDashboardKPIs", "Height", c => c.Int(nullable: false));
            AddColumn("dbo.UserDashboardKPIs", "Width", c => c.Int(nullable: false));
            AddColumn("dbo.UserDashboardKPIs", "X", c => c.Int(nullable: false));
            AddColumn("dbo.UserDashboardKPIs", "Y", c => c.Int(nullable: false));
            CreateIndex("dbo.UserDashboardKPIs", "IdProyecto");
            AddForeignKey("dbo.UserDashboardKPIs", "IdProyecto", "dbo.Proyecto", "IdProyecto", cascadeDelete: true);
            DropColumn("dbo.UserDashboardKPIs", "Row");
            DropColumn("dbo.UserDashboardKPIs", "Col");
            DropColumn("dbo.UserDashboardKPIs", "Span");
            DropColumn("dbo.UserDashboardKPIs", "Offset");
        }
        
        public override void Down()
        {
            AddColumn("dbo.UserDashboardKPIs", "Offset", c => c.Int(nullable: false));
            AddColumn("dbo.UserDashboardKPIs", "Span", c => c.Int(nullable: false));
            AddColumn("dbo.UserDashboardKPIs", "Col", c => c.Int(nullable: false));
            AddColumn("dbo.UserDashboardKPIs", "Row", c => c.Int(nullable: false));
            DropForeignKey("dbo.UserDashboardKPIs", "IdProyecto", "dbo.Proyecto");
            DropIndex("dbo.UserDashboardKPIs", new[] { "IdProyecto" });
            DropColumn("dbo.UserDashboardKPIs", "Y");
            DropColumn("dbo.UserDashboardKPIs", "X");
            DropColumn("dbo.UserDashboardKPIs", "Width");
            DropColumn("dbo.UserDashboardKPIs", "Height");
            DropColumn("dbo.UserDashboardKPIs", "IdProyecto");
        }
    }
}
