namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KpiTableColumDef : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.IndicatorColumnDefs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IndicatorId = c.String(nullable: false, maxLength: 128),
                        ColumnName = c.String(nullable: false, maxLength: 128),
                        Format = c.String(),
                        IsVisible = c.Boolean(nullable: false),
                        IsSearchable = c.Boolean(nullable: false),
                        IsKey = c.Boolean(nullable: false),
                        IsDate = c.Boolean(nullable: false),
                        IsCurrency = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Indicators", t => t.IndicatorId, cascadeDelete: true)
                .Index(t => t.IndicatorId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.IndicatorColumnDefs", "IndicatorId", "dbo.Indicators");
            DropIndex("dbo.IndicatorColumnDefs", new[] { "IndicatorId" });
            DropTable("dbo.IndicatorColumnDefs");
        }
    }
}
