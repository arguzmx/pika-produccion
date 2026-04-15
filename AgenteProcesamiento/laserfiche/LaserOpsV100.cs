using AgenteProcesamiento.foundation;
using ControlDefiniciones.enums;
//using DocumentProcessor100;
//using LFSO100Lib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenteProcesamiento.laserfiche
{

    public class LaserOpsV100 : iLaserOps
    {

        public LaserOpsV100()
        {
            _HistorialEventos = new List<EventoProcesamiento>();
        }


        private List<EventoProcesamiento> _HistorialEventos;

        public List<EventoProcesamiento> HistorialEventos
        {
            get { return _HistorialEventos; }
            set { _HistorialEventos = value; }
        }


        //private LFApplication LFApp;
        //private LFServer LFServer;
        //private LFDatabase LFDb;
        //private LFConnection LFConn;
        //private LFConnectionData _logindata;

        #region Acceso
        public EventoProcesamiento Login(LFConnectionData loginData)
        {

            EventoProcesamiento ev = new EventoProcesamiento();
            //try
            //{


            //    _logindata = loginData;

            //    LFApp = new LFApplication();
            //    LFServer = LFApp.GetServerByName(loginData.ServerName);
            //    LFDb = LFServer.GetDatabaseByName(loginData.Database);
            //    LFConn = new LFConnection();
            //    LFConn.UserName = loginData.User;
            //    LFConn.Password = loginData.Password;
            //    LFConn.Create(LFDb);
            //    System.Diagnostics.Debug.Print("Login OK");

            //}
            //catch (Exception ex)
            //{
            //    ev.Resultado = ResultadoEjecucion.finalizado_error;
            //    ev.Mensaje = ex.ToString();

            //}

            //_HistorialEventos.Add(ev);

            return ev;

        }

        public EventoProcesamiento Logout()
        {
            EventoProcesamiento ev = new EventoProcesamiento();
            //try
            //{
            //    LFConn.Terminate();

            //}
            //catch (Exception ex)
            //{
            //    ev.Mensaje = ex.ToString();
            //}
            //_HistorialEventos.Add(ev);
            return ev;
        }

        #endregion



        #region Folders
        public EventoProcesamiento CreateFolder(string Path, string TemplateName, List<LFMetadateField> Metadata)
        {
            EventoProcesamiento ev = new EventoProcesamiento();

            //try
            //{
            //    List<string> folders = Path.Split('\\').ToList();
            //    LFFolder parentFolder = new LFFolder();
            //    LFFolder childFolder = new LFFolder();
            //    int id = 0;
            //    string parentFolderPath = "";
            //    bool parentExists;


            //    for (int i = 0; i < (folders.Count - 1); i++)
            //    {
            //        parentExists = false;
            //        parentFolderPath += folders[i] + "\\";

            //        try
            //        {
            //            parentFolder = this.LFDb.GetEntryByPath(parentFolderPath);
            //            parentExists = true;
            //        }
            //        catch (Exception ex)
            //        {
            //            if (i == 0)
            //            {
            //                throw new Exception("No existe el repositorio");
            //            }
            //        }

            //        if (parentExists)
            //        {
            //            try
            //            {
            //                childFolder = this.LFDb.GetEntryByPath(parentFolderPath + "\\" + folders[i + 1]);
            //                id = childFolder.ID;
            //            }
            //            catch (Exception ex)
            //            {
            //                childFolder.Create(folders[i + 1], parentFolder, true);
            //                id = childFolder.ID;
            //                childFolder.UnlockObject();

            //            }

            //            if (Metadata != null) {

            //                if (i == (folders.Count - 2))
            //                {
            //                    if (TemplateName != "")
            //                    {
            //                        LFTemplate Template = this.LFDb.GetTemplateByName(TemplateName);
            //                        LFFieldData Fields = childFolder.FieldData;
            //                        Fields.LockObject(Lock_Type.LOCK_TYPE_WRITE);
            //                        Fields.Template = Template;

            //                        foreach (LFMetadateField m in Metadata.OrderBy(x => x.Index))
            //                        {
            //                            Fields.FieldByIndex[m.Index] = m.PropValue;
            //                        }
            //                        Fields.Update();
            //                        Fields.UnlockObject();

            //                        System.Diagnostics.Debug.Print("Ultimo <<" + TemplateName);

            //                    }
            //                }

            //            }
                        

            //        }


            //    }

            //    ev.ParametrosSalida.Add("ID", id.ToString());

            //}
            //catch (Exception ex)
            //{
            //    System.Diagnostics.Debug.Print(ex.ToString());
            //    ev.Resultado = ResultadoEjecucion.finalizado_error;
            //    ev.Mensaje = ex.ToString();
            //    ev.ParametrosSalida.Add("ID", "");
            //}

            //_HistorialEventos.Add(ev);
            return ev;

        }


        public EventoProcesamiento DeleteFolder(string Path)
        {
            EventoProcesamiento ev = new EventoProcesamiento();

            //try
            //{

            //    LFFolder parentFolder = this.LFDb.GetEntryByPath(Path);
            //    parentFolder.Delete();


            //}
            //catch (Exception ex)
            //{
            //    System.Diagnostics.Debug.Print(ex.ToString());
            //    ev.Mensaje = ex.ToString();
            //    ev.Resultado = ResultadoEjecucion.finalizado_error;
            //}

            //_HistorialEventos.Add(ev);
            return ev;
        }


        #endregion


        #region Documentos

        public EventoProcesamiento CreateDoc(string Name, string Path, string VolName, string TemplateName, List<string> Images, List<LFMetadateField> Metadata)
        {
            EventoProcesamiento ev = new EventoProcesamiento();

            //try
            //{

            //    LFFolder parentFolder = this.LFDb.GetEntryByPath(Path);
            //    LFDocument NewDoc = new LFDocument();
            //    LFVolume Vol = this.LFDb.GetVolumeByName(VolName);
            //    DocumentImporter DocImporter = new DocumentImporter();

            //    NewDoc.Create(Name, parentFolder, Vol, true);
            //    NewDoc.UnlockObject();

            //    LFDocument doc = this.LFDb.GetEntryByPath(Path + "\\" + NewDoc.Name.ToString());

            //    NewDoc.Dispose();


            //    DocImporter.Document = doc;
            //    DocImporter.PageAction = Import_Page_Action.IMPORT_PAGE_ACTION_OVERWRITE;

            //    foreach (string img in Images)
            //    {
            //        DocImporter.ImportImagesFromFile(img);
            //    }

            //    if (TemplateName != "") {
            //        if (Metadata != null)
            //        {
            //            LFTemplate Template = this.LFDb.GetTemplateByName(TemplateName);
            //            LFFieldData Fields = doc.FieldData;
            //            Fields.LockObject(Lock_Type.LOCK_TYPE_WRITE);
            //            Fields.Template = Template;

            //            foreach (LFMetadateField m in Metadata.OrderBy(x => x.Index))
            //            {
            //                Fields.FieldByIndex[m.Index] = m.PropValue;
            //            }


            //            Fields.Update();
            //            Fields.UnlockObject();

            //        }
            //    }
                


            //    doc.Dispose();

            //}
            //catch (Exception ex)
            //{
            //    System.Diagnostics.Debug.Print(ex.ToString());
            //    ev.Mensaje = ex.ToString();
            //    ev.Resultado = ResultadoEjecucion.finalizado_error;
            //}

            //_HistorialEventos.Add(ev);
            return ev;
        }


        public EventoProcesamiento DeleteDoc(string FullPath)
        {
            EventoProcesamiento ev = new EventoProcesamiento();

            //try
            //{
            //    LFDocument doc = this.LFDb.GetEntryByPath(FullPath);

            //    if (doc != null)
            //    {
            //        doc.Delete();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    log(ex.ToString(), TipoMensajeSistema.m_error);
            //    ev.Mensaje = ex.ToString();
            //    ev.Resultado = ResultadoEjecucion.finalizado_error;
            //}

            return ev;

        }

        public bool DocExists(string Name, string Path, int pagecout)
        {
            bool exists = false;

            //try
            //{
            //    LFDocument doc = this.LFDb.GetEntryByPath(Path + "\\" + Name.ToString());

            //    if (doc != null)
            //    {


            //        if (doc.PageCount == pagecout)
            //        {
            //            exists = true;
            //        }
            //        else
            //        {

            //            log("Discordacnia conteo doc " + doc.PageCount.ToString() + "<>" + pagecout.ToString(), TipoMensajeSistema.m_error);

            //            doc.Delete();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    //log(ex.ToString(), TipoMensajeSistema.m_error);
            //}

            return exists;
        }




        public int DocExistsId(string Name, string Path, int pagecout)
        {
            int exists = 0;

            //try
            //{
            //    LFDocument doc = this.LFDb.GetEntryByPath(Path + "\\" + Name.ToString());

            //    if (doc != null)
            //    {

            //        exists = doc.ID;
            //        //if (doc.PageCount == pagecout)
            //        //{
                       
            //        //}
            //        //else
            //        //{

            //        //    log("Discordacnia conteo doc " + doc.PageCount.ToString() + "<>" + pagecout.ToString(), TipoMensajeSistema.m_error);

            //        //    doc.Delete();
            //        //}
            //    }
            //}
            //catch (Exception ex)
            //{
            //    //log(ex.ToString(), TipoMensajeSistema.m_error);
            //}

            return exists;
        }


        public int DocPagesId(string Name, string Path, int pagecout)
        {
            int exists = 0;

            //try
            //{
            //    LFDocument doc = this.LFDb.GetEntryByPath(Path + "\\" + Name.ToString());

            //    if (doc != null)
            //    {

            //        exists = doc.PageCount;

                   
            //    }
            //}
            //catch (Exception ex)
            //{
            //    exists = -1;
            //    //log(ex.ToString(), TipoMensajeSistema.m_error);
            //}

            return exists;
        }


        private void log(string info, TipoMensajeSistema tipo)
        {
            string line = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "\t" + info + "\t" + ((short)tipo).ToString();

            ControlUtil.log.FileLog.Log(line);
        }



        #endregion




    }
}
