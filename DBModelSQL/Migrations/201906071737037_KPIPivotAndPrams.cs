namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KPIPivotAndPrams : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.IndicatorColumnDefs");
            CreateTable(
                "dbo.IndicatorParams",
                c => new
                    {
                        IndicatorId = c.String(nullable: false, maxLength: 128),
                        ParamName = c.String(nullable: false, maxLength: 128),
                        DefaultValue = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => new { t.IndicatorId, t.ParamName })
                .ForeignKey("dbo.Indicators", t => t.IndicatorId, cascadeDelete: true)
                .Index(t => t.IndicatorId);
            
            AddColumn("dbo.IndicatorColumnDefs", "IsXDimension", c => c.Boolean(nullable: false));
            AddColumn("dbo.IndicatorColumnDefs", "IsYDimension", c => c.Boolean(nullable: false));
            AddColumn("dbo.IndicatorColumnDefs", "IsAggregate", c => c.Boolean(nullable: false));
            AddColumn("dbo.IndicatorColumnDefs", "AggregateOp", c => c.String());
            AddColumn("dbo.IndicatorColumnDefs", "AggregateIndex", c => c.Int(nullable: false));
            AddColumn("dbo.IndicatorColumnDefs", "DimensionIndex", c => c.Int(nullable: false));
            AddPrimaryKey("dbo.IndicatorColumnDefs", new[] { "IndicatorId", "ColumnName" });
            DropColumn("dbo.IndicatorColumnDefs", "Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.IndicatorColumnDefs", "Id", c => c.Int(nullable: false, identity: true));
            DropForeignKey("dbo.IndicatorParams", "IndicatorId", "dbo.Indicators");
            DropIndex("dbo.IndicatorParams", new[] { "IndicatorId" });
            DropPrimaryKey("dbo.IndicatorColumnDefs");
            DropColumn("dbo.IndicatorColumnDefs", "DimensionIndex");
            DropColumn("dbo.IndicatorColumnDefs", "AggregateIndex");
            DropColumn("dbo.IndicatorColumnDefs", "AggregateOp");
            DropColumn("dbo.IndicatorColumnDefs", "IsAggregate");
            DropColumn("dbo.IndicatorColumnDefs", "IsYDimension");
            DropColumn("dbo.IndicatorColumnDefs", "IsXDimension");
            DropTable("dbo.IndicatorParams");
            AddPrimaryKey("dbo.IndicatorColumnDefs", "Id");
        }
    }
}
