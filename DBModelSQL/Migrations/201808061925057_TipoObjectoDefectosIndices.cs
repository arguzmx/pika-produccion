namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TipoObjectoDefectosIndices : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.HistorialDefectos", new[] { "IdProyecto" });
            DropIndex("dbo.HistorialDefectos", new[] { "IdSitioLaboral" });
            DropIndex("dbo.HistorialDefectos", new[] { "IdEtapaProceso" });
            AddColumn("dbo.HistorialDefectos", "CodigoExterno", c => c.String(maxLength: 50));
            CreateIndex("dbo.HistorialDefectos", "IdProyecto");
            CreateIndex("dbo.HistorialDefectos", "IdSitioLaboral");
            CreateIndex("dbo.HistorialDefectos", "IdEtapaProceso");
            CreateIndex("dbo.HistorialDefectos", "TipoElemento");
        }
        
        public override void Down()
        {
            DropIndex("dbo.HistorialDefectos", new[] { "TipoElemento" });
            DropIndex("dbo.HistorialDefectos", new[] { "IdEtapaProceso" });
            DropIndex("dbo.HistorialDefectos", new[] { "IdSitioLaboral" });
            DropIndex("dbo.HistorialDefectos", new[] { "IdProyecto" });
            DropColumn("dbo.HistorialDefectos", "CodigoExterno");
            CreateIndex("dbo.HistorialDefectos", "IdEtapaProceso");
            CreateIndex("dbo.HistorialDefectos", "IdSitioLaboral");
            CreateIndex("dbo.HistorialDefectos", "IdProyecto");
        }
    }
}
