create view VistaReporteEjecucionActual as
select hp.IdHistorialProceso, hp.FechaInicio , hp.FechaFinalizacion , hp.IdProyecto , 
hp.IdEmpleado ,hp.IdSitioLaboral, hp.IdetapaProceso, emp.Nombre + ' ' + emp.Apellidos as NombreEmpleado, emp.DeSistema ,
ep.Etapa, ep.EtiquetaReporteo, ep.TipoEtapa, ep.IdTipoLote
from HistorialProceso hp, Empleado emp, EtapaProceso ep
where hp.IdEmpleado= emp.IdEmpleado 
and hp.IdEtapaProceso=ep.IdEtapaProceso
and hp.FechaFinalizacion is   null