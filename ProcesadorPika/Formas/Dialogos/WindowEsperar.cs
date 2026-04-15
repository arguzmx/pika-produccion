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
    public partial class WindowEsperar : Form
    {
        public WindowEsperar()
        {
            InitializeComponent();
        }

        private string _Texto;

        public string Texto
        {
            get { return _Texto; }
            set { _Texto = value;
                this.lblActividad.Text = value;
            }
        }

        private void WindowEsperar_Load(object sender, EventArgs e)
        {

        }
    }
}
