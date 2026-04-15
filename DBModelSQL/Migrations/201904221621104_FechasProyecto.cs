namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FechasProyecto : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Proyecto", "FechaInicio", c => c.DateTime());
            AddColumn("dbo.Proyecto", "FechaFinalizacion", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Proyecto", "FechaFinalizacion");
            DropColumn("dbo.Proyecto", "FechaInicio");
        }
    }
}
