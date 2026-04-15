using ProcesadorPika.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProcesadorPika.Formas
{
    public partial class UnirFolder : Form
    {



        public UnirFolder()
        {
            InitializeComponent();
        }

        private string _SourcePath;

        public string SourcePath
        {
            get { return _SourcePath; }
            set { _SourcePath = value;
                lblFolderOrigen.Text = new DirectoryInfo(value).Name;
            }
        }


        private string _DestPath;

        public string DestPath
        {
            get { return _DestPath; }
            set { _DestPath = value; }
        }

        private posicionImagen _Posicion;

        public posicionImagen Posicion
        {
            get { return _Posicion; }
            set { _Posicion = value; }
        }


        private bool _DeletePatch;

        public bool DeletePatch
        {
            get { return _DeletePatch; }
            set { _DeletePatch = value; }
        }

        public void setCajasDestino(List<string> lista) {
            CmbDestino.Items.Clear();
            CmbDestino.ValueMember = "Key";
            CmbDestino.DisplayMember = "Texto";
            List<Par> Pares = new List<Par>();
            foreach (string s in lista) {
                System.Diagnostics.Debug.Print(s);
                if (s.ToUpper() != lblFolderOrigen.Text.ToUpper()) {
                    CmbDestino.Items.Add(new Par() { Key = s, Texto = s });
                }
                
            }
            

            if (CmbDestino.Items.Count > 0)
            {
                btnOK.Enabled = true;
                CmbDestino.SelectedIndex = 0;
                DestPath = ((Par)CmbDestino.SelectedItem).Key;
            }
            else {
                btnOK.Enabled = false;
            }

            List<Par> Pos = new List<Par>();
            CmbPOsicion.Items.Clear();
            CmbPOsicion.ValueMember = "Key";
            CmbPOsicion.DisplayMember = "Texto";

            CmbPOsicion.Items.Add(new Par() { Key = posicionImagen.final.GetHashCode().ToString(), Texto = "Al final" });
            CmbPOsicion.Items.Add(new Par() { Key = posicionImagen.inicio.GetHashCode().ToString(), Texto = "Al inicio" });
            
            CmbPOsicion.SelectedIndex = 0;
            _DeletePatch = false;
            _Posicion = posicionImagen.final;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {


            this.Close();
        }

        private void UnirFolder_Load(object sender, EventArgs e)
        {

        }

        private void CmbPOsicion_SelectedIndexChanged(object sender, EventArgs e)
        {
            Posicion = (posicionImagen)(int.Parse(((Par)CmbPOsicion.SelectedItem).Key));
        }

        private void CmbDestino_SelectedIndexChanged(object sender, EventArgs e)
        {
            DestPath = ((Par)CmbDestino.SelectedItem).Key;
        }

        private void ChkRremovePatch_CheckedChanged(object sender, EventArgs e)
        {
            this._DeletePatch = ChkRremovePatch.Checked;
        }
    }
}
