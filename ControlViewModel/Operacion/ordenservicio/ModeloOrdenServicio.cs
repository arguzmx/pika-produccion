using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBModelSQL.DataModel;
using ControlViewModel.ClasesBase;
using ControlDefiniciones.enums;
using System.IO;
using ControlViewModel.PlantillaMetadatos;
using ControlViewModel.Lotes;

namespace ControlViewModel.Operacion.ordenservicio
{
    public class ModeloOrdenServicio : FrontEndViewModel
    {
        public ModeloOrdenServicio() {
            _resultado = Resultado.ninguno;
            _UltimoError = "";
            _operacion = Operacion.ninguna;
        }
        /// <summary>
        /// Utilizado en caso de ser necesarias las listas de proyecto, sitio y tipo de lote
        /// </summary>
        /// <param name="IdEmpleado">Con base a este id, se obtienen las listas</param>
        /// <param name="obtieneListas">Verdadero para obtener las listas</param>
        public ModeloOrdenServicio(string IdEmpleado, bool obtieneListas) {
            _resultado = Resultado.ninguno;
            _UltimoError = "";
            _operacion = Operacion.ninguna;

            _IdEmpleado = IdEmpleado;
            if (obtieneListas)
            {
                obtieneProyectos(IdEmpleado);
                if (_ListaProyectos.Count > 0)
                {
                    obtieneSitios(_ListaProyectos.FirstOrDefault().IdProyecto);
                    obtieneTiposLote(IdEmpleado, _ListaProyectos.FirstOrDefault().IdProyecto);
                    if (_ListaSitios.Count > 0 && _ListaTipoLote.Count > 0)
                    {
                        //ObtieneListaCajas(_ListaProyectos.FirstOrDefault().IdProyecto, _ListaSitios.FirstOrDefault().IdSitioLaboral, _ListaTipoLote.FirstOrDefault().IdTipoLote);
                    }
                }
            }
        }

        /// <summary>
        /// Obtiene  los Lotes con base en el proyecto y al tipo de lote seleccionado
        /// </summary>
        /// <param name="IdProyecto"></param>
        /// <param name="IdTipoLote"></param>
        public ModeloOrdenServicio(string IdProyecto, string IdTipoLote, string IdEmpleado, bool obtieneListaLotes, EstadoLote estado = 0)
        {
            _resultado = Resultado.ninguno;
            _UltimoError = "";
            _operacion = Operacion.ninguna;
            _ListaCajas = new List<Caja>();
            _IdEmpleado = IdEmpleado;
            if (obtieneListaLotes)
            {
                ObtieneListaLotes(IdProyecto, IdTipoLote, estado);
                if (_ListaLotes.Count > 0)
                {
                    Lote first = _ListaLotes.FirstOrDefault();
                    ObtieneListaCajas(first.IdLote);
                }
            }
        }

        #region props
        private string _IdEmpleado;

        public string IdEmpleado
        {
            get { return _IdEmpleado; }
            set { _IdEmpleado = value; }
        }


        private Caja _Caja;

        public Caja Caja
        {
            get { return _Caja; }
            set { _Caja = value; }
        }

        private List<Caja> _ListaCajas;

        public List<Caja> ListaCajas
        {
            get { return _ListaCajas; }
            set { _ListaCajas = value; }
        }

        
        private NotaCaja _NotaCaja;

        public NotaCaja NotaCaja
        {
            get { return _NotaCaja; }
            set { _NotaCaja = value; }
        }

        private Expediente _Expediente;

        public Expediente Expediente
        {
            get { return _Expediente; }
            set { _Expediente = value; }
        }


        private NotaExpediente _NotaExpediente;

        public NotaExpediente NotaExpediente
        {
            get { return _NotaExpediente; }
            set { _NotaExpediente = value; }
        }

        private Lote _Lote;

        public Lote Lote
        {
            get { return _Lote; }
            set { _Lote = value; }
        }

        #endregion

        #region props Listas
        private List<Proyecto> _ListaProyectos;

        public List<Proyecto> ListaProyectos
        {
            get { return _ListaProyectos; }
            set { _ListaProyectos = value; }
        }

        private List<SitioLaboral> _ListaSitios;

        public List<SitioLaboral> ListaSitios
        {
            get { return _ListaSitios; }
            set { _ListaSitios = value; }
        }

        private List<TipoLote> _ListaTipoLote;

        public List<TipoLote> ListaTipoLote
        {
            get { return _ListaTipoLote; }
            set { _ListaTipoLote = value; }
        }

        private List<VistaExpedienteOrdenServicio> _ListaExpedientes;

        public List<VistaExpedienteOrdenServicio> ListaExpedientes
        {
            get { return _ListaExpedientes; }
            set { _ListaExpedientes = value; }
        }

        private List<Lote> _ListaLotes;

        public List<Lote> ListaLotes
        {
            get { return _ListaLotes; }
            set { _ListaLotes = value; }
        }



        #endregion

        #region Gestión de Listas

