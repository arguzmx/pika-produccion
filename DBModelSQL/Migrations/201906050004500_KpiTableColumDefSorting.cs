namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KpiTableColumDefSorting : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.IndicatorColumnDefs", "IsDefaultSort", c => c.Boolean(nullable: false));
            AddColumn("dbo.IndicatorColumnDefs", "SortDirection", c => c.String(maxLength: 10));
        }
        
        public override void Down()
        {
            DropColumn("dbo.IndicatorColumnDefs", "SortDirection");
            DropColumn("dbo.IndicatorColumnDefs", "IsDefaultSort");
        }
    }
}
