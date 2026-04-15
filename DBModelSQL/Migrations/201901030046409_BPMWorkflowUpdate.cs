namespace DBModelSQL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BPMWorkflowUpdate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Proceso",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 150),
                        Descripcion = c.String(nullable: false, maxLength: 500),
                        IdTipoLote = c.String(nullable: false, maxLength: 50, unicode: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.TipoLote", t => t.IdTipoLote, cascadeDelete: true)
                .Index(t => t.IdTipoLote);
            
            CreateTable(
                "dbo.VariableProceso",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProcesoId = c.Int(nullable: false),
                        Nombre = c.String(maxLength: 150),
                        Descripcion = c.String(maxLength: 500),
                        Tipo = c.Int(nullable: false),
                        Default = c.String(nullable: false),
                        Direccion = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Proceso", t => t.ProcesoId, cascadeDelete: true)
                .Index(t => t.ProcesoId);
            
            CreateTable(
                "dbo.TipoObjetoSistema",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TipoProcesoEtapa",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 50),
                        Nombre = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.InstanciaProceso",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProcesoId = c.Int(nullable: false),
                        FechaCreacion = c.DateTime(nullable: false),
                        FechaAsignacion = c.DateTime(nullable: false),
                        FechaActualizacion = c.DateTime(nullable: false),
                        FechaFinalizacion = c.DateTime(nullable: false),
                        EstadoEjecucionProceso = c.Int(nullable: false),
                        EstadoAsignacionProceso = c.Int(nullable: false),
                        GetewayId = c.String(maxLength: 50),
                        UsuarioId = c.String(maxLength: 128),
                        PadreId = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Proceso", t => t.ProcesoId, cascadeDelete: true)
                .ForeignKey("dbo.InstanciaProceso", t => t.PadreId)
                .Index(t => t.ProcesoId)
                .Index(t => t.FechaCreacion)
                .Index(t => t.FechaAsignacion)
                .Index(t => t.FechaActualizacion)
                .Index(t => t.FechaFinalizacion)
                .Index(t => t.EstadoEjecucionProceso)
                .Index(t => t.EstadoAsignacionProceso)
                .Index(t => t.GetewayId)
                .Index(t => t.UsuarioId)
                .Index(t => t.PadreId);
            
            AddColumn("dbo.EtapaProceso", "TipoEtapaProceso", c => c.Int(nullable: false));
            AddColumn("dbo.EtapaProceso", "TipoActorEtapaProceso", c => c.Int(nullable: false));
            AddColumn("dbo.EtapaProceso", "TipoObjetoSistemaId", c => c.Int());
            AddColumn("dbo.EtapaProceso", "ProcesoId", c => c.Int());
            AddColumn("dbo.EtapaProceso", "TipoProcesoEtapaId", c => c.String(maxLength: 50));
            AddColumn("dbo.EtapaProceso", "AgenteEjecucionId", c => c.String());
            AddColumn("dbo.EtapaProceso", "TareaAgenteEjecucionId", c => c.String());
            CreateIndex("dbo.EtapaProceso", "TipoObjetoSistemaId");
            CreateIndex("dbo.EtapaProceso", "ProcesoId");
            CreateIndex("dbo.EtapaProceso", "TipoProcesoEtapaId");
            AddForeignKey("dbo.EtapaProceso", "ProcesoId", "dbo.Proceso", "Id");
            AddForeignKey("dbo.EtapaProceso", "TipoObjetoSistemaId", "dbo.TipoObjetoSistema", "Id");
            AddForeignKey("dbo.EtapaProceso", "TipoProcesoEtapaId", "dbo.TipoProcesoEtapa", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.InstanciaProceso", "PadreId", "dbo.InstanciaProceso");
            DropForeignKey("dbo.InstanciaProceso", "ProcesoId", "dbo.Proceso");
            DropForeignKey("dbo.EtapaProceso", "TipoProcesoEtapaId", "dbo.TipoProcesoEtapa");
            DropForeignKey("dbo.EtapaProceso", "TipoObjetoSistemaId", "dbo.TipoObjetoSistema");
            DropForeignKey("dbo.VariableProceso", "ProcesoId", "dbo.Proceso");
            DropForeignKey("dbo.Proceso", "IdTipoLote", "dbo.TipoLote");
            DropForeignKey("dbo.EtapaProceso", "ProcesoId", "dbo.Proceso");
            DropIndex("dbo.InstanciaProceso", new[] { "PadreId" });
            DropIndex("dbo.InstanciaProceso", new[] { "UsuarioId" });
            DropIndex("dbo.InstanciaProceso", new[] { "GetewayId" });
            DropIndex("dbo.InstanciaProceso", new[] { "EstadoAsignacionProceso" });
            DropIndex("dbo.InstanciaProceso", new[] { "EstadoEjecucionProceso" });
            DropIndex("dbo.InstanciaProceso", new[] { "FechaFinalizacion" });
            DropIndex("dbo.InstanciaProceso", new[] { "FechaActualizacion" });
            DropIndex("dbo.InstanciaProceso", new[] { "FechaAsignacion" });
            DropIndex("dbo.InstanciaProceso", new[] { "FechaCreacion" });
            DropIndex("dbo.InstanciaProceso", new[] { "ProcesoId" });
            DropIndex("dbo.VariableProceso", new[] { "ProcesoId" });
            DropIndex("dbo.Proceso", new[] { "IdTipoLote" });
            DropIndex("dbo.EtapaProceso", new[] { "TipoProcesoEtapaId" });
            DropIndex("dbo.EtapaProceso", new[] { "ProcesoId" });
            DropIndex("dbo.EtapaProceso", new[] { "TipoObjetoSistemaId" });
            DropColumn("dbo.EtapaProceso", "TareaAgenteEjecucionId");
            DropColumn("dbo.EtapaProceso", "AgenteEjecucionId");
            DropColumn("dbo.EtapaProceso", "TipoProcesoEtapaId");
            DropColumn("dbo.EtapaProceso", "ProcesoId");
            DropColumn("dbo.EtapaProceso", "TipoObjetoSistemaId");
            DropColumn("dbo.EtapaProceso", "TipoActorEtapaProceso");
            DropColumn("dbo.EtapaProceso", "TipoEtapaProceso");
            DropTable("dbo.InstanciaProceso");
            DropTable("dbo.TipoProcesoEtapa");
            DropTable("dbo.TipoObjetoSistema");
            DropTable("dbo.VariableProceso");
            DropTable("dbo.Proceso");
        }
    }
}
