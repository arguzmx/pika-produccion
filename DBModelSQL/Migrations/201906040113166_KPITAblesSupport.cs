namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KPITAblesSupport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Indicators", "SQLQuery", c => c.String());
            AddColumn("dbo.Indicators", "Params", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Indicators", "Params");
            DropColumn("dbo.Indicators", "SQLQuery");
        }
    }
}
