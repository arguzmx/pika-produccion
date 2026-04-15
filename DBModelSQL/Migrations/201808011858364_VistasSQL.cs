namespace DBModelSQL.Migrations
{
    using DBModelSQL.DataModel;
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class VistasSQL : DbMigration
    {
        public override void Up()
        {
            string script;

            ARGUZCTLEntities ctx = new ARGUZCTLEntities();

            script =
                @"
               CREATE view [dbo].[EstadisticaExpedientesV1] as
                select ex.IdExpediente, ex.IdEtapaProceso, ex.CodigoInterno as CodigoExpediente, ep.EtiquetaReporteo as Etapa  ,
                c.IdCaja , c.CodigoInterno as CodigoCaja, l.IdLote , l.Nombre as NombreLote, m.Nombre as NombreMeta, m.IdMetaProduccion, elm.Cantidad, elm.Tipo
                 from Expediente ex, EtapaProceso ep, caja c, lote l 
                 join MetaProduccion m on l.IdMetaProduccion = m.IdMetaProduccion 
                 join ElementoMetaProdccion elm on m.IdMetaProduccion = elm.IdMetaProduccion
                 where 
                 ex.IdEtapaProceso = ep.IdEtapaProceso 
                 and ex.IdCaja = c.IdCaja
                 and c.IdLote = l.IdLote 
                ";
            ctx.Database.ExecuteSqlCommand(script);


            script =
                @"
                CREATE view [dbo].[EstadisticaProcesoV1] as
                select (e.Nombre + ' ' + e.Apellidos) as NombreCompleto, e.IdEmpleado, 
                h.IdProyecto, h.IdSitioLaboral ,  h.IdEtapaProceso , h.FechaInicio, h.FechaFinalizacion, h.IdObjetoAsociado as CajaId,
                ep.Etapa, ep.Indice, l.Nombre as NombreLote, m.Nombre as NombreMeta, DATEDIFF(mi, h.FechaInicio, h.FechaFinalizacion) Minutos
                from  Empleado e , HistorialProceso h, EtapaProceso ep, MetaProduccion m, Lote l, caja c
                where h.IdEmpleado=e.IdEmpleado
                and h.IdEtapaProceso = ep.IdEtapaProceso
                and c.IdCaja =  h.IdObjetoAsociado and c.IdLote = l.IdLote
                and l.IdProyecto = h.IdProyecto and l.IdSitioLaboral = h.IdSitioLaboral
                and m.IdMetaProduccion = l.[IdMetaProduccion] 
                ";
            ctx.Database.ExecuteSqlCommand(script);


            script =
                @"
                CREATE view [dbo].[HistorialCaja] as 
                select c.idcaja, c.codigointerno, e.nombre + ' ' + e.apellidos as NombreCompleto, e.IdEmpleado,
                p.FechaInicio, p.FechaFinalizacion , ep.etapa
                from caja c, HistorialProceso p, Empleado e , EtapaProceso ep
                where p.IdObjetoAsociado=c.idcaja and p.IdEmpleado=e.IdEmpleado  and p.[IdEtapaProceso]=ep.[IdEtapaProceso]
                ";
            ctx.Database.ExecuteSqlCommand(script);



            script =
                @"
                    Create view [dbo].[LotesProyecto]
                     as 
                    select p.Nombre as Proyecto, l.Nombre as Lote, l.FechaCreacion  
                    from Lote l 
                    join Proyecto p on l.IdProyecto = p.IdProyecto
                 ";
            ctx.Database.ExecuteSqlCommand(script);


            script =
                @"
                CREATE view [dbo].[VistaDetalleLote] as 
                select l.IdLote, l.IdProyecto, l.Estado,c.IdEmpleado,
                c.Codigoexterno as CECaja, C.CodigoInterno as CICaja, c.IdEtapaProceso as EtapaCaja, c.Indice as IndiceCaja,
                e.CodigoExterno as CEExpediente, e.CodigoInterno as CIExpediente, e.IdEtapaProceso as EtapaExpediente, e.Indice as IndiceExpediente,
                d.CodigoExterno as CEDocumento, e.CodigoInterno as CIDocumento, d.IdEtapaProceso as EtapaDocumento, d.Indice as IndiceDocumento,
                dl.Nombre as NombreDocumento
                 from
                lote l, Caja c, Expediente e, Documento d, DocumentoTipoLote dl
                where c.IdLote=l.IdLote and e.IdCaja=c.IdCaja and d.Idexpediente=e.IdExpediente and d.IdDocumentoTipoLote=dl.IdDocumentoTipoLote
                 ";
            ctx.Database.ExecuteSqlCommand(script);

            script =
                @"
                 CREATE view [dbo].[VistaEstadisticaEmpleadoAbiertos]
                as 
                select etapa.Etapa, empleado.Nombre + ' ' + empleado.Apellidos as NombreCompleto, historial.FechaRegistro
                , historial.FechaInicio, historial.FechaFinalizacion, 
                DATEDIFF(minute,historial.FechaInicio,historial.FechaFinalizacion)  as IntervaloEjecucion , historial.IdHistorialProceso, historial.IdObjetoAsociado , historial.TipoObjetoAplicable, etapa.IdEtapaProceso, etapa.IdEtapaProcesoPadre
                from 
                EtapaProceso etapa, 
                Empleado empleado,
                HistorialProceso historial
                where historial.IdEtapaProceso=etapa.IdEtapaProceso 
                and historial.IdEmpleado = empleado.IdEmpleado 
                and historial.FechaFinalizacion is  null
                 ";
            ctx.Database.ExecuteSqlCommand(script);


            script =
                @"
                create view [dbo].[VistaEstadisticaEmpleadoFinalizados]
                as 
                select etapa.Etapa, empleado.Nombre + ' ' + empleado.Apellidos as NombreCompleto, historial.FechaRegistro
                , historial.FechaInicio, historial.FechaFinalizacion, 
                DATEDIFF(minute,historial.FechaInicio,historial.FechaFinalizacion)  as IntervaloEjecucion from 
                EtapaProceso etapa, 
                Empleado empleado,
                HistorialProceso historial
                where historial.IdEtapaProceso=etapa.IdEtapaProceso 
                and historial.IdEmpleado = empleado.IdEmpleado 
                and historial.FechaFinalizacion is not null
                 ";
            ctx.Database.ExecuteSqlCommand(script);


            script =
                @"
                CREATE view [dbo].[VistaEstadoActualCaja] as
                select c.Idcaja, c.CodigoInterno, c.IdLote, e.IdEtapaProceso, e.EstadoProceso, p.Etapa, c.ConteoExpedientes, e.IdEmpleado , o.Nombre + ' ' + o.Apellidos as NombreEmpleado
                from EstadoActualObjeto e left join Empleado o on e.IdEmpleado = o.IdEmpleado, caja c, EtapaProceso p
                where e.IdObjetoAsociado = c.IdCaja and e.TipoObjetoAplicable =0
                and e.IdEtapaProceso = p.IdEtapaProceso
                 ";
            ctx.Database.ExecuteSqlCommand(script);


            script =
                @"
                CREATE VIEW [dbo].[VistaExpedienteOrdenServicio] as 
                 SELECT e.[IdExpediente]
                      ,e.[IdProyecto]
                      ,e.[IdSitioLaboral]
                      ,e.[IdCaja]
                      ,e.[CodigoInterno]
                      ,e.[CodigoExterno]
                      ,e.[IdEtapaProceso]
                      ,e.[Indice]
                      ,e.[Estado]
                      ,e.[Contenido]
                  FROM [dbo].[Expediente] e
                  left join NotaExpediente n on e.IdExpediente=n.IdExpediente  
                  and n.TipoNota=0
                  ";
            ctx.Database.ExecuteSqlCommand(script);



            script =
                @"
                create view [dbo].[VistaHistorialCaja] as
                select c.IdCaja , c.CodigoInterno , c.IdLote, c.ConteoExpedientes , p.IdEtapaProceso, h.FechaInicio , h.FechaFinalizacion 
                 , p.Etapa  , p.TipoEtapa , h.IdEmpleado , o.Nombre + ' ' + o.Apellidos as NommbreEmpleado 
                from caja c,  EtapaProceso p, HistorialProceso h, Empleado o where
                c.IdCaja = h.IdObjetoAsociado and h.TipoObjetoAplicable =0 and h.IdEtapaProceso  = p.IdEtapaProceso
                and o.IdEmpleado = h.IdEmpleado and idlote=4
                 ";
            ctx.Database.ExecuteSqlCommand(script);


            script =
                @"
                create view [dbo].[VistaProcesoActualCaja] as
                select c.IdCaja, c.CodigoInterno, c.EstadoCaja, c.IdLote , h.IdEtapaProceso , h.IdEmpleado , h.FechaInicio , h.IdProyecto , h.IdSitioLaboral , h.EstadoProceso   from caja c 
                left join  HistorialProceso h on c.IdCaja = h.IdObjetoAsociado 
                where h.TipoObjetoAplicable =0 and h.FechaFinalizacion is null
                 ";
            ctx.Database.ExecuteSqlCommand(script);

            script =
                @"
                create view [dbo].[VistaReporteEjecucionActual] as
                select hp.IdHistorialProceso, hp.FechaInicio , hp.FechaFinalizacion , hp.IdProyecto , 
                hp.IdEmpleado ,hp.IdSitioLaboral, hp.IdetapaProceso, emp.Nombre + ' ' + emp.Apellidos as NombreEmpleado, emp.DeSistema ,
                ep.Etapa, ep.EtiquetaReporteo, ep.TipoEtapa, ep.IdTipoLote
                from HistorialProceso hp, Empleado emp, EtapaProceso ep
                where hp.IdEmpleado= emp.IdEmpleado 
                and hp.IdEtapaProceso=ep.IdEtapaProceso
                and hp.FechaFinalizacion is   null
                 ";
            ctx.Database.ExecuteSqlCommand(script);


            script =
                @"
                create view [dbo].[VistaReporteHistorial] as
                select hp.IdHistorialProceso, hp.FechaInicio , hp.FechaFinalizacion , hp.IdProyecto , 
                hp.IdEmpleado ,hp.IdSitioLaboral, hp.IdetapaProceso, emp.Nombre + ' ' + emp.Apellidos as NombreEmpleado, emp.DeSistema ,
                ep.Etapa, ep.EtiquetaReporteo, ep.TipoEtapa, ep.IdTipoLote
                from HistorialProceso hp, Empleado emp, EtapaProceso ep
                where hp.IdEmpleado= emp.IdEmpleado 
                and hp.IdEtapaProceso=ep.IdEtapaProceso
                and hp.FechaFinalizacion is not null
                 ";
            ctx.Database.ExecuteSqlCommand(script);


            script =
                @"
                CREATE  view [dbo].[VistaResumenCajas] as 
                select l.IdLote, l.IdProyecto, l.Estado,c.IdEmpleado,
                c.Codigoexterno as CECaja, C.CodigoInterno as CICaja, c.IdCaja as IdCaja,  c.IdEtapaProceso as EtapaCaja, 
                c.Indice as IndiceCaja, c.FechaAsignacion, c.ProcesoFinalizado, c.ConteoExpedientes, C.EstadoCaja
                 from
                lote l, Caja c where l.IdLote=c.IdLote
                 ";
            ctx.Database.ExecuteSqlCommand(script);

            
            script =
                @"
                CREATE  view [dbo].[VistaResumenLote] as 
                select l.IdLote, l.IdProyecto, l.Estado,c.IdEmpleado, c.IdCaja,
                c.Codigoexterno as CECaja, C.CodigoInterno as CICaja, c.IdEtapaProceso as EtapaCaja, c.Indice as IndiceCaja,
                e.CodigoExterno as CEExpediente, e.CodigoInterno as CIExpediente, e.IdExpediente,
                 e.IdEtapaProceso as EtapaExpediente, e.Indice as IndiceExpediente, c.EstadoCaja as EstadoCaja, 
                 e.IdImportacion, e.RevisadoQA , e.ConteoArchivos 
                from lote l 
                inner join caja c on l.IdLote = c.IdLote 
                inner join Expediente e on c.IdCaja = e.IdCaja 
                 ";
            ctx.Database.ExecuteSqlCommand(script);
        }


        
        public override void Down()
        {
            ARGUZCTLEntities ctx = new ARGUZCTLEntities();
            ctx.Database.ExecuteSqlCommand("EstadisticaExpedientesV1");
            ctx.Database.ExecuteSqlCommand("DROP VIEW EstadisticaProcesoV1");
            ctx.Database.ExecuteSqlCommand("DROP VIEW HistorialCaja");
            ctx.Database.ExecuteSqlCommand("DROP VIEW LotesProyecto");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaDetalleLote");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaEstadisticaEmpleadoAbiertos");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaEstadisticaEmpleadoFinalizados");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaEstadoActualCaja");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaExpedienteOrdenServicio");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaHistorialCaja");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaProcesoActualCaja");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaReporteEjecucionActual");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaReporteHistorial");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaResumenCajas");
            ctx.Database.ExecuteSqlCommand("DROP VIEW VistaResumenLote");
        }
    }
}
