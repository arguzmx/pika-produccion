namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CajaUpdateDigitalizacionAlterna : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Caja", "DigitalizacionAlterna", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Caja", "DigitalizacionAlterna");
        }
    }
}
