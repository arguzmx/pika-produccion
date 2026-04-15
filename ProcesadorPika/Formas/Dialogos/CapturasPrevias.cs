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
    public partial class CapturasPrevias : Form
    {


        private string _Codigo;

        public string Codigo
        {
            get { return _Codigo; }
            set { _Codigo = value; }
        }


        private List<DuplaKiosko> Capturas;

        public CapturasPrevias(List<DuplaKiosko> Capturas, string Texto)
        {
        
            InitializeComponent();
            this.Capturas = new List<DuplaKiosko>();

            TxtCaptura.Text = Texto;

            CmbCaptura.DataSource = null;
            this.Capturas.Insert(0, new DuplaKiosko() { Id = "0", Name = "Mi captura es correcta" });
            foreach (DuplaKiosko d in Capturas) {
                this.Capturas.Add(d);
            }

            CmbCaptura.DisplayMember = "Name";
            CmbCaptura.ValueMember = "Id";
            CmbCaptura.DataSource = this.Capturas;

            CmbCaptura.SelectedIndex = 0;

           

            _Codigo = Texto;
        }




        private void CapturasPrevias_Load(object sender, EventArgs e)
        {

        }

        private void CmbCaptura_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (CmbCaptura.SelectedIndex >= 0) {
                this._Codigo = ((DuplaKiosko)CmbCaptura.SelectedItem).Name;
                TxtCaptura.Text = _Codigo;
            }
            
        }
    }
}
