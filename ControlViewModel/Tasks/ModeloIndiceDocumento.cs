using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBModelSQL.DataModel;
using ControlViewModel.ClasesBase;

namespace ControlViewModel.Tasks
{
    public class ModeloIndiceDocumento : FrontEndViewModel
    {
        public ModeloIndiceDocumento() { }
        public ModeloIndiceDocumento(int IdExpediente) {
            creaNuevoIndiceDocumento(IdExpediente);
            getListaIndiceDocumento(IdExpediente);
            
        }

        #region Objetos Individuales
        private IndiceDocumento _IndiceDocumento;

        public IndiceDocumento IndiceDocumento
        {
            get { return _IndiceDocumento; }
            set { _IndiceDocumento = value; }
        }

        private Expediente _Expediente;

        public Expediente Expediente
        {
            get { return _Expediente; }
            set { _Expediente = value; }
        }


        #endregion

        #region Colecciones
        private List<IndiceDocumento> _ListaIndiceDocumento;

        public List<IndiceDocumento> ListaIndiceDocumento
        {
            get { return _ListaIndiceDocumento; }
            set { _ListaIndiceDocumento = value; }
        }

        #endregion

        #region Gestion de IndiceDocumento

        public int getListaIndiceDocumento(int IdExpediente) {
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                this._ListaIndiceDocumento = db.IndiceDocumento.Where(x => x.IdExpediente == IdExpediente).OrderBy(x=>x.Pagina).ToList();
                
                db.Dispose();
            }
            catch (Exception)
            {
                _ListaIndiceDocumento = new List<IndiceDocumento>();

            }
            return _ListaIndiceDocumento.Count;

        }

        public IndiceDocumento creaNuevoIndiceDocumento(int IdExpediente) {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            _Expediente = db.Expediente.Find(IdExpediente);
            _IndiceDocumento = new IndiceDocumento();
            _IndiceDocumento.IdExpediente = IdExpediente;

            return _IndiceDocumento;
        }

        public int addIndiceDocumento(IndiceDocumento data) {
            int id = 0;
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.adicion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                IndiceDocumento temp = (from o in db.IndiceDocumento where o.Titulo == data.Titulo && o.IdExpediente == data.IdExpediente select o).FirstOrDefault();
                if (temp != null)
                {
                    base._resultado = Resultado.advertencia_duplicado;
                }
                else
                {
                    if (!string.IsNullOrEmpty(data.Titulo) && data.Pagina > 0)
                    {
                        temp = new IndiceDocumento();
                        temp.IdExpediente = data.IdExpediente;
                        temp.Titulo = data.Titulo;
                        temp.Pagina = data.Pagina;
                        temp.IndiceDocumentoPadreId = null;

                        db.IndiceDocumento.Add(temp);
                        db.SaveChanges();
                        id = temp.IndiceDocumentoId;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(data.Titulo))
                        {
                            base._resultado = Resultado.resultado_error;
                            base._UltimoError = "El campo título no puede estar en blanco.";
                        }

                        if (!(data.Pagina > 0))
                        {
                            base._resultado = Resultado.resultado_error;
                            base._UltimoError = "El campo página tiene que ser mayor a cero.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("ErrorAddIndiceDocumento:" + ex.Message);
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return id;
        }

        public bool updateIndiceDocumento(IndiceDocumento data) {
            bool result = false;
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.actualizacion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _IndiceDocumento = (from o in db.IndiceDocumento where o.Titulo == data.Titulo && o.IndiceDocumentoId != data.IndiceDocumentoId select o).FirstOrDefault();
                if (_IndiceDocumento != null)
                {
                    base._resultado = Resultado.advertencia_duplicado;
                }
                else
                {
                    if (!string.IsNullOrEmpty(data.Titulo) && data.Pagina > 0)
                    {
                        _IndiceDocumento = db.IndiceDocumento.Find(data.IndiceDocumentoId);
                        if (_IndiceDocumento != null)
                        {
                            _IndiceDocumento.IdExpediente = data.IdExpediente;
                            _IndiceDocumento.Titulo = data.Titulo;
                            _IndiceDocumento.Pagina = data.Pagina;
                            _IndiceDocumento.IndiceDocumentoPadreId = null;

                            db.SaveChanges();
                            result = true;
                        }
                        else
                        {
                            base._resultado = Resultado.advertencia_inexistente;
                            base._UltimoError = "";
                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(data.Titulo))
                        {
                            base._resultado = Resultado.resultado_error;
                            base._UltimoError = "El campo título no puede estar en blanco";
                        }

                        if (!(data.Pagina > 0))
                        {
                            base._resultado = Resultado.resultado_error;
                            base._UltimoError = "El campo páginano puede estar en blanco";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("ErrorUpdateIndiceDocumento:" + ex.Message);
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return result;
        }

        public bool deleteIndiceDocumento(int id) {
            bool result = false;
            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.eliminacion;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                IndiceDocumento temp = db.IndiceDocumento.Find(id);
                if (temp != null)
                {
                    db.IndiceDocumento.Remove(temp);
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
                ControlUtil.log.FileLog.Log("Error DeleteIndiceDocuimento: " + ex.ToString());
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
            }
            return result;
        }

        public IndiceDocumento getIndiceDocumento(int id) {

            base._resultado = Resultado.resultado_ok;
            base._UltimoError = "";
            base._operacion = Operacion.edicion;
            _IndiceDocumento = null;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                _IndiceDocumento = db.IndiceDocumento.Find(id);
                if (_IndiceDocumento != null)
                {
                    return _IndiceDocumento;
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
                ControlUtil.log.FileLog.Log("Error getIndiceDocuimento: " + ex.ToString());
                base._resultado = Resultado.resultado_error;
                base._UltimoError = "Ha ocurrido un error, intente de nuevo más tarde.";
                return null;
            }
        }

        #endregion
    }
}
