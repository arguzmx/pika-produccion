using ProcesadorPika.Modelo;
using ProcesadorPika.Servicios;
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
    public partial class Login : Form
    {

        public Login()
        {
            InitializeComponent();

          
            this.Activated += Login_Activated;
        }

        private void Login_Activated(object sender, EventArgs e)
        {
         
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {

                string token = ApiService.Login(txtUser.Text, txtPass.Text);
                if (token != "")
                {
                    Program.MainForm.ConfigureUI(false);
                    AppCache.UserName = txtUser.Text;
                    AppCache.UserPass = txtPass.Text;

                    ApiService.ObtieneEmpleadoSession();
                    ApiService.ProyectosEmpleado();
                    ApiService.ObtieneLotesQA();
                    if (AppCache.LotesQA == null || AppCache.LotesQA.Count == 0)
                    {
                        Program.MainForm.SetStatus($"Bienvenido {AppCache.EmpleadoSesion.Nombre} no hay proyectos con elementos de captura disponibles", Form1.EstadoMensaje.msg_ok);

                    }
                    else {
                        Program.MainForm.SetStatus($"Bienvenido {AppCache.EmpleadoSesion.Nombre} puede acceder  {AppCache.EmpleadoProyectos.Count} proyectos", Form1.EstadoMensaje.msg_ok);
                    }

                  

                    this.Close();
                    
                }
                else {
                    Program.MainForm.SetStatus("Usuario o contraseña no válidos", Form1.EstadoMensaje.msg_warning);
                }

            }
            catch (Exception ex)
            {
                Program.MainForm.SetStatus("Error inesperado: " + ex.Message, Form1.EstadoMensaje.msg_warning);
            }
           

        }


        // DEPRECATED
        //private void btnOK_Click(object sender, EventArgs e)
        //{
        //    if (Program.MainForm.Analizador.Login(txtUser.Text, txtPass.Text))
        //    {
        //        if (txtUser.Text.ToLower() == "admin")
        //        {
        //            Program.MainForm.ConfigureUI(true);
        //        }
        //        else {
        //            Program.MainForm.ConfigureUI(true);
        //        }

        //        this.Close();
        //    }
        //    else {
        //        Program.MainForm.SetStatus("Usuario o contraseña no válidos", Form1.EstadoMensaje.msg_warning); 
        //    }

        //}



        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
