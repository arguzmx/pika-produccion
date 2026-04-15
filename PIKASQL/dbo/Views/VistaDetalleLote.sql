CREATE view [dbo].[VistaDetalleLote] as 

select l.IdLote, l.IdProyecto, l.Estado,c.IdEmpleado,
c.Codigoexterno as CECaja, C.CodigoInterno as CICaja, c.IdEtapaProceso as EtapaCaja, c.Indice as IndiceCaja,
e.CodigoExterno as CEExpediente, e.CodigoInterno as CIExpediente, e.IdEtapaProceso as EtapaExpediente, e.Indice as IndiceExpediente,
d.CodigoExterno as CEDocumento, e.CodigoInterno as CIDocumento, d.IdEtapaProceso as EtapaDocumento, d.Indice as IndiceDocumento,
dl.Nombre as NombreDocumento
 from
lote l, Caja c, Expediente e, Documento d, DocumentoTipoLote dl
where c.IdLote=l.IdLote and e.IdCaja=c.IdCaja and d.Idexpediente=e.IdExpediente and d.IdDocumentoTipoLote=dl.IdDocumentoTipoLote

