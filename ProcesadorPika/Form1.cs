using AgenteProcesamiento.RemotoAgente;
using ProcesadorPika.Formas;
using ProcesadorPika.Formas.Dialogos;
using ProcesadorPika.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProcesadorPika
{
    public partial class Form1 : Form
    {
        private string _Token;

        public string Token
        {
            get { return _Token; }
            set { _Token = value; }
        }

        public AgenteProcesamiento.Analisis.AnalizadorLote Analizador;


        public string UltimoProyecto = "";
        public string UltimoEstado = "";
        public string UltimoLote = "";


        private SelectorCaja SelectorCaja;
        private AbrirCaja abrirCaja; 
        private List<EditorCaja> EditoresCaja;
        EditorCaja ed;
        private Login Login;

        public enum EstadoMensaje {
            msg_ok=0, msg_warning=1, msg_error=2
        }


        public void SetStatus(string Status, EstadoMensaje Estado) {
            this.TsLabel.Text = Status;
            switch (Estado) {
                case EstadoMensaje.msg_error:
                    System.Media.SystemSounds.Exclamation.Play();
                    break;

                case EstadoMensaje.msg_warning:
                    System.Media.SystemSounds.Asterisk.Play();
                    break;


                case EstadoMensaje.msg_ok:
                    break;
            }
        }

        public Form1()
        {
            InitializeComponent();
        }


        public void ConfigureUI(bool IsAdmin) {

            if (IsAdmin)
            {
                tsbOpenBox.Visible = true;
            }
            else {
                tsbOpenBox.Visible = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            toolStrip1.Visible = false;
            EditoresCaja = new List<EditorCaja>();
            Login = new Login();
            bool done = false;
            while (!done) {
                if (Login.ShowDialog(this) == DialogResult.OK)
                {

                    if (AppCache.CurrentToken != "") {
                        this.Text += $" {AppCache.UserName}"; 
                         done = true;
                        if (AppCache.LotesQA == null || AppCache.LotesQA.Count == 0)
                        {
                            toolStrip1.Visible = false;
                        }
                        else {
                            toolStrip1.Visible = true;
                        }
                    }
                }
            }
           
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

            

            if (SelectorCaja == null) {
                SelectorCaja = new Formas.SelectorCaja();
            }

            SelectorCaja.CajaSeleccionada = null;


            if (SelectorCaja.ShowDialog(this) == DialogResult.OK)
            {

                if (ed != null) {
                    ed.Dispose();
                    ed = null;
                }
                if (SelectorCaja.CajaSeleccionada != null) {
                    //ed = EditoresCaja.Where(x => x.Id == SelectorCaja.CajaSeleccionada.IdCaja).SingleOrDefault();
                    
                    if (ed == null)
                    {
                        ed = new EditorCaja();
                        ed.SetCaja(SelectorCaja.CajaSeleccionada, SelectorCaja.Etapa,false);
                        ed.MdiParent = this;
                        EditoresCaja.Add(ed);
                    }

                    ed.Show();
                    ed.WindowState = FormWindowState.Maximized;
                }
              
            }
            else {
                
            }

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
          

        }

        private void tsbOpenBox_Click(object sender, EventArgs e)
        {

            if (abrirCaja == null)
            {
                abrirCaja = new AbrirCaja();
            }

            abrirCaja.Caja = null;


            if (abrirCaja.ShowDialog(this) == DialogResult.OK)
            {

                if (ed != null)
                {
                    ed.Dispose();
                    ed = null;
                }
                if (abrirCaja.Caja != null)
                {
                    // ed = EditoresCaja.Where(x => x.Id == SelectorCaja.CajaSeleccionada.IdCaja).SingleOrDefault();

                    if (ed == null)
                    {
                        bool conciliado = false;

                        if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["forzar.conciliado"])) {
                            conciliado = ConfigurationManager.AppSettings["forzar.conciliado"] == "1" ? true : false ;
                        }

                        ed = new EditorCaja();
                        ed.SetCaja(abrirCaja.Caja, "", conciliado);
                        ed.MdiParent = this;
                        EditoresCaja.Add(ed);
                    }

                    ed.Show();
                    ed.WindowState = FormWindowState.Maximized;
                }

            }
        }
    }
}
