using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenteProcesamiento.network
{
    public static class FileSystem
    {

        public static bool copiaRuta(string origen, string destino)
        {

            bool resp = true;
            DirectoryInfo dorigen = new DirectoryInfo(origen);
            DirectoryInfo ddestino = new DirectoryInfo(destino);
            FileInfo aorigen;
            FileInfo adestino;
            bool copyFile;
            string endDirectory = destino.TrimEnd('\\') + "\\" + dorigen.Name;
            string endFile;
            if (!Directory.Exists(endDirectory))
            {
                Directory.CreateDirectory(endDirectory);
            }

            List<string> Archivos = Directory.GetFiles(origen, "*.*").ToList();
            foreach (string archivo in Archivos)
            {
                aorigen = new FileInfo(archivo);
                endFile = endDirectory + "\\" + aorigen.Name;
                adestino = new FileInfo(endFile);

                copyFile = true;
                if (File.Exists(endFile))
                {
                    if (aorigen.Length == adestino.Length)
                    {
                        copyFile = false;
                    }
                }

                if (copyFile)
                {
                    System.Diagnostics.Debug.Print(">> " + archivo + "->" + endFile);

                    File.Copy(archivo, endFile);
                }
                else
                {
                    System.Diagnostics.Debug.Print("== " + archivo + "->" + endFile);

                }
            }

            List<string> Directorios = Directory.GetDirectories(origen).ToList();
            foreach (string directorio in Directorios)
            {
                copiaRuta(directorio, endDirectory);
            }

            return resp;
        }

    }
}
