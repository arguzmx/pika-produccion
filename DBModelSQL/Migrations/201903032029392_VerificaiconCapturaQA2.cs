namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class VerificaiconCapturaQA2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.VerificacionCaptura", "EnEjecucion", c => c.Boolean(nullable: false));
            AddColumn("dbo.VerificacionCaptura", "FechaCreacion", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.VerificacionCaptura", "FechaCreacion");
            DropColumn("dbo.VerificacionCaptura", "EnEjecucion");
        }
    }
}
