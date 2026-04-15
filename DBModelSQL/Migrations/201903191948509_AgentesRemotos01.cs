namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgentesRemotos01 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AgenteRemoto", "IdEmpleado", c => c.String(nullable: false, maxLength: 50, unicode: false));
            CreateIndex("dbo.AgenteRemoto", "IdEmpleado");
            AddForeignKey("dbo.AgenteRemoto", "IdEmpleado", "dbo.Empleado", "IdEmpleado", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AgenteRemoto", "IdEmpleado", "dbo.Empleado");
            DropIndex("dbo.AgenteRemoto", new[] { "IdEmpleado" });
            DropColumn("dbo.AgenteRemoto", "IdEmpleado");
        }
    }
}
