namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KPIChartJSONSuport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Indicators", "RequireJSONData", c => c.Boolean(nullable: false));
            AddColumn("dbo.Indicators", "UILibrary", c => c.String(maxLength: 50));
            AddColumn("dbo.Indicators", "JSONDataURl", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Indicators", "JSONDataURl");
            DropColumn("dbo.Indicators", "UILibrary");
            DropColumn("dbo.Indicators", "RequireJSONData");
        }
    }
}
