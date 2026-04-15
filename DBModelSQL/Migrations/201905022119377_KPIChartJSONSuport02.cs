namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KPIChartJSONSuport02 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Indicators", "RequireUIConfig", c => c.Boolean(nullable: false));
            AddColumn("dbo.Indicators", "UIConfigURL", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Indicators", "UIConfigURL");
            DropColumn("dbo.Indicators", "RequireUIConfig");
        }
    }
}
