using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBModelSQL.DataModel;
using ControlViewModel.ClasesBase;
using ControlDefiniciones.PantillaMetadatos;
using System.Collections.Specialized;
using System.Globalization;
using System.Data.SqlClient;
using System.IO;

namespace ControlViewModel.PlantillaMetadatos
{
    public class ModeloMetadatos : FrontEndViewModel
    {

        public ModeloMetadatos(string IdProyecto = "")
        {
            base._resultado = Resultado.ninguno;
            base._UltimoError = "";
            base._operacion = Operacion.ninguna;
            creaNuevaPlantillaMetadatos();
            getListaPlantillaMetadatos(IdProyecto);

            creaNuevoCampoMetadato();

        }

        #region Objetos individuales
        private DBModelSQL.DataModel.PlantillaMetadatos _PlantillaMetadatos;
        /// <summary>
        /// Objeto primario para CRUD de modelos de PlantillaMetadatos
        /// </summary>
        public DBModelSQL.DataModel.PlantillaMetadatos PlantillaMetadatos
        {
            get { return _PlantillaMetadatos; }
            set { _PlantillaMetadatos = value; }
        }


        private CampoPlantillaMetadatos _CampoMetadato;
        /// <summary>
        /// Objeto primario para CRUD de MetadatoClasificacion
        /// </summary>
        public CampoPlantillaMetadatos CampoMetadato
        {
            get { return _CampoMetadato; }
            set { _CampoMetadato = value; }
        }

        private string _IdProyecto;

        public string IdProyecto
        {
            get { return _IdProyecto; }
            set { _IdProyecto = value; }
        }


        #endregion

        #region Colecciones

        private List<DBModelSQL.DataModel.PlantillaMetadatos> _ListaPlantillaMetadatos;
        /// <summary>
        /// Objeto primario para CRUD de modelos de acuerdo al tipo
        /// </summary>
        public List<DBModelSQL.DataModel.PlantillaMetadatos> ListaPlantillaMetadatos
        {
            get { return _ListaPlantillaMetadatos; }
            set { _ListaPlantillaMetadatos = value; }
        }

        private List<CampoPlantillaMetadatos> _ListadoCampoMetadatos;
        /// <summary>
        /// Listado de los tipos modelos definidos por la agencia
        /// </summary>
        public List<CampoPlantillaMetadatos> ListadoCampoMetadatos
        {
            get { return _ListadoCampoMetadatos; }
            set { _ListadoCampoMetadatos = value; }
        }


        #endregion

        #region Gestion PlantillaMetadatos

        public int getListaPlantillaMetadatos(string IdProyecto = "")
        {
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                if (!string.IsNullOrEmpty(IdProyecto))
                {
                    string query = "select * from PlantillaMetadatos where IdPlantillaMetadatos in (select IdPlantillaMetadatos from ProyectoPlantillaMetadatos where IdProyecto = '" + IdProyecto + "')";
                    _ListaPlantillaMetadatos = db.Database.SqlQuery<DBModelSQL.DataModel.PlantillaMetadatos>(query, new SqlParameter("", "")).ToList();
                }
                else
                {
                    this._ListaPlantillaMetadatos = db.PlantillaMetadatos.ToList();
                }
                db.Dispose();
            }
            catch (Exception)
            {
                _ListaPlantillaMetadatos = new List<DBModelSQL.DataModel.PlantillaMetadatos>();

            }
            return _ListaPlantillaMetadatos.Count;
        }

        public DBModelSQL.DataModel.PlantillaMetadatos creaNuevaPlantillaMetadatos()
        {
            _PlantillaMetadatos = new DBModelSQL.DataModel.PlantillaMetadatos();
            _PlantillaMetadatos.Nombre = "";
            return _PlantillaMetadatos;
        }

