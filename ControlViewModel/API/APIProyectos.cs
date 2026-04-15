using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.API.dtos;
using ControlViewModel.API.request;
using ControlViewModel.ClasesBase;
using ControlViewModel.Lotes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API
{
    public class APIProyectos : FrontEndViewModel
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();
        private SesionPermanente session;
        public APIProyectos(SesionPermanente sp)
        {
            session = sp;
        }


        public string Ultimoerror { get; set; }
        public DateTime HoraEvento { get; set; }

  public async Task<DTOResultadoOperacionBase> CreaDefectoFull(POSTDefectoFull defecto) {
            DTOResultadoOperacionBase resultado = new DTOResultadoOperacionBase();
            FileLog.Log("CreaDefectoFull");
            try
            {
                Caja c;
                HistorialDefectos hd;
                DefectoEtapaLote d = db.DefectosEtapaLote.Find(defecto.DefectoEtapaLoteId);


                if (d == null) {
                    resultado.Resultado = ResultadoOperacionBase.datos_incorrectos;
                } else {
                    if (d.IdEtapaProceso == defecto.IdEtapaProceso)
                    {
                        switch ((TipoObjetoEtapa)defecto.TipoElemento)
                        {
                            case TipoObjetoEtapa.caja:
                                if (!string.IsNullOrEmpty(defecto.CodigoExterno))
                                {
                                    c = db.Caja.Where(x => x.CodigoExterno == defecto.CodigoExterno && x.IdProyecto == defecto.IdProyecto).Take(1).SingleOrDefault();
                                }
                                else
                                {
                                    c = db.Caja.Find(defecto.IdObjetoAsociado);
                                }

                                if (c != null)
                                {
                                    hd = db.HistorialDefectos.Where(x => x.IdObjetoAsociado == c.IdCaja &&
                                    x.IdReportadoPor == defecto.IdReportadoPor &&
                                    x.DefectoEtapaLoteId == defecto.DefectoEtapaLoteId &&
                                    x.IdEmpleado == defecto.IdEmpleado).Take(1).SingleOrDefault();
                                    if (hd == null)
                                    {
                                        hd = new HistorialDefectos()
                                        {
                                            Fecha = DateTime.Now,
                                            DefectoEtapaLoteId = defecto.DefectoEtapaLoteId,
                                            IdEmpleado = defecto.IdEmpleado,
                                            IdReportadoPor = defecto.IdReportadoPor,
                                            IdProyecto = defecto.IdProyecto,
                                            IdSitioLaboral = defecto.IdSitioLaboral,
                                            IdEtapaProceso = defecto.IdEtapaProceso,
                                            TipoElemento = TipoObjetoEtapa.caja,
                                            CodigoExterno = c.CodigoExterno,
                                            IdObjetoAsociado = c.IdCaja
                                        };

                                        db.HistorialDefectos.Add(hd);
                                        await db.SaveChangesAsync();

                                        resultado.Resultado = ResultadoOperacionBase.exito;
                                        resultado.Fecha = hd.Fecha;
                                    }
                                    else
                                    {
                                        resultado.Resultado = ResultadoOperacionBase.duplicado;
                                        resultado.Fecha = hd.Fecha;
                                    }

                                }
                                else
                                {
                                    resultado.Resultado = ResultadoOperacionBase.datos_incorrectos;
                                }
                                break;

                            case TipoObjetoEtapa.documento :
                                break;

                            case TipoObjetoEtapa.expediente :
                                break;


                            default:
                                resultado.Resultado = ResultadoOperacionBase.datos_incorrectos;
                                break;
                        }

                    }
                    else {
                        resultado.Resultado = ResultadoOperacionBase.datos_incorrectos;
                    }



    
                }

           }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                resultado.Mensaje = ex.Message;
                resultado.Resultado = ResultadoOperacionBase.error_aplicacion;
            }
          

            return resultado;
        }

        public async Task<DTOResultadoOperacionBase> CreaDefectoDesdeCaja(int IdCaja, string IdEtapa, int TipoDefectoId, string IdEmpleado) {
            DTOResultadoOperacionBase resultado = new DTOResultadoOperacionBase();

            FileLog.Log($"IdCaja {IdCaja}  IdEtapa {IdEtapa}  TipoDefectoId {TipoDefectoId} TipoDefectoId {IdEmpleado}");

            try
            {
                Caja c = db.Caja.Find(IdCaja);
                HistorialProceso hp = db.HistorialProceso.Where(x => x.IdEtapaProceso == IdEtapa && x.IdObjetoAsociado == IdCaja && x.TipoObjetoAplicable == (int)TipoObjetoEtapa.caja).Take(1).SingleOrDefault();
                DefectoEtapaLote d = db.DefectosEtapaLote.Find(TipoDefectoId);
                HistorialDefectos hd;

                if ((c != null) && (hp != null) && (d != null))
                {

                    hd = db.HistorialDefectos.Where(x => x.IdObjetoAsociado == IdCaja 
                    && x.IdReportadoPor == IdEmpleado 
                    && x.DefectoEtapaLoteId == TipoDefectoId).Take(1).SingleOrDefault();

                    if (hd == null)
                    {
                        FileLog.Log($"Nuevo");
   
                           hd = new HistorialDefectos()
                        {
                            Fecha = DateTime.Now,
                            DefectoEtapaLoteId = TipoDefectoId,
                            IdEmpleado = hp.IdEmpleado,
                            IdReportadoPor = IdEmpleado,
                            IdProyecto = c.IdProyecto,
                            IdSitioLaboral = c.IdSitioLaboral,
                            IdEtapaProceso = IdEtapa,
                            TipoElemento = TipoObjetoEtapa.caja,
                            CodigoExterno = c.CodigoExterno,
                            IdObjetoAsociado = IdCaja

                        };

                        db.HistorialDefectos.Add(hd);
                        await db.SaveChangesAsync();

                        resultado.Resultado = ResultadoOperacionBase.exito;
                        resultado.Fecha = hd.Fecha;
                    }
                    else
                    {
                        FileLog.Log($"Existente");
                        resultado.Resultado = ResultadoOperacionBase.duplicado;
                        resultado.Fecha = hd.Fecha;
                    }

                }
                else
                {
                    FileLog.Log($"Incorrecto");
                    resultado.Resultado = ResultadoOperacionBase.datos_incorrectos;
                }

            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                resultado.Mensaje = ex.Message;
                resultado.Resultado = ResultadoOperacionBase.error_aplicacion;
            }
          

            return resultado;
        }


        public async Task<ResultadoAsistencia> APIRegistrarAsistencia(double tolerancia,
            double tiempoSalida, string IdProyecto, string IdSitioLaboral, bool entrada)
        {
            string IdUnico = session.UserId;
            Ultimoerror = "";
            HoraEvento = DateTime.MinValue;
            ResultadoAsistencia result = ResultadoAsistencia.invalido;
            ARGUZCTLEntities db = new ARGUZCTLEntities();

            ControlUtil.log.FileLog.Log("IdUnico: " + IdUnico);
            try
            {
                Empleado emp = await db.Empleado.FindAsync(IdUnico);
                EventoAsistencia ev;
                List<RolEmpleado> listRe;
                RolEmpleado re = new RolEmpleado();
                HorarioLaboral horario;
                DiaHorarioLaboral dia;

                DateTime today = DateTime.Now.Date;
                short day = (short)today.DayOfWeek;


                if (db.Proyecto.Find(IdProyecto) == null) {
                    Ultimoerror = "Datos de proyecto no válidos";
                    return ResultadoAsistencia.error;
                }

                if (db.SitioLaboral.Find(IdSitioLaboral) == null)
                {
                    Ultimoerror = "Datos de sitio no válidos";
                    return ResultadoAsistencia.error;
                }


                List<EventoAsistencia> asistencias = (from o in db.EventoAsistencia
                                                      where o.IdEmpleado == emp.IdEmpleado
                                                         && o.Fecha.Year == today.Year
                                                         && o.Fecha.Month == today.Month
                                                         && o.Fecha.Day == today.Day
                                                         && o.IdProyecto == IdProyecto
                                                         && o.IdSitioLaboral == IdSitioLaboral
                                                      orderby o.IndiceDia descending
                                                      select o).ToList();

                ControlUtil.log.FileLog.Log($"Eventos dia { asistencias.Count }");

                listRe = db.RolEmpleado.Where(x => x.IdEmpleado == emp.IdEmpleado && x.IdSitioLaboral == IdSitioLaboral).ToList();
                if (listRe != null)
                {
                    ControlUtil.log.FileLog.Log($"empleado en sitio laboral  { "OK" }");

                    re = listRe.Where(x => x.IdSitioLaboral == IdSitioLaboral).FirstOrDefault();

                    if (re.IdHorarioLaboral != null && re.IdTurnoHorarioLaboral != null)
                    {
                        ControlUtil.log.FileLog.Log($"Turno válido { re.IdTurnoHorarioLaboral }");

                        horario = await db.HorarioLaboral.FindAsync(re.IdHorarioLaboral);
                        dia = db.DiaHorarioLaboral.Where(x => x.IdHorarioLaboral == horario.IdHorarioLaboral && x.IdTurnoHorarioLaboral == re.IdTurnoHorarioLaboral && x.Dia == day).FirstOrDefault();
                        ControlUtil.log.FileLog.Log("dia " + dia.IdDiaHorarioLaboral);
                        if (dia != null)
                        {
                            ControlUtil.log.FileLog.Log($"Día válido {dia }");

                            if (entrada)
                            {

                                ControlUtil.log.FileLog.Log($"Entrada { dia }");
                                // no hay registro de ingreso
                                ev = asistencias.Where(x => x.Tipo == (short)TipoAsistencia.Ingreso).Take(1).SingleOrDefault();
                                if (ev == null)
                                {

                                    ControlUtil.log.FileLog.Log($"NO hay previo { dia }");
                                    ev = new EventoAsistencia
                                    {
                                        IdEmpleado = emp.IdEmpleado,
                                        IdSitioLaboral = IdSitioLaboral,
                                        IdProyecto = re.IdProyecto,
                                        Fecha = DateTime.Now,
                                        Tipo = (short)TipoAsistencia.Ingreso,
                                        IndiceDia = 1,
                                        Justificado = false,
                                        IdJustificanteAsistencia = null
                                    };

                                    ControlUtil.log.FileLog.Log($" {DateTime.Now.TimeOfDay} > { dia.HoraInicio.AddMinutes(tolerancia).TimeOfDay }");

                                    if (DateTime.Now.TimeOfDay > dia.HoraInicio.AddMinutes(tolerancia).TimeOfDay)
                                    {
                                        ControlUtil.log.FileLog.Log($"Retardo");
                                        ev.Retardo = true;
                                        result = ResultadoAsistencia.retardo;
                                    }
                                    else
                                    {
                                        ControlUtil.log.FileLog.Log($"Acceso ok");
                                        ev.Retardo = false;
                                        result = ResultadoAsistencia.entrada;
                                    }
                                    HoraEvento = ev.Fecha;
                                    db.EventoAsistencia.Add(ev);
                                    await db.SaveChangesAsync();

                                }
                                else
                                {
                                    ControlUtil.log.FileLog.Log($"Regstor previo");
                                    HoraEvento = ev.Fecha;
                                    result = ResultadoAsistencia.registroPrevio;
                                }

                            }
                            else
                            {

                                ControlUtil.log.FileLog.Log($"SAlida {dia}");
                                ev = asistencias.Where(x => x.Tipo == (short)TipoAsistencia.salida).Take(1).SingleOrDefault();
                                if (ev == null)
                                {
                                    ControlUtil.log.FileLog.Log($"NO hay previo { dia }");
                                    ev = new EventoAsistencia
                                    {
                                        IdEmpleado = emp.IdEmpleado,
                                        IdSitioLaboral = IdSitioLaboral,
                                        IdProyecto = re.IdProyecto,
                                        Fecha = DateTime.Now,
                                        IndiceDia = 10,
                                        Justificado = false,
                                        IdJustificanteAsistencia = null
                                    };

                                    ControlUtil.log.FileLog.Log($"{dia.HoraFinal.TimeOfDay} <= {DateTime.Now.TimeOfDay}");
                                    if (dia.HoraFinal.TimeOfDay <= DateTime.Now.TimeOfDay)
                                    {
                                        ControlUtil.log.FileLog.Log($"Salida válida");
                                        HoraEvento = ev.Fecha;
                                        ev.Tipo = (short)TipoAsistencia.salida;
                                        result = ResultadoAsistencia.salida;
                                        db.EventoAsistencia.Add(ev);
                                        await db.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        ControlUtil.log.FileLog.Log($"Salida NO válida");

                                        result = ResultadoAsistencia.noSalida;
                                    }
                                }
                                else
                                {
                                    ControlUtil.log.FileLog.Log($"Registro previo");
                                    HoraEvento = ev.Fecha;
                                    result = ResultadoAsistencia.registroPrevio;
                                }

                            }

                        }
                        else
                        {
                            result = ResultadoAsistencia.diaNoLaboral;
                        }
                    }
                    else
                    {
                        result = ResultadoAsistencia.sinHorario;
                    }
                }
                else
                {
                    result = ResultadoAsistencia.invalido;
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error: " + ex.ToString());
                Ultimoerror = ex.Message;
                result = ResultadoAsistencia.error;
            }

            return result;
        }


        public async Task<DTOInfoProyecto> APIProyectoInfo(string IdProyecto) {
            string sqls;
            DTOInfoProyecto info = new DTOInfoProyecto();
            UltimoError = "";
            try
            {
                sqls = $@"
                    select ep.IdTipoLote, ep.IdEtapaProceso, ep.Etapa, ep.Indice, ep.TipoObjetoAplicable  from Proyecto p
                    inner join LoteProyecto lp on p.IdProyecto = lp.IdProyecto
                    inner join TipoLote tl on lp.IdTipoLote=tl.IdTipoLote
                    inner join EtapaProceso ep on lp.IdTipoLote = ep.IdTipoLote and ep.Elminada=0
                    where p.IdProyecto ='{IdProyecto}'
                    ";
                info.Etapas = await Task.Run(() => db.Database.SqlQuery<DTOEtapaProceso>(sqls, new SqlParameter("", "")).ToList());

                sqls = $@"
                    select distinct e.IdEmpleado, e.Nombre + ' ' + e.Apellidos as NombreCompleto  from Proyecto p
                    inner join  RolEmpleado re on p.IdProyecto = re.IdProyecto
                    inner join Empleado e on re.IdEmpleado = e.IdEmpleado
                    where p.IdProyecto ='{IdProyecto}'
                    ";
                info.Empleados = await Task.Run(() => db.Database.SqlQuery<DTOEmpleado>(sqls, new SqlParameter("", "")).ToList());

                sqls = $@"
                    select distinct tl.IdTipoLote, tl.Nombre  from Proyecto p
                    inner join LoteProyecto lp on p.IdProyecto = lp.IdProyecto
                    inner join TipoLote tl on lp.IdTipoLote=tl.IdTipoLote
                    inner join EtapaProceso ep on lp.IdTipoLote = ep.IdTipoLote and ep.Elminada=0
                    where p.IdProyecto ='{IdProyecto}'
                    ";
                info.TiposLote = await Task.Run(() => db.Database.SqlQuery<DTOTipoLote>(sqls, new SqlParameter("", "")).ToList());

                sqls = $@"
                    select distinct de.Id, de.Nombre , de.Descripcion, de.TipoElemento, de.IdTipoLote, de.IdEtapaProceso  from Proyecto p
                    inner join LoteProyecto lp on p.IdProyecto = lp.IdProyecto
                     inner join DefectoEtapaLote de on lp.IdTipoLote = de.IdTipoLote
                    where p.IdProyecto ='{IdProyecto}'
                    ";
                info.Defectos = await Task.Run(() => db.Database.SqlQuery<DTODefectoEtapaLote>(sqls, new SqlParameter("", "")).ToList());


                return info;
            }
            catch (Exception ex)
            {
                Ultimoerror = ex.Message;
                return null;
            }
           

        }


        public List<DTOSitioLaboral> ObtieneSitiosLaborales(bool IncluirInacticos) {
            List<DTOSitioLaboral> lista = new List<DTOSitioLaboral>();
            this.resultado = Resultado.resultado_ok;
            this.UltimoError = "";
            try
            {

                Empleado emp = db.Empleado.Find(session.UserId);

          
                if (emp.AdministradorSistema)
                {
                    if (IncluirInacticos)
                    {
                        lista = db.SitioLaboral.OrderBy(x => x.Nombre).Select(x => new DTOSitioLaboral() { Id = x.IdSitioLaboral, Nombre = x.Nombre, ProyectoId = x.IdProyecto }).ToList();
                    }
                    else
                    {
                        lista = db.SitioLaboral.Where(x => x.Proyecto.Status == 0).OrderBy(x => x.Nombre).Select(x => new DTOSitioLaboral() { Id = x.IdSitioLaboral, Nombre = x.Nombre, ProyectoId = x.IdProyecto }).ToList();
                    }
                }
                else
                {

                    string sql = $@"select distinct s.*  from RolEmpleado re
                        inner join Proyecto p on re.IdProyecto = p.IdProyecto
                        inner join SitioLaboral s on p.IdProyecto = s.IdProyecto
                        where re.IdEmpleado ='{session.UserId}'";

                  
                    if (!IncluirInacticos)
                    {
                        sql += " and p.Status =0";
                    }
                    sql += " order by Nombre";

                 

                    lista = db.Database.SqlQuery<SitioLaboral>(sql, new SqlParameter("", "")).Select(x => new DTOSitioLaboral() { Id = x.IdSitioLaboral, Nombre = x.Nombre, ProyectoId = x.IdProyecto }).ToList();
                }

                return lista;
            }
            catch (Exception ex)
            {
                this.resultado = Resultado.resultado_error;
                this.UltimoError = ex.Message;
                return null;
            }
          
        }


        public List<DTOProyecto> ObtieneProyectos(bool IncluirInacticos)
        {
            List<DTOProyecto> lista = new List<DTOProyecto>();
            this.resultado = Resultado.resultado_ok;
            this.UltimoError = "";

            try
            {

                Empleado emp = db.Empleado.Find(session.UserId);

                ControlUtil.log.FileLog.Log($"----{emp.AdministradorSistema}----------");

                if (emp.AdministradorSistema)
                {
                    if (IncluirInacticos)
                    {
                        lista = db.Proyecto.OrderBy(x => x.Nombre).Select(x => new DTOProyecto() { Id = x.IdProyecto, Nombre = x.Nombre }).ToList();
                    }
                    else
                    {
                        lista = db.Proyecto.Where(x => x.Status == 0).OrderBy(x => x.Nombre).Select(x => new DTOProyecto() { Id = x.IdProyecto, Nombre = x.Nombre }).ToList();
                    }
                }
                else
                {
                    string sql = $@"select distinct p.*  from RolEmpleado re
                                inner join Proyecto p on re.IdProyecto = p.IdProyecto
                                where re.IdEmpleado ='{session.UserId}'";
                    if (!IncluirInacticos)
                    {
                        sql += " and p.Status =0";
                    }
                    sql += " order by Nombre";

                    ControlUtil.log.FileLog.Log($"{sql}");

                    lista = db.Database.SqlQuery<Proyecto>(sql, new SqlParameter("", "")).Select(x => new DTOProyecto() { Id = x.IdProyecto, Nombre = x.Nombre }).ToList();
                }

                return lista;
            }
            catch (Exception ex)
            {
                this.resultado = Resultado.resultado_error;
                this.UltimoError = ex.Message;
                return null;
            }

        }

        #region Estadisticas


        public async Task<List<DTOEstadisticaBasica>> EstadisticaEmpleado(string Id, int dias, bool ObtenerUnicos) {

            List<DTOEstadisticaBasica> resultado;
            DateTime start = DateTime.Now.AddDays((-1) * dias);
            DateTime end = DateTime.Now; 

            string sql = $@"
					    set dateformat dmy;
						select ep.Etapa as Etiqueta, cast( count(hp.Idempleado) as decimal) as Valor
						from HistorialProceso  hp
						inner join Empleado emp on hp.IdEmpleado = emp.IdEmpleado 
						inner join EtapaProceso ep on hp.IdEtapaProceso = ep.IdEtapaProceso and ep.Elminada=0
						where hp.IdEmpleado='{Id}' 
						and hp.FechaFinalizacion between '{start.ToString("dd/MM/yyyy")} 00:00:00' and '{end.ToString("dd/MM/yyyy")} 23:59:59'
						group by ep.Etapa
						order by ep.Etapa
                        ";

        

            resultado = await Task.Run(() => db.Database.SqlQuery<DTOEstadisticaBasica>(sql, new SqlParameter("", "")).ToList());

            if (ObtenerUnicos)
            {
                foreach (DTOEstadisticaBasica eb in resultado)
                {
                    sql = $@"
	                    set dateformat dmy;
						                     select  distinct c.CodigoInterno as Etiqueta, hp.FechaFinalizacion  as Fecha
						                    from HistorialProceso  hp
						                     inner join Caja c on hp.IdObjetoAsociado = c.IdCaja 
						                     inner join EtapaProceso ep on hp.IdEtapaProceso = ep.IdEtapaProceso and ep.Elminada=0
						                    where hp.IdEmpleado='{Id}' 
						                    and hp.FechaFinalizacion between '{start.ToString("dd/MM/yyyy")} 00:00:00' and '{end.ToString("dd/MM/yyyy")} 23:59:59'
						                    and ep.Etapa ='{eb.Etiqueta}'
						                    order by hp.FechaFinalizacion, c.CodigoInterno
                    ";
 
                    eb.ObjetosUnicos = await Task.Run(() => db.Database.SqlQuery<DTOObjetoEstadistica>(sql, new SqlParameter("", "")).ToList());
                }
            }
            return resultado;

        }


        #endregion region


        #region Cajas

        public async Task<EstadoFinalizacion> FinalizarCajaPorIdestado(int Id)
        {
            EstadoFinalizacion resp = EstadoFinalizacion.ninguno;
            try
            {
                EstadoActualObjeto estado = await db.EstadoActualObjeto.FindAsync(Id);

                Caja c = (from o in db.Caja where o.IdCaja == estado.IdObjetoAsociado select o).First();
            
                Empleado emp = (from o in db.Empleado where o.IdEmpleado == estado.IdEmpleado select o).First();

        
 

                resp = EjecutorEtapas.FinalizarCaja(c.IdCaja, c.CodigoExterno, emp.IdUnico, "", c.IdEtapaProceso);


            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                resp = EstadoFinalizacion.error_sistema;


            }
            return resp;

        }

        public async Task<List<DTOHPCajaUsuario>> ObtieneCajasAbiertasUsuario(string IdUsuario, string Caja)
        {
            try
            {
        

                List<DTOHPCajaUsuario> lista = new List<DTOHPCajaUsuario>();
                string sqls = $@"
                       select 
                        etapa.Etapa, caja.IdCaja, caja.CodigoInterno, 
                        historial.FechaRegistro
                        , historial.FechaInicio,  historial.FechaFinalizacion,
                        historial.IdEmpleado,  
                        historial.IdHistorialProceso, 
                        etapa.IdEtapaProceso, etapa.IdEtapaProcesoPadre
                          from HistorialProceso historial
                        inner join Empleado empleado on historial.IdEmpleado = empleado.IdEmpleado
                        inner join EtapaProceso etapa on historial.IdEtapaProceso = etapa.IdEtapaProceso  and etapa.Elminada=0
                        inner join Caja caja on historial.IdObjetoAsociado = caja.IdCaja
                        where historial.FechaFinalizacion is  null and historial.TipoObjetoAplicable =0 
                        and historial.IdEmpleado='{IdUsuario}'
                        ";
                if ((Caja != "''") && (Caja != ""))
                {
                    sqls += $" and caja.CodigoInterno like '%{Caja}%'";
                }

                FileLog.Log($"{sqls}");
                lista = await Task.Run(() => db.Database.SqlQuery<DTOHPCajaUsuario>(sqls, new SqlParameter("", "")).ToList());

                return lista;
            }
            catch (Exception ex)
            {

                FileLog.Log($"{ex.ToString()}");
                return null;

            }

        }

        public async Task<List<DTOCaja>> BuscarCajas(POSTBuscarCaja buscar)
        {
            try
            {
                List<DTOCaja> lista = new List<DTOCaja>();
                string sqls = $@"

                         select top 50
                       IdCaja, CodigoInterno from Caja caja 
                        where caja.IdProyecto ='{buscar.ProyectoId}' and caja.CodigoInterno like '%{buscar.Caja}%'
                        order by caja.CodigoInterno
                        ";


                FileLog.Log($"{sqls}");
                lista = await Task.Run(() => db.Database.SqlQuery<DTOCaja>(sqls, new SqlParameter("", "")).ToList());

                return lista;
            }
            catch (Exception ex)
            {

                FileLog.Log($"{ex.ToString()}");
                return null;

            }

        }


        public async Task<DTODetalleCaja> DetalleCaja(int IdCaja)
        {
            try
            {

                Caja c = db.Caja.Where(x => x.IdCaja == IdCaja).SingleOrDefault();
                if (c != null)
                {
                    DTODetalleCaja resultado = new DTODetalleCaja()
                    {
                        CodigoInterno = c.CodigoInterno,
                        ConteoExpedientes = c.ConteoExpedientes,
                        ExpedientesCMS = c.ExpedientesCMS,
                        IdCaja = c.IdCaja,
                        Indice = c.Indice,
                        Ruta = c.Ruta,
                        ExpedientesFisicos = c.ExpedientesFisicos
                    };

                    resultado.Expedientes = db.Expediente.Where(x => x.IdCaja == IdCaja).OrderBy(x => x.Indice)
                        .Select(x => new DTOExpediente()
                        {
                            ConteoArchivos = x.ConteoArchivos.HasValue ? (int)x.ConteoArchivos : 0,
                            Estado = x.Estado,
                            RevisadoQA = x.RevisadoQA,
                            CodigoInterno = x.CodigoInterno,
                            IdExpediente = x.IdExpediente
                        }).ToList();

                    string sql = $@"
						select hp.IdHistorialProceso, hp.FechaInicio, hp.FechaFinalizacion, hp.EstadoProceso,
						emp.Nombre + ' ' + emp.Apellidos as Empleado , emp.IdEmpleado, ep.IdEtapaProceso , ep.Etapa
						from HistorialProceso  hp
						inner join Empleado emp on hp.IdEmpleado = emp.IdEmpleado 
						inner join EtapaProceso ep on hp.IdEtapaProceso = ep.IdEtapaProceso and ep.Elminada=0
						where  hp.IdObjetoAsociado ={IdCaja} order by hp.FechaInicio desc
                        ";


                    resultado.Historial = await Task.Run(() => db.Database.SqlQuery<DTOHistorialProceso>(sql, new SqlParameter("", "")).ToList());

                    sql = $@"
	                   select ea.EstadoActualObjetoId, ea.IdEtapaProceso, ea.FechaAsignacionEstado, ea.EstadoProceso, 
	                   ea.IdEmpleado, ep.Etapa 
                       from EstadoActualObjeto  ea 
					   inner join EtapaProceso ep on ea.IdEtapaProceso=ep.IdEtapaProceso and ep.Elminada=0
					   where ea.IdObjetoAsociado = {IdCaja} and ea.TipoObjetoAplicable =0
                    ";

                    resultado.EstadoActual = await Task.Run(() => db.Database.SqlQuery<DTOEstadoActualObjeto>(sql, new SqlParameter("", "")).ToList());


                    return resultado;
                }

                return null;
            }
            catch (Exception ex)
            {

                FileLog.Log($"{ex.ToString()}");
                return null;

            }

        }


        #endregion






    }
}
