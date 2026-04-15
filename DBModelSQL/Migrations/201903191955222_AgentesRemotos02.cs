namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgentesRemotos02 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AgenteRemoto", "IdEmpleado", "dbo.Empleado");
            DropIndex("dbo.AgenteRemoto", new[] { "IdEmpleado" });
            RenameColumn(table: "dbo.AgenteRemoto", name: "IdEmpleado", newName: "Empleado_IdEmpleado");
            AddColumn("dbo.PluginAgenteRemoto", "IdProyecto", c => c.String(nullable: false, maxLength: 50));
            AddColumn("dbo.PluginAgenteRemoto", "IdEtapaProceso", c => c.String(nullable: false, maxLength: 50));
            AddColumn("dbo.PluginAgenteRemoto", "IdTipoLote", c => c.String(nullable: false, maxLength: 50));
            AddColumn("dbo.PluginAgenteRemoto", "IdEmpleado", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.AgenteRemoto", "Empleado_IdEmpleado", c => c.String(maxLength: 50, unicode: false));
            CreateIndex("dbo.AgenteRemoto", "Empleado_IdEmpleado");
            AddForeignKey("dbo.AgenteRemoto", "Empleado_IdEmpleado", "dbo.Empleado", "IdEmpleado");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AgenteRemoto", "Empleado_IdEmpleado", "dbo.Empleado");
            DropIndex("dbo.AgenteRemoto", new[] { "Empleado_IdEmpleado" });
            AlterColumn("dbo.AgenteRemoto", "Empleado_IdEmpleado", c => c.String(nullable: false, maxLength: 50, unicode: false));
            DropColumn("dbo.PluginAgenteRemoto", "IdEmpleado");
            DropColumn("dbo.PluginAgenteRemoto", "IdTipoLote");
            DropColumn("dbo.PluginAgenteRemoto", "IdEtapaProceso");
            DropColumn("dbo.PluginAgenteRemoto", "IdProyecto");
            RenameColumn(table: "dbo.AgenteRemoto", name: "Empleado_IdEmpleado", newName: "IdEmpleado");
            CreateIndex("dbo.AgenteRemoto", "IdEmpleado");
            AddForeignKey("dbo.AgenteRemoto", "IdEmpleado", "dbo.Empleado", "IdEmpleado", cascadeDelete: true);
        }
    }
}
