namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActualizacionPermiso : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PermisoModulo", "Administrar", c => c.Boolean(nullable: false, defaultValue:false) );
            AddColumn("dbo.ModuloSistema", "VisibleMenu", c => c.Boolean(nullable: false, defaultValue: true));
            AddColumn("dbo.ModuloSistema", "Descripcion", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ModuloSistema", "Descripcion");
            DropColumn("dbo.ModuloSistema", "VisibleMenu");
            DropColumn("dbo.PermisoModulo", "Administrar");
        }
    }
}
