namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TipoObjectoDefectos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DefectoEtapaLote", "TipoElemento", c => c.Int(nullable: false));
            AddColumn("dbo.HistorialDefectos", "TipoElemento", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.HistorialDefectos", "TipoElemento");
            DropColumn("dbo.DefectoEtapaLote", "TipoElemento");
        }
    }
}
