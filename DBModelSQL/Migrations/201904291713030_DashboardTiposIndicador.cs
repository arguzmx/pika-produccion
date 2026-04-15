namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DashboardTiposIndicador : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.IndicatorTypes",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Indicators", "IndicatorTypeId", c => c.String(maxLength: 128));
            CreateIndex("dbo.Indicators", "IndicatorTypeId");
            AddForeignKey("dbo.Indicators", "IndicatorTypeId", "dbo.IndicatorTypes", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Indicators", "IndicatorTypeId", "dbo.IndicatorTypes");
            DropIndex("dbo.Indicators", new[] { "IndicatorTypeId" });
            DropColumn("dbo.Indicators", "IndicatorTypeId");
            DropTable("dbo.IndicatorTypes");
        }
    }
}