        public int vinculaProyectoPlantilla(int IdPlantillaMetadatos, string IdProyecto) {
            int id = 0;
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.adicion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                ProyectoPlantillaMetadatos ppm = (from o in db.ProyectoPlantillaMetadatos
                                                  where o.IdPlantillaMetadatos == IdPlantillaMetadatos
                                                  && o.IdProyecto == IdProyecto
                                                  select o).FirstOrDefault();
                if (ppm == null)
                {
                    ppm = new ProyectoPlantillaMetadatos();
                    ppm.IdPlantillaMetadatos = IdPlantillaMetadatos;
                    ppm.IdProyecto = IdProyecto;

                    db.ProyectoPlantillaMetadatos.Add(ppm);
                    db.SaveChanges();

                    id = ppm.IdProyectoPlantillaMetadatos;
                }
                else
                {
                    base._resultado = Resultado.advertencia_duplicado;
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("ErrorVinculaProyectoPlatnilla " + ex.ToString());
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return id;
        }
        public int addPlantilla(DBModelSQL.DataModel.PlantillaMetadatos data)
        {
            int id = 0;
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.adicion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                DBModelSQL.DataModel.PlantillaMetadatos temp = (from o in db.PlantillaMetadatos where o.Nombre == data.Nombre select o).FirstOrDefault();
                if (temp != null)
                {
                    base._resultado = Resultado.advertencia_duplicado;
                }
                else
                {
                    if (!string.IsNullOrEmpty(data.Nombre))
                    {
                        temp = new DBModelSQL.DataModel.PlantillaMetadatos();
                        temp.Nombre = data.Nombre;
                        db.PlantillaMetadatos.Add(temp);
                        db.SaveChanges();
                        id = temp.IdPlantillaMetadatos;


                        if (!gestorTablasMetadatosMSSQL.creaTabla(id))
                        {
                            db.PlantillaMetadatos.Remove(temp);
                            db.SaveChanges();
                            base._resultado = Resultado.resultado_error;
                            base._UltimoError = "No pudo crearse la tabla dinámica";
                        }

                    }
                    else
                    {
                        base._resultado = Resultado.resultado_error;
                        base._UltimoError = "El campo Nombre no puede estar en blanco";
                    }
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("ErrorAddPlantilla: "+ex.ToString());
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return id;
        }

        public bool updatePlantilla(DBModelSQL.DataModel.PlantillaMetadatos data)
        {
            bool result = false;
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.actualizacion;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _PlantillaMetadatos = (from o in db.PlantillaMetadatos where o.Nombre == data.Nombre && o.IdPlantillaMetadatos != data.IdPlantillaMetadatos select o).FirstOrDefault();
                if (_PlantillaMetadatos != null)
                {
                    result = false;
                    base._resultado = Resultado.advertencia_duplicado;
                }
                else
                {
                    if (!string.IsNullOrEmpty(data.Nombre))
                    {
                        _PlantillaMetadatos = db.PlantillaMetadatos.Find(data.IdPlantillaMetadatos);
                        if (_PlantillaMetadatos != null)
                        {
                            _PlantillaMetadatos.Nombre = data.Nombre;
                            db.SaveChanges();
                            result = true;
                        }
                        else
                        {
                            result = false;
                            base._resultado = Resultado.advertencia_inexistente;
                            base._UltimoError = "";
                        }
                    }
                    else
                    {

                        result = false;
                        base._resultado = Resultado.resultado_error;
                        base._UltimoError = "El campo Nombre no puede estar en blanco";
                    }
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("ErrorUpdatePlMe: " + ex.ToString());
                base._resultado = Resultado.resultado_error;
                base._UltimoError = ex.ToString();
                result = false;
            }

            return result;

        }

        public bool deletePlantilla(int IdPlantilla)
        {
            bool result = false;
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.eliminacion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                DBModelSQL.DataModel.PlantillaMetadatos temp = db.PlantillaMetadatos.Find(IdPlantilla);
                if (temp != null)
                {
                    //funcion para borrar todos los campos de la plantilla en CampoPlantillaMetadatos
                    string resuladoError = deleteCamposPlantilla(temp.IdPlantillaMetadatos);
                    if (string.IsNullOrEmpty(resuladoError))
                    {
                        bool deleteTable = gestorTablasMetadatosMSSQL.eliminaTabla(temp.IdPlantillaMetadatos);
                    }
                    else
                    {
                        base.resultado = Resultado.resultado_error;
                        base.UltimoError = resuladoError;
                    }
                    List<ProyectoPlantillaMetadatos> pmm = db.ProyectoPlantillaMetadatos.Where(x => x.IdPlantillaMetadatos == temp.IdPlantillaMetadatos).ToList();
                    if (pmm != null)
                    {
                        db.ProyectoPlantillaMetadatos.RemoveRange(pmm);
                    }

                    db.PlantillaMetadatos.Remove(temp);
                    db.SaveChanges();
                    result = true;
                }
                else
                {
                    base._resultado = Resultado.advertencia_inexistente;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error DeletePlMe: " + ex.ToString());
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return result;
        }

        public DBModelSQL.DataModel.PlantillaMetadatos getPlantillaMetadatos(int IdPlantilla)
        {
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.edicion;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _PlantillaMetadatos = db.PlantillaMetadatos.Find(IdPlantilla);
                db.Dispose();
                if (_PlantillaMetadatos != null)
                {
                    return _PlantillaMetadatos;
                }
                else
                {
                    base._resultado = Resultado.advertencia_inexistente;
                    base._UltimoError = "";
                    return null;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error getPlMe: " + ex.ToString());
                return null;
            }

        }

        public string deleteCamposPlantilla(int IdPlantilla)
        {
            string result = "";
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                List<CampoPlantillaMetadatos> campos = db.CampoPlantillaMetadatos.Where(x => x.IdPlantillaMetadatos == IdPlantilla).ToList();
                if (campos != null)
                {
                    List<CampoPlantillaMetadatos> camposLista = campos.Where(x => x.TipoDato == (short)TipoDatoCampo.lista).ToList();
                    if (camposLista != null)
                    {
                        foreach (CampoPlantillaMetadatos campo in camposLista)
                        {
                            List<ListaValoresCampoPlantillaMetadatos> valores = db.ListaValoresCampoPlantillaMetadatos.Where(x => x.IdCampoPlantillaMetadatos == campo.IdCampoPlantillaMetadatos).ToList();
                            if (valores != null)
                            {
                                db.ListaValoresCampoPlantillaMetadatos.RemoveRange(valores);
                            }
                        }
                    }
                    db.CampoPlantillaMetadatos.RemoveRange(campos);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error deleteCamposPlantilla: \t" + ex.ToString());
                result = "Ha ocurrido un error, intente de nuevo más tarde.";
            }

            return result;
        }
        #endregion

        #region Gestion CampoPlantillaMetadatos

        public CampoPlantillaMetadatos creaNuevoCampoMetadato()
        {
            _CampoMetadato = new CampoPlantillaMetadatos();
            _CampoMetadato.IdPlantillaMetadatos = 0;
            _CampoMetadato.Nombre = "";
            _CampoMetadato.Indice = 0;
            _CampoMetadato.TipoDato = 0;
            _CampoMetadato.Default = "";
            return _CampoMetadato;
        }

        private static string validarCampo(CampoPlantillaMetadatos data, Operacion operacion)
        {
            string resultValidate = "";

            if (string.IsNullOrEmpty(data.Nombre))
            {
                resultValidate += "<br/>El campo <b>Nombre</b> no puede estar en blanco";
            }
            if (data.TipoDato == (short)TipoDatoCampo.edad)
            {
                //if (data.FechaComparacion == DateTime.MinValue || data.FechaComparacion == null)
                //{
                //    resultValidate += "<br/>El campo <b>Fecha de comparación</b> no puede estar en blanco";
                //}
            }

            if (data.TipoDato == (short)TipoDatoCampo.folio)
            {
                //if (data.Folio.Incremento <= 0)
                //{
                //    resultValidate += "<br/>El incremento del folio tiene que ser mayor que 0.";
                //}

                //if (data.Folio.Inicio <= 0)
                //{
                //    resultValidate += "<br/>El inicio del folio tiene que ser mayor que 0.";

                //}

                //if ((data.Folio.CaracterRelleno != "") && (data.Folio.LongitudRelleno <= 0))
                //{
                //    resultValidate += "<br/>La longitud de relleno debe mayor a 0.";

                //}
            }

            if (data.TipoDato == (short)TipoDatoCampo.texto_limitado)
            {
                //if (data.Longiitud <= 0)
                //{
                //    resultValidate += "<br/>El campo longitud tiene que ser mayor que 0.";
                //}
            }
            ControlUtil.log.FileLog.Log("1 Add: " + data.ListaValoresCampoPlantillaMetadatos.Count);
            ControlUtil.log.FileLog.Log("2 Update: " + getValoresLista(data.IdCampoPlantillaMetadatos).Count);

            ControlUtil.log.FileLog.Log("1 AddR: " + (data.ListaValoresCampoPlantillaMetadatos.Count < 1));
            ControlUtil.log.FileLog.Log("2 UpR: " + (getValoresLista(data.IdCampoPlantillaMetadatos).Count < 1));

            if (operacion == Operacion.adicion)
            {
                if (((short)TipoDatoCampo.lista == data.TipoDato) && data.ListaValoresCampoPlantillaMetadatos.Count < 1) //menor que 1
                {
                    resultValidate += "<br/>Debe existir al menos un valor en la lista";
                }
            }

            if (operacion == Operacion.actualizacion)
            {
                if (((short)TipoDatoCampo.lista == data.TipoDato) && getValoresLista(data.IdCampoPlantillaMetadatos).Count < 1)//menor que 1
                {
                    resultValidate += "<br/>Debe existir al menos un valor en la lista";
                }
            }
           

            return resultValidate;
        }
        public int addCampoMetadato(CampoPlantillaMetadatos data)
        {
            int id = 0;
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.adicion;
            int ultimoIndice = obtieneUltimoIndice(data.IdPlantillaMetadatos);
            try
            {
                string resultadoValidar = validarCampo(data, _operacion);
                if (!string.IsNullOrEmpty(resultadoValidar))
                {
                    base._resultado = Resultado.resultado_error;
                    base._UltimoError = resultadoValidar;
                }
                else
                {
                    ARGUZCTLEntities db = new ARGUZCTLEntities();
                    CampoPlantillaMetadatos campo = (from o in db.CampoPlantillaMetadatos where o.IdCampoPlantillaMetadatos != data.IdCampoPlantillaMetadatos && o.IdPlantillaMetadatos == data.IdPlantillaMetadatos && o.Nombre == data.Nombre select o).FirstOrDefault();
                    if (campo != null)
                    {
                        base._resultado = Resultado.advertencia_duplicado;
                    }
                    else
                    {
                        data.Indice = ultimoIndice + 1;
                        ControlUtil.log.FileLog.Log("Numero de items lista: " + data.ListaValoresCampoPlantillaMetadatos.Count);
                        if ((short)ControlDefiniciones.PantillaMetadatos.TipoDatoCampo.lista == data.TipoDato && data.ListaValoresCampoPlantillaMetadatos.Count < 1)
                        {
                            base._resultado = Resultado.resultado_error;
                            base._UltimoError = "Inserte al menos un valor en la lista.";
                        }
                        else
                        {
                            data.Default = string.IsNullOrEmpty(data.Default) ? "" : data.Default;
                            //if (data.TipoDato != (short)ControlDefiniciones.PantillaMetadatos.TipoDatoCampo.edad)
                            //{
                            //    data.FechaComparacion = Convert.ToDateTime("2001-01-01");
                            //    data.IntervaloComparacion = (short)AMDefiniciones.metadatos.MetadatosEnums.IntervaloComparacion.ninguno;
                            //}

                            //if (data.TipoDato != (short)ControlDefiniciones.PantillaMetadatos.TipoDatoCampo.texto_limitado)
                            //{
                            //    data.Longiitud = 0;
                            //}
                            db.CampoPlantillaMetadatos.Add(data);
                            db.SaveChanges();
                            id = data.IdCampoPlantillaMetadatos;

                            // FOLIO (si es que va)

                            //END FOLIO

                            TipoDatoCampo typeEnum = (TipoDatoCampo)Enum.Parse(typeof(TipoDatoCampo), data.TipoDato.ToString());

                            //FUNCIONAMIENTO SQL
                            if (!gestorTablasMetadatosMSSQL.creaCampo(data.IdPlantillaMetadatos, data.IdCampoPlantillaMetadatos, typeEnum, 0))
                            {
                                base._resultado = Resultado.resultado_error;
                                base._UltimoError = "no ha sido posible crear campo en tabla";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error addCampo: " + ex.ToString());
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return id;
        }

        public CampoPlantillaMetadatos getMetadatoClasificacion(int IdCampoPlantillaMetadatos)
        {
            CampoPlantillaMetadatos gettM = new CampoPlantillaMetadatos();
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.edicion;

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                this._CampoMetadato = null;

                CampoPlantillaMetadatos m = (from o in db.CampoPlantillaMetadatos where o.IdCampoPlantillaMetadatos == IdCampoPlantillaMetadatos select o).SingleOrDefault();

                if (m != null)
                {
                    //this._CampoMetadato = llenaMetadatoAmpliado(m);
                    this._CampoMetadato = m;

                    //Folio folio = (from o in db.Folio where o.IdPadreFolio == m.IdMetadatoClasificacion && o.TipoFolio == (int)MetadatosEnums.TipoPadreFolio.metadato select o).SingleOrDefault(); ;
                    //if (folio != null)
                    //{
                    //    folio.Inicio = folio.Actual;
                    //    _MetadatoClasificacion.Folio = folio;
                    //}
                    //else
                    //{

                    //    _MetadatoClasificacion.Folio = GeneraFolioNuevo();
                    //}

                    //if ((short)MetadatosEnums.TipoDatoCampo.lista == this._MetadatoClasificacion.Tipo)
                    //{
                    //    this._MetadatoClasificacion.Default = this._MetadatoClasificacion.ListaValores;
                    //}                    
                    return this.CampoMetadato;
                }
                else
                {
                    base._resultado = Resultado.advertencia_inexistente;
                    base._UltimoError = "";
                    return null;
                }
            }
            catch (Exception ex)
            {
                base._resultado = Resultado.resultado_error;
                base._UltimoError = ex.ToString();
                return null;
            }
        }

        public bool updateMetadatoClasificacion(CampoPlantillaMetadatos data)
        {
            bool result = true;
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.actualizacion;
            try
            {
                string resultValidate = validarCampo(data, _operacion);
                if (resultValidate != "")
                {
                    base._resultado = Resultado.resultado_error;
                    base._UltimoError = resultValidate;
                    return false;
                }

                ARGUZCTLEntities db = new ARGUZCTLEntities();
                CampoPlantillaMetadatos m = (from o in db.CampoPlantillaMetadatos where o.Nombre == data.Nombre && o.IdPlantillaMetadatos == data.IdPlantillaMetadatos && o.IdCampoPlantillaMetadatos != data.IdCampoPlantillaMetadatos select o).SingleOrDefault();

                if (m != null)
                {
                    result = false;
                    base._resultado = Resultado.advertencia_duplicado;
                }
                else
                {
                    string resValidate = validarCampo(data, _operacion);
                    if (resValidate == "")
                    {
                        m = (from o in db.CampoPlantillaMetadatos where o.IdCampoPlantillaMetadatos == data.IdCampoPlantillaMetadatos select o).SingleOrDefault();
                        if (m != null)
                        {
                            #region Folio (sin implementar)
                            //if (data.TipoDato == TipoDatoCampo.folio.GetHashCode())
                            //{

                            //    Folio folio = (from o in db.Folio where o.IdPadreFolio == data.IdMetadatoClasificacion && o.TipoFolio == (int)MetadatosEnums.TipoPadreFolio.metadato select o).SingleOrDefault(); ;
                            //    bool existeFolio = true;

                            //    if (folio == null)
                            //    {
                            //        folio = new Folio();
                            //        existeFolio = false;
                            //    }

                            //    if (string.IsNullOrEmpty(data.Folio.Prefijo))
                            //    {
                            //        folio.Prefijo = "";
                            //    }
                            //    else
                            //    {
                            //        folio.Prefijo = data.Folio.Prefijo;
                            //    }

                            //    if (string.IsNullOrEmpty(data.Folio.Sufijo))
                            //    {
                            //        folio.Sufijo = "";
                            //    }
                            //    else
                            //    {
                            //        folio.Sufijo = data.Folio.Sufijo;
                            //    }

                            //    folio.Actual = data.Folio.Actual;
                            //    folio.CaracterRelleno = data.Folio.CaracterRelleno;
                            //    folio.IdPadreFolio = data.IdMetadatoClasificacion;
                            //    folio.Incremento = data.Folio.Incremento;
                            //    folio.Inicio = data.Folio.Inicio;
                            //    folio.LongitudRelleno = data.Folio.LongitudRelleno;
                            //    //folio.Prefijo = data.Folio.Prefijo;
                            //    //folio.Sufijo = data.Folio.Sufijo;
                            //    folio.Actual = data.Folio.Inicio;
                            //    folio.TipoFolio = (int)MetadatosEnums.TipoPadreFolio.metadato;

                            //    if (!existeFolio)
                            //    {
                            //        db.Folio.Add(folio);
                            //    }
                            //    db.SaveChanges();

                            //}
                            #endregion

                            m.Default = string.IsNullOrEmpty(data.Default) ? "" : data.Default;
                            m.Nombre = data.Nombre;
                            //m.Unico = data.Unico;

                        

                            if (data.TipoDato == m.TipoDato)
                            {
                                //m.TipoBusqueda = data.TipoBusqueda;
                                //m.VisibleCapturaExterna = data.VisibleCapturaExterna;
                                //m.VisibleExternos = data.VisibleExternos;
                                //m.Longiitud = data.Longiitud;
                                m.ListaValoresCampoPlantillaMetadatos = data.ListaValoresCampoPlantillaMetadatos;
                                db.SaveChanges();
                                result = true;
                            }
                            else
                            {
                                data.Default = string.IsNullOrEmpty(data.Default) ? "" : data.Default;
                                data.Indice = m.Indice;

                                //FUNCIONAMIENTO SQL
                                bool eliminaCampo = gestorTablasMetadatosMSSQL.eliminaCampo(data.IdPlantillaMetadatos, data.IdCampoPlantillaMetadatos);

                                db.CampoPlantillaMetadatos.Remove(m);
                                db.SaveChanges();
                                if (data.TipoDato != (short)TipoDatoCampo.edad)
                                {
                                    //data.FechaComparacion = Convert.ToDateTime("2001-01-01");
                                    //data.IntervaloComparacion = (short)AMDefiniciones.metadatos.MetadatosEnums.IntervaloComparacion.ninguno;
                                }

                                if (data.TipoDato != (short)TipoDatoCampo.texto_limitado)
                                {
                                    //data.Longiitud = 0;
                                }

                                //CampoPlantillaMetadatos mc = data.getMetadatoClasificacion();
                                CampoPlantillaMetadatos cp = data;

                                db.CampoPlantillaMetadatos.Add(cp);
                                db.SaveChanges();

                                data.IdCampoPlantillaMetadatos = cp.IdCampoPlantillaMetadatos;

                                TipoDatoCampo typeEnum = (TipoDatoCampo)Enum.Parse(typeof(TipoDatoCampo), data.TipoDato.ToString());

                                //FUNCIONAMIENTO SQL
                                if (!gestorTablasMetadatosMSSQL.creaCampo(data.IdPlantillaMetadatos, data.IdCampoPlantillaMetadatos, typeEnum, 0))
                                {
                                    base._resultado = Resultado.resultado_error;
                                    base._UltimoError = "no ha sido posible crear campo en tabla";
                                }
                            }

                        }
                        else
                        {
                            result = false;
                            base._resultado = Resultado.advertencia_inexistente;
                            base._UltimoError = "";
                        }

                    }
                    else
                    {
                        result = false;
                        base._resultado = Resultado.resultado_error;
                        base._UltimoError = resValidate;
                    }

                }
                db.Dispose();
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error en updateCampo: " + ex.ToString());
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
                result = false;
            }

            return result;
        }

        public Boolean delMetadatoClasificacion(long IdCampoPlantillaMetadatos)
        {
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.eliminacion;
            int index;
            long IdPlantillaMetadatos = 0;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                CampoPlantillaMetadatos temp = (from o in db.CampoPlantillaMetadatos where o.IdCampoPlantillaMetadatos == IdCampoPlantillaMetadatos select o).SingleOrDefault();
                if (temp != null)
                {
                    //FUNCIONAMIENTO SQL
                    //if (!gestorTablasMetadatosMSSQL.eliminaTabla(temp.IdPlantillaMetadatos))
                    //{
                    //}
                    index = temp.Indice;
                    IdPlantillaMetadatos = temp.IdPlantillaMetadatos;

                    //FUNCIONAMIENTO SQL
                    gestorTablasMetadatosMSSQL.eliminaCampo(temp.IdPlantillaMetadatos, temp.IdCampoPlantillaMetadatos);

                    #region FOLIO(sin implementar)
                    //if (temp.Tipo == MetadatosEnums.TipoDatoCampo.folio.GetHashCode())
                    //{
                    //    Folio folio = (from o in db.Folio where o.IdPadreFolio == temp.IdMetadatoClasificacion && o.TipoFolio == (int)MetadatosEnums.TipoPadreFolio.metadato select o).SingleOrDefault();
                    //    if (folio != null)
                    //    {
                    //        db.Folio.Remove(folio);
                    //        db.SaveChanges();
                    //    }
                    //}
                    #endregion

                    if (temp.TipoDato == (short)TipoDatoCampo.lista)
                    {
                        List<ListaValoresCampoPlantillaMetadatos> valores = db.ListaValoresCampoPlantillaMetadatos.Where(x => x.IdCampoPlantillaMetadatos == temp.IdCampoPlantillaMetadatos).ToList();
                        if (valores != null)
                        {
                            db.ListaValoresCampoPlantillaMetadatos.RemoveRange(valores);
                        }
                    }
                    db.CampoPlantillaMetadatos.Remove(temp);
                    db.SaveChanges();

                    ajustarIndice(IdPlantillaMetadatos, index);
                }
                return true;

            }
            catch (Exception ex)
            {
                base._resultado = Resultado.resultado_error;
                base._UltimoError = ex.ToString();
                return false;
            }
        }

        #region Indice de Metadatos
        private int obtieneUltimoIndice(long IdPlantillaMetadatos)
        {
            int index = -1;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                List<CampoPlantillaMetadatos> listMeta = (from o in db.CampoPlantillaMetadatos where o.IdPlantillaMetadatos == IdPlantillaMetadatos orderby o.Indice select o).ToList();
                if (listMeta != null)
                {
                    foreach (CampoPlantillaMetadatos item in listMeta)
                    {
                        index = item.Indice > index ? item.Indice : index;
                    }
                }
            }
            catch (Exception)
            {
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Error al establecer indice";
                index = -1;
            }
            return index;
        }

        private bool ajustarIndice(long IdPlantillaMetadatos, int indexDeleted)
        {
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();

                List<CampoPlantillaMetadatos> listaMetadato = (from o in db.CampoPlantillaMetadatos where o.IdPlantillaMetadatos == IdPlantillaMetadatos && o.Indice >= indexDeleted select o).ToList();
                if (listaMetadato.Count() > 0)
                {
                    foreach (CampoPlantillaMetadatos item in listaMetadato)
                    {
                        item.Indice = indexDeleted;
                        indexDeleted++;
                        db.SaveChanges();
                    }
                }
                db.Dispose();
                return true;
            }
            catch (Exception)
            {
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "error al ajustar indice";
                return false;
            }
        }

        public bool anteponerIndice(long IdCampoPlantillaMetadatos)
        {
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.adicion;

            bool couldLower = false;
            int IndexLow;
            int IdPlantilla;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                CampoPlantillaMetadatos metaLow = (from o in db.CampoPlantillaMetadatos where o.IdCampoPlantillaMetadatos == IdCampoPlantillaMetadatos select o).FirstOrDefault();

                if (metaLow != null)
                {
                    IdPlantilla = metaLow.IdPlantillaMetadatos;
                    if (metaLow.Indice == 0 && IdPlantilla != 0)
                    {
                        base._resultado = Resultado.resultado_error;
                        base._UltimoError = "El elemento no puede anteponerse más";
                    }

                    else if (metaLow.Indice > 0 && IdPlantilla != 0)
                    {
                        IndexLow = metaLow.Indice - 1;
                        CampoPlantillaMetadatos metaUp = (from o in db.CampoPlantillaMetadatos where o.IdPlantillaMetadatos == IdPlantilla && o.Indice == IndexLow select o).FirstOrDefault();
                        if (metaUp != null)
                        {
                            metaLow.Indice = metaLow.Indice - 1;
                            metaUp.Indice = metaUp.Indice + 1;
                            db.SaveChanges();
                            couldLower = true;
                        }
                    }
                }
                db.Dispose();
            }
            catch (Exception)
            {
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "No es posible realizar operación";
                couldLower = false;
            }
            return couldLower;
        }

        public bool posponerIndice(long IdCampoPlantillaMetadatos)
        {
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.adicion;

            bool couldUpper = false;
            int lastIndex;
            int IndexUp;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();

                CampoPlantillaMetadatos metaUp = (from o in db.CampoPlantillaMetadatos where o.IdCampoPlantillaMetadatos == IdCampoPlantillaMetadatos select o).FirstOrDefault();

                if (metaUp != null)
                {
                    lastIndex = obtieneUltimoIndice(metaUp.IdPlantillaMetadatos);

                    if (lastIndex == metaUp.Indice)
                    {
                        base._resultado = Resultado.resultado_error;
                        base._UltimoError = "El elemento no puede posponerse más";
                    }
                    else if (lastIndex > 0 && metaUp.Indice < lastIndex)
                    {
                        IndexUp = metaUp.Indice + 1;
                        CampoPlantillaMetadatos metaLow = (from o in db.CampoPlantillaMetadatos where o.IdPlantillaMetadatos == metaUp.IdPlantillaMetadatos && o.Indice == IndexUp select o).FirstOrDefault();
                        if (metaLow != null)
                        {
                            metaUp.Indice = metaUp.Indice + 1;
                            metaLow.Indice = metaLow.Indice - 1;
                            db.SaveChanges();
                            couldUpper = true;
                        }
                    }

                }

                db.Dispose();
            }
            catch (Exception)
            {
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Error al posponer elemento";
                couldUpper = false;
            }
            return couldUpper;
        }

        #endregion


        public void generaListadoCampoPlantilla(long IdPlantillaMetadatos)
        {
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _ListadoCampoMetadatos = new List<CampoPlantillaMetadatos>();
                CampoPlantillaMetadatos campo; ;

                List<CampoPlantillaMetadatos> lista = (from o in db.CampoPlantillaMetadatos where o.IdPlantillaMetadatos == IdPlantillaMetadatos select o).ToList();

                foreach (CampoPlantillaMetadatos m in lista)
                {

                    campo = new CampoPlantillaMetadatos();
                    //Folio folio = (from o in db.Folio where o.IdPadreFolio == m.IdMetadatoClasificacion && o.TipoFolio == (int)MetadatosEnums.TipoPadreFolio.metadato select o).SingleOrDefault(); ;
                    //if (folio != null)
                    //{
                    //    ampliado.Folio = folio;
                    //}
                    //else
                    //{

                    //    ampliado.Folio = GeneraFolioNuevo();
                    //}

                    campo.IdCampoPlantillaMetadatos = m.IdCampoPlantillaMetadatos;
                    campo.IdPlantillaMetadatos = m.IdPlantillaMetadatos;
                    campo.Nombre = m.Nombre;
                    campo.Default = m.Default;
                    campo.Indice = m.Indice;
                    campo.TipoDato = m.TipoDato;
                    campo.Nombre = m.Nombre;
                    campo.ListaValoresCampoPlantillaMetadatos = m.ListaValoresCampoPlantillaMetadatos;


                    _ListadoCampoMetadatos.Add(campo);
                }

                db.Dispose();
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error en generaListadoCampoPlantilla: " + ex.ToString());
                _ListadoCampoMetadatos = new List<CampoPlantillaMetadatos>();
            }

        }

        public static List<ListaValoresCampoPlantillaMetadatos> getValoresLista(int IdCampoPlantillaMetadatos) {
            List<ListaValoresCampoPlantillaMetadatos> listaValores;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                listaValores = db.ListaValoresCampoPlantillaMetadatos.Where(x => x.IdCampoPlantillaMetadatos == IdCampoPlantillaMetadatos).ToList();
            }
            catch (Exception)
            {
                listaValores = new List<ListaValoresCampoPlantillaMetadatos>();
            }

            return listaValores;
        }
        #endregion

