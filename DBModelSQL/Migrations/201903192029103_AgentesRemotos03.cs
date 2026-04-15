namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgentesRemotos03 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AgenteRemoto", "Empleado_IdEmpleado", "dbo.Empleado");
            DropIndex("dbo.AgenteRemoto", new[] { "Empleado_IdEmpleado" });
            DropColumn("dbo.AgenteRemoto", "Empleado_IdEmpleado");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AgenteRemoto", "Empleado_IdEmpleado", c => c.String(maxLength: 50, unicode: false));
            CreateIndex("dbo.AgenteRemoto", "Empleado_IdEmpleado");
            AddForeignKey("dbo.AgenteRemoto", "Empleado_IdEmpleado", "dbo.Empleado", "IdEmpleado");
        }
    }
}
