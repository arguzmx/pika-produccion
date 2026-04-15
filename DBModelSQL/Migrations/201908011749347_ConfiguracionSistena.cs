namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ConfiguracionSistena : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ConfiguracionSistemas",
                c => new
                    {
                        Clave = c.String(nullable: false, maxLength: 50),
                        Etiqueta = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false),
                        Valor = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Clave);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.ConfiguracionSistemas");
        }
    }
}
