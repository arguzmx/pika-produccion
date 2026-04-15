namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CostosRol01 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CostoRolProyecto", "FechaInicio", c => c.DateTime());
            AddColumn("dbo.CostoRolProyecto", "FechaFin", c => c.DateTime());
            AddColumn("dbo.CostoRolProyecto", "Cantidad", c => c.Int(nullable: false));
            AddColumn("dbo.CostoRolProyecto", "TomarDeBitacora", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.CostoRolProyecto", "TomarDeBitacora");
            DropColumn("dbo.CostoRolProyecto", "Cantidad");
            DropColumn("dbo.CostoRolProyecto", "FechaFin");
            DropColumn("dbo.CostoRolProyecto", "FechaInicio");
        }
    }
}
