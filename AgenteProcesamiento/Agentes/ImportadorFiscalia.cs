using AgenteProcesamiento.foundation;
using AgenteProcesamiento.laserfiche;
using AgenteProcesamiento.wsagente;
using ControlDefiniciones.enums;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 

namespace AgenteProcesamiento.Agentes
{

    public enum estadoImportacion
    {
      desconocido=0,  sin_error = 10, sin_ruta = 1, sin_archivos = 2,
        sin_acceso_repositorio = 3, error_crear_documento = 5, error_imagenes_corrompidas = 6,
        error_crear_folder =7, no_actualizado_api=10
    }

    public class FinalizadoEventArgs : EventArgs {
        public ExpedienteProceso expediente { get; set; }
        public bool ImportadoOK { get; set; }
        public int Paginas { get; set; }
        public string UltimoError { get; set; }
        public int LFID { get; set; }
        public estadoImportacion Estado { get; set; }


        public FinalizadoEventArgs() {
            ImportadoOK = false;
            Paginas = 0;
            UltimoError = "";
            Estado = estadoImportacion.desconocido;
            LFID = 0;
        }

    }

    public class LogEventArgs : EventArgs
    {
        public string mensaje { get; set; }
        public string threadid { get; set; }

        public TipoMensajeSistema Tipo { get; set; }
    }

    public class ImportadorFiscalia
    {


        #region Eventos

        public event EventHandler Finalizado;
        public event EventHandler Log;

