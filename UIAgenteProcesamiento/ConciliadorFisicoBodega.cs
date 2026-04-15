using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using UIAgenteProcesamiento.Model;

namespace UIAgenteProcesamiento
{
    public partial class ConciliadorFisicoBodega : Form
    {
        public ConciliadorFisicoBodega()
        {
            InitializeComponent();
        }
        private Model.PIKAEntities db = new PIKAEntities();
        List<string> folders = ConfigurationManager.AppSettings["folderscreudo"].Split(',').ToList();
        string q = ConfigurationManager.AppSettings["query_conciliadorfisico"];
        private bool ejecutar = true;
        private void btnCociliar_Click(object sender, EventArgs e)
        {

            while (ejecutar) {
                this.execute();
                Log("Iniciando intervalo de espera");
                System.Threading.Thread.Sleep(30000);
           }
            

        }


        private void execute() {
            
 
                Application.DoEvents();
                List<Caja> cajas = db.Database.SqlQuery<Caja>(q, new SqlParameter("", "")).ToList();
                Log($"procesando {cajas.Count} cajas");
                

            int index = 0;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 0;
            progressBar1.Value = 0;
            Application.DoEvents();

            foreach (Caja c in cajas)
            {
                index++;
                progressBar1.Value = index;
                Application.DoEvents();

                bool encontrada = false;
                Log($"procesando {c.CodigoInterno} ");
                foreach (string p in folders)
                {
                    string path = this.FindPath(p, c.CodigoInterno);
                    if (path != "")
                    {
                        int conteo = ContarJpgs(path);
                        string updsql = $"update caja set RutaFisica ='{path}', CantidadArchivos={conteo}, FisicoLocalizado=1 where idcaja={c.IdCaja} ";
                        db.Database.ExecuteSqlCommand(updsql);
                        Application.DoEvents();
                        Log($"actualizando {c.CodigoInterno} : {conteo}");
                        encontrada = true;
                        break;
                    }
                }

                if (!encontrada) {
                    Log($"Caja {c.CodigoInterno} no localizada");
                }
            }




        }


        private int ContarJpgs(string path) {
            int conteo = 0;

            conteo = Directory.GetFiles(path, "*.jpg").Length;
            if (conteo >= 2) {
                conteo = -2;
            }

            foreach (string dir in Directory.GetDirectories(path)) {
                conteo = conteo + ContarJpgs(dir);
            }

            return conteo;
        }

        private string FindPath(string basepath, string caja)
        {
            string path = "";


            if ((basepath.LastIndexOf("\\19") > 5))
            {
                return "";
            }

            string testpath = basepath.TrimEnd('\\') + "\\" + caja;

            if (Directory.Exists(testpath))
            {
                path = testpath;

            }
            else
            {

                List<string> dirs = Directory.GetDirectories(basepath).ToList();
                foreach (string d in dirs)
                {
                    path = FindPath(d, caja);
                    if (path != "")
                    {
                        break;
                    }
                }


            }


            return path;
        }


        string LogFile = Application.StartupPath.TrimEnd('\\') + "\\log_conciliador_fisico.txt";

        private void Log(string info) {
            try
            {
                info = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "\t" + info;

                label1.Text = info;
                File.AppendAllText(LogFile, info);
            }
            catch (Exception ex)
            {

                
            }
        }


        private void ConciliadorFisicoBodega_Load(object sender, EventArgs e)
        {
            label1.Text = "";
        }
    }
}
