namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TiposCosto : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CategoriaCosto",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Nombre = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TipoCosto",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        CategoriaCostoId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CategoriaCosto", t => t.CategoriaCostoId, cascadeDelete: true)
                .Index(t => t.CategoriaCostoId);
            
            AddColumn("dbo.CostoProyecto", "TipoEntrada", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TipoCosto", "CategoriaCostoId", "dbo.CategoriaCosto");
            DropIndex("dbo.TipoCosto", new[] { "CategoriaCostoId" });
            DropColumn("dbo.CostoProyecto", "TipoEntrada");
            DropTable("dbo.TipoCosto");
            DropTable("dbo.CategoriaCosto");
        }
    }
}
