namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CostosUpdate01 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CostoProyecto", "TipoCostoId", c => c.Int());
            AddColumn("dbo.CostoProyecto", "CategoriaCostoId", c => c.String(maxLength: 128));
            AddColumn("dbo.CostoProyecto", "ActivoInventarioId", c => c.Int());
            AddColumn("dbo.CostoProyecto", "IdRol", c => c.String(maxLength: 50));
            AddColumn("dbo.CostoProyecto", "IdEmpleado", c => c.String(maxLength: 50));
            CreateIndex("dbo.CostoProyecto", "TipoEntrada");
        }
        
        public override void Down()
        {
            DropIndex("dbo.CostoProyecto", new[] { "TipoEntrada" });
            DropColumn("dbo.CostoProyecto", "IdEmpleado");
            DropColumn("dbo.CostoProyecto", "IdRol");
            DropColumn("dbo.CostoProyecto", "ActivoInventarioId");
            DropColumn("dbo.CostoProyecto", "CategoriaCostoId");
            DropColumn("dbo.CostoProyecto", "TipoCostoId");
        }
    }
}
