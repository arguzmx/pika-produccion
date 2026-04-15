


 
 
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

