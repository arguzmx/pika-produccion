create view [dbo].[VistaHistorialCaja] as
select c.IdCaja , c.CodigoInterno , c.IdLote, c.ConteoExpedientes , p.IdEtapaProceso, h.FechaInicio , h.FechaFinalizacion 
 , p.Etapa  , p.TipoEtapa , h.IdEmpleado , o.Nombre + ' ' + o.Apellidos as NommbreEmpleado 
from caja c,  EtapaProceso p, HistorialProceso h, Empleado o where
c.IdCaja = h.IdObjetoAsociado and h.TipoObjetoAplicable =0 and h.IdEtapaProceso  = p.IdEtapaProceso
and o.IdEmpleado = h.IdEmpleado and idlote=4