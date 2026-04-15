namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class QAUPDATE01 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.SeleccionQA", "ProgramadaAutomatica", c => c.Boolean(nullable: false));
            CreateIndex("dbo.SeleccionQA", "ProgramadaAutomatica");
        }
        
        public override void Down()
        {
            DropIndex("dbo.SeleccionQA", new[] { "ProgramadaAutomatica" });
            DropColumn("dbo.SeleccionQA", "ProgramadaAutomatica");
        }
    }
}
