namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BPMdiagram : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TipoLote", "Diagram", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.TipoLote", "Diagram");
        }
    }
}
