CREATE  view [dbo].[VistaResumenLote] as 

select l.IdLote, l.IdProyecto, l.Estado,c.IdEmpleado, c.IdCaja,
c.Codigoexterno as CECaja, C.CodigoInterno as CICaja, c.IdEtapaProceso as EtapaCaja, c.Indice as IndiceCaja,
e.CodigoExterno as CEExpediente, e.CodigoInterno as CIExpediente, e.IdExpediente,
 e.IdEtapaProceso as EtapaExpediente, e.Indice as IndiceExpediente, c.EstadoCaja as EstadoCaja
 from
lote l, Caja c, Expediente e 
where c.IdLote=l.IdLote and e.IdCaja=c.IdCaja  




