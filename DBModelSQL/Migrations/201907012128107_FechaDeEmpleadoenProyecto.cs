namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FechaDeEmpleadoenProyecto : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.RolEmpleado", "FechaInicio", c => c.DateTime());
            AddColumn("dbo.RolEmpleado", "FechaFinalizacion", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.RolEmpleado", "FechaFinalizacion");
            DropColumn("dbo.RolEmpleado", "FechaInicio");
        }
    }
}
