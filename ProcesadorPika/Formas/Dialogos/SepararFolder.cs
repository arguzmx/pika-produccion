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
namespace ProcesadorPika.Formas
{
    public partial class SepararFolder : Form
    {
        public SepararFolder()
        {
            InitializeComponent();
        }

        private string _Path;

        public string Path
        {
            get { return _Path; }
            set { _Path = value;
                lblFolderOrigen.Text = new DirectoryInfo(value).Name;
            }
        }


        private string _File;

        public string File
        {
            get { return _File; }
            set { _File = value;
                lblArchivoOrigen.Text = new FileInfo(value).Name;
            }
        }



        private void btnOK_Click(object sender, EventArgs e)
        {
             this.Close();
        }

        private void SepararFolder_Load(object sender, EventArgs e)
        {

        }
    }
}
