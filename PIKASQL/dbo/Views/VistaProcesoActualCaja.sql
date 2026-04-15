

create view VistaProcesoActualCaja as
select c.IdCaja, c.CodigoInterno, c.EstadoCaja, c.IdLote , h.IdEtapaProceso , h.IdEmpleado , h.FechaInicio , h.IdProyecto , h.IdSitioLaboral , h.EstadoProceso   from caja c 
left join  HistorialProceso h on c.IdCaja = h.IdObjetoAsociado 
where h.TipoObjetoAplicable =0 and h.FechaFinalizacion is null
