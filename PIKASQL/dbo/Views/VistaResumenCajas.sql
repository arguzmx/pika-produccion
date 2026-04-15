


CREATE  view [dbo].[VistaResumenCajas] as 

select l.IdLote, l.IdProyecto, l.Estado,c.IdEmpleado,
c.Codigoexterno as CECaja, C.CodigoInterno as CICaja, c.IdCaja as IdCaja,  c.IdEtapaProceso as EtapaCaja, 
c.Indice as IndiceCaja, c.FechaAsignacion, c.ProcesoFinalizado, c.ConteoExpedientes, C.EstadoCaja
 from
lote l, Caja c where l.IdLote=c.IdLote

