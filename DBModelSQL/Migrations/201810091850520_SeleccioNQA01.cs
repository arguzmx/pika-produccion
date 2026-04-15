namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SeleccioNQA01 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.SeleccionQA", "IdProyecto", c => c.String(nullable: false, maxLength: 50));
            CreateIndex("dbo.SeleccionQA", "IdProyecto");
        }
        
        public override void Down()
        {
            DropIndex("dbo.SeleccionQA", new[] { "IdProyecto" });
            DropColumn("dbo.SeleccionQA", "IdProyecto");
        }
    }
}
