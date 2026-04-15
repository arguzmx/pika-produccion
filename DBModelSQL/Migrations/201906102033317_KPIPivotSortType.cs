namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KPIPivotSortType : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.IndicatorColumnDefs", "SortType", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.IndicatorColumnDefs", "SortType");
        }
    }
}
