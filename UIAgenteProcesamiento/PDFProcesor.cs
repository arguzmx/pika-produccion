using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Configuration;
using LaserficheIO.core;

namespace UIAgenteProcesamiento
{
    public class PDFProcesor
    {

        private List<string> ids;
        private string path;
        private string outputDir;
        LaserficheIO.LaserOpsV100 l;

        public PDFProcesor(string path, string outputDir) {
            this.path = path;
            this.outputDir = outputDir;
        }

        public void Start() {
            LeeIds(path);

            l = new LaserficheIO.LaserOpsV100();
            LaserficheIO.core.EventoProcesamiento ep = l.Login(new LaserficheIO.core.LFConnectionData()
            {
                Database = ConfigurationManager.AppSettings["LFDatabase"],
                Password = ConfigurationManager.AppSettings["LFPassword"],
                ServerName = ConfigurationManager.AppSettings["LFServerName"],
                User = ConfigurationManager.AppSettings["LFUser"]
            });

            foreach (string s in ids.ToList())
            {

                if (s != "")
                {
                    int id;
                    if (int.TryParse(s, out id))
                    {
                        EventoProcesamiento ev= l.ExportDocPDF(id, outputDir, true);
                        switch (ev.Resultado) {
                            case ResultadoEjecucion.finalizado_error:
                                LogResultado(id.ToString(), "0", ev.Mensaje);
                                break;

                            case ResultadoEjecucion.finalizado_ok:
                                LogResultado(id.ToString(), "1", "");
                                break;

                        }
                    }
                }
            }

            l.Logout();
        }



        private void LogResultado(string id, string resultado, string mensaje) {
            File.AppendAllText(outputDir.TrimEnd('\\') + "\\log.txt", id + "\t" + resultado + "\t" + mensaje + "\r\n");
        }

        private void LeeIds(string path) {
            this.ids = File.ReadAllLines(path).ToList();
        }

    }
}
