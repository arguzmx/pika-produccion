namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KPIUpdateChartTypesAndCAche : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ChartTypes",
                c => new
                {
                    Id = c.String(nullable: false, maxLength: 50),
                    Name = c.String(nullable: false, maxLength: 128),
                })
                .PrimaryKey(t => t.Id);

            AddColumn("dbo.Indicators", "ChartTypeId", c => c.String(maxLength: 50));
            AddColumn("dbo.UserDashboardKPIs", "Title", c => c.String());
            AddColumn("dbo.UserDashboardKPIs", "CachedChart", c => c.String());
            AddColumn("dbo.UserDashboardKPIs", "CachedTable", c => c.String());
            CreateIndex("dbo.Indicators", "ChartTypeId");
            AddForeignKey("dbo.Indicators", "ChartTypeId", "dbo.ChartTypes", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Indicators", "ChartTypeId", "dbo.ChartTypes");
            DropIndex("dbo.Indicators", new[] { "ChartTypeId" });
            DropColumn("dbo.UserDashboardKPIs", "CachedTable");
            DropColumn("dbo.UserDashboardKPIs", "CachedChart");
            DropColumn("dbo.UserDashboardKPIs", "Title");
            DropColumn("dbo.Indicators", "ChartTypeId");
            DropTable("dbo.ChartTypes");
        }
    }
}