        public List<Proyecto> obtieneProyectos(string IdEmpleado)
        {
            _ListaProyectos = new List<Proyecto>();

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                Empleado emp = db.Empleado.Find(IdEmpleado);
                string sql = "";
                if (emp.AdministradorSistema)
                    sql = "select * from Proyecto where Status=" + (short)StatusProyecto.Abierto;
                else
                    sql = "select * from Proyecto where IdProyecto in (select IdProyecto from RolEmpleado Where IdEmpleado = '" + IdEmpleado + "') and Status = " + (short)StatusProyecto.Abierto;
                _ListaProyectos = db.Database.SqlQuery<Proyecto>(sql, new System.Data.SqlClient.SqlParameter("", "")).ToList();
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error obtieneProyectosMOS: " + ex.ToString());
            }
            return _ListaProyectos;
        }
        public List<SitioLaboral> obtieneSitios(string IdProyecto)
        {
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _ListaSitios = db.SitioLaboral.Where(x => x.IdProyecto == IdProyecto).ToList();
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error obtieneSitiosMOS: " + ex.ToString());
                _ListaSitios = new List<SitioLaboral>();
            }
            return _ListaSitios;
        }
        public List<TipoLote> obtieneTiposLote(string IdEmpleado, string IdProyecto)
        {
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _ListaTipoLote = new List<TipoLote>();
                LoteProyecto loteProyecto;
                TipoLote lote;

                List<EtapaProceso> etapas = new List<EtapaProceso>();
                EtapaProceso et;
                Empleado emp = db.Empleado.Find(IdEmpleado);

                if (emp.AdministradorSistema)
                {
                    var lotesProyecto = (from o in db.LoteProyecto where o.IdProyecto == IdProyecto select o.IdTipoLote).ToList();
                    if (lotesProyecto != null)
                    {
                        _ListaTipoLote = (from o in db.TipoLote where lotesProyecto.Any(l => o.IdTipoLote.Contains(l)) select o).ToList();
                    }
                }
                else
                {
                    //Etapas con permiso por empleado
                    List<string> IdEtapasPermitidas = (from o in db.PermisoEtapa where o.IdEmpleado == IdEmpleado && o.Lectura == true select o.IdEtapaProceso).ToList();
                    foreach (string IdEt in IdEtapasPermitidas)
                    {
                        et = (from o in db.EtapaProceso where o.IdEtapaProceso == IdEt && o.Elminada==false select o).FirstOrDefault();
                        if (et != null)
                        {
                            etapas.Add(et);
                        }
                    }

                    //Etapas con permiso por rol
                    List<RolEmpleado> rolesEmpleado = (from o in db.RolEmpleado where o.IdEmpleado == IdEmpleado select o).ToList();
                    if (rolesEmpleado != null)
                    {
                        foreach (RolEmpleado rolE in rolesEmpleado)
                        {
                            var modRol = (from o in db.PermisoEtapa where o.IdRol == rolE.IdRol select o).ToList();
                            if (modRol != null)
                            {
                                foreach (var IdModRol in modRol)
                                {
                                    if (!etapas.Exists(x => x.IdEtapaProceso == IdModRol.IdEtapaProceso))
                                    {
                                        et = (from o in db.EtapaProceso where o.Elminada ==false && o.IdEtapaProceso == IdModRol.IdEtapaProceso select o).FirstOrDefault();
                                        if (et != null) etapas.Add(et);
                                    }
                                }
                            }
                        }
                    }

                    //Recupera tipos Lote en etapas con permiso

                    foreach (EtapaProceso etapa in etapas)
                    {
                        //lote = db.TipoLote.Find(etapa.IdTipoLote);
                        //if (lote != null)
                        //{
                        //    if (!lotes.Exists(x => x.IdTipoLote == lote.IdTipoLote)) lotes.Add(lote);
                        //}

                        loteProyecto = db.LoteProyecto.Where(x => x.IdTipoLote == etapa.IdTipoLote && x.IdProyecto == IdProyecto).FirstOrDefault();
                        if (loteProyecto != null)
                        {
                            lote = db.TipoLote.Find(etapa.IdTipoLote);
                            if (!_ListaTipoLote.Exists(x => x.IdTipoLote == loteProyecto.IdTipoLote)) _ListaTipoLote.Add(lote);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error obtieneTiposLoteMOS: " + ex.ToString());
                _ListaTipoLote = new List<TipoLote>();
            }
            return _ListaTipoLote;
        }

        public List<Lote> ObtieneListaLotes(string IdProyecto, string IdTipoLote, EstadoLote estado) {
            _ListaLotes = new List<Lote>();
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string strEstado = "";
                switch (estado)
                {
                    case EstadoLote.listo:
                        strEstado = ((short)EstadoLote.listo).ToString();
                        break;
                    case EstadoLote.captura_orden_servicio:
                        strEstado = ((short)EstadoLote.captura_orden_servicio).ToString();
                        break;
                    case EstadoLote.llenado_orden_servicio:
                        strEstado = ((short)EstadoLote.llenado_orden_servicio).ToString();
                        break;
                }
                string sql = "";
                sql = "select * from Lote where IdProyecto='" + IdProyecto + "' and IdTipoLote ='" + IdTipoLote + "' and Estado =" + strEstado;
                ControlUtil.log.FileLog.Log("SQL: ");
                ControlUtil.log.FileLog.Log(sql);
                _ListaLotes = db.Database.SqlQuery<Lote>(sql, new System.Data.SqlClient.SqlParameter("", "")).ToList();
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ObtieneLotesMOS: " + ex.ToString());
            }
            return _ListaLotes;
        }

        public bool ObtieneLote(int IdLote) {
            bool result = false;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _Lote = db.Lote.Find(IdLote);
                db.Dispose();
                if (_Lote != null) result = true;
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ObtieneLote: " + ex.ToString());
            }
            return result;
        }

        #endregion

        #region Gestión de cajas

        public Caja CreaNuevaCaja() {
            _Caja = new Caja();
            _Caja.CodigoInterno = "";
            _Caja.IdEmpleado = IdEmpleado;

            return _Caja;
        }

        public Caja CreaNuevaCaja(int IdLote)
        {
            if (_Lote == null)
            {
                ObtieneLote(IdLote);
            }

            _Caja = new Caja();
            _Caja.IdLote = IdLote;
            _Caja.IdProyecto = _Lote.IdProyecto;
            _Caja.IdSitioLaboral = _Lote.IdSitioLaboral;
            _Caja.IdTipoLote = _Lote.IdTipoLote;
            
            _Caja.CodigoInterno = "";
            _Caja.IdEmpleado = _IdEmpleado;

            return _Caja;
        }
        public Caja ObtieneCaja(int IdCaja)
        {
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.edicion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _Caja = db.Caja.Find(IdCaja);
                db.Dispose();
                if (_Caja != null)
                {
                    return _Caja;
                }
                else
                {
                    _resultado = Resultado.advertencia_inexistente;
                }
            }
            catch (Exception ex)
            {
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo más tarde";
                ControlUtil.log.FileLog.Log("Error ObtieneCaja: " + ex.ToString());
            }
            return _Caja;
        }

        public List<Caja> ObtieneListaCajas(int IdLote) {
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                //string query = "select * from caja where IdProyecto = '" + IdProyecto + "' and IdSitioLaboral = '" + IdSitioLaboral + "' and IdTipoLote = '" + IdTipoLote + "' and EstadoCaja = 0";
                string query = "select * from caja where IdLote =" + IdLote + " order by Indice";
                _ListaCajas = db.Database.SqlQuery<Caja>(query, new System.Data.SqlClient.SqlParameter("", "")).ToList();
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ModeloOrdenServicio/ObtieneListaCajas: "+ex.ToString());
            }


            return _ListaCajas;
        }

        public string validaCaja(Caja data, string nota)
        {
            string error = "";
            try
            {
                if (string.IsNullOrEmpty(data.IdProyecto))
                {
                    error += "<br/> El proyecto se encuentra vacío.";
                }
                if (string.IsNullOrEmpty(data.IdSitioLaboral))
                {
                    error += "<br/> El sitio laboral se encuentra vacío.";
                }
                if (string.IsNullOrEmpty(data.IdTipoLote))
                {
                    error += "<br/> El tipo de lote se encuentra vacío.";
                }
                if (string.IsNullOrEmpty(data.CodigoInterno))
                {
                    error += "<br/> El código interno se encuentra vacío.";
                }
                if (string.IsNullOrEmpty(nota))
                {
                    error += "<br/> La nota encuentra se vacío.";
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error validaCaja: " + ex.ToString());
                error += "<br /> Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return error;
        }

        public int AddCaja(Caja dataCaja, string nota, bool insertaNota)
        {
            int id = 0;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.adicion;
            
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string errores = validaCaja(dataCaja, nota);
                if (string.IsNullOrEmpty(errores))
                {
                    Caja temp = (from o in db.Caja where o.CodigoInterno == dataCaja.CodigoInterno && o.IdLote == dataCaja.IdLote select o).FirstOrDefault();
                    if (temp != null)
                    {
                        _resultado = Resultado.advertencia_duplicado;
                    }
                    else
                    {
                        if (ObtieneLote(dataCaja.IdLote ?? 0))
                        {
                            int consecutivo = getIndiceCaja(dataCaja.IdLote ?? 0, ref db);
                            temp = new Caja();
                            temp.IdProyecto = _Lote.IdProyecto;
                            temp.IdSitioLaboral = _Lote.IdSitioLaboral;
                            temp.IdTipoLote = _Lote.IdTipoLote;
                            temp.CodigoInterno = dataCaja.CodigoInterno;
                            temp.CodigoExterno = dataCaja.CodigoInterno;
                            temp.IdLote = dataCaja.IdLote;
                            temp.Indice = consecutivo;
                            temp.IdEmpleado = _IdEmpleado;
                            temp.FechaAsignacion = DateTime.Now;
                            temp.ProcesoFinalizado = false;
                            temp.ConteoExpedientes = 0;

                            db.Caja.Add(temp);
                            db.SaveChanges();

                            id = temp.IdCaja;
                            if (id > 0 && insertaNota)
                            {
                                NotaCaja dataNota = new NotaCaja();
                                dataNota.IdCaja = id;
                                dataNota.IdEmpleado = _IdEmpleado;
                                dataNota.Nota = nota;

                                AddNotaCaja(dataNota);
                            }
                        }
                        else
                        {
                            _resultado = Resultado.advertencia_inexistente;
                            _UltimoError = "No se ha podido encontrar el Lote seleccionado";
                        }
                    }
                }
                else
                {
                    _resultado = Resultado.resultado_advertencia;
                    _UltimoError = errores;
                }

            }
            catch (Exception ex)
            {
                 ControlUtil.log.FileLog.Log("Error AddCaja: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "<br />Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return id;
        }

        /// <summary>
        /// Usado antes del 1 de Marzo 18 ticket #63
        /// </summary>
        /// <param name="IdLote"></param>
        /// <param name="IdEmpleado"></param>
        /// <param name="listado"></param>
        /// <returns></returns>
        public bool OldAddMultiplesCajasOld(int IdLote, string IdEmpleado, string listado) {
            bool result = false;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                List<string> lineas = listado.Split('\n').ToList();
                List<AltaLoteExpediente> altas = new List<AltaLoteExpediente>();
                List<string> cajas = new List<string>();
                ObtieneLote(IdLote);
                string IdProyecto = _Lote.IdProyecto, IdSitioLaboral = _Lote.IdSitioLaboral, IdTipoLote = _Lote.IdTipoLote;
                string lineasError = "";
                bool entradaOK = true;
                for (int i = 0; i < lineas.Count; i++)
                {
                    if (lineas[i].Split('\t').Count() == 1)
                    {
                        entradaOK = true;
                        string idcaja = lineas[i].Split('\t').ToList()[0].TrimEnd().TrimStart();
                        string consecutivo = lineas[i].Split('\t').ToList()[1].TrimEnd().TrimStart();
                        string idexpediente = lineas[i].Split('\t').ToList()[2].TrimEnd().TrimStart();
                        string errstr = "";

                        if (idcaja == "" || consecutivo == "" || idexpediente == "")
                        {
                            errstr = errstr + "Elementos vacíos,";
                            entradaOK = false;
                        }
                        else
                        {
                            int iconsecutivo;
                            if (!int.TryParse(consecutivo, out iconsecutivo))
                            {
                                errstr = errstr + "Consecutivo no numérico,";
                                entradaOK = false;
                            }
                        }


                        if (entradaOK)
                        {
                            if (cajas.IndexOf(idcaja) < 0) cajas.Add(idcaja);

                            altas.Add(new AltaLoteExpediente() { IdCaja = idcaja, ConsecutivoExpediente = int.Parse(consecutivo), IdExpediente = idexpediente });
                        }
                        else
                        {
                            lineasError += (i + 1).ToString() + ",";
                        }
                    }
                    else
                    {
                        if (lineas[i].TrimEnd().TrimStart() != "")
                        {
                            lineasError += (i + 1).ToString() + ",";
                        }
                    }
                }

                int IdCaja = 0;
                bool unInsertado = false;

                foreach (var c in cajas)
                {
                    Caja caja = (from o in db.Caja
                                    where o.IdLote == IdLote && o.CodigoInterno == c
                                    select o).FirstOrDefault();
                    if (caja == null)
                    {
                        int consecutivo = 1;
                        try
                        {
                            consecutivo = (from o in db.Caja where o.IdProyecto == IdProyecto && o.IdSitioLaboral == IdSitioLaboral
                                           && o.IdTipoLote == IdTipoLote select o.Indice).Max() + 1;

                        }
                        catch (Exception ex)
                        {
                        }
                        caja = new Caja();
                        caja.IdProyecto = IdProyecto;
                        caja.IdSitioLaboral = IdSitioLaboral;
                        caja.IdTipoLote = IdTipoLote;
                        caja.IdEmpleado = IdEmpleado;
                        caja.CodigoInterno = c;
                        caja.Indice = consecutivo;
                        caja.IdLote = IdLote;

                        IdCaja = AddCaja(caja, "nota", false);
                        if (IdCaja > 0)
                        {
                            unInsertado = true;
                        }

                    }
                    else
                        IdCaja = caja.IdCaja;


                    foreach (AltaLoteExpediente alta in altas)
                    {
                        if (alta.IdCaja == c) //codigo interno
                        {
                            Expediente tmpexp = (from o in db.Expediente where o.IdCaja == IdCaja && (o.CodigoInterno == alta.IdExpediente || o.Indice == alta.ConsecutivoExpediente) select o).SingleOrDefault();
                            if (tmpexp == null)
                            {
                                tmpexp = new Expediente();
                                tmpexp.IdProyecto = IdProyecto;
                                tmpexp.IdSitioLaboral = IdSitioLaboral;
                                tmpexp.IdCaja = IdCaja;
                                tmpexp.CodigoInterno = alta.IdExpediente;
                                tmpexp.CodigoExterno = alta.IdExpediente;
                                tmpexp.Indice = ObtenerIndiceMaxCaja(IdCaja) + 1;
                                tmpexp.Estado = 0;

                                db.Expediente.Add(tmpexp);
                                db.SaveChanges();
                                unInsertado = true;
                            }
                            else
                            {
                                _resultado = Resultado.advertencia_duplicado;
                                lineasError += "\nExpediente duplicado " + alta.IdExpediente + "(" + alta.ConsecutivoExpediente.ToString() + ") en la caja  [" + c + "] )";
                            }
                        }
                    }
                }
                if (lineasError == "")
                {
                    List<Caja> cs = (from o in db.Caja
                                     where o.IdProyecto == IdProyecto && o.IdSitioLaboral == IdSitioLaboral
                                     && o.IdTipoLote == IdTipoLote 
                                     select o).ToList();
                    foreach (Caja c in cs)
                    {
                        string sqls = "update Caja set ConteoExpedientes=(select count(idexpediente) from Expediente where IdCaja =" + c.IdCaja.ToString() + " ) where IdCaja=" + c.IdCaja.ToString();
                        db.Database.ExecuteSqlCommand(sqls);
                    }
                    result = true;
                }

                if (unInsertado)
                {
                    result = true;
                    _resultado = Resultado.resultado_ok;
                    _UltimoError = lineasError;
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error AddMultiplesCajas: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            _operacion = Operacion.adicionvarios;
            return result;
        }
        public bool AddMultiplesCajas(int IdLote, string IdEmpleado, string listado)
        {
            bool result = false;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                List<string> lineas = listado.Split('\n').ToList();
                List<string> cajas = new List<string>();
                ObtieneLote(IdLote);
                string IdProyecto = _Lote.IdProyecto, IdSitioLaboral = _Lote.IdSitioLaboral, IdTipoLote = _Lote.IdTipoLote;
                string lineasError = "";
                bool entradaOK = true;
                for (int i = 0; i < lineas.Count; i++)
                {
                    if (!lineas[i].Contains(' '))
                    {
                        entradaOK = true;
                        string idcaja = lineas[i].TrimEnd().TrimStart();
                        //string consecutivo = lineas[i].Split('\t').ToList()[1].TrimEnd().TrimStart();
                        //string idexpediente = lineas[i].Split('\t').ToList()[2].TrimEnd().TrimStart();

                        if (idcaja == "")
                        {
                            lineasError += "<br/>La línea [" + (i + 1).ToString() + "] contiene elementos vacíos,";
                            entradaOK = false;
                        }


                        if (entradaOK)
                        {
                            if (cajas.IndexOf(idcaja) < 0) cajas.Add(idcaja);
                        }
                    }
                    else
                    {
                        if (lineas[i].TrimEnd().TrimStart() != "")
                            lineasError += "<br/>La línea [" + (i + 1).ToString() + "] no utliza el formato solicitado,";
                    }
                }

                int IdCaja = 0;
                bool unInsertado = false;

                foreach (var c in cajas)
                {
                    Caja caja = (from o in db.Caja
                                 where o.IdLote == IdLote && o.CodigoInterno == c
                                 select o).FirstOrDefault();
                    if (caja == null)
                    {
                        int consecutivo = getIndiceCaja(IdLote, ref db);
                      
                        caja = new Caja();
                        caja.IdProyecto = IdProyecto;
                        caja.IdSitioLaboral = IdSitioLaboral;
                        caja.IdTipoLote = IdTipoLote;
                        caja.IdEmpleado = IdEmpleado;
                        caja.CodigoInterno = c;
                        caja.Indice = consecutivo;
                        caja.IdLote = IdLote;

                        IdCaja = AddCaja(caja, "nota", false);
                        if (IdCaja > 0)
                        {
                            unInsertado = true;
                        }

                    }
                    else {
                        lineasError += "<br/>El código interno [" + caja.CodigoInterno + "] está duplicado,";
                        IdCaja = caja.IdCaja;
                    }


                }
                if (lineasError == "")
                {
                    result = true;
                }
                else
                {
                    lineasError = lineasError.TrimEnd(',') + ".";
                }

                if (unInsertado)
                {
                    result = true;
                    _resultado = Resultado.resultado_ok;
                }
                else
                {
                    _resultado = Resultado.resultado_advertencia;
                }
                _UltimoError = lineasError;
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error AddMultiplesCajas: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            _operacion = Operacion.adicionvarios;
            return result;
        }
        public bool UpdateCaja(Caja dataCaja, string nota)
        {
            bool result = false;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.actualizacion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string errores = validaCaja(dataCaja, nota);
                if (string.IsNullOrEmpty(errores))
                {
                    _Caja = (from o in db.Caja where o.CodigoInterno == dataCaja.CodigoInterno 
                             && o.IdLote == dataCaja.IdLote 
                             && o.IdCaja != dataCaja.IdCaja
                            select o).FirstOrDefault();

                    if (_Caja != null)
                    {
                        _resultado = Resultado.advertencia_duplicado;
                    }
                    else
                    {
                        _Caja = db.Caja.Find(dataCaja.IdCaja);
                        if (_Caja != null)
                        {
                            _Caja.CodigoInterno = dataCaja.CodigoInterno;
                            _Caja.CodigoExterno = dataCaja.CodigoInterno;

                            db.SaveChanges();
                            result = true;
                            if (result)
                            {
                                UpdateNotaCaja(dataCaja.IdCaja, nota);
                            }
                        }
                        else
                        {
                            _resultado = Resultado.advertencia_inexistente;
                        }
                    }
                }
                else
                {
                    _resultado = Resultado.resultado_advertencia;
                    _UltimoError = errores;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error UpdateCaja: " + ex.ToString());
            }
            return result;
        }
        public bool DeleteCaja(long IdCaja)
        {
            bool result = false;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.eliminacion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                Caja temp = db.Caja.Find(IdCaja);
                if (temp != null)
                {
                    List<NotaCaja> notas = db.NotaCaja.Where(x => x.IdCaja == IdCaja).ToList();
                    List<Expediente> exps = db.Expediente.Where(x => x.IdCaja == IdCaja).ToList();

                    db.NotaCaja.RemoveRange(notas);
                    if (exps.Count > 0)
                    {
                        foreach (Expediente e in exps)
                        {
                            DeleteExpediente(e.IdExpediente);
                        }
                    }
                    db.SaveChanges();

                    db.Caja.Remove(temp);
                    db.SaveChanges();
                    result = true;
                }
                else
                {
                    _resultado = Resultado.advertencia_inexistente;
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error DeleteCaja: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return result;
        }

        public int getIndiceCaja(int IdLote, ref ARGUZCTLEntities db) {
            int indice = 0;
            try
            {
                string query = "select  max(indice) from caja where IdLote=" + IdLote;
                indice = db.Database.SqlQuery<int>(query, new System.Data.SqlClient.SqlParameter("", "")).FirstOrDefault();
                if (indice > 0) indice++;
                else
                    indice = 1;
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error getMaxIndiceCaja: " + ex.ToString());
            }
            return indice;
        }

        #endregion

        #region Géstión de Notas de caja

        public NotaCaja CreaNuevaNotaCaja()
        {
            _NotaCaja = new NotaCaja();
            _NotaCaja.Nota = "";
            _NotaCaja.IdEmpleado = _IdEmpleado;
            return _NotaCaja;
        }
        public NotaCaja ObtieneNotaCaja(int IdCaja)
        {
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.edicion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _NotaCaja = db.NotaCaja.Where(x => x.IdCaja == IdCaja).FirstOrDefault();
                db.Dispose();
                if (_NotaCaja != null)
                {
                    return _NotaCaja;
                }
                else
                {
                    _resultado = Resultado.advertencia_inexistente;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ObtieneNotaCaja: " + ex.ToString());
            }
            return _NotaCaja;
        }
        private string AddNotaCaja(NotaCaja dataNota)
        {
            long id = 0;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.adicion;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                NotaCaja temp = null;
                temp = new NotaCaja();

                temp.IdCaja = dataNota.IdCaja;
                temp.IdEmpleado = dataNota.IdEmpleado;
                temp.TipoNota = ((short)TipoNota.creacion).ToString();
                temp.Fecha = DateTime.Now;
                temp.Nota = dataNota.Nota;

                db.NotaCaja.Add(temp);
                db.SaveChanges();

                id = temp.NotaId;

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error AddNotaCaja: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "<br />Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return id.ToString();
        }
        private bool UpdateNotaCaja(int IdCaja, string nota)
        {
            bool result = false;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.actualizacion;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                Caja caja = db.Caja.Find(IdCaja);

                NotaCaja temp = db.NotaCaja.Where(x => x.IdCaja == IdCaja).FirstOrDefault();
                if (temp != null)
                {
                    temp.Nota = nota;
                }
                else if (!string.IsNullOrEmpty(nota))
                {
                    NotaCaja dataNota = new NotaCaja();
                    dataNota.IdCaja = caja.IdCaja;
                    dataNota.IdEmpleado = _IdEmpleado;
                    dataNota.Nota = nota;

                    AddNotaCaja(dataNota);
                }
                

                db.SaveChanges();
                result = true;

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error UpdateNotaCaja: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "<br />Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return result;
        }

        #endregion

        #region Gestión de Expedientes

        public Expediente CreaNuevoExpediente()
        {
            _Expediente = new Expediente();
            _Expediente.CodigoInterno = "";
            

            return _Expediente;
        }
        public Expediente CreaNuevoExpediente(int IdLote, int IdCaja)
        {
            if (_Lote == null)
            {
                ObtieneLote(IdLote);
            }

            _Expediente = new Expediente();
            _Expediente.IdProyecto = _Lote.IdProyecto;
            _Expediente.IdSitioLaboral = _Lote.IdSitioLaboral;
            _Expediente.IdCaja = IdCaja;
            _Expediente.CodigoInterno = "";
            _Expediente.Contenido = "";

            return _Expediente;
        }
        public Expediente ObtieneExpediente(int IdExpediente)
        {
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.edicion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _Expediente = db.Expediente.Find(IdExpediente);
                db.Dispose();
                if (_Expediente != null)
                {
                    return _Expediente;
                }
                else
                {
                    _resultado = Resultado.advertencia_inexistente;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ObtieneExpedientea: " + ex.ToString());
            }
            return _Expediente;
        }
        public string validaExpediente(Expediente data, string nota) {
            string errores = "";
            try
            {
                if (string.IsNullOrEmpty(data.IdProyecto))
                {
                    errores += "<br/>Seleccione un proyecto de la lista.";
                }
                if (string.IsNullOrEmpty(data.IdSitioLaboral))
                {
                    errores += "<br/>Seleccione un sitio laboral de la lista.";
                }
                if (data.IdCaja < 0)
                {
                    errores += "<br/>Seleccione una caja de la lista.";
                }
                if (string.IsNullOrEmpty(data.CodigoInterno))
                {
                    errores += "<br/>El código interno está vacío.";
                }
                if (string.IsNullOrEmpty(data.Contenido))
                {
                    errores += "<br/>El contenido está vacío.";
                }
                if (string.IsNullOrEmpty(nota))
                {
                    errores += "<br/>La nota del expediente está vacía.";
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ValidaExpediente: " + ex.ToString());
                errores += "<br/> Ha ocurrido un error, intente de nuevo más tarde.";
            }

            return errores;

        }
        public int AddExpediente(Expediente data, string nota)
        {
            int id = 0;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.adicion;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string errores = validaExpediente(data, nota);
                if (string.IsNullOrEmpty(errores))
                {
                    Expediente temp = (from o in db.Expediente
                                       where o.CodigoInterno == data.CodigoInterno
                                      && o.IdProyecto == data.IdProyecto && o.IdSitioLaboral == data.IdSitioLaboral
                                      && o.IdCaja == data.IdCaja
                                      select o).FirstOrDefault();
                    if (temp != null)
                    {
                        _resultado = Resultado.advertencia_duplicado;
                    }
                    else
                    {
                        temp = new Expediente();
                        temp.IdProyecto = data.IdProyecto;
                        temp.IdSitioLaboral = data.IdSitioLaboral;
                        temp.IdCaja = data.IdCaja;
                        temp.CodigoInterno = data.CodigoInterno;
                        temp.CodigoExterno = data.CodigoInterno;
                        temp.Indice = ObtenerIndiceMaxCaja(data.IdCaja) + 1;
                        temp.Estado = 0;//Enum?
                        temp.Contenido = data.Contenido;

                        db.Expediente.Add(temp);
                        db.SaveChanges();

                        id = temp.IdExpediente;
                        if (id > 0)
                        {
                            NotaExpediente dataExp = new NotaExpediente();
                            dataExp.IdExpediente = id;
                            dataExp.IdEmpleado = _IdEmpleado;
                            dataExp.Nota = nota;

                            AddNotaExpediente(dataExp);
                        }
                    }
                }
                else
                {
                    _resultado = Resultado.resultado_advertencia;
                    _UltimoError = errores;
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error AddExpediente: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "<br />Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return id;
        }
        public bool UpdateExpediente(Expediente data, string nota)
        {
            bool result = false;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.actualizacion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string errores = validaExpediente(data, nota);
                if (string.IsNullOrEmpty(errores))
                {
                    _Expediente = (from o in db.Expediente
                                       where o.CodigoInterno == data.CodigoInterno
                                      && o.IdProyecto == data.IdProyecto && o.IdSitioLaboral == data.IdSitioLaboral
                                      && o.IdCaja == data.IdCaja && o.IdExpediente != data.IdExpediente
                                       select o).FirstOrDefault();

                    if (_Expediente != null)
                    {
                        _resultado = Resultado.advertencia_duplicado;
                    }
                    else
                    {
                        _Expediente = db.Expediente.Find(data.IdExpediente);
                        if (_Expediente != null)
                        {
                            _Expediente.CodigoInterno = data.CodigoInterno;
                            _Expediente.CodigoExterno = data.CodigoInterno;
                            _Expediente.Contenido = data.Contenido;

                            db.SaveChanges();
                            result = true;
                            if (result)
                            {
                                UpdateNotaExpediente(data.IdExpediente, nota);
                            }
                        }
                        else
                        {
                            _resultado = Resultado.advertencia_inexistente;
                        }
                    }
                }
                else
                {
                    _resultado = Resultado.resultado_advertencia;
                    _UltimoError = errores;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error UpdateExpediente: " + ex.ToString());
            }
            return result;
        }
        public bool DeleteExpediente(int IdExpediente)
        {
            bool result = false;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.eliminacion;
            int indiceEliminado = 0;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                Expediente temp = db.Expediente.Find(IdExpediente);
                if (temp != null)
                {
                    List<NotaExpediente> notas = db.NotaExpediente.Where(x => x.IdExpediente == IdExpediente).ToList();

                    indiceEliminado = temp.Indice;

                    db.NotaExpediente.RemoveRange(notas);
                    db.Expediente.Remove(temp);
                    db.SaveChanges();

                    AjustaIndice(temp.IdCaja, indiceEliminado);
                    result = true;
                }
                else
                {
                    _resultado = Resultado.advertencia_inexistente;
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error DeleteExpediente: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return result;
        }
        public bool AddVariosExpedientes(int IdLote, int IdCaja, int IdPlantillaMetadatos, string IdEmpleado, string listado) {
            bool result = false;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";

            try
            {
                ModeloMetadatos helperMeta = new ModeloMetadatos();
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                DBModelSQL.DataModel.PlantillaMetadatos p = db.PlantillaMetadatos.Find(IdPlantillaMetadatos);



                string tipoOrigen = "";
                string listadoExpedientes = "";
                string listadoMetadatos = "";
                string lineasError = "";
                string[] datos;
                Expediente exp;

                List<Expediente> expedientes = new List<Expediente>();
                bool entradaOK = true;

                ObtieneLote(IdLote);
                string IdProyecto = _Lote.IdProyecto, IdSitioLaboral = _Lote.IdSitioLaboral, IdTipoLote = _Lote.IdTipoLote;

                List<string> lineas = listado.Split('\n').ToList();
                for (int i = 0; i < lineas.Count; i++)
                {
                    datos = lineas[i].Split('\t');

                    for (int j = 0; j < datos.Count(); j++)
                    {
                        if (j <= 2)
                        {
                            if (j == 2)
                                listadoExpedientes += datos[j] + '\n';
                            else
                                listadoExpedientes += datos[j] + '\t';

                        }
                        if (j > 2)
                        {

                            if (j == datos.Count() - 1)
                                listadoMetadatos += datos[j] + '\n';
                            else
                                listadoMetadatos += datos[j] + '\t';

                        }
                    }


                }

                #region Expedientes
                lineas = listadoExpedientes.Split('\n').ToList();
                for (int i = 0; i < lineas.Count(); i++)
                {
                    if (lineas[i].Split('\t').Count() == 3)
                    {
                        string CodigoInterno = lineas[i].Split('\t').ToList()[0].TrimEnd().TrimStart();
                        string contenido = lineas[i].Split('\t').ToList()[1].TrimEnd().TrimStart();
                        string nota = lineas[i].Split('\t').ToList()[2].TrimEnd().TrimStart();
                        string errstr = "";

                        if (string.IsNullOrEmpty(CodigoInterno) || string.IsNullOrEmpty(contenido) || string.IsNullOrEmpty(nota))
                        {
                            errstr += "Elementos vacíos,";
                            entradaOK = false;
                        }

                        if (entradaOK)
                        {

                            if (expedientes.Find(x => x.CodigoInterno == CodigoInterno) == null)
                            {
                                //ControlUtil.log.FileLog.Log("OK " + CodigoInterno);
                                exp = new Expediente();
                                exp.IdProyecto = IdProyecto;
                                exp.IdSitioLaboral = IdSitioLaboral;
                                exp.IdCaja = IdCaja;
                                exp.CodigoInterno = CodigoInterno;
                                exp.Contenido = contenido;
                                exp.CodigoExterno = nota;

                                expedientes.Add(exp);
                            }
                        }
                        else
                        {
                            lineasError = "Error línea " + (i + 1).ToString() + " (" + errstr.TrimEnd(',') + ")";
                            ControlUtil.log.FileLog.Log(lineasError);
                        }
                    }
                }
                #endregion

                int IdExp = 0;
                string erroresMetadatos = "";
                bool unInsertado = false;

                if (string.IsNullOrEmpty(lineasError))
                {
                    for (int i = 0; i < expedientes.Count; i++)
                    {
                        tipoOrigen = AddExpediente(expedientes[i], expedientes[i].CodigoExterno).ToString();
                        //Metadatos por cada expediente
                        if (!string.IsNullOrEmpty(tipoOrigen) && IdPlantillaMetadatos > 0 && p.CampoPlantillaMetadatos.Count > 0)
                        {
                            erroresMetadatos = helperMeta.addListaMetadatos(IdPlantillaMetadatos, listadoMetadatos.Split('\n')[i], IdProyecto, IdTipoLote, tipoOrigen);
                            if (!string.IsNullOrEmpty(erroresMetadatos))
                            {
                                int.TryParse(tipoOrigen, out IdExp);
                                DeleteExpediente(IdExp);
                                ControlUtil.log.FileLog.Log("erroresMetadatos: " + erroresMetadatos);
                                lineasError += erroresMetadatos;
                                _UltimoError = lineasError;

                            }
                            else
                            {
                                unInsertado = true;
                            }
                        }
                    }
                }
                else
                {
                    _resultado = Resultado.resultado_advertencia;
                    _UltimoError = lineasError;
                }

                if (unInsertado)
                {
                    result = true;
                    _resultado = Resultado.resultado_ok;
                    _UltimoError = lineasError;
                }
            }
            catch (IndexOutOfRangeException ex) {
                ControlUtil.log.FileLog.Log("Error AddVariosExpedientes: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "Inserte todos los datos solicitados en el formato.";
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error AddVariosExpedientes: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            _operacion = Operacion.adicionvarios;
            return result;
        }
        public int ObtenerIndiceMaxCaja(int IdCaja) {
            int max = 0;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                var listaExps = db.VistaExpedienteOrdenServicio.Where(x => x.IdCaja == IdCaja).ToList();
                if (listaExps.Count > 0)
                {
                    max = listaExps.Max(x=>x.Indice);
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ObtenerIndiceMax" + ex.ToString());
            }

            return max;
        }
        public void AjustaIndice(int IdCaja, int indiceEliminado) {
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                List<Expediente> expedientes = db.Expediente.Where(x => x.Indice > indiceEliminado && x.IdCaja == IdCaja).ToList();
                if (expedientes.Count > 0)
                {
                    foreach (Expediente e in expedientes)
                    {
                        e.Indice = e.Indice - 1;
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error AjustaIndice: " + ex.ToString());
            }

        }
        public List<VistaExpedienteOrdenServicio> obtieneListaExpedientes(int IdCaja)
        {
            _ListaExpedientes = new List<VistaExpedienteOrdenServicio>();
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                Empleado emp = db.Empleado.Find(IdEmpleado);
                string sql = "";
                sql = "select * from VistaExpedienteOrdenServicio where IdCaja=" + IdCaja;
                _ListaExpedientes = db.Database.SqlQuery<VistaExpedienteOrdenServicio>(sql, new System.Data.SqlClient.SqlParameter("", "")).ToList();
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error obtieneListaExpedientes: " + ex.ToString());
            }

            return _ListaExpedientes;
        }
        public string generaDocumentoExpedientes(int IdCaja) {
            string path = "";
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                path = Path.Combine(Path.GetTempPath(), "expedientes.csv");
                if (File.Exists(path)) File.Delete(path);
                StreamWriter sw = System.IO.File.CreateText(path);
                sw.WriteLine("\"Índice\",\"Expediente\",\"Contenido\",\"Notas\"");

                List<VistaExpedienteOrdenServicio> expedientes = obtieneListaExpedientes(IdCaja);
                if (expedientes.Count > 0)
                {
                    foreach (VistaExpedienteOrdenServicio e in expedientes)
                    {
                        sw.WriteLine(string.Format("\"{0}\",\"{1}\",\"{2}\",\"{3}\",",
                           e.Indice, e.CodigoInterno, e.Contenido, ObtieneContenidoNotaExpediente(e.IdExpediente)));
                    }
                }

                sw.Flush();
                sw.BaseStream.Seek(0, SeekOrigin.Begin);
                sw.Dispose();

                path = "expedientes.csv";
                
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error generaDocumentoExpedientes: " + ex.ToString());
                path = "";
            }
            return path;
        }

        #endregion

        #region Gestión de Notas de expediente

        public NotaExpediente CreaNuevaNotaExpediente()
        {
            _NotaExpediente = new NotaExpediente();
            _NotaExpediente.Nota = "";
            _NotaExpediente.IdEmpleado = IdEmpleado;
            return _NotaExpediente;
        }
        public NotaExpediente ObtieneNotaExpediente(int IdExpediente)
        {
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.edicion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _NotaExpediente = db.NotaExpediente.Where(x => x.IdExpediente == IdExpediente).FirstOrDefault();
                db.Dispose();
                if (_NotaCaja != null)
                {
                    return _NotaExpediente;
                }
                else
                {
                    _resultado = Resultado.advertencia_inexistente;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ObtieneNotaExpediente: " + ex.ToString());
            }
            return _NotaExpediente;
        }
        private string AddNotaExpediente(NotaExpediente dataExp)
        {
            long id = 0;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.adicion;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                NotaExpediente temp = null;
                temp = new NotaExpediente();

                temp.IdExpediente = dataExp.IdExpediente;
                temp.IdEmpleado = dataExp.IdEmpleado;
                temp.TipoNota = ((short)TipoNota.creacion).ToString();
                temp.Fecha = DateTime.Now;
                temp.Nota = dataExp.Nota;

                db.NotaExpediente.Add(temp);
                db.SaveChanges();

                id = temp.NotaId;

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error AddNotaExpediente: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "<br />Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return id.ToString();
        }
        private bool UpdateNotaExpediente(int IdExpediente, string nota)
        {
            bool result = false;
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.actualizacion;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();

                NotaExpediente temp = db.NotaExpediente.Where(x => x.IdExpediente == IdExpediente).FirstOrDefault();
                temp.Nota = nota;

                db.SaveChanges();
                result = true;

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error UpdateNotaExpediente: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "<br />Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return result;
        }

        public static string ObtieneContenidoNotaExpediente(int IdExpediente) {
            string nota = "";
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                NotaExpediente ne = db.NotaExpediente.Where(x => x.IdExpediente == IdExpediente).FirstOrDefault();
                db.Dispose();
                if (ne != null)
                {
                    return ne.Nota;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ObtieneContenidoNotaExpediente: " + ex.ToString());
            }
            return nota;
        }

        #endregion

        #region Gestión de Lotes

        /// <summary>
        /// Cambia el estado del lote a listo = 0
        /// </summary>
        /// <param name="IdLote"></param>
        public void FinalizarLote(int IdLote)
        {
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.ninguna;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();

                Lote temp = db.Lote.Find(IdLote);
                if (temp != null)
                {
                    temp.Estado = (short)EstadoLote.listo;
                    db.Entry(temp).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                else
                {
                    _resultado = Resultado.advertencia_inexistente;
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error FinalizarLote: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
                throw;
            }
        }
        /// <summary>
        /// Cambia el estado del lote a captura orden servicio = 10
        /// </summary>
        /// <param name="IdLote"></param>
        public void CapturarLote(int IdLote)
        {
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.ninguna;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();

                Lote temp = db.Lote.Find(IdLote);
                if (temp != null)
                {
                    temp.Estado = (short)EstadoLote.captura_orden_servicio;
                    db.Entry(temp).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                else
                {
                    _resultado = Resultado.advertencia_inexistente;
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error FinalizarLote: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
                throw;
            }
        }
        /// <summary>
        /// Cambia el estao del lote a llenado orden servicio = 11
        /// </summary>
        /// <param name="IdLote"></param>
        public void LlenarLote(int IdLote)
        {
            _resultado = Resultado.resultado_ok;
            _UltimoError = "";
            _operacion = Operacion.ninguna;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();

                Lote temp = db.Lote.Find(IdLote);
                if (temp != null)
                {
                    temp.Estado = (short)EstadoLote.llenado_orden_servicio;
                    db.Entry(temp).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                else
                {
                    _resultado = Resultado.advertencia_inexistente;
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error FinalizarLote: " + ex.ToString());
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
                throw;
            }
        }

        #endregion
    }
}
