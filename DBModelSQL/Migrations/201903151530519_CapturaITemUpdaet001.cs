namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CapturaITemUpdaet001 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.VerificacionCapturaItem", "Props", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.VerificacionCapturaItem", "Props");
        }
    }
}
