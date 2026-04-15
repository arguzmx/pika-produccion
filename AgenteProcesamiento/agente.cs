using AgenteProcesamiento.Agentes;
using AgenteProcesamiento.foundation;
using AgenteProcesamiento.laserfiche;
using AgenteProcesamiento.network;
using AgenteProcesamiento.wsagente;
using ControlDefiniciones.enums;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace AgenteProcesamiento
{
    public class agente
    {
        private wsagente.agenteSoapClient wsa;
        private List<RutaRedLocal> rutasDigitalizado;
        private List<RutaRedLocal> rutasCopiaDigitalizado;
        private List<DTODocumentoTipoLote> documentosLote;
        private string tempDir = System.Configuration.ConfigurationManager.AppSettings["tmpdir"];
        private string PrefijoCaja = System.Configuration.ConfigurationManager.AppSettings["PrefijoCaja"];
        private string SufijoCaja = System.Configuration.ConfigurationManager.AppSettings["SufijoCaja"];
        private string PrefijoExpediente = System.Configuration.ConfigurationManager.AppSettings["PrefijoExpediente"];
        private string SufijoExpediente = System.Configuration.ConfigurationManager.AppSettings["SufijoExpediente"];
        private string ExtensionDocumento = System.Configuration.ConfigurationManager.AppSettings["ExtensionDocumento"];
        private int PaginaMinimasdocumento = int.Parse(System.Configuration.ConfigurationManager.AppSettings["PaginaMinimasdocumento"]);

        private bool CopiarArchivosAlmacen = false;
        private int FoldersPorExpediente = 0;
        private BitacoraProcesamientoCaja BitacoraCaja;


        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword,
                    int dwLogonType, int dwLogonProvider, ref IntPtr phToken);

        [DllImport("kernel32.dll")]
        private static extern Boolean CloseHandle(IntPtr hObject);

        public agente()
        {
            poller = new System.Timers.Timer();
            poller.Interval = 5000;
            poller.Enabled = false;
            poller.Elapsed += Poller_Elapsed;

            if (System.Configuration.ConfigurationManager.AppSettings["CopiarArchivosRutaAlmacen"] == "1")
            {
                CopiarArchivosAlmacen = true;
            }
            FoldersPorExpediente = int.Parse(System.Configuration.ConfigurationManager.AppSettings["FoldersExpediente"]);
        }


        public void ProcesaExpedientes(int idLote, int IdEstado, string IdEtapaProceso, int Count, List<string> rutasFisicas) {

            try
            {

                BitacoraCaja = new BitacoraProcesamientoCaja();
                wsa = new wsagente.agenteSoapClient();
                log("Iniciando procesamiento ", TipoMensajeSistema.m_info);
                List<wsagente.ExpedienteProceso> expedientes = (wsa.obtieneExpedientesProceso(idLote, Count, IdEtapaProceso, IdEstado));


                rutasFisicas = ConfigurationManager.AppSettings["rutas"].Split('|').ToList().Where(x => x != "").ToList();
                iLaserOps l = new LaserOpsV100();


                while (expedientes.Count > 0) {

                    log("Expedientes encontrados " + expedientes.Count.ToString(), TipoMensajeSistema.m_error);

                    EventoProcesamiento evlf;

                    evlf = l.Login(new LFConnectionData()
                    {
                        Database = ConfigurationManager.AppSettings["LFDatabase"],
                        Password = ConfigurationManager.AppSettings["LFPassword"],
                        ServerName = ConfigurationManager.AppSettings["LFServerName"],
                        User = ConfigurationManager.AppSettings["LFUser"]
                    });

                    if (evlf.Resultado == ResultadoEjecucion.finalizado_ok)
                    {

                        foreach (wsagente.ExpedienteProceso expediente in expedientes)
                        {
                            //string caja = "CAJA " + int.Parse(expediente.cicaja.ToUpper().Replace("C", "")).ToString();
                            string caja = expediente.cicaja.ToUpper();
                            string exp = expediente.indice.ToString("00000000");
                            bool addedOK = false;
                            bool RutaFisicaOK = false;

                            foreach (string ruta in rutasFisicas)
                            {
                                string path = ruta.TrimEnd('\\') + "\\" + caja + "\\" + exp + "\\";
                                log("Verificadno ruta " + path, TipoMensajeSistema.m_error);

                                if (Directory.Exists(path))
                                {
                                    List<string> archivos = Directory.GetFiles(path, "*.jpg").ToList();
                                    RutaFisicaOK = true;

                                    string rutaFolderBase = ConfigurationManager.AppSettings["LFRutaImportacion"].TrimEnd('\\') + "\\" + expediente.lote + "\\" + caja;
                                    ;
                                    EventoProcesamiento ev = l.CreateFolder(rutaFolderBase, ConfigurationManager.AppSettings["LFFolderTemplate"], null);

                                    if (ev.Resultado == ResultadoEjecucion.finalizado_error)
                                    {
                                        log("No fue posible crear el folder " + rutaFolderBase + " en laserfiche:  " + ev.Mensaje, TipoMensajeSistema.m_error);
                                        BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
                                    }
                                    else
                                    {


                                        int maxRetrys = 5;

                                        log("Páginas a añadir al documento = " + archivos.Count().ToString(), TipoMensajeSistema.m_info);


                                        while (maxRetrys > 1)
                                        {
                                            string folderDestino = rutaFolderBase;
                                            EventoProcesamiento evDoc;

                                            log("Creando documento " + folderDestino + "\\" + expediente.ciexpediente + "  intento " + (5 - maxRetrys).ToString(), TipoMensajeSistema.m_info);
                                            evDoc = l.CreateDoc(expediente.ciexpediente, folderDestino, ConfigurationManager.AppSettings["LFVol"], ConfigurationManager.AppSettings["LFTemplate"], archivos, null);

                                            if (evDoc.Resultado == ResultadoEjecucion.finalizado_error)
                                            {
                                                BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
                                                log("No fue posible crear documento " + "Creando documento " + folderDestino + "\\" + expediente.ciexpediente + " en laserfiche:  " + evDoc.Mensaje, TipoMensajeSistema.m_error);
                                                maxRetrys--;
                                            }
                                            else
                                            {

                                                if (l.DocExists(expediente.ciexpediente, folderDestino, archivos.Count))
                                                {
                                                    log("Documento añadido satisfactoriamnte " + expediente.ciexpediente, TipoMensajeSistema.m_info);
                                                    addedOK = true;
                                                    //hproceso.addelementoProcesado(CodigoCaja, int.Parse(exp.IdCaja), metadatosDocumento[0].PropValue, int.Parse(exp.IdExpediente), doc.Nombre, imegenes.Count, true);
                                                    break;
                                                }
                                                else
                                                {
                                                    log("Error al crear expediente " + expediente.ciexpediente, TipoMensajeSistema.m_info);
                                                    l.DeleteDoc(folderDestino.TrimEnd('\\') + "\\" + expediente.ciexpediente);
                                                }

                                            }


                                        } // While del retyr de creación de documento





                                    }  // Pudo crearse el folder

                                    break;

                                } // Si la ruta fue encontrada

                            } //WHile busqueda en las rutas


                            if (addedOK)
                            {
                                wsa.UpdateExpedienteProceso(expediente.idexpediente, 10);
                            }
                            else
                            {
                                if (!RutaFisicaOK)
                                {
                                    wsa.UpdateExpedienteProceso(expediente.idexpediente, 1);
                                }
                                else {
                                    wsa.UpdateExpedienteProceso(expediente.idexpediente, 5);
                                }

                            }


                        } //While cada expediente

                        log("FInalizando proceso expeientes ", TipoMensajeSistema.m_info);
                        l.Logout();

                    }
                    else {

                        log("Error de login " + evlf.Mensaje, TipoMensajeSistema.m_error);
                    }

                    expedientes = (wsa.obtieneExpedientesProceso(idLote, Count, IdEtapaProceso, IdEstado));
                }

                log("NO hay Expedientes encontrados ", TipoMensajeSistema.m_error);

            }
            catch (Exception ex)
            {
                log("Error ProcesaExpedientes:  " + ex.ToString(), TipoMensajeSistema.m_error);

            }

            log("Fin del proceso ", TipoMensajeSistema.m_error);
        }

        public void ProcesaExpedientesRHFGJ(int idLote, int IdEstado, string IdEtapaProceso, int Count, List<string> rutasFisicas)
        {

            //try
            //{
            //    System.Diagnostics.Debug.Print(">>" + idLote);
            //    BitacoraCaja = new BitacoraProcesamientoCaja();
            //    wsa = new wsagente.agenteSoapClient();
            //    log("Iniciando procesamiento ", TipoMensajeSistema.m_info);
            //    List<wsagente.ExpedienteProceso> expedientes = (wsa.obtieneExpedientesProceso(idLote, Count, IdEtapaProceso, IdEstado));


            //    rutasFisicas = ConfigurationManager.AppSettings["rutas"].Split('|').ToList().Where(x => x != "").ToList();
            //    iLaserOps l = new LaserOpsV100();


            //    while (expedientes.Count > 0)
            //    {

            //        log("Expedientes encontrados " + expedientes.Count.ToString(), TipoMensajeSistema.m_error);

            //        EventoProcesamiento evlf;

            //        evlf = l.Login(new LFConnectionData()
            //        {
            //            Database = ConfigurationManager.AppSettings["LFDatabase"],
            //            Password = ConfigurationManager.AppSettings["LFPassword"],
            //            ServerName = ConfigurationManager.AppSettings["LFServerName"],
            //            User = ConfigurationManager.AppSettings["LFUser"]
            //        });

            //        if (evlf.Resultado == ResultadoEjecucion.finalizado_ok)
            //        {

            //            foreach (wsagente.ExpedienteProceso expediente in expedientes)
            //            {
            //                //string caja = "CAJA " + int.Parse(expediente.cicaja.ToUpper().Replace("C", "")).ToString();
            //                string caja = expediente.cicaja.ToUpper();
            //                string exp = expediente.ciexpediente;
            //                string expfolder = expediente.indice.ToString("00000000");
            //                bool addedOK = false;
            //                bool RutaFisicaOK = false;
            //                List<int> paginas = new List<int>();

            //                foreach (string ruta in rutasFisicas)
            //                {
            //                    string path = ruta.TrimEnd('\\') + "\\" + caja + "\\" + expfolder + "\\";
            //                    log("Verificadno ruta " + path, TipoMensajeSistema.m_error);

            //                    log("Verificadno ruta " + path + "=" + Directory.Exists(path).ToString(), TipoMensajeSistema.m_error);

            //                    if (Directory.Exists(path))
            //                    {

            //                        log("Verificadno ruta " + path + "?OK", TipoMensajeSistema.m_error);

            //                        List<string> archivos = Directory.GetFiles(path, "*.jpg").ToList();
            //                        archivos.RemoveAt(0);
            //                        archivos.RemoveAt(0);
            //                        RutaFisicaOK = true;

            //                        string rutaFolderBase = ConfigurationManager.AppSettings["LFRutaImportacion"].TrimEnd('\\') + "\\" + expediente.lote + "\\" + caja;
            //                        ;
            //                        EventoProcesamiento ev = l.CreateFolder(rutaFolderBase, ConfigurationManager.AppSettings["LFFolderTemplate"], null);

            //                        if (ev.Resultado == ResultadoEjecucion.finalizado_error)
            //                        {
            //                            log("No fue posible crear el folder " + rutaFolderBase + " en laserfiche:  " + ev.Mensaje, TipoMensajeSistema.m_error);
            //                            BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
            //                        }
            //                        else
            //                        {


            //                            int maxRetrys = 5;

            //                            log("Páginas a añadir al documento = " + archivos.Count().ToString(), TipoMensajeSistema.m_info);


            //                            while (maxRetrys > 1)
            //                            {
            //                                string folderDestino = rutaFolderBase;
            //                                EventoProcesamiento evDoc;

            //                                log("Obteniendo metadatos = " + exp, TipoMensajeSistema.m_info);

            //                                DBModelSQL.DataModel.ARGUZCTLEntities db = new DBModelSQL.DataModel.ARGUZCTLEntities();
            //                                ZMETADATO2 metadata = (from o in db.ZMETADATO2 where o.COL5 == exp select o).Take(1).SingleOrDefault();
            //                                List<metadato> lista;
            //                                if (metadata != null)
            //                                {

            //                                    lista = new List<metadato>();

            //                                    lista.Add(new metadato() { Indice = 1, Nombre = "Nombre", Valor = metadata.COL4 });
            //                                    lista.Add(new metadato() { Indice = 2, Nombre = "Apellido Paterno", Valor = metadata.COL2 });
            //                                    lista.Add(new metadato() { Indice = 3, Nombre = "Apellido Materno", Valor = metadata.COL3 });
            //                                    lista.Add(new metadato() { Indice = 4, Nombre = "Clave del empleado", Valor = metadata.COL5 });
            //                                    lista.Add(new metadato() { Indice = 5, Nombre = "No. Gafete", Valor = metadata.COL6 });


            //                                }
            //                                else {

            //                                    log("Metadatos nulos = " + exp, TipoMensajeSistema.m_info);
            //                                    lista = new List<metadato>();

            //                                    lista.Add(new metadato() { Indice = 1, Nombre = "Nombre", Valor = "" });
            //                                    lista.Add(new metadato() { Indice = 2, Nombre = "Apellido Paterno", Valor = "" });
            //                                    lista.Add(new metadato() { Indice = 3, Nombre = "Apellido Materno", Valor = "" });
            //                                    lista.Add(new metadato() { Indice = 3, Nombre = "Clave del empleado", Valor = exp });
            //                                    lista.Add(new metadato() { Indice = 3, Nombre = "No. Gafete", Valor = "" });

            //                                }

            //                                List<LFMetadateField> metadatosFolder = new List<LFMetadateField>();
            //                                foreach (metadato m in lista)
            //                                {
            //                                    try
            //                                    {
            //                                        log(" " + m.Nombre + " =  " + m.Valor, TipoMensajeSistema.m_info);
            //                                    }
            //                                    catch (Exception ex)
            //                                    {
            //                                        log(ex.ToString(), TipoMensajeSistema.m_error);
            //                                        throw;
            //                                    }

            //                                    metadatosFolder.Add(new LFMetadateField() { Index = m.Indice, PropName = m.Nombre.TrimStart().TrimEnd(), PropValue = m.Valor.TrimStart().TrimEnd() });
            //                                }

            //                                log("Creando documento " + folderDestino + "\\" + expediente.ciexpediente + "  intento " + (5 - maxRetrys).ToString(), TipoMensajeSistema.m_info);
            //                                evDoc = l.CreateDoc(expediente.ciexpediente, folderDestino, ConfigurationManager.AppSettings["LFVol"], ConfigurationManager.AppSettings["LFTemplate"], archivos, metadatosFolder);

            //                                if (evDoc.Resultado == ResultadoEjecucion.finalizado_error)
            //                                {
            //                                    BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
            //                                    log("No fue posible crear documento " + "Creando documento " + folderDestino + "\\" + expediente.ciexpediente + " en laserfiche:  " + evDoc.Mensaje, TipoMensajeSistema.m_error);
            //                                    maxRetrys--;
            //                                }
            //                                else
            //                                {

            //                                    if (l.DocExists(expediente.ciexpediente, folderDestino, archivos.Count))
            //                                    {
            //                                        log("Documento añadido satisfactoriamnte " + expediente.ciexpediente, TipoMensajeSistema.m_info);
            //                                        addedOK = true;


            //                                        //hproceso.addelementoProcesado(CodigoCaja, int.Parse(exp.IdCaja), metadatosDocumento[0].PropValue, int.Parse(exp.IdExpediente), doc.Nombre, imegenes.Count, true);
            //                                        break;
            //                                    }
            //                                    else
            //                                    {
            //                                        log("Error al crear expediente " + expediente.ciexpediente, TipoMensajeSistema.m_info);
            //                                        l.DeleteDoc(folderDestino.TrimEnd('\\') + "\\" + expediente.ciexpediente);
            //                                    }

            //                                }


            //                            } // While del retyr de creación de documento





            //                        }  // Pudo crearse el folder

            //                        break;

            //                    } // Si la ruta fue encontrada

            //                } //WHile busqueda en las rutas


            //                if (addedOK)
            //                {
            //                    wsa.UpdateExpedienteProceso(expediente.idexpediente, 10);
            //                }
            //                else
            //                {
            //                    if (!RutaFisicaOK)
            //                    {
            //                        wsa.UpdateExpedienteProceso(expediente.idexpediente, 1);
            //                    }
            //                    else
            //                    {
            //                        wsa.UpdateExpedienteProceso(expediente.idexpediente, 5);
            //                    }

            //                }


            //            } //While cada expediente

            //            log("FInalizando proceso expeientes ", TipoMensajeSistema.m_info);
            //            l.Logout();

            //        }
            //        else
            //        {

            //            log("Error de login " + evlf.Mensaje, TipoMensajeSistema.m_error);
            //        }

            //        expedientes = (wsa.obtieneExpedientesProceso(idLote, Count, IdEtapaProceso, IdEstado));
            //    }

            //    log("NO hay Expedientes encontrados ", TipoMensajeSistema.m_error);

            //}
            //catch (Exception ex)
            //{
            //    System.Diagnostics.Debug.Print(">>" + ex.ToString());
            //    log("Error ProcesaExpedientes:  " + ex.ToString(), TipoMensajeSistema.m_error);

            //}

            log("Fin del proceso ", TipoMensajeSistema.m_error);
        }



        private string FindPath(string basepath, string caja, string expfolder) {
            string path = "";
           

            if ((basepath.LastIndexOf("\\19") > 5)) {
                return "";
            }

           // log($"Bucando en {basepath} ", TipoMensajeSistema.m_info);

            string testpath = basepath.TrimEnd('\\') + "\\" + caja + "\\" + expfolder + "\\";

            if (Directory.Exists(testpath))
            {
                path = testpath;
       
            }
            else {

                List<string> dirs = Directory.GetDirectories(basepath).ToList();
                foreach (string d in dirs) {
                    path = FindPath(d, caja, expfolder);
                    if (path != "") {
                        break;
                    }
                }
                

            }

     
            return path;
        }

        public void ProcesaExpedientesFiscalia(int idLote, int IdEstado, string IdEtapaProceso, int Count, List<string> rutasFisicas)
        {
            string query = ConfigurationManager.AppSettings["Query"];


            try
            {
                System.Diagnostics.Debug.Print(">>" + idLote);
                BitacoraCaja = new BitacoraProcesamientoCaja();
                wsa = new wsagente.agenteSoapClient();
                log("Iniciando procesamiento ", TipoMensajeSistema.m_info);
                List<wsagente.ExpedienteProceso> expedientes = (GetExpedientesProceso(query, 10));
                estadoImportacion status = estadoImportacion.error_crear_documento;
                string rutaFisica = ""; 
                int LFID = 0;
                int pageCount = 0;
                rutasFisicas = ConfigurationManager.AppSettings["rutas"].Split('|').ToList().Where(x => x != "").ToList();
                iLaserOps l = new LaserOpsV100();
                bool una = true;

                while (una)
                {

                   
                    log("Expedientes encontrados " + expedientes.Count.ToString(), TipoMensajeSistema.m_error);


                    EventoProcesamiento evlf;

                    evlf = l.Login(new LFConnectionData()
                    {
                        Database = ConfigurationManager.AppSettings["LFDatabase"],
                        Password = ConfigurationManager.AppSettings["LFPassword"],
                        ServerName = ConfigurationManager.AppSettings["LFServerName"],
                        User = ConfigurationManager.AppSettings["LFUser"]
                    });

                    if (evlf.Resultado == ResultadoEjecucion.finalizado_ok)
                    {


                        log("Login Laserfiche OK", TipoMensajeSistema.m_error);

                        //expedientes.Insert(0, new ExpedienteProceso() { indice =0, idexpediente =0 , ciexpediente ="_Inventario", idcaja  = expedientes[0].idcaja , cicaja= expedientes[0].cicaja ,  estado =0, idmetaproduccion =0, lote = expedientes[0].lote }); 

                        foreach (wsagente.ExpedienteProceso expediente in expedientes)
                        {
                            
                            //string caja = "CAJA " + int.Parse(expediente.cicaja.ToUpper().Replace("C", "")).ToString();
                            string caja = expediente.cicaja.ToUpper();
                            string exp = expediente.ciexpediente;
                            string expfolder = expediente.indice.ToString("00000000");
                            bool addedOK = false;
                            bool RutaFisicaOK = false;
                            List<int> paginas = new List<int>();
                            rutaFisica = "";
                            List<string> archivos = new List<string>();

                            log($"Procesando expediente {expfolder} de la caja {caja}", TipoMensajeSistema.m_info);

                            log($"Buscando Ruta", TipoMensajeSistema.m_info);

                            expediente.ruta = "";
                            foreach (string ruta in rutasFisicas)
                            {
                                try
                                {
                                    string xruta = Path.Combine(ruta, expediente.lote, expediente.cicaja, expediente.indice.ToString().PadLeft(8, '0'));
                                    if (Directory.Exists(xruta))
                                    {
                                        expediente.ruta = xruta;
                                        break;
                                    }
                                    //expediente.ruta = FindPath(ruta, caja, expfolder);
                                    //if (expediente.ruta != "")
                                    //{

                                    //    break;
                                    //}

                                }
                                catch (Exception ex)
                                {

                                }
                            }

                            //if (string.IsNullOrEmpty( expediente.ruta)) {



                            //}

                            string path = expediente.ruta;
                            log($"ASIGNADO {path}", TipoMensajeSistema.m_info);
                          
                            if (path!="" && Directory.Exists(path))
                            {
                                rutaFisica = path;
                                log("Ruta encontrada:  " + path + "", TipoMensajeSistema.m_error);

                                archivos = Directory.GetFiles(path, "*.jpg").ToList();
                                FileInfo P1 = new FileInfo(archivos[0]);
                                FileInfo P2 = new FileInfo(archivos[1]);

                                if (P1.Length < 215000)
                                {
                                    archivos.RemoveAt(0);
                                    archivos.RemoveAt(0);
                                }

                                RutaFisicaOK = true;

                                string rutaFolderBase = ConfigurationManager.AppSettings["LFRutaImportacion"].TrimEnd('\\') + "\\" + expediente.lote + "\\" + caja;


                                log("Importando a " + rutaFolderBase, TipoMensajeSistema.m_error);


                                EventoProcesamiento ev = l.CreateFolder(rutaFolderBase, "", null);

                                if (ev.Resultado == ResultadoEjecucion.finalizado_error)
                                {
                                    log("No fue posible crear el folder " + rutaFolderBase + " en laserfiche:  " + ev.Mensaje, TipoMensajeSistema.m_error);
                                    BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
                                }
                                else
                                {


                                    int maxRetrys = int.Parse(ConfigurationManager.AppSettings["retry_limit"]);

                                    log("Páginas a añadir al documento = " + archivos.Count().ToString(), TipoMensajeSistema.m_info);


                                    while (maxRetrys > 1)
                                    {
                                        string folderDestino = rutaFolderBase;
                                        EventoProcesamiento evDoc;


                                        List<LFMetadateField> metadatosFolder = new List<LFMetadateField>();
                                        metadatosFolder.Add(new LFMetadateField()
                                        {
                                            Index = 1,
                                            PropName = "Averiguacion Previa",
                                            PropValue = expediente.ciexpediente
                                        });

                                        metadatosFolder.Add(new LFMetadateField()
                                        {
                                            Index = 2,
                                            PropName = "Numero de Caja",
                                            PropValue = expediente.cicaja 
                                        });


                                        metadatosFolder.Add(new LFMetadateField()
                                        {
                                            Index = 3,
                                            PropName = "No de Consecutivo en Caja Pika",
                                            PropValue =   expediente.indice.ToString ()  
                                        });

                                        string Volumen = "ETAPA3" + expediente.etapa.Split(' ')[1].PadLeft(3,'0');
                                        

                                        evDoc = new EventoProcesamiento();
                                        
                                        string tempDoc = expediente.ciexpediente + "_" + expediente.idexpediente.ToString();

                                        log("Creando documento " + folderDestino + "\\" + tempDoc + "  intento " + (5 - maxRetrys).ToString(), TipoMensajeSistema.m_info);
                                        LFID = l.DocExistsId(tempDoc, folderDestino, archivos.Count);
                                        if (LFID == 0)
                                        {
                                            evDoc = l.CreateDoc(tempDoc, folderDestino, Volumen, "Acuerdo 6", archivos, metadatosFolder);
                                        }

                                        if (evDoc.Resultado == ResultadoEjecucion.finalizado_error)
                                        {
                                            BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
                                            log("No fue posible crear documento " + "Creando documento " + folderDestino + "\\" + tempDoc + " en laserfiche:  " + evDoc.Mensaje, TipoMensajeSistema.m_error);
                                            maxRetrys--;
                                        }
                                        else
                                        {
                                            LFID = l.DocExistsId(tempDoc, folderDestino, archivos.Count);
                                            pageCount = l.DocPagesId(tempDoc, folderDestino, archivos.Count);

                                            log($"{tempDoc} = {LFID}:{pageCount} == { archivos.Count } ", TipoMensajeSistema.m_info);

                                            if (LFID != 0)
                                            {
                                                if (archivos.Count == pageCount)
                                                {
                                                    log("Documento añadido satisfactoriamnte " + tempDoc, TipoMensajeSistema.m_info);
                                                    addedOK = true;
                                                    status = estadoImportacion.sin_error;

                                                    //hproceso.addelementoProcesado(CodigoCaja, int.Parse(exp.IdCaja), metadatosDocumento[0].PropValue, int.Parse(exp.IdExpediente), doc.Nombre, imegenes.Count, true);
                                                    break;
                                                }
                                                else
                                                {
                                                    status = estadoImportacion.error_imagenes_corrompidas;
                                                    maxRetrys--;
                                                    l.DeleteDoc(folderDestino.TrimEnd('\\') + "\\" + tempDoc);
                                                }


                                            }
                                            else
                                            {
                                                log("Error al crear expediente " + tempDoc, TipoMensajeSistema.m_info);
                                                maxRetrys--;
                                                status = estadoImportacion.error_desconodido;
                                            }

                                        }


                                    } // While del retyr de creación de documento


                                }  // Pudo crearse el folder


                            } // Si la ruta fue encontrada
                            else
                            {
                                status = estadoImportacion.sin_ruta;
                            }



                            if (status == estadoImportacion.sin_ruta){
                                log($"Ruta no encoentrada", TipoMensajeSistema.m_error);
                            }

                            bool updated = false;
                            while (!updated) {
                                try
                                {
                                    wsa.UpdateExpedienteProcesoRutaID(expediente.idexpediente, (int)status, rutaFisica, LFID, archivos.Count);
                                    updated = true;
                                }
                                catch (Exception ex)
                                {
                                    log("Error de comunicaciones para actualizar ..." + ex.ToString(), TipoMensajeSistema.m_info);
                                    System.Threading.Thread.Sleep(30000);

                                }
                            }
                            
                          

                        } //While cada expediente

                        log("FInalizando proceso expeientes ", TipoMensajeSistema.m_info);
                        l.Logout();

                    }
                    else
                    {
                        status = estadoImportacion.sin_acceso_repositorio;
                        log("Error de login " + evlf.Mensaje, TipoMensajeSistema.m_error);
                    }

                    expedientes = (GetExpedientesProceso(query, 10));

                    while(expedientes.Count == 0) {
                        log("Esperando ...", TipoMensajeSistema.m_info);
                        System.Threading.Thread.Sleep(30000);
                        expedientes = (GetExpedientesProceso(query, 10));
                    }
                }

                log("NO hay Expedientes encontrados ", TipoMensajeSistema.m_error);

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.Print(">>" + ex.ToString());
                log("Error ProcesaExpedientes:  " + ex.ToString(), TipoMensajeSistema.m_error);

            }

            log("Fin del proceso ", TipoMensajeSistema.m_error);
        }

        public enum estadoImportacion {
            sin_error=10, sin_ruta=1, sin_archivos=2, sin_acceso_repositorio=3, error_crear_documento=5, error_imagenes_corrompidas=6, error_desconodido=20
        }


        public void ProcesarExpediente(int idcaja, int indiceExpediente, string Nlote, int idMetaProduccion, int idExpediente)
        {
            try
            {
                wsa = new wsagente.agenteSoapClient();
                setup();


                BitacoraCaja = null;

                log("Iniciando carga de expediente " + indiceExpediente.ToString(), TipoMensajeSistema.m_info);

                string CodigoCaja = "";
                UnidadTrabajoProcesamiento siguienteCaja = new UnidadTrabajoProcesamiento();
                siguienteCaja.IdObjetoAsociado = idcaja;
                siguienteCaja.NombreLote = Nlote;
                siguienteCaja.IdMetaProduccion = idMetaProduccion;

                log("Finalizando búsqueda de trabajo", TipoMensajeSistema.m_info);

                if (siguienteCaja.IdObjetoAsociado != 0)
                {
                    log("Caja encontrada " + siguienteCaja.IdObjetoAsociado.ToString() + "", TipoMensajeSistema.m_info);

                    string nombreLote = siguienteCaja.NombreLote.Replace("- Recursos Humanos SEG", "").Replace("0000000", "").TrimStart().TrimEnd();
                    BitacoraCaja = new BitacoraProcesamientoCaja();

                    log("Caja encontrada " + siguienteCaja.IdObjetoAsociado.ToString() + ", obteniendo contenido", TipoMensajeSistema.m_info);

                    List<wsagente.VistaResumenLote> resumen = wsa.ObtieneExpedientesCaja(siguienteCaja.IdObjetoAsociado);
                    BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.sin_error;
                    BitacoraCaja.ExpedientesEsperados = resumen.Count;

                    log(resumen.Count().ToString() + " expedientes disponibles", TipoMensajeSistema.m_info);

                    for (int i = 0; i < resumen.Count; i++) {
                        log(resumen[i].IdCaja + "\t" + resumen[i].IdExpediente + "t" + resumen[i].CECaja + "\t" + resumen[i].CEExpediente , TipoMensajeSistema.m_info);
                    }
                    
                    if (ConfigurationManager.AppSettings["DebugService"] != "1")
                    {
                        for (int i = 0; i < resumen.Count; i++)
                        {
                            ExpedienteDigitalizado expediente = new ExpedienteDigitalizado();
                            expediente.EstadoExpediente = ExpedienteDigitalizado.Estado.sin_error;
                            expediente.Indice = resumen[i].IndiceExpediente;
                            CodigoCaja = resumen[i].CICaja;
                            log("Procesando expediente " + resumen[i].IndiceExpediente.ToString(), TipoMensajeSistema.m_info);
                            string Ruta = obtieneRutaExpediente(resumen[i].CICaja, resumen[i].IndiceExpediente.ToString());
                            expediente.Ruta = Ruta;


                            if (Ruta != "")
                            {
                                log("Ruta del expediente " + Ruta, TipoMensajeSistema.m_info);

                                expediente.Documentos = ProcesaFileSystemExpeddiente(Ruta);

                                //hay un valor fijo para los documentos del expediente
                                if (this.FoldersPorExpediente != 0)
                                {
                                    if (expediente.Documentos.Count != FoldersPorExpediente)
                                    {
                                        expediente.EstadoExpediente = ExpedienteDigitalizado.Estado.conteo_folders_erroneo;
                                        BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.conteo_folders_erroneo;
                                        log("Conteo erroneo de folders para lote = " + resumen[i].IndiceExpediente.ToString(), TipoMensajeSistema.m_error);
                                    }
                                }
                                else
                                {
                                    log("No hay folders para el expediente en " + Ruta, TipoMensajeSistema.m_info);

                                }


                                foreach (DocumentoDigitalizado doc in expediente.Documentos)
                                {
                                    if (doc.EstadoDocumento != DocumentoDigitalizado.Estado.sin_error)
                                    {
                                        log("El documento " + doc.NOmbre + " del expediente " + resumen[i].IndiceExpediente.ToString() + " tiene errores", TipoMensajeSistema.m_error);
                                        BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.conteo_folders_erroneo;
                                    }
                                    else
                                    {

                                        //log("Sin errores " + doc.NOmbre, TipoMensajeSistema.m_info);
                                    }
                                }


                                if (this.CopiarArchivosAlmacen)
                                {
                                    log("Copiando a respaldo el expediente " + resumen[i].IndiceExpediente.ToString(), TipoMensajeSistema.m_info);
                                    copiaARutasDestino(Ruta);
                                }

                            }
                            else
                            {
                                BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.no_encontrado;
                                expediente.EstadoExpediente = ExpedienteDigitalizado.Estado.no_encontrado;
                                log("Expediente no encontrado " + resumen[i].IndiceExpediente.ToString(), TipoMensajeSistema.m_error);
                            }


                            BitacoraCaja.Expedientes.Add(expediente);

                        }


                        if (BitacoraCaja.ExpedientesEsperados != BitacoraCaja.Expedientes.Count)
                        {
                            BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.conteo_folders_erroneo;
                            log("El numero de expedientes " + BitacoraCaja.Expedientes.Count.ToString() + " no coincide con el esperado " + BitacoraCaja.ExpedientesEsperados.ToString(), TipoMensajeSistema.m_error);
                        }
                        else
                        {
                            log("Conteo expedientes OK", TipoMensajeSistema.m_info);
                        }

                        log("ESTADO Bitacora 0=" + BitacoraCaja.EstadoCaja.ToString(), TipoMensajeSistema.m_info);

                        if (BitacoraCaja.EstadoCaja == BitacoraProcesamientoCaja.Estado.sin_error)
                        {

                            log("Iniciando proceso LF", TipoMensajeSistema.m_info);
                            foreach (ExpedienteDigitalizado exp in BitacoraCaja.Expedientes)
                            {
                                if (exp.Indice == indiceExpediente) {

                                    if (exp.EstadoExpediente == ExpedienteDigitalizado.Estado.sin_error)
                                    {
                                        log("Metadatos para expeiente = " + exp.Indice.ToString() + "@" + exp.IdExpediente, TipoMensajeSistema.m_info);

                                        List<metadato> metadatos = wsa.ObtieneMetadatodExpediente(siguienteCaja.IdObjetoAsociado, exp.Indice);

                                        log("Metadatos = " + exp.Indice.ToString() + ":" + metadatos.Count.ToString(), TipoMensajeSistema.m_info);


                                        try
                                        {
                                            if (metadatos.Count > 0)
                                            {

                                                log("Importando a laserfiche = " + exp.Indice.ToString() + "@" + exp.IdExpediente + ":" + exp.Ruta, TipoMensajeSistema.m_info);

                                                LaserOpsV10 l = new LaserOpsV10();
                                                EventoProcesamiento evlf;

                                                evlf = l.Login(new LFConnectionData()
                                                {
                                                    Database = ConfigurationManager.AppSettings["LFDatabase"],
                                                    Password = ConfigurationManager.AppSettings["LFPassword"],
                                                    ServerName = ConfigurationManager.AppSettings["LFServerName"],
                                                    User = ConfigurationManager.AppSettings["LFUser"]
                                                });

                                                if (evlf.Resultado == ResultadoEjecucion.finalizado_ok)
                                                {

                                                    List<LFMetadateField> metadatosFolder = new List<LFMetadateField>();
                                                    foreach (metadato m in metadatos)
                                                    {
                                                        try
                                                        {
                                                            log(" " + m.Nombre + " =  " + m.Valor, TipoMensajeSistema.m_info);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            log(ex.ToString(), TipoMensajeSistema.m_error);
                                                            throw;
                                                        }

                                                        metadatosFolder.Add(new LFMetadateField() { Index = m.Indice, PropName = m.Nombre.TrimStart().TrimEnd(), PropValue = m.Valor.TrimStart().TrimEnd() });
                                                    }


                                                    string rutaFolderBase = ConfigurationManager.AppSettings["LFRutaImportacion"].TrimEnd('\\') + "\\" + nombreLote + "\\" + CodigoCaja + "\\" + metadatos.Find(x => x.Indice == 1).Valor;
                                                    EventoProcesamiento ev = l.CreateFolder(rutaFolderBase, ConfigurationManager.AppSettings["LFFolderTemplate"], metadatosFolder);
                                                    EventoProcesamiento evDoc;
                                                    if (ev.Resultado == ResultadoEjecucion.finalizado_error)
                                                    {
                                                        log("No fue posible crear el folder " + rutaFolderBase + " en laserfiche:  " + ev.Mensaje, TipoMensajeSistema.m_error);
                                                        BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
                                                    }

                                                    log("Documentos a añadir = " + documentosLote.Count().ToString(), TipoMensajeSistema.m_info);

                                                    foreach (DTODocumentoTipoLote doc in documentosLote.Where(x=>x.IdTipoLote == ConfigurationManager.AppSettings["IdTipoLote"]).OrderBy(x=>x.Nombre).ToList())
                                                    {
                                                        string folderDestino = rutaFolderBase + "\\" + doc.Nombre;


                                                        log("Añadiendo documento = " + doc.Nombre + " en " + folderDestino, TipoMensajeSistema.m_info);

                                                        ev = l.CreateFolder(folderDestino, "", new List<LFMetadateField>());
                                                        if (ev.Resultado == ResultadoEjecucion.finalizado_error)
                                                        {
                                                            log("No fue posible crear el folder " + folderDestino + " en laserfiche:  " + ev.Mensaje, TipoMensajeSistema.m_error);
                                                            BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
                                                        }

                                                        foreach (DocumentoDigitalizado d in exp.Documentos)
                                                        {
                                                            if (doc.Indice == d.Indice)
                                                            {
                                                                List<LFMetadateField> metadatosDocumento = new List<LFMetadateField>();
                                                                List<string> imegenes = new List<string>();
                                                                int indice = 1;
                                                                metadatosDocumento.Add(new LFMetadateField() { Index = 1, PropName = "R.F.C", PropValue = metadatos.Find(x => x.Indice == 1).Valor });
                                                                metadatosDocumento.Add(new LFMetadateField() { Index = 2, PropName = "Tipo de Documento", PropValue = doc.Nombre.Substring(4, doc.Nombre.Length - 4).Replace("ó", "o").Replace("é", "e") });

                                                                if (PaginaMinimasdocumento > 0)
                                                                {
                                                                    indice = 1;
                                                                    foreach (FileInfo fi in d.Paginas)
                                                                    {
                                                                        if (indice > PaginaMinimasdocumento)
                                                                        {
                                                                            imegenes.Add(fi.FullName);
                                                                        }
                                                                        indice++;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    foreach (FileInfo fi in d.Paginas)
                                                                    {
                                                                        imegenes.Add(fi.FullName);
                                                                    }
                                                                }



                                                                if (imegenes.Count > 0)
                                                                {

                                                                    if (!l.DocExists("001", folderDestino, imegenes.Count))
                                                                    {
                                                                        int maxRetrys = 5;

                                                                        while (maxRetrys > 1)
                                                                        {
                                                                            log("Creando documento " + folderDestino + "\\00000001 intento " + (5 - maxRetrys).ToString(), TipoMensajeSistema.m_info);
                                                                            evDoc = l.CreateDoc("001", folderDestino, ConfigurationManager.AppSettings["LFVol"], ConfigurationManager.AppSettings["LFTemplate"], imegenes, metadatosDocumento);
                                                                            if (evDoc.Resultado == ResultadoEjecucion.finalizado_error)
                                                                            {
                                                                                BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
                                                                                log("No fue posible crear documento " + "Creando documento " + folderDestino + "\\001" + " en laserfiche:  " + evDoc.Mensaje, TipoMensajeSistema.m_error);
                                                                                maxRetrys--;
                                                                            }
                                                                            else
                                                                            {
                                                                                break;
                                                                            }

                                                                        }
                                                                    }
                                                                    else
                                                                    {

                                                                        log("Documento existente = " + doc.Nombre + " en " + folderDestino, TipoMensajeSistema.m_info);

                                                                    }


                                                                }

                                                            }

                                                        }



                                                    }


                                                    l.Logout();

                                                    wsa.ActualizarMetrica(siguienteCaja.IdMetaProduccion, (int)TipoObjetoEtapa.expediente, idExpediente, 1);

                                                }
                                                else
                                                {

                                                    log("No fue posible ingresar a laserfiche " + evlf.Mensaje, TipoMensajeSistema.m_error);
                                                }

                                            }
                                            else
                                            {
                                                BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.sin_metadatos;
                                                log("No se encontraron metadatos para la caja " + siguienteCaja.ToString() + " consecutivo expediente " + exp.Indice.ToString(), TipoMensajeSistema.m_error);
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.generico;
                                            log("Error  " + ex.ToString(), TipoMensajeSistema.m_error);
                                        }

                                    } // Expeiente con idnice
                                    break;
                                }

                            } //Froa echa
                        }

                    }




                    log("Finalizando proceso expediente...", TipoMensajeSistema.m_info);


                }
                else
                {
                    log("NO hay cajas disponibles" + siguienteCaja.Mensaje + ", iniciando temporizador...", TipoMensajeSistema.m_info);

                }

            }
            catch (Exception ex)
            {

                log("Error de procesamiento: " + ex.ToString(), TipoMensajeSistema.m_error);
                //poller.Enabled = true;
            }
        }

        private void Poller_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            poller.Enabled = false;
            ProcesaCaja();
        }

        System.Timers.Timer poller;
        private HistorialProceso hproceso;
        public void start(string appPath, string runType)
        {



            hproceso = new HistorialProceso(appPath);

            if (runType == "SEG") {
                wsa = new wsagente.agenteSoapClient();
                setup();

                poller.Enabled = true;
                ProcesaCaja();
            }

            if (runType == "UNAM") {
                List<string> idslote = ConfigurationManager.AppSettings["IdLote"].Split('|').ToList().Where(x => x != "").ToList();
                foreach (string id in idslote) {
                    ProcesaExpedientes(int.Parse(id) , 0, "", 10, new List<string>());
                }
                
            }

            if (runType == "RHFGJ")
            {
                List<string> idslote = ConfigurationManager.AppSettings["IdLote"].Split('|').ToList().Where(x => x != "").ToList();
                System.Diagnostics.Debug.Print(">>" + idslote[0]);
                foreach (string id in idslote)
                {
                    System.Diagnostics.Debug.Print(">>" + id);
                    ProcesaExpedientesRHFGJ(int.Parse(id), 0, "", 100, new List<string>());
                }

            }


            if (runType == "FISCALIA")
            {
                List<string> idslote = ConfigurationManager.AppSettings["IdLote"].Split('|').ToList().Where(x => x != "").ToList();
                System.Diagnostics.Debug.Print(">>" + idslote[0]);

                //System.Diagnostics.Debug.Print(">>" + id);
                ProcesaExpedientesFiscalia(0, 0, "", 5, new List<string>()  );

            }


        }


        private string idAgente = System.Environment.MachineName;

        private int currCaja = 0; 


        private void ProcesaCaja()
        {
            try
            {
                BitacoraCaja = null;

                log("Iniciando búsqueda de trabajo", TipoMensajeSistema.m_info);

                string CodigoCaja = "";
                UnidadTrabajoProcesamiento siguienteCaja = wsa.ObtieneCajaSiguienteParaAgente(idAgente);

                log("Finalizando búsqueda de trabajo", TipoMensajeSistema.m_info);

                if (siguienteCaja.IdObjetoAsociado != 0)
                {

                    log("------------------------------------------------------------------------------", TipoMensajeSistema.m_info);

                    log("Caja encontrada " + siguienteCaja.IdObjetoAsociado.ToString() + "", TipoMensajeSistema.m_info);

                    currCaja = siguienteCaja.IdObjetoAsociado;

                    string nombreLote = siguienteCaja.NombreLote.Replace("- Recursos Humanos SEG", "").Replace("0000000", "").TrimStart().TrimEnd();
                    BitacoraCaja = new BitacoraProcesamientoCaja();

                    log("Caja encontrada " + siguienteCaja.IdObjetoAsociado.ToString() + ", obteniendo contenido", TipoMensajeSistema.m_info);

                    List<wsagente.VistaResumenLote> resumen = wsa.ObtieneExpedientesCaja(siguienteCaja.IdObjetoAsociado);
                    BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.sin_error;
                    BitacoraCaja.ExpedientesEsperados = resumen.Count;

                    log(resumen.Count().ToString() + " expedientes para procesar", TipoMensajeSistema.m_info);

      
                    for (int i = 0; i < resumen.Count; i++)
                    {
                        log(resumen[i].IdCaja + "\t" + resumen[i].IdExpediente + "t" + resumen[i].CECaja + "\t" + resumen[i].CEExpediente, TipoMensajeSistema.m_info);
                    }

                    log("------------------------------------------------------------------------------", TipoMensajeSistema.m_info);

                    for (int i = 0; i < resumen.Count; i++)
                    {

                        ExpedienteDigitalizado expediente = new ExpedienteDigitalizado();
                        expediente.EstadoExpediente = ExpedienteDigitalizado.Estado.sin_error;
                        expediente.Indice = resumen[i].IndiceExpediente;
                        expediente.IdExpediente = resumen[i].IdExpediente.ToString();
                        expediente.IdCaja = resumen[i].IdCaja.ToString();
                        CodigoCaja = resumen[i].CICaja;
                        log("Procesando expediente " + resumen[i].IndiceExpediente.ToString(), TipoMensajeSistema.m_info);
                        string Ruta = obtieneRutaExpediente(resumen[i].CICaja, resumen[i].IndiceExpediente.ToString());
                        expediente.Ruta = Ruta;


                        if (Ruta != "")
                        {
                            log("Ruta del expediente " + Ruta, TipoMensajeSistema.m_info);

                            expediente.Documentos = ProcesaFileSystemExpeddiente(Ruta);

                            //hay un valor fijo para los documentos del expediente
                            if (this.FoldersPorExpediente != 0)
                            {
                                if (expediente.Documentos.Count != FoldersPorExpediente)
                                {
                                    expediente.EstadoExpediente = ExpedienteDigitalizado.Estado.conteo_folders_erroneo;
                                    BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.conteo_folders_erroneo;
                                    log("Conteo erroneo de folders para lote = " + resumen[i].IndiceExpediente.ToString(), TipoMensajeSistema.m_error);
                                }
                            }
                            else
                            {
                                log("No hay folders para el expediente en " + Ruta, TipoMensajeSistema.m_info);

                            }


                            foreach (DocumentoDigitalizado doc in expediente.Documentos)
                            {
                                if (doc.EstadoDocumento != DocumentoDigitalizado.Estado.sin_error)
                                {
                                    log("El documento " + doc.NOmbre + " del expediente " + resumen[i].IndiceExpediente.ToString() + " tiene errores", TipoMensajeSistema.m_error);
                                    BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.conteo_folders_erroneo;
                                }
                                else
                                {

                                    log("Sin errores " + doc.NOmbre, TipoMensajeSistema.m_info);
                                }
                            }


                            if (this.CopiarArchivosAlmacen)
                            {
                                log("Copiando a respaldo el expediente " + resumen[i].IndiceExpediente.ToString(), TipoMensajeSistema.m_info);
                                copiaARutasDestino(Ruta);
                            }

                        }
                        else
                        {
                            BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.no_encontrado;
                            expediente.EstadoExpediente = ExpedienteDigitalizado.Estado.no_encontrado;
                            log("Expediente no encontrado " + resumen[i].IndiceExpediente.ToString(), TipoMensajeSistema.m_error);
                        }


                        BitacoraCaja.Expedientes.Add(expediente);

                    }


                    if (BitacoraCaja.ExpedientesEsperados != BitacoraCaja.Expedientes.Count)
                    {
                        BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.conteo_folders_erroneo;
                        log("El numero de expedientes " + BitacoraCaja.Expedientes.Count.ToString() + " no coincide con el esperado " + BitacoraCaja.ExpedientesEsperados.ToString(), TipoMensajeSistema.m_error);
                    }
                    else
                    {
                        log("Conteo expedientes OK", TipoMensajeSistema.m_info);
                    }

                    log("ESTADO Bitacora 0=" + BitacoraCaja.EstadoCaja.ToString(), TipoMensajeSistema.m_info);

                    log("Iniciando proceso LF", TipoMensajeSistema.m_info);

                    foreach (ExpedienteDigitalizado exp in BitacoraCaja.Expedientes)
                    {
                        
                        List<ElementoProcesado> eps = this.hproceso.ElementosProcesados.Where(x => x.IdExpediente == int.Parse(exp.IdExpediente) && x.IdCaja == int.Parse(exp.IdCaja)).ToList();

                        log("Conteo cahcé expediente " + eps.Count.ToString() , TipoMensajeSistema.m_info);

                        if (eps.Count != 21)
                        {
                            log("Documentos faltantes " + eps.Count.ToString(), TipoMensajeSistema.m_info);

                            if (exp.EstadoExpediente == ExpedienteDigitalizado.Estado.sin_error)
                            {
                                log("Metadatos para expediente = " + exp.Indice.ToString() + "@" + exp.IdExpediente, TipoMensajeSistema.m_info);

                                List<metadato> metadatos = wsa.ObtieneMetadatodExpediente(siguienteCaja.IdObjetoAsociado, exp.Indice);

                                log("Metadatos = " + exp.Indice.ToString() + ":" + metadatos.Count.ToString(), TipoMensajeSistema.m_info);
                                try
                                {
                                    if (metadatos.Count > 0)
                                    {

                                        log("Importando a laserfiche = " + exp.Indice.ToString() + "@" + exp.IdExpediente + ":" + exp.Ruta, TipoMensajeSistema.m_info);

                                        LaserOpsV10 l = new LaserOpsV10();
                                        EventoProcesamiento evlf;

                                        evlf = l.Login(new LFConnectionData()
                                        {
                                            Database = ConfigurationManager.AppSettings["LFDatabase"],
                                            Password = ConfigurationManager.AppSettings["LFPassword"],
                                            ServerName = ConfigurationManager.AppSettings["LFServerName"],
                                            User = ConfigurationManager.AppSettings["LFUser"]
                                        });

                                        if (evlf.Resultado == ResultadoEjecucion.finalizado_ok)
                                        {

                                            List<LFMetadateField> metadatosFolder = new List<LFMetadateField>();
                                            foreach (metadato m in metadatos)
                                            {
                                                try
                                                {
                                                    log(" " + m.Nombre + " =  " + m.Valor, TipoMensajeSistema.m_info);
                                                }
                                                catch (Exception ex)
                                                {
                                                    log(ex.ToString(), TipoMensajeSistema.m_error);
                                                    throw;
                                                }

                                                metadatosFolder.Add(new LFMetadateField() { Index = m.Indice, PropName = m.Nombre.TrimStart().TrimEnd(), PropValue = m.Valor.TrimStart().TrimEnd() });
                                            }


                                            string rutaFolderBase = ConfigurationManager.AppSettings["LFRutaImportacion"].TrimEnd('\\') + "\\" + nombreLote + "\\" + CodigoCaja + "\\" + metadatos.Find(x => x.Indice == 1).Valor;
                                            EventoProcesamiento ev = l.CreateFolder(rutaFolderBase, ConfigurationManager.AppSettings["LFFolderTemplate"], metadatosFolder);
                                            EventoProcesamiento evDoc;
                                            if (ev.Resultado == ResultadoEjecucion.finalizado_error)
                                            {
                                                log("No fue posible crear el folder " + rutaFolderBase + " en laserfiche:  " + ev.Mensaje, TipoMensajeSistema.m_error);
                                                BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
                                            }

                                            log("Documentos a añadir = " + documentosLote.Count().ToString(), TipoMensajeSistema.m_info);

                                            foreach (DTODocumentoTipoLote doc in documentosLote.Where(x => x.IdTipoLote == ConfigurationManager.AppSettings["IdTipoLote"]).OrderBy(x => x.Nombre).ToList())
                                            {

                                                if (eps.Where(x => x.Documento.ToUpper() == doc.Nombre.ToUpper()).Count() == 0)
                                                {
                                                    string folderDestino = rutaFolderBase + "\\" + doc.Nombre;


                                                    log("Añadiendo documento = " + doc.Nombre + " en " + folderDestino, TipoMensajeSistema.m_info);

                                                    ev = l.CreateFolder(folderDestino, "", new List<LFMetadateField>());
                                                    if (ev.Resultado == ResultadoEjecucion.finalizado_error)
                                                    {
                                                        log("No fue posible crear el folder " + folderDestino + " en laserfiche:  " + ev.Mensaje, TipoMensajeSistema.m_error);
                                                        BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
                                                    }

                                                    if (ev.Resultado == ResultadoEjecucion.finalizado_ok)
                                                    {

                                                        log("Folder válido", TipoMensajeSistema.m_info);

                                                        foreach (DocumentoDigitalizado d in exp.Documentos)
                                                        {
                                                            if (doc.Indice == d.Indice)
                                                            {

                                                                log("Documento indice encontrado", TipoMensajeSistema.m_info);

                                                                List<LFMetadateField> metadatosDocumento = new List<LFMetadateField>();
                                                                List<string> imegenes = new List<string>();
                                                                int indice = 1;
                                                                metadatosDocumento.Add(new LFMetadateField() { Index = 1, PropName = "R.F.C", PropValue = metadatos.Find(x => x.Indice == 1).Valor });
                                                                metadatosDocumento.Add(new LFMetadateField() { Index = 2, PropName = "Tipo de Documento", PropValue = doc.Nombre.Substring(4, doc.Nombre.Length - 4).Replace("ó", "o").Replace("é", "e") });

                                                                log("Contando páginas", TipoMensajeSistema.m_info);

                                                                if (PaginaMinimasdocumento > 0)
                                                                {
                                                                    indice = 1;
                                                                    foreach (FileInfo fi in d.Paginas)
                                                                    {
                                                                        if (indice > PaginaMinimasdocumento)
                                                                        {
                                                                            imegenes.Add(fi.FullName);
                                                                        }
                                                                        indice++;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    foreach (FileInfo fi in d.Paginas)
                                                                    {
                                                                        imegenes.Add(fi.FullName);
                                                                    }
                                                                }

                                                                log("Conteo final " + imegenes.Count.ToString(), TipoMensajeSistema.m_info);

                                                                if (imegenes.Count > 0)
                                                                {

                                                                    if (!l.DocExists("001", folderDestino, imegenes.Count))
                                                                    {
                                                                        int maxRetrys = 5;

                                                                        while (maxRetrys > 1)
                                                                        {
                                                                            log("Creando documento " + folderDestino + "\\00000001 intento " + (5 - maxRetrys).ToString(), TipoMensajeSistema.m_info);
                                                                            evDoc = l.CreateDoc("001", folderDestino, ConfigurationManager.AppSettings["LFVol"], ConfigurationManager.AppSettings["LFTemplate"], imegenes, metadatosDocumento);
                                                                            if (evDoc.Resultado == ResultadoEjecucion.finalizado_error)
                                                                            {
                                                                                BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.impotacion_lf;
                                                                                log("No fue posible crear documento " + "Creando documento " + folderDestino + "\\001" + " en laserfiche:  " + evDoc.Mensaje, TipoMensajeSistema.m_error);
                                                                                maxRetrys--;
                                                                            }
                                                                            else
                                                                            {
                                                                                if (l.DocExists("001", folderDestino, imegenes.Count))
                                                                                {
                                                                                    hproceso.addelementoProcesado(CodigoCaja, int.Parse(exp.IdCaja), metadatosDocumento[0].PropValue, int.Parse(exp.IdExpediente), doc.Nombre, imegenes.Count, true);
                                                                                    break;
                                                                                }
                                                                            }

                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        hproceso.addelementoProcesado(CodigoCaja, int.Parse(exp.IdCaja), metadatosDocumento[0].PropValue, int.Parse(exp.IdExpediente), doc.Nombre, imegenes.Count, true);
                                                                        log("Documento existente = " + doc.Nombre + " en " + folderDestino, TipoMensajeSistema.m_info);

                                                                    }


                                                                }
                                                                else {

                                                                    log("Documento sin páginas", TipoMensajeSistema.m_info);
                                                                    hproceso.addelementoProcesado(CodigoCaja, int.Parse(exp.IdCaja), metadatosDocumento[0].PropValue, int.Parse(exp.IdExpediente), doc.Nombre, imegenes.Count, true);

                                                                }

                                                            }

                                                        }

                                                    }
                                                }
                                                else
                                                {

                                                    log("Docuento completo en caché...", TipoMensajeSistema.m_info);

                                                }


                                            }

                                            l.Logout();

                                            wsa.ActualizarMetrica(siguienteCaja.IdMetaProduccion, (int)TipoObjetoEtapa.expediente, int.Parse(exp.IdExpediente), 1);

                                        }
                                        else
                                        {

                                            log("No fue posible ingresar a laserfiche " + evlf.Mensaje, TipoMensajeSistema.m_error);
                                        }

                                    }
                                    else
                                    {
                                        BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.sin_metadatos;
                                        log("No se encontraron metadatos para la caja " + siguienteCaja.ToString() + " consecutivo expediente " + exp.Indice.ToString(), TipoMensajeSistema.m_error);
                                    }

                                }
                                catch (Exception ex)
                                {
                                    BitacoraCaja.EstadoCaja = BitacoraProcesamientoCaja.Estado.generico;
                                    log("Error  " + ex.ToString(), TipoMensajeSistema.m_error);
                                }

                            }

                        }
                        else
                        {
                            log("Expediente completo en caché...", TipoMensajeSistema.m_info);
                        }

                    }



                    wsa.FinalizarCajaAgente(siguienteCaja.IdObjetoAsociado, idAgente, (short)BitacoraCaja.EstadoCaja, siguienteCaja.IdEtapaProceso, BitacoraCaja.Bitacora.ToString());
                    BitacoraCaja = null;

                    log("Iniciando temporizador...", TipoMensajeSistema.m_info);
                    poller.Enabled = true;

                }
                else
                {
                    log("NO hay cajas disponibles" + siguienteCaja.Mensaje + ", iniciando temporizador...", TipoMensajeSistema.m_info);
                    poller.Enabled = true;
                }

            }
            catch (Exception ex)
            {
                log("Error de procesamiento: " + ex.ToString(), TipoMensajeSistema.m_error);
                log("Iniciando temporizador...", TipoMensajeSistema.m_info);
                poller.Enabled = true;
            }


        }


        public List<DocumentoDigitalizado> ProcesaFileSystemExpeddiente(string ruta)
        {
            List<DocumentoDigitalizado> documentos = new List<DocumentoDigitalizado>();
            int indice = 1;
            bool conError = false;
            log("Analizando expediente", TipoMensajeSistema.m_info);

            foreach (RutaRedLocal r in rutasDigitalizado)
            {
                // log("Ruta de red asignada = " + r.Ruta); 

                log(ruta.ToUpper() + "=" + r.Ruta.ToUpper(), TipoMensajeSistema.m_info);

                if (ruta.ToUpper().StartsWith(r.Ruta.ToUpper()))
                {

                    log("Ruta encontrada " + ruta.ToUpper(), TipoMensajeSistema.m_info);

                    IntPtr token = IntPtr.Zero;
                    LogonUser(r.Usuario, r.Dominio, r.Contrasena, 9, 0, ref token);

                    using (WindowsImpersonationContext person = new WindowsIdentity(token).Impersonate())
                    {
                        try
                        {
                            foreach (string directorio in Directory.GetDirectories(ruta).ToList())
                            {

                                //log("Analizando directorio " + directorio, TipoMensajeSistema.m_info);

                                DocumentoDigitalizado d = new DocumentoDigitalizado();
                                DirectoryInfo di = new DirectoryInfo(directorio);

                                try
                                {
                                    d.EstadoDocumento = DocumentoDigitalizado.Estado.sin_error;
                                    d.Ruta = directorio;
                                    d.NOmbre = di.Name;
                                    d.Indice = int.Parse(di.Name);
                                    foreach (string archivo in Directory.GetFiles(directorio, "*." + ExtensionDocumento))
                                    {
                                        FileInfo fi = new FileInfo(archivo);
                                        d.Paginas.Add(fi);
                                        fi = null;
                                    }
                                    di = null;


                                    log("Ruta analizada  " + d.Indice + ":" +  d.Ruta + "@" + d.Paginas.Count(), TipoMensajeSistema.m_info);
                                    if (d.Paginas.Count < PaginaMinimasdocumento)
                                    {
                                        d.EstadoDocumento = DocumentoDigitalizado.Estado.sin_contenido;
                                    }

                                    

                                    documentos.Add(d);
                                    d = null;
                                }
                                catch (Exception ex)
                                {
                                    conError = true;
                                    log("Error deformato en la carpeta " + di.FullName, TipoMensajeSistema.m_info);
                                    documentos = new List<DocumentoDigitalizado>();
                                }


                            }

                        }
                        catch (IOException e)
                        {
                            conError = true;
                            log("Error al analizar ruta  " + ruta + e.Message, TipoMensajeSistema.m_info);
                            System.Diagnostics.Debug.Print(e.ToString());
                        }
                        finally
                        {
                            person.Undo();
                            CloseHandle(token);
                        }
                    }

                    break;
                }




            }
            if (conError)
            {
                documentos = new List<DocumentoDigitalizado>();
            }
            return documentos;
        }

        private int CuentaFolders(string path)
        {
            int conteo = 0;


            return conteo;
        }


        private void log(string info, TipoMensajeSistema tipo)
        {
            string line = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "\t" + info + "\t" + ((short)tipo).ToString();
            if (BitacoraCaja != null)
            {
                BitacoraCaja.Bitacora.Append(line + "\r\n");
            }
            ControlUtil.log.FileLog.Log(line);
        }


        private void copiaARutasDestino(string path)
        {

            foreach (RutaRedLocal r in rutasCopiaDigitalizado)
            {

                IntPtr token = IntPtr.Zero;
                LogonUser(r.Usuario, r.Dominio, r.Contrasena, 9, 0, ref token);
                using (WindowsImpersonationContext person = new WindowsIdentity(token).Impersonate())
                {
                    try
                    {
                        FileSystem.copiaRuta(path, r.Ruta);
                    }
                    catch (IOException e)
                    {
                        System.Diagnostics.Debug.Print(e.ToString());
                    }
                    finally
                    {
                        person.Undo();
                        CloseHandle(token);
                    }


                }
            }

        }

        private string obtieneRutaExpediente(string caja, string expediente)
        {


            string path = "";

            foreach (RutaRedLocal r in rutasDigitalizado)
            {

                //log("Buscando en ruta: " + r.Ruta);

                IntPtr token = IntPtr.Zero;
                LogonUser(r.Usuario, r.Dominio, r.Contrasena,
                    9, 0, ref token);
                using (WindowsImpersonationContext person = new WindowsIdentity(token).Impersonate())
                {
                    try
                    {
                        foreach (string directorio in Directory.GetDirectories(r.Ruta).ToList())
                        {

                            //log("Explorando: " + directorio);

                            DirectoryInfo dp = new DirectoryInfo(directorio);
                            //log("Caja:\t" + dp.Name.ToUpper() + " = " + (PrefijoCaja + caja + SufijoCaja).ToUpper());

                            if (dp.Name.ToUpper() == (PrefijoCaja + caja + SufijoCaja).ToUpper())
                            {
                                //log("Caja : " + dp.Name);

                                foreach (string directorioHijo in Directory.GetDirectories(directorio).ToList())
                                {
                                    DirectoryInfo dh = new DirectoryInfo(directorioHijo);

                                    //log("Expediente:\t" + dh.Name.ToUpper() + " = " + (PrefijoExpediente + expediente + SufijoExpediente).ToUpper());



                                    if (dh.Name.ToUpper() == (PrefijoExpediente + expediente + SufijoExpediente).ToUpper())
                                    {
                                        //log("Directorio: " + directorioHijo);

                                        path = directorioHijo;

                                        break;
                                    }

                                }

                            }

                            if (path != "")
                            {
                                if (this.CopiarArchivosAlmacen)
                                {
                                    FileSystem.copiaRuta(path, tempDir);
                                    path = tempDir.TrimEnd('\\') + "\\" + new FileInfo(path).Name;

                                }

                                break;
                            }
                        }


                    }
                    catch (IOException e)
                    {
                        System.Diagnostics.Debug.Print(e.ToString());
                    }
                    finally
                    {
                        person.Undo();
                        CloseHandle(token);
                    }
                }



            }

            return path;
        }


        private void setup()
        {
            rutasDigitalizado = wsa.obtieneRutasDigitalizado();
            rutasCopiaDigitalizado = wsa.obtieneRutasCopiaDigitalizado();
            documentosLote = wsa.ObtieneDocumentosLote();
        }


        
        private int CurrentThreads;
        private int MaxThreads;
        private List<wsagente.ExpedienteProceso> expedientes;
        private List<wsagente.ExpedienteProceso> expedienteEnTrhead;
        private StringDictionary TiemposExpediente;
        private Object SyncLock = new Object();
        private Object LogLock = new Object();
        public void ProcesaExpedientesFiscalia(List<string> rutasFisicas, int RunningThreads, int MaxThreads)
        {
            this.CurrentThreads = 0;
            this.MaxThreads = MaxThreads;
            this.expedienteEnTrhead = new List<ExpedienteProceso>();
            this.TiemposExpediente = new StringDictionary();

            string query = $@"
                        select distinct top 5
                        c.idcaja, ex.estado,  ex.indice ,  l.Nombre as lote, l.idmetaproduccion, ex.ruta as ruta,
                        ex.idexpediente, ex.CodigoInterno as ciexpediente, c.codigointerno as cicaja , mp.Nombre as etapa
                        from Caja c
                        inner join Expediente ex on c.IdCaja = ex.IdCaja
                        inner join lote l on c.idlote=l.idlote
						inner join MetaProduccion mp on l.IdMetaProduccion = mp.IdMetaProduccion
                        inner join EstadoActualObjeto e on c.IdCaja = e.IdObjetoAsociado
                        left join HistorialProceso h on c.IdCaja = h.IdObjetoAsociado and e.IdEmpleado=h.IdEmpleado and h.IdEtapaProceso='QA_DIGITALIZADO_ACUERDO06' 
                        where  c.idcaja=3810 and  c.IdLote >=131 and  e.IdEtapaProceso = 'QA_DIGITALIZADO_ACUERDO06'  and h.FechaFinalizacion is not null and ex.Estado =0
                    ";


            try
            {
             
                BitacoraCaja = new BitacoraProcesamientoCaja();
                wsa = new wsagente.agenteSoapClient();
                log("Iniciando procesamiento ", TipoMensajeSistema.m_info);
                expedientes = (GetExpedientesProceso(query, 10));

                iLaserOps l = new LaserOpsV100();

                EventoProcesamiento evlf;

                evlf = l.Login(new LFConnectionData()
                {
                    Database = ConfigurationManager.AppSettings["LFDatabase"],
                    Password = ConfigurationManager.AppSettings["LFPassword"],
                    ServerName = ConfigurationManager.AppSettings["LFServerName"],
                    User = ConfigurationManager.AppSettings["LFUser"]
                });


                bool procesar = true;
                if (evlf.Resultado == ResultadoEjecucion.finalizado_ok)
                {
                    procesar = true;
                }
                else {

                    procesar = false;
                    log("Error de login en laserfiche", TipoMensajeSistema.m_error);

                }


                while (procesar)
                {


                    log("Expedientes encontrados " + expedientes.Count.ToString(), TipoMensajeSistema.m_error);


                    while(this.CurrentThreads >= this.MaxThreads) {
                        log("Esperando thread count" , TipoMensajeSistema.m_error);
                        System.Threading.Thread.Sleep(15000);
                        lock (this.SyncLock) {

                            foreach (KeyValuePair<string, string> entry in TiemposExpediente)
                            {
                                DateTime d = new DateTime(long.Parse(entry.Value));
                                if (Math.Abs( (DateTime.Now - d).TotalMinutes) > 10) {
                                    int index = -1;
                                    wsagente.ExpedienteProceso exp = null;
                                    for (int i = 0; i < this.expedienteEnTrhead.Count; i++)
                                    {
                                        if (this.expedienteEnTrhead[i].idexpediente == int.Parse(entry.Key)) {
                                            exp = this.expedienteEnTrhead[i];
                                            index = i;
                                            break;
                                        }
                                    }

                                    if (exp != null) {
                                        this.TiemposExpediente.Remove(entry.Key);
                                        this.expedienteEnTrhead.RemoveAt(index);
                                        this.expedientes.Insert(0, exp);
                                    }

                                }
                            }

                        }

                    }


                    if (expedientes.Count > 0)
                    {
                        lock (this.SyncLock)
                        {
                            wsagente.ExpedienteProceso expediente = expedientes[0];
                            expedientes.RemoveAt(0);

                            TiemposExpediente.Add(expediente.idexpediente.ToString(), DateTime.Now.Ticks.ToString());

                            ImportadorFiscalia imp = new ImportadorFiscalia(l, expediente, "", ConfigurationManager.AppSettings["LFRutaImportacion"].TrimEnd('\\'), 3);
                            imp.Finalizado += Imp_Finalizado;
                            imp.Log += Imp_Log;
                            System.Threading.Thread t = new System.Threading.Thread(imp.start);
                            this.CurrentThreads++;
                            this.expedienteEnTrhead.Add(expediente);

                            t.Start();
                        }
                   

                    }
                    else {
                        log("Obteniendo más expedientes", TipoMensajeSistema.m_info);


                        expedientes = (GetExpedientesProceso(query, 10));

                        while (expedientes.Count==0)
                        {
                            log("Esperando más expedientes", TipoMensajeSistema.m_error);
                            System.Threading.Thread.Sleep(15000);
                            expedientes = (GetExpedientesProceso(query, 10));
                        }
                    }

                  
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.Print(">>" + ex.ToString());
                log("Error ProcesaExpedientes:  " + ex.ToString(), TipoMensajeSistema.m_error);

            }

            log("Fin del proceso ", TipoMensajeSistema.m_error);
        }

        private List<ExpedienteProceso> GetExpedientesProceso(string query, int count) { 
            bool obtenidos = false;
            List<ExpedienteProceso> lista = new List<ExpedienteProceso>();

            while (!obtenidos) {

                try
                {
                    lista= wsa.ObtieneExpedientesProcesoByQuery(query, count);
                    obtenidos = true;
                }
                catch (Exception ex)
                {
                    log("Error de comunicaciones ... esperando", TipoMensajeSistema.m_error);
                    System.Threading.Thread.Sleep(15000);
                   
                } 

            }

            return lista;

        } 

        private void Imp_Log(object sender, EventArgs e)
        {
            lock (this.LogLock) {
                this.log(((LogEventArgs)e).mensaje, ((LogEventArgs)e).Tipo);
            }
            
        }

        private void Imp_Finalizado(object sender, EventArgs e)
        {
            FinalizadoEventArgs r = (FinalizadoEventArgs)e;

            lock (this.SyncLock)
            {
               
                int index = -1;
                for (int i = 0; i < this.expedienteEnTrhead.Count; i++)
                {
                    if (this.expedienteEnTrhead[i].idexpediente == r.expediente.idexpediente)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1) {
                    this.expedienteEnTrhead.RemoveAt(index);
                }

                this.TiemposExpediente.Remove(r.expediente.idexpediente.ToString());

            }

          
 
        }
    }
}
