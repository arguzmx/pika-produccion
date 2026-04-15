namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KPIChartJSONSuport03 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UserDashboardKPIs", "Params", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.UserDashboardKPIs", "Params");
        }
    }
}
