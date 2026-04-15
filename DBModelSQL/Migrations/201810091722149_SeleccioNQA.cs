namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SeleccioNQA : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DefectosSeleccionQA",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SeleccionQAId = c.Int(nullable: false),
                        ElementoSeleccionQAId = c.Int(nullable: false),
                        DefectoEtapaLoteId = c.Int(),
                        OtroDefecto = c.String(maxLength: 500),
                        Fecha = c.DateTime(nullable: false),
                        IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DefectoEtapaLote", t => t.DefectoEtapaLoteId)
                .ForeignKey("dbo.ElementoSeleccionQA", t => t.ElementoSeleccionQAId, cascadeDelete: false)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado, cascadeDelete: false)
                .ForeignKey("dbo.SeleccionQA", t => t.SeleccionQAId, cascadeDelete: false)
                .Index(t => t.SeleccionQAId)
                .Index(t => t.ElementoSeleccionQAId)
                .Index(t => t.DefectoEtapaLoteId)
                .Index(t => t.IdEmpleado);
            
            CreateTable(
                "dbo.ElementoSeleccionQA",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SeleccionQAId = c.Int(nullable: false),
                        IdCaja = c.Int(),
                        IdExpediente = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.SeleccionQA", t => t.SeleccionQAId, cascadeDelete: false)
                .Index(t => t.SeleccionQAId);
            
            CreateTable(
                "dbo.SeleccionQA",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 250),
                        FechaCreacion = c.DateTime(nullable: false),
                        FechaCierre = c.DateTime(nullable: false),
                        Estado = c.Int(nullable: false),
                        TipoElemento = c.Int(nullable: false),
                        Total = c.Int(nullable: false),
                        Muestra = c.Int(nullable: false),
                        NivelConfianza = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ErrorEsperado = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ExitoEsperado = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Precision = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IdEtapaProceso = c.String(nullable: false, maxLength: 50, unicode: false),
                        IdLote = c.Int(nullable: false),
                        IdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Empleado", t => t.IdEmpleado, cascadeDelete: false)
                .ForeignKey("dbo.EtapaProceso", t => t.IdEtapaProceso, cascadeDelete: false)
                .ForeignKey("dbo.Lote", t => t.IdLote, cascadeDelete: false)
                .Index(t => t.FechaCreacion)
                .Index(t => t.Estado)
                .Index(t => t.TipoElemento)
                .Index(t => t.IdEtapaProceso)
                .Index(t => t.IdLote)
                .Index(t => t.IdEmpleado);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DefectosSeleccionQA", "SeleccionQAId", "dbo.SeleccionQA");
            DropForeignKey("dbo.DefectosSeleccionQA", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.DefectosSeleccionQA", "ElementoSeleccionQAId", "dbo.ElementoSeleccionQA");
            DropForeignKey("dbo.SeleccionQA", "IdLote", "dbo.Lote");
            DropForeignKey("dbo.SeleccionQA", "IdEtapaProceso", "dbo.EtapaProceso");
            DropForeignKey("dbo.SeleccionQA", "IdEmpleado", "dbo.Empleado");
            DropForeignKey("dbo.ElementoSeleccionQA", "SeleccionQAId", "dbo.SeleccionQA");
            DropForeignKey("dbo.DefectosSeleccionQA", "DefectoEtapaLoteId", "dbo.DefectoEtapaLote");
            DropIndex("dbo.SeleccionQA", new[] { "IdEmpleado" });
            DropIndex("dbo.SeleccionQA", new[] { "IdLote" });
            DropIndex("dbo.SeleccionQA", new[] { "IdEtapaProceso" });
            DropIndex("dbo.SeleccionQA", new[] { "TipoElemento" });
            DropIndex("dbo.SeleccionQA", new[] { "Estado" });
            DropIndex("dbo.SeleccionQA", new[] { "FechaCreacion" });
            DropIndex("dbo.ElementoSeleccionQA", new[] { "SeleccionQAId" });
            DropIndex("dbo.DefectosSeleccionQA", new[] { "IdEmpleado" });
            DropIndex("dbo.DefectosSeleccionQA", new[] { "DefectoEtapaLoteId" });
            DropIndex("dbo.DefectosSeleccionQA", new[] { "ElementoSeleccionQAId" });
            DropIndex("dbo.DefectosSeleccionQA", new[] { "SeleccionQAId" });
            DropTable("dbo.SeleccionQA");
            DropTable("dbo.ElementoSeleccionQA");
            DropTable("dbo.DefectosSeleccionQA");
        }
    }
}
