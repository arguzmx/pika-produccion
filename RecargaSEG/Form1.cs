using RecargaSEG.infra;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using LaserficheIO.core;
using RecargaSEG.model;
using System.IO;
using LaserficheIO;

namespace RecargaSEG
{
    public partial class Form1 : Form
    {

        private Poller Poller;
        //private Importador im;
        //private LaserOpsV100 lfclient;
        public Form1()
        {
            InitializeComponent();
            int maxthreads = int.Parse (ConfigurationManager.AppSettings["maxthread"]);
            List<string> Paths = ConfigurationManager.AppSettings["paths"].Split(',').ToList();
            LFConnectionData LFconn = new LFConnectionData()
            {
                Database = ConfigurationManager.AppSettings["LFDatabase"],
                Password = ConfigurationManager.AppSettings["LFPassword"],
                ServerName = ConfigurationManager.AppSettings["LFServerName"],
                User = ConfigurationManager.AppSettings["LFUser"]
            };

            //export x=new model.export() { AMaterno = "APM", APaterno = "APP",
            //    Caja = "DEMO", Curp = "CRUPS", Estado = 0, ID = 1,
            //    IdEmpleado = "IDEMP", Indice = 1, Nombre = "NOmbre",
            //    RFC = "RFC", Seccion = "SECCION"  };


            //TControl t = new TControl(x);


            //im = new Importador(t, LFconn, Paths );
            //im.EventCambioEstado += Im_EventCambioEstado;
            //im.EventInfo += Im_EventInfo;


            Poller = new Poller(0, maxthreads, Paths, LFconn );
            Poller.EventCambioEstado += Poller_EventCambioEstado;
            Poller.EventInfo += Poller_EventInfo;
            Poller.EventEventoAvance += Poller_EventEventoAvance;
        }

        

        private void UpdateLabel(EventoAvance e) {

            if (this.lblConteo.InvokeRequired)
            {
                this.lblConteo.BeginInvoke((MethodInvoker) delegate () { this.lblConteo.Text = $"{e.Actual}/{e.Maximo}"; }  );
            }
            else
            {
                this.lblConteo.Text = $"{e.Actual}/{e.Maximo}";
            }
            Application.DoEvents();
        }

        private void UpdatPB(EventoAvance e)
        {

            if (this.progressBar1.InvokeRequired)
            {
                this.progressBar1.BeginInvoke((MethodInvoker)delegate () {
                    this.progressBar1.Minimum = e.Minimo;
                    this.progressBar1.Maximum = e.Maximo;
                    this.progressBar1.Value = e.Actual;
                });
            }
            else
            {
                this.progressBar1.Minimum = e.Minimo;
                this.progressBar1.Maximum= e.Maximo;
                this.progressBar1.Value = e.Actual;

            }

            Application.DoEvents();
        }


        private void Poller_EventEventoAvance(object sender, EventoAvance e)
        {
            UpdateLabel(e);
            UpdatPB(e);
        }

        private void Im_EventInfo(object sender, EventInfo e)
        {
            Log(e.Texto,e.ThreadId , e.Tipo);
        }

        private void Im_EventCambioEstado(object sender, EventCambioEstado e)
        {
            Log($"Cambio estado {e.Estado}" ,e.ThreadId );
        }

        private void Poller_EventInfo(object sender, EventInfo e)
        {
            Log(e.Texto , e.ThreadId ,  e.Tipo);   
        }

        private void Log(string info, string ThreadId, TipoInfo tipo = TipoInfo.none)
        {
            System.Diagnostics.Debug.Print(info);
            try
            {
                string file = Path.Combine(Application.StartupPath, ThreadId + ".txt");
                File.AppendAllText(file, $"{DateTime.Now.ToString("dd/MM/yy hh:mm:ss")}\t{info}\t{tipo}\r\n"); 
            }
            catch (Exception ex)
            {
            }
        }

        private void Poller_EventCambioEstado(object sender, EventCambioEstado e)
        {
            throw new NotImplementedException();
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            Poller.Start();

            //Poller.TestDb();
            //Poller.TestLF();

            //im.Start();
        }
    }
}
