namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SeleccionQA06 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ElementoSeleccionQA", new[] { "SeleccionQAId" });
            AddColumn("dbo.ElementoSeleccionQA", "Comentario", c => c.String(maxLength: 500));
            CreateIndex("dbo.ElementoSeleccionQA", "SeleccionQAId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ElementoSeleccionQA", new[] { "SeleccionQAId" });
            DropColumn("dbo.ElementoSeleccionQA", "Comentario");
            CreateIndex("dbo.ElementoSeleccionQA", "SeleccionQAId");
        }
    }
}
