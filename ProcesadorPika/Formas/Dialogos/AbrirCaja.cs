using ProcesadorPika.pika.api;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProcesadorPika.Formas.Dialogos
{
    public partial class AbrirCaja : Form
    {
        public AbrirCaja()
        {
            InitializeComponent();
        }

        private void AbrirCaja_Load(object sender, EventArgs e)
        {
            ObtieneProyectos();
        }


        private CajaAgente _Caja;

        public CajaAgente Caja
        {
            get { return _Caja; }
            set { _Caja = value; }
        }


        private void ObtieneProyectos()
        {
     
            CmbProyectos.Items.Clear();
            CmbProyectos.ValueMember = "Key";
            CmbProyectos.DisplayMember = "Value";


            List<DuplaKiosko> lista = new List<DuplaKiosko>();  //Program.MainForm.Analizador.GetProyectos();


            foreach (DuplaKiosko d in lista)
            {
                CmbProyectos.Items.Add(d);

            }

            if (CmbProyectos.Items.Count > 0)
            {

                CmbProyectos.SelectedIndex = 0;

            }

          
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if ((textBox1.Text != "") && (CmbProyectos.SelectedIndex >= 0)) {
                _Caja = null; //Program.MainForm.Analizador.GetCajaPorCodigo(((DuplaKiosko)CmbProyectos.SelectedItem).Id, textBox1.Text);
                if (_Caja != null)
                {
                    this.Close();
                }
                else {

                    Program.MainForm.SetStatus("La caja seleccionada no existe", Form1.EstadoMensaje.msg_warning);
                }

            } else {
                Program.MainForm.SetStatus("Debe seleccionar un proyetco y una caja para continuar", Form1.EstadoMensaje.msg_warning);
            }
        }
    }
}
