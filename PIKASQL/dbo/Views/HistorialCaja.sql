CREATE view HistorialCaja as 

select c.idcaja, c.codigointerno, e.nombre + ' ' + e.apellidos as NombreCompleto, e.IdEmpleado,
p.FechaInicio, p.FechaFinalizacion , ep.etapa
from caja c, HistorialProceso p, Empleado e , EtapaProceso ep
where p.IdObjetoAsociado=c.idcaja and p.IdEmpleado=e.IdEmpleado  and p.[IdEtapaProceso]=ep.[IdEtapaProceso]
 