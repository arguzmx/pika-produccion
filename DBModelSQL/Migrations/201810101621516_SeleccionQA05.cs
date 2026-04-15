namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SeleccionQA05 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ElementoSeleccionQA", "Defecto", c => c.Boolean(nullable: false));
            AddColumn("dbo.ElementoSeleccionQA", "Finalizado", c => c.Boolean(nullable: false));
            AddColumn("dbo.ElementoSeleccionQA", "Actualizacion", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ElementoSeleccionQA", "Actualizacion");
            DropColumn("dbo.ElementoSeleccionQA", "Finalizado");
            DropColumn("dbo.ElementoSeleccionQA", "Defecto");
        }
    }
}