        #region DataUpload

        public string addListaMetadatos(int IdPlantilla, string listado, string IdProyecto, string IdTipoLote, int IdLote = 0)
        {
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            string errores = "";
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                List<CampoPlantillaMetadatos> campos = db.CampoPlantillaMetadatos.Where(x => x.IdPlantillaMetadatos == IdPlantilla).ToList();
                List<string> lineas = listado.Split('\n').ToList();
                string errorLinea = "";
                StringDictionary datos;
                //ControlUtil.log.FileLog.Log("Lineas: " + lineas.Count());
                if (!string.IsNullOrEmpty(IdProyecto) && !string.IsNullOrEmpty(IdTipoLote))
                {
                    for (int i = 0; i < lineas.Count(); i++)
                    {
                        if (lineas[i].Split('\t').Count() == campos.Count())
                        {
                            datos = creaDiccionarioDatosValidados(lineas[i], campos);
                            errorLinea = datos["Errores"];
                            if (!string.IsNullOrEmpty(errorLinea))
                            {
                                errores += "\n\n\n\n\n\nLa línea (" + (i + 1) + ") no se ha insertado debido a: " + errorLinea;
                            }
                            else
                            {
                                errorLinea = addLinea(IdPlantilla, datos, campos, IdProyecto, IdTipoLote, IdLote);
                                if (!string.IsNullOrEmpty(errorLinea))
                                {
                                    errores += "\nLa línea (" + (i + 1) + ") no se ha insertado debido a: " + errorLinea;
                                }
                            }
                        }
                        else
                        {
                            errores += "\nLa línea (" + (i + 1) + ") no contiene las [" + campos.Count() + "] columnas solicitadas en el formato.";
                        }
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(IdProyecto))
                    {
                        errores += "\nEl proyecto es obligatorio.";
                    }
                    if (string.IsNullOrEmpty(IdTipoLote))
                    {
                        errores += "\nEl Tipo de lote es obligatorio.";
                    }
                }
                
                if (!string.IsNullOrEmpty(errores))
                {
                    _resultado = Resultado.resultado_error;
                    _UltimoError = errores;
                }

            }
            catch (Exception ex)
            {
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo por favor.";
                ControlUtil.log.FileLog.Log("Error AddListaMetadatos: "+ex.ToString());
            }
            return errores;
        }
        public string addListaMetadatos(int IdPlantilla, string listado, string IdProyecto, string IdTipoLote, string tipoOrigen,int IdLote = 0)
        {
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            string errores = "";
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                List<CampoPlantillaMetadatos> campos = db.CampoPlantillaMetadatos.Where(x => x.IdPlantillaMetadatos == IdPlantilla).ToList();
                List<string> lineas = listado.Split('\n').ToList();
                string errorLinea = "";
                StringDictionary datos;
                //ControlUtil.log.FileLog.Log("Lineas: " + lineas.Count());
                if (!string.IsNullOrEmpty(IdProyecto) && !string.IsNullOrEmpty(IdTipoLote))
                {
                    for (int i = 0; i < lineas.Count(); i++)
                    {
                        if (lineas[i].Split('\t').Count() == campos.Count())
                        {
                            datos = creaDiccionarioDatosValidados(lineas[i], campos);
                            errorLinea = datos["Errores"];
                            if (!string.IsNullOrEmpty(errorLinea))
                            {
                                errores += "\n\n\n\n\n\nLa línea (" + (i + 1) + ") no se ha insertado debido a: " + errorLinea;
                            }
                            else
                            {
                                errorLinea = addLinea(IdPlantilla, datos, campos, IdProyecto, IdTipoLote, tipoOrigen, IdLote);
                                if (!string.IsNullOrEmpty(errorLinea))
                                {
                                    errores += "\nLa línea (" + (i + 1) + ") no se ha insertado debido a: " + errorLinea;
                                }
                            }
                        }
                        else
                        {
                            errores += "\nLa línea (" + (i + 1) + ") no contiene las [" + campos.Count() + "] columnas solicitadas en el formato.";
                        }
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(IdProyecto))
                    {
                        errores += "\nEl proyecto es obligatorio.";
                    }
                    if (string.IsNullOrEmpty(IdTipoLote))
                    {
                        errores += "\nEl Tipo de lote es obligatorio.";
                    }
                }

                if (!string.IsNullOrEmpty(errores))
                {
                    _resultado = Resultado.resultado_error;
                    _UltimoError = errores;
                }

            }
            catch (Exception ex)
            {
                _resultado = Resultado.resultado_error;
                _UltimoError = "Ha ocurrido un error, intente de nuevo por favor.";
                ControlUtil.log.FileLog.Log("Error AddListaMetadatos: " + ex.ToString());
            }
            return errores;
        }

        private StringDictionary creaDiccionarioDatosValidados(string linea, List<CampoPlantillaMetadatos> campos)
        {
            StringDictionary datos = new StringDictionary();
            string nombreColumna = "";
            string value = "";
            string errores = "";
            string[] entradas = linea.Split('\t');
            for (int i = 0; i < entradas.Count(); i++)
            {
                nombreColumna = gestorTablasMetadatosMSSQL.NombreColumnaDesdeId(campos.ElementAt(i).IdCampoPlantillaMetadatos);
                switch ((TipoDatoCampo)campos.ElementAt(i).TipoDato)
                {
                    case TipoDatoCampo.ninguno:
                        break;
                    case TipoDatoCampo.texto:
                        if (!string.IsNullOrEmpty(entradas[i]))
                            value = "'" + entradas[i] + "'";
                        else
                            errores += "\n\tEl dato de tipo texto en la posición [" + (i + 1) + "] se encuentra vacío.";
                        break;
                    case TipoDatoCampo.entero:
                        int validationInt = 0;
                        if (int.TryParse(entradas[i], out validationInt))
                            value = validationInt.ToString();
                        else
                            errores += "\n\tEl dato de tipo entero en la posición [" + (i + 1) + "] no es válido.";
                        break;
                    case TipoDatoCampo.flotante:
                        float validationFloat = 0;
                        if (float.TryParse(entradas[i], out validationFloat))
                            value = validationFloat.ToString();
                        else
                            errores += "\n\tEl dato de tipo decimal en la posición [" + (i + 1) + "] no es válido.";
                        break;
                    case TipoDatoCampo.fecha:
                        value = "'" + generaFormatoFecha(entradas[i]) + "'";
                        
                        if (string.IsNullOrEmpty(value))
                            errores += "\n\tEl dato de tipo fecha en la posición [" + (i + 1) + "] no es válido.";
                        break;
                    case TipoDatoCampo.hora:
                        value = "'" + generaFormatoHora(entradas[i]) + "'";
                        if (string.IsNullOrEmpty(value))
                            errores += "\n\tEl dato de tipo hora en la posición [" + (i + 1) + "] no es válido.";
                        break;
                    case TipoDatoCampo.fechahora:
                        if (!string.IsNullOrEmpty(entradas[i]))
                        {
                            try
                            {
                                value = "'" + Convert.ToDateTime(value).ToString("yyyy-MM-dd HH:mm") + "'";
                                if (string.IsNullOrEmpty(value))
                                    errores += "\n\tEl dato de tipo Fecha Hora en la posición [" + (i + 1) + "] no es válido.";
                            }
                            catch (Exception)
                            {
                                errores += "\n\tEl dato de tipo Fecha Hora en la posición [" + (i + 1) + "] no es válido.";
                            }
                            
                        }
                        else
                            errores += "\n\tEl dato de tipo Fecha Hora en la posición [" + (i + 1) + "] no es válido.";
                        break;
                    case TipoDatoCampo.lista:
                        if (!string.IsNullOrEmpty(entradas[i]))
                            value = "'" + entradas[i] + "'";
                        else
                            errores += "\n\tEl dato de tipo Lista en la posición [" + (i + 1) + "] no es válido.";
                        break;
                    case TipoDatoCampo.booleano:
                        if (entradas[i].ToString() == "0" || entradas[i].ToString() == "1")
                            value = entradas[i];
                        else
                            errores += "\n\tEl dato de tipo Lógico en la posición [" + (i + 1) + "] no es válido.";
                        break;
                    //case TipoDatoCampo.edad:
                    //    break;
                    //case TipoDatoCampo.texto_limitado:
                    //    break;
                    //case TipoDatoCampo.folio:
                    //    break;
                    //default:
                    //    break;
                }


                datos.Add(nombreColumna, value);
            }
            datos.Add("Errores", errores);
            return datos;
        }

        private string generaFormatoFecha(string item)
        {
            DateTime datef;
            string result = "";
            if (item == null)
            {
                item = "";
            }

            List<string> dt = item.Split('-').ToList();
            if (dt.Count >= 3)
            {
                result = dt[0] + "-" + dt[1] + "-" + dt[2];
                if (DateTime.TryParseExact(result, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out datef))
                {
                    return result;
                }
                return "";
            }
            else
                return "";
        }

        private string generaFormatoHora(string item)
        {
            DateTime dateh;
            string result = "";

            List<string> l_item = item.Split('T').ToList();

            result = l_item.Count() == 1 ? l_item[0] : l_item[1];

            if (DateTime.TryParseExact(result, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateh))
            {
                return result;
            }
            else
                return "";
        }

        private string addLinea(int IdPlantillaMetadatos, StringDictionary datos, List<CampoPlantillaMetadatos> campos, string IdProyecto, string IdTipoLote, int IdLote = 0)
        {
            datos.Remove("Errores");

            if (!gestorTablasMetadatosMSSQL.insertaDatos(IdPlantillaMetadatos, datos, IdProyecto, IdTipoLote, IdLote))
            {
                return "Ha ocurrido un error al insertar los datos.";
            }
            return "";
        }
        private string addLinea(int IdPlantillaMetadatos, StringDictionary datos, List<CampoPlantillaMetadatos> campos, string IdProyecto, string IdTipoLote, string tipoOrigen = "", int IdLote = 0)
        {
            datos.Remove("Errores");
            
            if (!gestorTablasMetadatosMSSQL.insertaDatos(IdPlantillaMetadatos, datos, IdProyecto, IdTipoLote, tipoOrigen,IdLote))
            {
                ControlUtil.log.FileLog.Log("TipoOrigen vacío");
                return "Ha ocurrido un error al insertar los datos.";
            }
            return "";
        }

        public string generaDocumentoPlantilla(int IdPlantilla) {
            string nombreDoc = "";
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                string pathFile = Path.Combine(Path.GetTempPath(), "formatoCamposPlantilla.csv");
                if (System.IO.File.Exists(pathFile)) System.IO.File.Delete(pathFile);
                StreamWriter sw = System.IO.File.CreateText(pathFile);
                List<CampoPlantillaMetadatos> campos = db.CampoPlantillaMetadatos.Where(x => x.IdPlantillaMetadatos == IdPlantilla).ToList();
                string formatoCampos = "";
                string nombreCampos = "";
                if (campos != null)
                {
                    foreach (CampoPlantillaMetadatos campo in campos)
                    {
                        nombreCampos += "\"" + campo.Nombre + "\","; ;
                        if (campo.TipoDato == (short)TipoDatoCampo.lista)
                        {
                            formatoCampos += "\"" + "Lista(Elemento 1, Elemento 2, Elemento 3, ..., Elemento X)" + "\",";
                        }
                        else if (campo.TipoDato == (short)TipoDatoCampo.fecha)
                        {
                            formatoCampos += "\"" + "Fecha(yyyy-MM-dd)" + "\",";
                        }
                        else if (campo.TipoDato == (short)TipoDatoCampo.fechahora)
                        {
                            formatoCampos += "\"" + "Fecha Hora(yyyy-MM-dd HH:mm)" + "\",";
                        }
                        else if (campo.TipoDato == (short)TipoDatoCampo.hora)
                        {
                            formatoCampos += "\"" + "Hora(HH:mm)" + "\",";
                        }
                        else if (campo.TipoDato == (short)TipoDatoCampo.booleano)
                        {
                            formatoCampos += "\"" + "\"Lógico(0 ó 1)" + "\",";
                        }
                        else
                        {
                            formatoCampos += "\"" + ListaTipoDatoCampo.getNombrePorTipo(campo.TipoDato) + "\",";
                        }
                    }
                    formatoCampos = formatoCampos.TrimEnd(',');
                    nombreCampos = nombreCampos.TrimEnd(',');
                    sw.WriteLine(nombreCampos);
                    sw.WriteLine(formatoCampos);
                    sw.Flush();
                    sw.BaseStream.Seek(0, SeekOrigin.Begin);
                    sw.Dispose();
                    nombreDoc = "formatoCamposPlantilla.csv";
                }

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error generaDocumentoPlantilla \n" + ex.ToString());
            }
            return nombreDoc;
        }

        #endregion
    }
}