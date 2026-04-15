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
