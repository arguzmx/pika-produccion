namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProcessErrUPdate03 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.EstadoActualObjeto", "UltimoIntento", c => c.DateTime());
            AlterColumn("dbo.EstadoActualObjeto", "SiguienteIntento", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.EstadoActualObjeto", "SiguienteIntento", c => c.DateTime(nullable: false));
            AlterColumn("dbo.EstadoActualObjeto", "UltimoIntento", c => c.DateTime(nullable: false));
        }
    }
}
