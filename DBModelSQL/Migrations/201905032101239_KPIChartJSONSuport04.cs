namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KPIChartJSONSuport04 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Indicators", "ViewURL", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Indicators", "ViewURL");
        }
    }
}
