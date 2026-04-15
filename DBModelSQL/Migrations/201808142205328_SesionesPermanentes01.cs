namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SesionesPermanentes01 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.SesionPermanente",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserLogin = c.String(maxLength: 128),
                        UserId = c.String(maxLength: 128),
                        Token = c.String(maxLength: 128),
                        Fecha = c.DateTime(nullable: false),
                        DispositivoId = c.String(nullable: false),
                        Keep = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.SesionPermanente");
        }
    }
}
