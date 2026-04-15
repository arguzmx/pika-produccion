CREATE view [dbo].[VistaEstadoActualCaja] as
select c.Idcaja, c.CodigoInterno, c.IdLote, e.IdEtapaProceso, e.EstadoProceso, p.Etapa, c.ConteoExpedientes, e.IdEmpleado , o.Nombre + ' ' + o.Apellidos as NombreEmpleado
from EstadoActualObjeto e left join Empleado o on e.IdEmpleado = o.IdEmpleado, caja c, EtapaProceso p
where e.IdObjetoAsociado = c.IdCaja and e.TipoObjetoAplicable =0
and e.IdEtapaProceso = p.IdEtapaProceso

