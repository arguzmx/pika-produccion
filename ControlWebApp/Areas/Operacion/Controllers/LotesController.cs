using Angle.Helpers;
using Angle.Models;
using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.Login;
using ControlViewModel.Lotes;
using ControlViewModel.Operacion.Lotes;
using ControlViewModelPatch.Operacion;
using DBModelSQL.DataModel;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.Operacion.Controllers
{
    public class LotesController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public LotesController()
        {
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        public FileResult ExportElementosLote(int id)
        {
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            string str = string.Concat("select *  from VistaResumenLote where IdLote=", id.ToString(), " order by [IndiceCaja], [IndiceExpediente]");
            Lote lote = (
                from o in aRGUZCTLEntity.Lote
                where o.IdLote == id
                select o).First<Lote>();
            List<VistaResumenLote> list = aRGUZCTLEntity.Database.SqlQuery<VistaResumenLote>(str, new object[] { new SqlParameter("", "") }).ToList<VistaResumenLote>();
            string str1 = "Caja\tIndice\tExpediente\r\n";
            foreach (VistaResumenLote vistaResumenLote in list)
            {
                string[] cICaja = new string[] { str1, vistaResumenLote.CICaja, "\t", null, null, null, null };
                cICaja[3] = vistaResumenLote.IndiceExpediente.ToString();
                cICaja[4] = "\t";
                cICaja[5] = vistaResumenLote.CIExpediente;
                cICaja[6] = "\r\n";
                str1 = string.Concat(cICaja);
            }
            FileResult fileResult = this.File((new UTF8Encoding()).GetBytes(str1), "text/csv", string.Concat(lote.Nombre, ".txt"));
            return fileResult;
        }

        public async Task<ActionResult> AddCajasLote(int id)
        {
            DbSet<Lote> lote = this.db.Lote;
            Lote lote1 = await (
                from x in lote
                where x.IdLote == id
                select x).FirstAsync<Lote>();
            return base.View(lote1);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddCajasLote(
       int Idlote,
       string listado,
       string inicial,
       string final,
       string prefix = "")
        {
            FileLog.Log(nameof(AddCajasLote));
            try
            {
                List<string> cajas = new List<string>();
                int padding = 6;
                if (string.IsNullOrEmpty(listado))
                {
                    int i;
                    int o;
                    if (!string.IsNullOrEmpty(inicial) && !string.IsNullOrEmpty(final) && int.TryParse(inicial, out i) && int.TryParse(final, out o))
                    {
                        int x = i;
                        for (; i <= o; ++i)
                            cajas.Add(i.ToString().PadLeft(padding, '0'));
                    }
                }
                else
                    cajas = ((IEnumerable<string>)listado.Split('\n')).ToList<string>();
                int num = cajas.Count<string>();
                FileLog.Log(num.ToString());
                FileLog.Log(Idlote.ToString());
                Lote tmplote = this.db.Lote.Where<Lote>((Expression<Func<Lote, bool>>)(o => o.IdLote == Idlote)).First<Lote>();
                if (tmplote == null)
                    FileLog.Log("TMPLLOTE NULL");
                else
                    FileLog.Log("TMPLLOTE OK");
                CookieData cookie = CookieManager.readUserCookie(this.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string IdEmpleado = cookie.IdEmpleado;
                int repetidas = 0;
                foreach (string str in cajas)
                {
                    string s = str;
                    string ss = prefix + s.TrimEnd().TrimStart();
                    FileLog.Log("+" + ss);
                    Caja tempc = this.db.Caja.Where<Caja>((Expression<Func<Caja, bool>>)(o => o.IdLote == (int?)Idlote && o.CodigoInterno == ss)).SingleOrDefault<Caja>();
                    if (tempc == null)
                    {
                        FileLog.Log("Not found " + ss);
                        int consecutivo = 1;
                        try
                        {
                            consecutivo = this.db.Caja.Where<Caja>((Expression<Func<Caja, bool>>)(o => o.IdLote == (int?)Idlote)).Select<Caja, int>((Expression<Func<Caja, int>>)(o => o.Indice)).Max<int>() + 1;
                        }
                        catch (Exception ex1)
                        {
                            Exception ex = ex1;
                        }
                        FileLog.Log("Consecutivo " + consecutivo.ToString());
                        tempc = new Caja();
                        tempc.IdProyecto = tmplote.IdProyecto;
                        tempc.IdSitioLaboral = tmplote.IdSitioLaboral;
                        tempc.IdLote = new int?(tmplote.IdLote);
                        tempc.IdEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(tmplote.IdTipoLote).IdEtapaProceso;
                        tempc.CodigoInterno = ss;
                        tempc.CodigoExterno = ss;
                        tempc.Indice = consecutivo;
                        tempc.ProcesoFinalizado = true;
                        tempc.Ruta = "";
                        tempc.RutaFisica = "";
                        this.db.Caja.Add(tempc);
                        this.db.SaveChanges();
                        FileLog.Log("SAVec caja ");
                        HistorialProceso hp = new HistorialProceso()
                        {
                            IdProyecto = tmplote.IdProyecto,
                            IdSitioLaboral = tmplote.IdSitioLaboral,
                            IdEmpleado = IdEmpleado,
                            IdEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(tmplote.IdTipoLote).IdEtapaProceso,
                            FechaRegistro = DateTime.Now,
                            FechaInicio = DateTime.Now,
                            FechaFinalizacion = new DateTime?(DateTime.Now),
                            TipoObjetoAplicable = 0,
                            IdEmpleadosAdicionales = "",
                            IdObjetoAsociado = tempc.IdCaja,
                            EstadoProceso = 10
                        };
                        this.db.HistorialProceso.Add(hp);
                        this.db.SaveChanges();
                        EstadoActualObjeto estado = new EstadoActualObjeto()
                        {
                            IdEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(tmplote.IdTipoLote).IdEtapaProceso,
                            IdObjetoAsociado = tempc.IdCaja,
                            FechaAsignacionEstado = DateTime.Now,
                            TipoObjetoAplicable = 0,
                            EstadoProceso = 10
                        };
                        this.db.EstadoActualObjeto.Add(estado);
                        this.db.SaveChanges();
                        hp = (HistorialProceso)null;
                        estado = (EstadoActualObjeto)null;
                    }
                    else
                        num = repetidas++;
                    tempc = (Caja)null;
                    s = (string)null;
                }
                return (ActionResult)this.RedirectToAction("ElementosLote", (object)new
                {
                    id = Idlote,
                    r = repetidas
                });
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                Lote lote = await this.db.Lote.Where<Lote>((Expression<Func<Lote, bool>>)(x => x.IdLote == Idlote)).FirstAsync<Lote>();
                return (ActionResult)this.View((object)lote);
            }

        }


        public async Task<ActionResult> AddElementosLote(int id)
        {
            DbSet<Lote> lote = this.db.Lote;
            Lote lote1 = await (
                from x in lote
                where x.IdLote == id
                select x).FirstAsync<Lote>();
            return base.View(lote1);
        }




        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _DetalleCaja(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CajasVM cajasVM = new CajasVM();
                ((dynamic)base.ViewBag).P = this.GetPermisos();
                httpStatusCodeResult = base.PartialView(cajasVM.GetCajaById(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _DetalleLote(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                Lote loteById = (new LotesVM()).GetLoteById(id);
                ((dynamic)base.ViewBag).P = this.GetPermisos();
                httpStatusCodeResult = base.PartialView(loteById);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'W', IsAjax = true)]
        [HttpGet]
        public ActionResult _EditorAddCajasLote()
        {
            return base.PartialView();
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCajasALote(int Idlote, string listado, string inicial, string final, string prefix = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CajasVM cajasVM = new CajasVM();
                Lote loteById = (new LotesVM()).GetLoteById(Idlote);
                string idEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(loteById.IdTipoLote).IdEtapaProceso;
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string idEmpleado = cookieDatum.IdEmpleado;
                httpStatusCodeResult = base.Json(cajasVM.AddCajas(loteById, idEmpleado, idEtapaProceso, listado, inicial, final, prefix));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }



     

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddElementosLote([Bind(Include = "IdLote,listado")] int Idlote, string listado)
        {
            try
            {
                List<string> lineas = ((IEnumerable<string>)listado.Split('\n')).ToList<string>();
                List<AltaLoteExpediente> altas = new List<AltaLoteExpediente>();
                List<string> cajas = new List<string>();
                CookieData cookie = CookieManager.readUserCookie(this.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string IdEmpleado = cookie.IdEmpleado;
                string lineasError = "";
                bool entradaOK = true;
                int num;
                for (int i = 0; i < lineas.Count; num = i++)
                {
                    if (((IEnumerable<string>)lineas[i].Split('\t')).Count<string>() == 3)
                    {
                        entradaOK = true;
                        string idcaja = ((IEnumerable<string>)lineas[i].Split('\t')).ToList<string>()[0].TrimEnd().TrimStart();
                        string consecutivo = ((IEnumerable<string>)lineas[i].Split('\t')).ToList<string>()[1].TrimEnd().TrimStart();
                        string idexpediente = ((IEnumerable<string>)lineas[i].Split('\t')).ToList<string>()[2].TrimEnd().TrimStart();
                        string errstr = "";
                        if (idcaja == "" || consecutivo == "" || idexpediente == "")
                        {
                            errstr += "Elementos vacíos,";
                            entradaOK = false;
                        }
                        else if (!int.TryParse(consecutivo, out int _))
                        {
                            errstr += "Consecutivo no numérico,";
                            entradaOK = false;
                        }
                        if (entradaOK)
                        {
                            if (cajas.IndexOf(idcaja) < 0)
                                cajas.Add(idcaja);
                            altas.Add(new AltaLoteExpediente()
                            {
                                IdCaja = idcaja,
                                ConsecutivoExpediente = int.Parse(consecutivo),
                                IdExpediente = idexpediente
                            });
                        }
                        else
                        {
                            string str1 = lineasError;
                            num = i + 1;
                            string str2 = num.ToString();
                            lineasError = str1 + str2 + ",";
                            ModelStateDictionary modelState = this.ModelState;
                            string[] strArray = new string[5]
                            {
                "Error línea ",
                null,
                null,
                null,
                null
                            };
                            num = i + 1;
                            strArray[1] = num.ToString();
                            strArray[2] = " (";
                            strArray[3] = errstr.TrimEnd(',');
                            strArray[4] = ")";
                            string errorMessage = string.Concat(strArray);
                            modelState.AddModelError("", errorMessage);
                        }
                        idcaja = (string)null;
                        consecutivo = (string)null;
                        idexpediente = (string)null;
                        errstr = (string)null;
                    }
                    else if (lineas[i].TrimEnd().TrimStart() != "")
                    {
                        string str1 = lineasError;
                        num = i + 1;
                        string str2 = num.ToString();
                        lineasError = str1 + str2 + ",";
                    }
                }
                if (!(lineasError != "") && this.ModelState.IsValid)
                {
                    Lote tmplote = this.db.Lote.Where<Lote>((Expression<Func<Lote, bool>>)(o => o.IdLote == Idlote)).First<Lote>();
                    List<DocumentoTipoLote> docs = this.db.DocumentoTipoLote.Where<DocumentoTipoLote>((Expression<Func<DocumentoTipoLote, bool>>)(o => o.IdTipoLote == tmplote.IdTipoLote)).OrderBy<DocumentoTipoLote, int>((Expression<Func<DocumentoTipoLote, int>>)(o => o.Indice)).ToList<DocumentoTipoLote>();
                    foreach (string str in cajas)
                    {
                        string caja = str;
                        Caja tempc = this.db.Caja.Where<Caja>((Expression<Func<Caja, bool>>)(o => o.IdLote == (int?)Idlote && o.CodigoInterno == caja)).SingleOrDefault<Caja>();
                        if (tempc == null)
                        {
                            int consecutivo = 1;
                            try
                            {
                                consecutivo = this.db.Caja.Where<Caja>((Expression<Func<Caja, bool>>)(o => o.IdLote == (int?)Idlote)).Select<Caja, int>((Expression<Func<Caja, int>>)(o => o.Indice)).Max<int>() + 1;
                            }
                            catch (Exception ex1)
                            {
                                Exception ex = ex1;
                            }
                            tempc = new Caja();
                            tempc.IdProyecto = tmplote.IdProyecto;
                            tempc.IdSitioLaboral = tmplote.IdSitioLaboral;
                            tempc.IdLote = new int?(tmplote.IdLote);
                            tempc.IdEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(tmplote.IdTipoLote).IdEtapaProceso;
                            tempc.CodigoInterno = caja;
                            tempc.CodigoExterno = caja;
                            tempc.Indice = consecutivo;
                            tempc.ProcesoFinalizado = true;
                            tempc.Ruta = "";
                            tempc.RutaFisica = "";
                            this.db.Caja.Add(tempc);
                            this.db.SaveChanges();
                            HistorialProceso hp = new HistorialProceso()
                            {
                                IdProyecto = tmplote.IdProyecto,
                                IdSitioLaboral = tmplote.IdSitioLaboral,
                                IdEmpleado = IdEmpleado,
                                IdEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(tmplote.IdTipoLote).IdEtapaProceso,
                                FechaRegistro = DateTime.Now,
                                FechaInicio = DateTime.Now,
                                FechaFinalizacion = new DateTime?(DateTime.Now),
                                TipoObjetoAplicable = 0,
                                IdEmpleadosAdicionales = "",
                                IdObjetoAsociado = tempc.IdCaja,
                                EstadoProceso = 10
                            };
                            this.db.HistorialProceso.Add(hp);
                            this.db.SaveChanges();
                            EstadoActualObjeto estado = new EstadoActualObjeto()
                            {
                                IdEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(tmplote.IdTipoLote).IdEtapaProceso,
                                IdObjetoAsociado = tempc.IdCaja,
                                FechaAsignacionEstado = DateTime.Now,
                                TipoObjetoAplicable = 0,
                                EstadoProceso = 10
                            };
                            this.db.EstadoActualObjeto.Add(estado);
                            this.db.SaveChanges();
                            hp = (HistorialProceso)null;
                            estado = (EstadoActualObjeto)null;
                        }
                        foreach (AltaLoteExpediente altaLoteExpediente in altas)
                        {
                            AltaLoteExpediente alta = altaLoteExpediente;
                            if (alta.IdCaja == caja)
                            {
                                Expediente tmpexp = this.db.Expediente.Where<Expediente>((Expression<Func<Expediente, bool>>)(o => o.IdCaja == tempc.IdCaja && o.CodigoInterno == alta.IdExpediente && o.Indice == alta.ConsecutivoExpediente)).SingleOrDefault<Expediente>();
                                if (tmpexp == null)
                                {
                                    tmpexp = new Expediente();
                                    tmpexp.IdProyecto = tmplote.IdProyecto;
                                    tmpexp.IdSitioLaboral = tmplote.IdSitioLaboral;
                                    tmpexp.IdCaja = tempc.IdCaja;
                                    tmpexp.CodigoInterno = alta.IdExpediente;
                                    tmpexp.CodigoExterno = alta.IdExpediente;
                                    tmpexp.Indice = alta.ConsecutivoExpediente;
                                    tmpexp.IdEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(tmplote.IdTipoLote).IdEtapaProceso;
                                    this.db.Expediente.Add(tmpexp);
                                    this.db.SaveChanges();
                                }
                                else
                                {
                                    lineasError += " ";
                                    ModelStateDictionary modelState = this.ModelState;
                                    string[] strArray = new string[7]
                                    {
                    "Expediente duplicado ",
                    alta.IdExpediente,
                    "(",
                    null,
                    null,
                    null,
                    null
                                    };
                                    num = alta.ConsecutivoExpediente;
                                    strArray[3] = num.ToString();
                                    strArray[4] = ") en la caja  ";
                                    strArray[5] = caja;
                                    strArray[6] = " )";
                                    string errorMessage = string.Concat(strArray);
                                    modelState.AddModelError("", errorMessage);
                                }
                                tmpexp = (Expediente)null;
                            }
                        }
                    }
                    if (lineasError == "")
                    {
                        List<Caja> cs = this.db.Caja.Where<Caja>((Expression<Func<Caja, bool>>)(o => o.IdLote == (int?)Idlote)).ToList<Caja>();
                        foreach (Caja caja in cs)
                        {
                            Caja c = caja;
                            int idCaja = c.IdCaja;
                            string str1 = idCaja.ToString();
                            idCaja = c.IdCaja;
                            string str2 = idCaja.ToString();
                            string sqls = "update Caja set ConteoExpedientes=(select count(idexpediente) from Expediente where IdCaja =" + str1 + " ) where IdCaja=" + str2;
                            this.db.Database.ExecuteSqlCommand(sqls);
                            sqls = (string)null;
                            c = (Caja)null;
                        }
                        return (ActionResult)this.RedirectToAction("ElementosLote", (object)new
                        {
                            id = Idlote
                        });
                    }
                    docs = (List<DocumentoTipoLote>)null;
                }
                Lote lote = await this.db.Lote.Where<Lote>((Expression<Func<Lote, bool>>)(x => x.IdLote == Idlote)).FirstAsync<Lote>();
                return (ActionResult)this.View((object)lote);
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                throw;
            }
        }


        [Autorizador(Id = "OPERACION-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddExpedientesACaja(int IdCaja, int start, int end, bool dups)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ExpedientesVM expedientesVM = new ExpedientesVM();
                Caja cajaById = (new CajasVM()).GetCajaById(IdCaja);
                Lote lote = (
                    from x in this.db.Lote
                    where (int?)x.IdLote == cajaById.IdLote
                    select x).Take<Lote>(1).SingleOrDefault<Lote>();
                string idEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(lote.IdTipoLote).IdEtapaProceso;
                httpStatusCodeResult = base.Json(expedientesVM.AddExpedientesCaja(IdCaja, idEtapaProceso, start, end, dups));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddExpedientesCaja(int idcaja, int start, int end, bool dups)
        {
            ActionResult httpNotFoundResult;
            if ((end <= 0 ? false : start > 0))
            {
                Caja caja = this.db.Caja.Find(new object[] { idcaja });
                if (caja == null)
                {
                    httpNotFoundResult = new HttpNotFoundResult(idcaja.ToString());
                }
                else
                {
                    Lote lote = (
                        from x in this.db.Lote
                        where (int?)x.IdLote == caja.IdLote
                        select x).Take<Lote>(1).SingleOrDefault<Lote>();
                    List<Expediente> list = (
                        from x in this.db.Expediente
                        where x.IdCaja == caja.IdCaja
                        select x).ToList<Expediente>();
                    List<Expediente> expedientes = new List<Expediente>();
                    int num = 1;
                    string str = "";
                    if (list.Count > 0)
                    {
                        num = list.Max<Expediente>((Expediente x) => x.Indice) + 1;
                    }
                    if (end < start)
                    {
                        int num1 = end;
                        end = start;
                        start = num1;
                    }
                    for (int i = start; i <= end; i++)
                    {
                        string str1 = string.Concat(caja.CodigoInterno, "-", i.ToString().PadLeft(6, '0'));
                        Expediente expediente = new Expediente()
                        {
                            CodigoExterno = str1,
                            CodigoInterno = str1,
                            IdProyecto = caja.IdProyecto,
                            IdSitioLaboral = caja.IdSitioLaboral,
                            IdCaja = caja.IdCaja,
                            IdEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(lote.IdTipoLote).IdEtapaProceso,
                            Indice = num,
                            Estado = 0,
                            Contenido = "",
                            Error = "",
                            Ruta = "",
                            IdImportacion = "",
                            ConteoArchivos = new int?(0),
                            RevisadoQA = false
                        };
                        if ((dups ? true : (
                            from x in list
                            where x.CodigoInterno == expediente.CodigoInterno
                            select x).Count<Expediente>() <= 0))
                        {
                            expedientes.Add(expediente);
                            num++;
                        }
                        else
                        {
                            str = string.Concat(str, expediente.CodigoInterno, ",");
                        }
                    }
                    if (str == "")
                    {
                        this.db.Expediente.AddRange(expedientes);
                        this.db.SaveChanges();
                        httpNotFoundResult = base.Json(true);
                    }
                    else
                    {
                        httpNotFoundResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, string.Concat("Los expedientes: ", str.TrimEnd(new char[] { ',' }), " ya existen"));
                    }
                }
            }
            else
            {
                httpNotFoundResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, "El inicio y fin deben ser enteros mayores a 0");
            }
            return httpNotFoundResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddExpedientesLista(int IdLote, string listado)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ExpedientesVM expedientesVM = new ExpedientesVM();
                Lote loteById = (new LotesVM()).GetLoteById(IdLote);
                string idEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(loteById.IdTipoLote).IdEtapaProceso;
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                string idEmpleado = cookieDatum.IdEmpleado;
                httpStatusCodeResult = base.Json(expedientesVM.AddExpedientesLista(IdLote, idEtapaProceso, listado, idEmpleado));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddLote(Lote l, string IdProyecto = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                if (string.IsNullOrEmpty(base.Request["OrdenServicio"].ToString()))
                {
                    l.OrdenServicio = new bool?(false);
                }
                else
                {
                    l.OrdenServicio = new bool?(true);
                }
                httpStatusCodeResult = base.Json((new LotesVM()).AddLote(l));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ActionName("TipoLotesProyecto")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> agregarLoteProyecto(
              string IdTipoLote,
              string IdProyecto)
        {
            try
            {
                if (this.ModelState.IsValid)
                {
                    LoteProyecto loteProyecto = this.db.LoteProyecto.Where<LoteProyecto>((Expression<Func<LoteProyecto, bool>>)(o => o.IdProyecto == IdProyecto && o.IdTipoLote == IdTipoLote)).FirstOrDefault<LoteProyecto>();
                    if (loteProyecto == null)
                    {
                        if (!string.IsNullOrEmpty(IdTipoLote) && !string.IsNullOrEmpty(IdProyecto))
                        {
                            loteProyecto = new LoteProyecto();
                            loteProyecto.IdTipoLote = IdTipoLote;
                            loteProyecto.IdProyecto = IdProyecto;
                            this.db.LoteProyecto.Add(loteProyecto);
                            int num = await this.db.SaveChangesAsync();
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(IdTipoLote))
                                this.ModelState.AddModelError(nameof(IdTipoLote), "Seleccione un lote");
                            if (string.IsNullOrEmpty(IdProyecto))
                                this.ModelState.AddModelError(nameof(IdProyecto), "Ha ocurrido un error");
                        }
                    }
                }
                else
                    this.ModelState.AddModelError("Error", "Ha ocurrido un error");
                return (ActionResult)this.RedirectToAction("TipoLotesProyecto", (object)new
                {
                    IdProyecto = IdProyecto
                });
            }
            catch (Exception ex)
            {
                this.ModelState.AddModelError("Error", "Ha ocurrido un error");
                return (ActionResult)this.RedirectToAction("TipoLotesProyecto", (object)new
                {
                    IdProyecto = IdProyecto
                });
            }
        }

        [HttpGet]
        public ActionResult BuscarCajas()
        {
            return base.View((new ModeloBuscarCajas()).resultado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> BuscarCajas(string codigosCaja)
        {
            ModeloBuscarCajas modeloBuscarCaja = new ModeloBuscarCajas();
            string value = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value;
            string[] strArrays = value.Split(new char[] { '|' });
            string str = strArrays[0];
            string str1 = strArrays[1];
            string str2 = strArrays[2];
            Task<ResultadoBusquedaCajas> task = modeloBuscarCaja.buscarCajas(codigosCaja, str, str1);
            return base.View("BuscarCajas", await task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> BuscarLotes(string IdProyecto, string IdSitioLaboral, string IdTipoLote)
        {
            DbSet<Lote> lote = this.db.Lote;
            IQueryable<Lote> idProyecto =
                from o in lote
                where (o.IdProyecto == IdProyecto || IdProyecto == "") && (o.IdSitioLaboral == IdSitioLaboral || IdSitioLaboral == "") && (o.IdTipoLote == IdTipoLote || IdTipoLote == "")
                select o;
            IQueryable<Lote> lotes = idProyecto.Include<Lote, Proyecto>((Lote l) => l.Proyecto);
            IQueryable<Lote> lotes1 = lotes.Include<Lote, SitioLaboral>((Lote l) => l.SitioLaboral);
            IQueryable<Lote> lotes2 = lotes1.Include<Lote, TipoLote>((Lote l) => l.TipoLote);
            List<Lote> listAsync = await QueryableExtensions.ToListAsync<Lote>(lotes2.Include<Lote, MetaProduccion>((Lote l) => l.MetaProduccion));
            List<Lote> lotes3 = listAsync;
            listAsync = null;
            Database database = this.db.Database;
            object[] sqlParameter = new object[] { new SqlParameter("", "") };
            List<Proyecto> proyectos = await database.SqlQuery<Proyecto>("select * from Proyecto order by Nombre", sqlParameter).ToListAsync();
            List<Proyecto> proyectos1 = proyectos;
            proyectos = null;
            base.ViewData["listaProyecto"] = new SelectList(proyectos1, "IdProyecto", "Nombre");
            Database database1 = this.db.Database;
            object[] objArray = new object[] { new SqlParameter("", "") };
            List<SitioLaboral> sitioLaborals = await database1.SqlQuery<SitioLaboral>("select * from SitioLaboral order by Nombre", objArray).ToListAsync();
            List<SitioLaboral> sitioLaborals1 = sitioLaborals;
            sitioLaborals = null;
            base.ViewData["listaSitioLaboral"] = new SelectList(sitioLaborals1, "IdSitioLaboral", "Nombre");
            Database database2 = this.db.Database;
            object[] sqlParameter1 = new object[] { new SqlParameter("", "") };
            List<TipoLote> tipoLotes = await database2.SqlQuery<TipoLote>("select * from TipoLote order by Nombre", sqlParameter1).ToListAsync();
            List<TipoLote> tipoLotes1 = tipoLotes;
            tipoLotes = null;
            base.ViewData["listaTipoLote"] = new SelectList(tipoLotes1, "IdTipoLote", "Nombre");
            return base.View("Index", lotes3);
        }


        [HttpGet]
        public async Task<ActionResult> CajaElementoLote(int id)
        {
            List<VistaResumenLote> l = new List<VistaResumenLote>();
            try
            {
                l = await this.db.Database.SqlQuery<VistaResumenLote>(string.Format("select *  from VistaResumenLote where idcaja={0} order  by IndiceCaja, IndiceExpediente  ", (object)id), (object)new SqlParameter("", (object)"")).ToListAsync();
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
            }
            return (ActionResult)this.PartialView((object)l);
        }

        public ActionResult Create(string idproyecto = "", string idsitio = "", string idtipolote = "")
        {
            SelectList selectList;
            Lote lote = new Lote()
            {
                IdLote = 0
            };
            SelectList selectList1 = new SelectList(this.db.MetaProduccion, "IdMetaProduccion", "Nombre");
            SelectList selectList2 = new SelectList(this.db.Proyecto, "IdProyecto", "Nombre", idproyecto);
            string str = string.Concat("select * from TipoLote where IdTipoLote in (select IdTipoLote from LoteProyecto where IdProyecto = '", idproyecto, "')");
            List<TipoLote> list = this.db.Database.SqlQuery<TipoLote>(str, new object[] { new SqlParameter("", "") }).ToList<TipoLote>();
            SelectList selectList3 = new SelectList(list, "IdTipoLote", "Nombre", idtipolote);
            string str1 = "";
            if (selectList2.Count<SelectListItem>() <= 0)
            {
                selectList = new SelectList(this.db.SitioLaboral, "IdSitioLaboral", "Nombre");
            }
            else
            {
                str1 = (idproyecto == "" ? selectList2.First<SelectListItem>().Value : idproyecto);
                selectList = (idsitio == "" ? new SelectList(
                    from x in this.db.SitioLaboral
                    where x.IdProyecto == str1
                    select x, "IdSitioLaboral", "Nombre") : new SelectList(
                    from x in this.db.SitioLaboral
                    where x.IdProyecto == str1
                    select x, "IdSitioLaboral", "Nombre", idsitio));
            }
            int num = 1;
            if (str1 != "")
            {
                try
                {
                    num = (
                        from o in this.db.Lote
                        where o.IdProyecto == str1
                        select o.Indice).Max<int>() + 1;
                }
                catch (Exception exception)
                {
                }
                Proyecto proyecto = (
                    from o in this.db.Proyecto
                    where o.IdProyecto == str1
                    select o).First<Proyecto>();
                lote.Nombre = string.Concat("Lote ", num.ToString().PadLeft(10, '0'), " - ", proyecto.Nombre);
                selectList1 = new SelectList(
                    from x in this.db.MetaProduccion
                    where x.IdProyecto == str1
                    select x, "IdMetaProduccion", "Nombre");
            }
            lote.Indice = num;
            ((dynamic)base.ViewBag).IdMetaProduccion = selectList1;
            ((dynamic)base.ViewBag).IdProyecto = selectList2;
            ((dynamic)base.ViewBag).IdSitioLaboral = selectList;
            ((dynamic)base.ViewBag).IdTipoLote = selectList3;
            string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
            string str2 = strArrays[0];
            string str3 = strArrays[1];
            string str4 = strArrays[2];
            base.ViewData["IdProyectoSelected"] = str2;
            base.ViewData["IdSitioLaboralSelected"] = str3;
            base.ViewData["IdTipoLoteSelected"] = str4;
            return base.View(lote);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "IdLote,IdProyecto,IdSitioLaboral,IdTipoLote,Nombre,FechaCreacion,Estado,Indice,IdMetaProduccion")] Lote lote)
        {
            ActionResult action;
            bool? ordenServicio;
            object obj;
            try
            {
                string str = base.Request["OrdenServicio"].ToString();
                if (string.IsNullOrEmpty(str))
                {
                    lote.OrdenServicio = new bool?(false);
                }
                else
                {
                    lote.OrdenServicio = new bool?(true);
                }
                str = null;
            }
            catch (Exception exception)
            {
                lote.OrdenServicio = new bool?(false);
            }
            if (!base.ModelState.IsValid)
            {
                ((dynamic)base.ViewBag).IdProyecto = new SelectList(this.db.Proyecto, "IdProyecto", "Nombre", lote.IdProyecto);
                ((dynamic)base.ViewBag).IdSitioLaboral = new SelectList(this.db.SitioLaboral, "IdSitioLaboral", "Nombre", lote.IdSitioLaboral);
                ((dynamic)base.ViewBag).IdTipoLote = new SelectList(this.db.TipoLote, "IdTipoLote", "Nombre", lote.IdTipoLote);
                dynamic viewBag = base.ViewBag;
                DbSet<MetaProduccion> metaProduccion = this.db.MetaProduccion;
                viewBag.IdMetaProduccion = new SelectList(
                    from x in metaProduccion
                    where x.IdProyecto == lote.IdProyecto
                    select x, "IdMetaProduccion", "Nombre");
                string value = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value;
                string[] strArrays = value.Split(new char[] { '|' });
                string str1 = strArrays[0];
                string str2 = strArrays[1];
                string str3 = strArrays[2];
                base.ViewData["IdProyectoSelected"] = str1;
                base.ViewData["IdSitioLaboralSelected"] = str2;
                base.ViewData["IdTipoLoteSelected"] = str3;
                ViewDataDictionary viewData = base.ViewData;
                ordenServicio = lote.OrdenServicio;
                obj = (ordenServicio.GetValueOrDefault() & ordenServicio.HasValue ? "checked" : "");
                viewData["ordChecked"] = obj;
                action = base.View(lote);
            }
            else
            {
                ordenServicio = lote.OrdenServicio;
                if (!(ordenServicio.GetValueOrDefault() & ordenServicio.HasValue))
                {
                    lote.Estado = 0;
                }
                else
                {
                    lote.Estado = 10;
                }
                lote.FechaCreacion = DateTime.Now;
                this.db.Lote.Add(lote);
                await this.db.SaveChangesAsync();
                action = base.RedirectToAction("Index");
            }
            return action;
        }

        public async Task<ActionResult> Delete(int? id)
        {
            ActionResult httpStatusCodeResult;
            if (id.HasValue)
            {
                DbSet<Lote> lote = this.db.Lote;
                object[] objArray = new object[] { id };
                Lote lote1 = await lote.FindAsync(objArray);
                Lote lote2 = lote1;
                lote1 = null;
                if (lote2 != null)
                {
                    httpStatusCodeResult = base.View(lote2);
                }
                else
                {
                    httpStatusCodeResult = base.HttpNotFound();
                }
            }
            else
            {
                httpStatusCodeResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCajas(int[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CajasVM cajasVM = new CajasVM();
                httpStatusCodeResult = base.Json(cajasVM.DeleteCajas(ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [ActionName("Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            string str = string.Format("delete from expediente where idcaja in (\r\n            select idcaja from caja where idlote={0}\r\n            )", id);
            Database database = this.db.Database;
            string str1 = str;
            object[] sqlParameter = new object[] { new SqlParameter("", "") };
            database.ExecuteSqlCommand(str1, sqlParameter);
            str = string.Format("delete from LogProcesoAgente where idcaja in (\r\n                select idcaja from caja where idlote={0}\r\n                )", id);
            Database database1 = this.db.Database;
            string str2 = str;
            object[] objArray = new object[] { new SqlParameter("", "") };
            database1.ExecuteSqlCommand(str2, objArray);
            str = string.Format("delete from HistorialProceso where IdObjetoAsociado in (\r\n            select idcaja from caja where idlote={0}\r\n            ) and TipoObjetoAplicable=0", id);
            Database database2 = this.db.Database;
            string str3 = str;
            object[] sqlParameter1 = new object[] { new SqlParameter("", "") };
            database2.ExecuteSqlCommand(str3, sqlParameter1);
            str = string.Format("delete from caja where idlote={0}", id);
            Database database3 = this.db.Database;
            string str4 = str;
            object[] objArray1 = new object[] { new SqlParameter("", "") };
            database3.ExecuteSqlCommand(str4, objArray1);
            DbSet<Lote> lote = this.db.Lote;
            object[] objArray2 = new object[] { id };
            Lote lote1 = await lote.FindAsync(objArray2);
            Lote lote2 = lote1;
            lote1 = null;
            this.db.Lote.Remove(lote2);
            await this.db.SaveChangesAsync();
            return base.RedirectToAction("Index");
        }

        [ActionName("DeleteLoteProyecto")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmedLoteProyecto(int IdLoteProyecto)
        {
            DbSet<LoteProyecto> loteProyecto = this.db.LoteProyecto;
            object[] idLoteProyecto = new object[] { IdLoteProyecto };
            LoteProyecto loteProyecto1 = await loteProyecto.FindAsync(idLoteProyecto);
            LoteProyecto loteProyecto2 = loteProyecto1;
            loteProyecto1 = null;
            string idProyecto = loteProyecto2.IdProyecto;
            this.db.LoteProyecto.Remove(loteProyecto2);
            await this.db.SaveChangesAsync();
            ActionResult action = base.RedirectToAction("TipoLotesProyecto", new { IdProyecto = idProyecto });
            return action;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteExpedientes(int[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ExpedientesVM expedientesVM = new ExpedientesVM();
                httpStatusCodeResult = base.Json(expedientesVM.DeleteExpedientes(ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        public async Task<ActionResult> DeleteLoteProyecto(int? IdLoteProyecto)
        {
            ActionResult httpStatusCodeResult;
            if (IdLoteProyecto.HasValue)
            {
                DbSet<LoteProyecto> loteProyecto = this.db.LoteProyecto;
                object[] idLoteProyecto = new object[] { IdLoteProyecto };
                LoteProyecto loteProyecto1 = await loteProyecto.FindAsync(idLoteProyecto);
                LoteProyecto loteProyecto2 = loteProyecto1;
                loteProyecto1 = null;
                if (loteProyecto2 != null)
                {
                    httpStatusCodeResult = base.View(loteProyecto2);
                }
                else
                {
                    httpStatusCodeResult = base.HttpNotFound();
                }
            }
            else
            {
                httpStatusCodeResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteLotes(int[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                LotesVM lotesVM = new LotesVM();
                httpStatusCodeResult = base.Json(lotesVM.DeleteLotes(ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DelExpedientesCaja(int idcaja)
        {
            ActionResult httpNotFoundResult;
            Caja caja = this.db.Caja.Find(new object[] { idcaja });
            if (caja == null)
            {
                httpNotFoundResult = new HttpNotFoundResult(idcaja.ToString());
            }
            else
            {
                List<Expediente> list = (
                    from x in this.db.Expediente
                    where x.IdCaja == caja.IdCaja
                    select x).ToList<Expediente>();
                this.db.Expediente.RemoveRange(list);
                this.db.SaveChanges();
                httpNotFoundResult = base.Json(true);
            }
            return httpNotFoundResult;
        }

        public async Task<ActionResult> Details(int? id)
        {
            ActionResult httpStatusCodeResult;
            if (id.HasValue)
            {
                DbSet<Caja> caja = this.db.Caja;
                IQueryable<Caja> idLote =
                    from o in caja
                    where o.IdLote == id
                    select o;
                IOrderedQueryable<Caja> cajas =
                    from o in idLote
                    orderby o.IdLote
                    select o;
                List<Caja> list = cajas.ThenBy<Caja, int>((Caja o) => o.Indice).ToList<Caja>();
                DbSet<VistaEstadoActualCaja> vistaEstadoActualCaja = this.db.VistaEstadoActualCaja;
                List<VistaEstadoActualCaja> vistaEstadoActualCajas = (
                    from o in vistaEstadoActualCaja
                    where (int?)o.IdLote == id
                    select o).ToList<VistaEstadoActualCaja>();
                DbSet<Lote> lote = this.db.Lote;
                object[] objArray = new object[] { id };
                Lote lote1 = await lote.FindAsync(objArray);
                Lote lote2 = lote1;
                lote1 = null;
                if (lote2 != null)
                {
                    ((dynamic)base.ViewBag).estadosCaja = vistaEstadoActualCajas;
                    ((dynamic)base.ViewBag).cajas = list;
                    httpStatusCodeResult = base.View(lote2);
                }
                else
                {
                    httpStatusCodeResult = base.HttpNotFound();
                }
            }
            else
            {
                httpStatusCodeResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return httpStatusCodeResult;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.db.Dispose();
            }
            base.Dispose(disposing);
        }

        public async Task<ActionResult> Edit(int? id)
        {
            ActionResult httpStatusCodeResult;
            string str;
            if (id.HasValue)
            {
                DbSet<Lote> lote = this.db.Lote;
                object[] objArray = new object[] { id };
                Lote lote1 = await lote.FindAsync(objArray);
                Lote lote2 = lote1;
                lote1 = null;
                bool? ordenServicio = lote2.OrdenServicio;
                str = (ordenServicio.GetValueOrDefault() & ordenServicio.HasValue ? "checked" : "");
                string str1 = str;
                if (lote2 != null)
                {
                    dynamic viewBag = base.ViewBag;
                    DbSet<MetaProduccion> metaProduccion = this.db.MetaProduccion;
                    viewBag.IdMetaProduccion = new SelectList(
                        from x in metaProduccion
                        where x.IdProyecto == lote2.IdProyecto
                        select x, "IdMetaProduccion", "Nombre", (object)lote2.IdMetaProduccion);
                    ((dynamic)base.ViewBag).IdProyecto = new SelectList(this.db.Proyecto, "IdProyecto", "Nombre", lote2.IdProyecto);
                    ((dynamic)base.ViewBag).IdSitioLaboral = new SelectList(this.db.SitioLaboral, "IdSitioLaboral", "Nombre", lote2.IdSitioLaboral);
                    ((dynamic)base.ViewBag).IdTipoLote = new SelectList(this.db.TipoLote, "IdTipoLote", "Nombre", lote2.IdTipoLote);
                    base.ViewData["ordChecked"] = str1;
                    string value = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value;
                    value.Split(new char[] { '|' });
                    httpStatusCodeResult = base.View(lote2);
                }
                else
                {
                    httpStatusCodeResult = base.HttpNotFound();
                }
            }
            else
            {
                httpStatusCodeResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "IdLote,IdProyecto,IdSitioLaboral,IdTipoLote,Nombre,FechaCreacion,Estado,IdMetaProduccion")] Lote lote)
        {
            ActionResult action;
            try
            {
                string str = base.Request["OrdenServicio"].ToString();
                if (string.IsNullOrEmpty(str))
                {
                    lote.OrdenServicio = new bool?(false);
                }
                else
                {
                    lote.OrdenServicio = new bool?(true);
                }
                str = null;
            }
            catch (Exception exception)
            {
                lote.OrdenServicio = new bool?(false);
            }
            if (!base.ModelState.IsValid)
            {
                ((dynamic)base.ViewBag).IdProyecto = new SelectList(this.db.Proyecto, "IdProyecto", "Nombre", lote.IdProyecto);
                ((dynamic)base.ViewBag).IdSitioLaboral = new SelectList(this.db.SitioLaboral, "IdSitioLaboral", "IdProyecto", lote.IdSitioLaboral);
                ((dynamic)base.ViewBag).IdTipoLote = new SelectList(this.db.TipoLote, "IdTipoLote", "Nombre", lote.IdTipoLote);
                string value = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value;
                value.Split(new char[] { '|' });
                action = base.View(lote);
            }
            else
            {
                bool? ordenServicio = lote.OrdenServicio;
                if (!(ordenServicio.GetValueOrDefault() & ordenServicio.HasValue))
                {
                    lote.Estado = 0;
                }
                else
                {
                    lote.Estado = 10;
                }
                this.db.Entry<Lote>(lote).State = EntityState.Modified;
                await this.db.SaveChangesAsync();
                action = base.RedirectToAction("Index");
            }
            return action;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditorLote(int id = 0)
        {
            ActionResult httpStatusCodeResult;
            Lote lote = new Lote();
            HttpCookie item = base.Request.Cookies[CookieManager.LOTECOOKIENAME];
            string proyectoFromCookie = CookieManager.GetProyectoFromCookie(item);
            string sitioFromCookie = CookieManager.GetSitioFromCookie(item);
            string tipoLoteFromCookie = CookieManager.GetTipoLoteFromCookie(item);
            LotesVM lotesVM = new LotesVM();
            try
            {
                if (id <= 0)
                {
                    int num = lotesVM.ObtieneConsecutivo(proyectoFromCookie);
                    lote.Nombre = string.Concat("Lote ", num.ToString().PadLeft(10, '0'), " - ", lotesVM.GetNombreProyecto(proyectoFromCookie));
                    lote.Indice = num;
                    lote.IdProyecto = proyectoFromCookie;
                    lote.IdSitioLaboral = sitioFromCookie;
                    lote.IdTipoLote = tipoLoteFromCookie;
                }
                else
                {
                    lote = lotesVM.GetLoteById(id);
                }
                ((dynamic)base.ViewBag).CurrentProject = proyectoFromCookie;
                ((dynamic)base.ViewBag).CurrentTipoLote = tipoLoteFromCookie;
                httpStatusCodeResult = base.Json(lote);
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }


        public async Task<ActionResult> ElementosLote(int id, int r = 0, string task = "")
        {
            List<VistaResumenLote> l = new List<VistaResumenLote>();


            Lote lote = db.Lote.Find(id);
            ViewBag.Lote = lote;
            ViewBag.Cajas = lote.Caja.ToList();
            ViewBag.repetidas = r;
            ViewBag.task = task;
           
            //    if (lista.Count > 0)
            //        l = await this.db.Database.SqlQuery<VistaResumenLote>("select *  from VistaResumenLote where idcaja =" + lista[0].IdCaja.ToString() + " order  by IndiceCaja, IndiceExpediente  ", (object)new SqlParameter("", (object)"")).ToListAsync();
            //    else
            //        l = new List<VistaResumenLote>();
            //    lista = (List<Caja>)null;
            //}
            //catch (Exception ex)
            //{
            //    FileLog.Log(ex.ToString());
            //}
            return (ActionResult)this.View(l);
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpGet]
        public ActionResult ExportaElementosLote(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CajasVM cajasVM = new CajasVM();
                Lote loteById = (new LotesVM()).GetLoteById(id);
                httpStatusCodeResult = this.File((new UTF8Encoding()).GetBytes(cajasVM.GetExportElementosLote(id)), "text/csv", string.Concat(loteById.Nombre, ".txt"));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

       

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetCajaById(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new CajasVM()).GetCajaById(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetExpedienteById(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new ExpedientesVM()).GetExpedienteById(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetLoteById(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new LotesVM()).GetLoteById(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResults(string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
                string str = strArrays[0];
                string str1 = strArrays[1];
                string str2 = strArrays[2];
                base.ViewData["IdProyecto"] = str;
                base.ViewData["IdSitioLaboral"] = str1;
                base.ViewData["IdTipoLote"] = str2;
                StringDictionary @params = this.GetParams("Params");
                LotesVMV2 lotesVM = new LotesVMV2();
                PaginaResultados<LoteTableRow> paginaResultados = lotesVM.GetPaginaResultados(str, Buscar, @params, page, pagesize, SortColumn, SortDirection);
                paginaResultados.Columnas = Columnas.ToList<string>();
                paginaResultados.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_LotesViewer", paginaResultados);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsCaja(int IdLote, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "", string FiltroCaja = "", string FiltroExpediente = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                StringDictionary @params = this.GetParams("Params");
                if (!string.IsNullOrEmpty(FiltroCaja))
                {
                    @params.Add("FiltroCaja", FiltroCaja);
                }
                if (!string.IsNullOrEmpty(FiltroExpediente))
                {
                    @params.Add("FiltroExpediente", FiltroExpediente);
                }
                CajasVM cajasVM = new CajasVM();
                PaginaResultados<CajaTableRow> paginaResultados = cajasVM.GetPaginaResultados(IdLote, page, pagesize, SortColumn, SortDirection, @params);
                paginaResultados.Columnas = Columnas.ToList<string>();
                paginaResultados.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_CajasViewer", paginaResultados);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsExpedientes(int IdCaja, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "", string FiltroExpedientes = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ExpedientesVM expedientesVM = new ExpedientesVM();
                StringDictionary stringDictionaries = new StringDictionary();
                if (FiltroExpedientes != "")
                {
                    stringDictionaries.Add("FiltroExpedientes", FiltroExpedientes);
                }
                PaginaResultados<ExpedienteTableRow> paginaResultados = expedientesVM.GetPaginaResultados(IdCaja, page, pagesize, SortColumn, SortDirection, stringDictionaries);
                paginaResultados.Columnas = Columnas.ToList<string>();
                paginaResultados.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_ExpedientesViewer", paginaResultados);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResultsHistorialCaja(int IdCaja, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CajasVM cajasVM = new CajasVM();
                PaginaResultados<HistorialCajaTableRow> paginaResultadosHistorialCaja = cajasVM.GetPaginaResultadosHistorialCaja(IdCaja, page, pagesize, SortColumn, SortDirection);
                paginaResultadosHistorialCaja.Columnas = Columnas.ToList<string>();
                paginaResultadosHistorialCaja.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_HistorialCajaViewer", paginaResultadosHistorialCaja);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        private StringDictionary GetParams(string keyName)
        {
            StringDictionary stringDictionaries = new StringDictionary();
            foreach (string form in base.Request.Form)
            {
                if (form.StartsWith(string.Concat(keyName, "[")))
                {
                    stringDictionaries.Add(form.Replace(string.Concat(keyName, "["), "").Replace("]", ""), base.Request.Form[form]);
                }
            }
            return stringDictionaries;
        }

        private PermisosAcceso GetPermisos()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            PermisosAcceso permisosAcceso = null;
            permisosAcceso = (!cookieDatum.SysAdmin ? (
                from x in UserCache.GetUser(cookieDatum.IdEmpleado).Permisos
                where (x.IdModuloSistema != "OPERACION-LOTES" ? false : x.IdProyecto == value)
                select x).First<PermisosAcceso>() : new PermisosAcceso()
                {
                    Administrar = true,
                    Eliminacion = true,
                    Escritura = true,
                    Lectura = true,
                    IdProyecto = "*",
                    IdModuloSistema = "*"
                });
            return permisosAcceso;
        }

        public ActionResult HistorialCaja(int id)
        {
            string configValue = SystemCache.GetConfigValue("EMPLEADO-AGENTE");
            List<HistorialCaja> list = (
                from o in this.db.HistorialCaja
                where o.idcaja == id && o.IdEmpleado != configValue
                orderby o.FechaInicio
                select o).ToList<HistorialCaja>();
            Caja caja = this.db.Caja.Find(new object[] { id });
            ((dynamic)base.ViewBag).caja = caja;
            return base.View(list);
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'R')]
        public async Task<ActionResult> Index()
        {
            CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            string str = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value;
            string[] strArrays = str.Split(new char[] { '|' });
            string str1 = strArrays[1];
            string str2 = strArrays[2];
            ((dynamic)base.ViewBag).PageSize = SystemCache.GetConfigValue("BASE-PAGE-SIZE");
            LotesVM lotesVM = new LotesVM();
            lotesVM.ObtieneListas(value);
            ((dynamic)base.ViewBag).metas = lotesVM.ListaMetaProd;
            ((dynamic)base.ViewBag).proyectos = lotesVM.ListaProyectos;
            ((dynamic)base.ViewBag).sitios = lotesVM.ListaSitios;
            ((dynamic)base.ViewBag).tiposLote = lotesVM.ListaTipoLote;
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            DbSet<Lote> lote = this.db.Lote;
            IQueryable<Lote> idProyecto =
                from o in lote
                where o.IdProyecto == value && o.IdTipoLote == str2
                select o;
            IQueryable<Lote> lotes = idProyecto.Include<Lote, Proyecto>((Lote l) => l.Proyecto);
            IQueryable<Lote> lotes1 = lotes.Include<Lote, SitioLaboral>((Lote l) => l.SitioLaboral);
            IQueryable<Lote> lotes2 = lotes1.Include<Lote, TipoLote>((Lote l) => l.TipoLote);
            List<Lote> listAsync = await QueryableExtensions.ToListAsync<Lote>(lotes2.Include<Lote, MetaProduccion>((Lote l) => l.MetaProduccion));
            List<Lote> lotes3 = listAsync;
            listAsync = null;
            Database database = this.db.Database;
            object[] sqlParameter = new object[] { new SqlParameter("", "") };
            List<Proyecto> proyectos = await database.SqlQuery<Proyecto>("select * from Proyecto order by Nombre", sqlParameter).ToListAsync();
            List<Proyecto> proyectos1 = proyectos;
            proyectos = null;
            base.ViewData["listaProyecto"] = new SelectList(proyectos1, "IdProyecto", "Nombre");
            Database database1 = this.db.Database;
            object[] objArray = new object[] { new SqlParameter("", "") };
            List<SitioLaboral> sitioLaborals = await database1.SqlQuery<SitioLaboral>("select * from SitioLaboral order by Nombre", objArray).ToListAsync();
            List<SitioLaboral> sitioLaborals1 = sitioLaborals;
            sitioLaborals = null;
            base.ViewData["listaSitioLaboral"] = new SelectList(sitioLaborals1, "IdSitioLaboral", "Nombre");
            Database database2 = this.db.Database;
            object[] sqlParameter1 = new object[] { new SqlParameter("", "") };
            List<TipoLote> tipoLotes = await database2.SqlQuery<TipoLote>("select * from TipoLote order by Nombre", sqlParameter1).ToListAsync();
            List<TipoLote> tipoLotes1 = tipoLotes;
            tipoLotes = null;
            base.ViewData["listaTipoLote"] = new SelectList(tipoLotes1, "IdTipoLote", "Nombre");
            base.ViewData["IdProyecto"] = value;
            base.ViewData["IdSitioLaboral"] = str1;
            base.ViewData["IdTipoLote"] = str2;
            return base.View(lotes3);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RenameCaja([Bind(Include = "IdLote,caja")] int Idlote, int caja, string newname, string op)
        {
            if (newname != "")
            {
                op = "";
                Caja caja1 = this.db.Caja.Find(new object[] { caja });
                if (caja1 != null)
                {
                    caja1.CodigoExterno = newname;
                    caja1.CodigoInterno = newname;
                    this.db.SaveChanges();
                }
            }
            else if (op == "delete")
            {
                Caja caja2 = this.db.Caja.Find(new object[] { caja });
                if (caja2 != null)
                {
                    this.db.Expediente.RemoveRange((
                        from x in this.db.Expediente
                        where x.IdCaja == caja2.IdCaja
                        select x).ToList<Expediente>());
                    this.db.HistorialMuestreo.RemoveRange((
                        from x in this.db.HistorialMuestreo
                        where x.IdObjetoAsociado == caja2.IdCaja
                        select x).ToList<HistorialMuestreo>());
                    this.db.HistorialProceso.RemoveRange((
                        from x in this.db.HistorialProceso
                        where x.IdObjetoAsociado == caja2.IdCaja
                        select x).ToList<HistorialProceso>());
                    this.db.HistorialProceso.RemoveRange((
                        from x in this.db.HistorialProceso
                        where x.IdObjetoAsociado == caja2.IdCaja
                        select x).ToList<HistorialProceso>());
                    this.db.EstadoActualObjeto.RemoveRange((
                        from x in this.db.EstadoActualObjeto
                        where x.IdObjetoAsociado == caja2.IdCaja
                        select x).ToList<EstadoActualObjeto>());
                    this.db.Caja.Remove(caja2);
                    this.db.SaveChanges();
                    op = "deletedok";
                }
            }
            ActionResult action = base.RedirectToAction("ElementosLote", new { id = Idlote, r = 0, task = op });
            return action;
        }

        public async Task<ActionResult> TipoLotesProyecto(string IdProyecto)
        {
            DbSet<Proyecto> proyecto = this.db.Proyecto;
            Proyecto proyecto1 = (
                from o in proyecto
                where o.IdProyecto == IdProyecto
                select o).FirstOrDefault<Proyecto>();
            ((dynamic)base.ViewBag).SelectedTab = 2;
            ((dynamic)base.ViewBag).SelectedProject = proyecto1;
            List<TipoLote> listAsync = await QueryableExtensions.ToListAsync<TipoLote>(this.db.TipoLote);
            List<TipoLote> tipoLotes = listAsync;
            listAsync = null;
            base.ViewData["listaTipoLote"] = new SelectList(tipoLotes, "IdTipoLote", "Nombre");
            DbSet<LoteProyecto> loteProyecto = this.db.LoteProyecto;
            List<LoteProyecto> loteProyectos = await QueryableExtensions.ToListAsync<LoteProyecto>(
                from x in loteProyecto
                where x.IdProyecto == IdProyecto
                select x);
            List<LoteProyecto> loteProyectos1 = loteProyectos;
            loteProyectos = null;
            return base.View(loteProyectos1);
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCaja(Caja c, int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CajasVM cajasVM = new CajasVM();
                httpStatusCodeResult = base.Json(cajasVM.UpdateCaja(c, id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateExpediente(Expediente e, int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ExpedientesVM expedientesVM = new ExpedientesVM();
                httpStatusCodeResult = base.Json(expedientesVM.UpdateExpediente(e, id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "OPERACION-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateLote(Lote l, int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                LotesVM lotesVM = new LotesVM();
                httpStatusCodeResult = base.Json(lotesVM.UpdateLote(l, id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }
    }
}