        protected virtual void OnFinalizado(FinalizadoEventArgs e)
        {
            EventHandler handler = Finalizado;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected virtual void OnLog(LogEventArgs e)
        {
            EventHandler handler = Log;
            if (handler != null)
            {
                handler(this, e);
            }
        }


        private void log(string info, TipoMensajeSistema tipo)
        {
            string line = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "\t" + info + "\t" + ((short)tipo).ToString();
            LogEventArgs ev = new LogEventArgs() { mensaje = line, threadid = this.ThreadID };
            OnLog(ev);
        }


        #endregion


        private string FindPath(string basepath, string caja, string expfolder)
        {
            string path = "";


            if ((basepath.LastIndexOf("192") > 5))
            {
                return "";
            }

            string testpath = basepath.TrimEnd('\\') + "\\" + caja + "\\" + expfolder + "\\";

            if (Directory.Exists(testpath))
            {
                path = testpath;

            }
            else
            {

                List<string> dirs = Directory.GetDirectories(basepath).ToList();
                foreach (string d in dirs)
                {
                    path = FindPath(d, caja, expfolder);
                    if (path != "")
                    {
                        break;
                    }
                }


            }


            return path;
        }


        estadoImportacion status = estadoImportacion.error_crear_documento;
        string rutaFisica = "";
        int LFID = 0;
        int pageCount = 0;
        string ThreadID;
        List<string> rutasFisicas = ConfigurationManager.AppSettings["rutas"].Split('|').ToList().Where(x => x != "").ToList();
        private FinalizadoEventArgs resultado;
        private string RutaLF;
        private bool RutaFisicaOK;
        private int maxRetrys;
        private iLaserOps l;
  

       
        public ImportadorFiscalia(iLaserOps l, 
            ExpedienteProceso expediente, string ThreadId, string RutaLF, int maxRetrys) {
  
            this.l = l;
            this.ThreadID = ThreadId;
            this.RutaLF = RutaLF;
            this.RutaFisicaOK = false;
            this.maxRetrys = maxRetrys;

            resultado = new FinalizadoEventArgs() { expediente = expediente};
        }



        public void start() {
            
            string caja = resultado.expediente.cicaja.ToUpper();
            string exp = resultado.expediente.ciexpediente;
            string expfolder = resultado.expediente.indice.ToString("00000000");
            wsagente.agenteSoapClient wsa = new wsagente.agenteSoapClient();
            List<string> archivos = new List<string>();
            rutaFisica = "";

            log($"Procesando expediente {expfolder} de la caja {caja}", TipoMensajeSistema.m_info);

            if (string.IsNullOrEmpty(resultado.expediente.ruta))
            {

                log($"Buscando Ruta", TipoMensajeSistema.m_info);
                foreach (string ruta in rutasFisicas)
                {

                    resultado.expediente.ruta = FindPath(ruta, caja, expfolder);
                    if (resultado.expediente.ruta != "")
                    {

                        break;
                    }
                }

            }

            string path = resultado.expediente.ruta;
            if (path != "" && Directory.Exists(path))
            {
                log("Ruta encontrada:  " + path + "", TipoMensajeSistema.m_error);
                RutaFisicaOK = true;
                archivos = Directory.GetFiles(path, "*.jpg").ToList();
                FileInfo P1 = new FileInfo(archivos[0]);
                FileInfo P2 = new FileInfo(archivos[1]);

                if (P1.Length < 200000)
                {
                    archivos.RemoveAt(0);
                    archivos.RemoveAt(0);
                }

                this.resultado.Paginas = archivos.Count;
                string rutaFolderBase = RutaLF.TrimEnd('\\') + "\\" + this.resultado.expediente.lote + "\\" + caja;

                log("Importando a " + rutaFolderBase, TipoMensajeSistema.m_error);

                EventoProcesamiento ev = l.CreateFolder(rutaFolderBase, "", null);
                ev.Resultado = ResultadoEjecucion.finalizado_error;

                if (ev.Resultado == ResultadoEjecucion.finalizado_ok)
                {


                    log("Páginas a añadir al documento = " + archivos.Count().ToString(), TipoMensajeSistema.m_info);
                    string folderDestino = rutaFolderBase;
                    while (maxRetrys > 1)
                    {

                        EventoProcesamiento evDoc;
                        string Volumen = "ETAPA0" + this.resultado.expediente.etapa.Split(' ')[1];


                        evDoc = new EventoProcesamiento();

                        log("Creando documento " + folderDestino + "\\" + this.resultado.expediente.ciexpediente + "  intentos disponibles " + (maxRetrys).ToString(), TipoMensajeSistema.m_info);
                        LFID = l.DocExistsId(this.resultado.expediente.ciexpediente, folderDestino, archivos.Count);
                        if (LFID == 0)
                        {
                            evDoc = l.CreateDoc(this.resultado.expediente.ciexpediente, folderDestino, Volumen, "", archivos, null);
                        }

                        if (evDoc.Resultado == ResultadoEjecucion.finalizado_error)
                        {
                            log("No fue posible crear documento " + "Creando documento " + folderDestino + "\\" + this.resultado.expediente.ciexpediente + " en laserfiche:  " + evDoc.Mensaje, TipoMensajeSistema.m_error);
                            maxRetrys--;
                        }
                        else
                        {
                            LFID = l.DocExistsId(this.resultado.expediente.ciexpediente, folderDestino, archivos.Count);
                            pageCount = l.DocPagesId(this.resultado.expediente.ciexpediente, folderDestino, archivos.Count);

                            if (LFID != 0)
                            {
                                if (archivos.Count == pageCount)
                                {
                                    log("Documento añadido satisfactoriamnte " + this.resultado.expediente.ciexpediente, TipoMensajeSistema.m_info);
                                    this.resultado.Estado = estadoImportacion.sin_error;
                                    this.resultado.LFID = LFID;
                                    break;
                                }
                                else
                                {

                                    log("El cotneo de imágenes difiere" + this.resultado.expediente.ciexpediente, TipoMensajeSistema.m_info);
                                    this.resultado.Estado = estadoImportacion.error_imagenes_corrompidas;
                                    maxRetrys--;
                                    l.DeleteDoc(folderDestino.TrimEnd('\\') + "\\" + this.resultado.expediente.ciexpediente);
                                }


                            }
                            else
                            {
                                log("Error al crear expediente " + this.resultado.expediente.ciexpediente, TipoMensajeSistema.m_info);
                                try
                                {
                                    l.DeleteDoc(folderDestino.TrimEnd('\\') + "\\" + this.resultado.expediente.ciexpediente);
                                }
                                catch (Exception ex)
                                {

                                }
                                
                                this.resultado.Estado = estadoImportacion.error_crear_documento;
                                maxRetrys--;
                            }

                        }


                    } // While del retyr de creación de documento

                }
                else {
                    log("Error al crear folder", TipoMensajeSistema.m_error);
                    resultado.ImportadoOK = false;
                    resultado.Estado = estadoImportacion.error_crear_folder;

                }


            }
            else {
                log("Sin ruta física", TipoMensajeSistema.m_error);
                resultado.ImportadoOK = false;
                resultado.Estado = estadoImportacion.sin_ruta;
            }

            try
            {
                wsa.UpdateExpedienteProcesoRutaID(resultado.expediente.idexpediente, (int)resultado.Estado, resultado.expediente.ruta, resultado.LFID, archivos.Count);

            }
            catch (Exception ex)
            {
                this.resultado.Estado = estadoImportacion.no_actualizado_api;


            }
         
            this.OnFinalizado(this.resultado);


        }

    }
}

 