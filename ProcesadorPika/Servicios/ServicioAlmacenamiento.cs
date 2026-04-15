using Newtonsoft.Json;
using ProcesadorPika.Modelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcesadorPika.Servicios
{
    public static class ServicioAlmacenamiento
    {

        #region Cache

        public static void SaveUIConfig(UIConfig config, string path)
        {

            string file = Path.Combine(path, AppCache.UserName + "_" + CCONFIG_FILE);
            System.Diagnostics.Debug.Print(file);

            string output = JsonConvert.SerializeObject(config);
            if (File.Exists(file))
            {
                File.Delete(file);

            }

            File.AppendAllText(file, output);

        }


        public static UIConfig LoadUIConfig (string path)
        {
            UIConfig r = null;
            string file = Path.Combine(path, AppCache.UserName + "_" + CCONFIG_FILE);
            if (File.Exists(file))
            {
                 r = JsonConvert.DeserializeObject<UIConfig>(File.ReadAllText(file));
            }
            return r;
        }

        #endregion


        #region Revision Caja

        private const  string REVISION_CAJA = "RevisionCaja";
        private const string CACHE_FILE = "app.cache";
        private const string CCONFIG_FILE = "app.cache";

        public static void SaveRevisionCaja(RevisionCaja revision, string path, long IdCaja, string CodigoCaja) {

            string file = Ruta(path,  CodigoCaja, REVISION_CAJA);
            string output = JsonConvert.SerializeObject(revision);
            if (File.Exists(file))
            {
                File.Delete(file);

            }

            File.AppendAllText(file, output);

        }

        public static bool DelRevisionCaja(string path, long IdCaja, string CodigoCaja)
        {
            bool resp = true;

            string file = Ruta(path, CodigoCaja, REVISION_CAJA);
            if (File.Exists(file))
            {
                File.Delete(file);
                resp = true;

            }

            return resp;
        }


        public static RevisionCaja LoadRevisionCaja(string path, long IdCaja, string CodigoCaja)
        {

            RevisionCaja r = null;
            string file = Ruta(path, CodigoCaja, REVISION_CAJA);

            System.Diagnostics.Debug.Print($"Load Caja {path}");
            System.Diagnostics.Debug.Print($"Load Caja {CodigoCaja}");
            System.Diagnostics.Debug.Print($"Load Caja {REVISION_CAJA}");
            System.Diagnostics.Debug.Print($"Load Caja {file}");

            if (File.Exists(file))
            {
                System.Diagnostics.Debug.Print($"Load Caja {file} OK");
                r = JsonConvert.DeserializeObject<RevisionCaja>(File.ReadAllText(file));
                if (r != null) {
                    r.StartupPath = path;
                }
            }
            return r;
        }


        #endregion


        #region RevisionFolder

        public static void SaveRevisionFolder(RevisionFolder revision, string path, string Id)
        {
            DirectoryInfo di = new DirectoryInfo(revision.Path);

            string file = Ruta(path, Id + "_" + di.Name, "RevisionRuta");

            JsonSerializerSettings settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };

            string output = JsonConvert.SerializeObject(revision, settings);
            if (File.Exists(file))
            {
                File.Delete(file);

            }

            File.AppendAllText(file, output);

        }


        public static bool EliiminaRevisionFolder(string path, string Id, string FolderPath) {
            bool resp = true;
            DirectoryInfo di = new DirectoryInfo(FolderPath);
            string file = Ruta(path, Id + "_" + di.Name, "RevisionRuta");
            if (File.Exists(file)) {

                File.Delete(file);
                resp = true;

            }

            return resp;
        }
        public static RevisionFolder LoadRevisionFolder(string path, string Id, string FolderPath)
        {
            DirectoryInfo di = new DirectoryInfo(FolderPath);
            RevisionFolder r = null;
            string file = Ruta(path, Id + "_" + di.Name, "RevisionRuta");
            string input = "";

            if (File.Exists(file))
            {
                input = File.ReadAllText(file);
                r = JsonConvert.DeserializeObject<RevisionFolder>(input);
            }
            return r;
        }



        #endregion

        #region Cajas

        public static void SaveCaja(RevisionCajaAgente Caja, string path, string Id)
        {
            string file = Ruta(path, Id, "Caja");
            System.Diagnostics.Debug.Print(Caja.LocalPath);
            JsonSerializerSettings settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };

            string output = JsonConvert.SerializeObject(Caja, settings);
            if (File.Exists(file))
            {
                System.Diagnostics.Debug.Print("Del");
                File.Delete(file);
               
            }

            File.AppendAllText(file, output);

        }

        public static bool EliminaCaja(string path, long IdCaja, string Codigo)
        {
           
            string file = Ruta(path, Codigo, REVISION_CAJA);
            System.Diagnostics.Debug.Print(file);
            
            if (File.Exists(file)) {
                File.Delete(file);

            }

            return true;
        }

        public static RevisionCajaAgente LoadCaja(string path, long IdCaja)
        {
            RevisionCajaAgente c = null;
            string file = Ruta(path, IdCaja.ToString(), "Caja");
            string input = "";

            if (File.Exists(file))
            {
                input = File.ReadAllText(file);
                c = JsonConvert.DeserializeObject<RevisionCajaAgente>(input);
            }
            return c;
        }

 

        #endregion

        #region Rutas
        public static void SaveRutas(List<string> rutas, string path, string Id)
        {
            string file = Ruta(path, Id, "Rutas");
            string output = JsonConvert.SerializeObject(rutas);
            if (File.Exists(file))
            {
                File.Delete(file);
            }

            File.AppendAllText(file, output);

        }

        public static bool DeleteRutas(string path, string Id)
        {
            List<string> l = new List<string>();
            string file = Ruta(path, Id, "Rutas");
            if (File.Exists(file)) {
                File.Delete(file);
            }

            return true;
        }


        public static List<string> LoadRutas(string path, string Id)
        {
            List<string> l = new List<string>();
            string file = Ruta(path, Id, "Rutas");
            string input = "";

            if (File.Exists(file))
            {
                input = File.ReadAllText(file);
                l = JsonConvert.DeserializeObject<List<string>>(input);
            }
            return l;
        }

        private static string Ruta(string path, string Id, string Tipo)
        {

            string file = path.TrimEnd('\\') + "\\config\\";
            if (!Directory.Exists(file))
            {
                Directory.CreateDirectory(file);
            }

            file += Tipo + "_" + Id + ".json";

            return file;
        }
        #endregion



    }
}
