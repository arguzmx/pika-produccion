using AgenteProcesamiento.RemotoAgente;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProcesadorPika.Formas
{
    public partial class CreaExpediente : Form
    {
        public CreaExpediente()
        {
            InitializeComponent();
        }



        private long _IdCaja;

        public long IdCaja
        {
            get { return _IdCaja; }
            set { _IdCaja = value; }
        }


        private ExpedienteAgente _Expediente;

        public ExpedienteAgente Expediente
        {
            get { return _Expediente; }
            set { _Expediente = value; }
        }


        public void ClearText(string text) {
            txtCodigo.Text = text;
        }

        private void btnOK_Click_1(object sender, EventArgs e)
        {

            try
            {
                txtCodigo.Text = txtCodigo.Text.TrimStart().TrimEnd();

                if (txtCodigo.Text == "")
                {
                    Program.MainForm.SetStatus("Debe proporcionar un nombre para el expediente", Form1.EstadoMensaje.msg_error);
                    return;
                }

                btnOK.Enabled = false;

                Expediente = Program.MainForm.Analizador.CreaExpediente(_IdCaja, txtCodigo.Text);

                btnOK.Enabled = true;

                if (Expediente != null)
                {
                    Program.MainForm.SetStatus($"Expediente creado satistactoriamente {Expediente.CodigoInterno }", Form1.EstadoMensaje.msg_error);
                    this.Close();
                }
                else
                {
                    Program.MainForm.SetStatus("Error al añadir expediente", Form1.EstadoMensaje.msg_error);
                }

            }
            catch (Exception ex)
            {
                btnOK.Enabled = true;
                Program.MainForm.SetStatus("Error al añadir expediente, verifique la conexión de internet", Form1.EstadoMensaje.msg_error);
            }
          

           
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
