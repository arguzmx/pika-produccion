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

