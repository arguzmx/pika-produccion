using ProcesadorPika.Modelo;
using ProcesadorPika.Servicios;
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
using static ProcesadorPika.Controles.VisorImagenes;
using System.Configuration;
using ProcesadorPika.Formas.Dialogos;
using System.Diagnostics;
using ProcesadorPika.pika.api;

namespace ProcesadorPika.Formas
{

    public partial class EditorCaja : Form
    {

        List<DuplaKiosko> CapturaExistente = new List<DuplaKiosko>();
        private UIConfig uic;
        private const string LOC_LABEL = "Localizado en: ";
        private const string PREV_LOC_LABEL = "Localizado previo en: ";
        private string PredictText = "";
        private string LastText = "";

        #region Setup

        public EditorCaja()
        {
            InitializeComponent();

            Templates = new List<TemplateInfo>();
            ServicioImagenes = new ServicioImagenes(Application.StartupPath);
            SetupTemplateWorker();

            this.KeyPreview = true;
            this.KeyPress += EditorCaja_KeyPress;

            txtCmbfilter.KeyUp += TxtCmbfilter_KeyUp;
            txtCmbfilter.KeyPress += TxtCmbfilter_KeyPress;
            txtCmbfilter.KeyDown += TxtCmbfilter_KeyDown;
            txtCmbfilter.GotFocus += TxtCmbfilter_GotFocus;

            TxtMetaExpediente.KeyUp += TxtMetaExpediente_KeyUp;
            TxtMetaExpediente.GotFocus += TxtMetaExpediente_GotFocus;
            TxtMetaExpediente.LostFocus += TxtMetaExpediente_LostFocus;
            LvRutasExpediente.MouseDown += LvRutasExpediente_MouseDown;


            splitContainer1.SplitterMoved += SplitContainer1_SplitterMoved;

            visorImagenes1.SplitterMoved += VisorImagenes1_SplitterMoved;
            visorImagenes1.OCRDone += VisorImagenes1_OCRDone;
            visorImagenes1.PageIndexChange += VisorImagenes1_PageIndexChange;
            visorImagenes1.ThumbDoubleClicked += VisorImagenes1_ThumbDoubleClicked;

            uic = ServicioAlmacenamiento.LoadUIConfig(Application.StartupPath);
            if (uic == null)
            {
                uic = new UIConfig();
            }

            this.SizeChanged += EditorCaja_SizeChanged;
            this.AutoSizeChanged += EditorCaja_AutoSizeChanged;

            this.LblInfoCaptura.Text = "";
            this.LblInfoCapturaPrevia.Text = "";

            splitContainer2.SplitterDistance = this.Width - (this.Width / 4);
        }

        private void VisorImagenes1_ThumbDoubleClicked(object sender, string e)
        {
            TxtMetaExpediente.Focus();
            buscando = true;
            TxtMetaExpediente.BackColor = System.Drawing.SystemColors.Info;
            
        }

        private void TxtMetaExpediente_LostFocus(object sender, EventArgs e)
        {
            //buscando = false;
            //TxtMetaExpediente.BackColor = System.Drawing.SystemColors.ControlLight;
        }

        private void VisorImagenes1_PageIndexChange(object sender, string e)
        {

        }

        private void VisorImagenes1_OCRDone(object sender, string e)
        {
            this.TxtMetaExpediente.Text = e.ToUpper();
            this.TxtMetaExpediente.Focus();
        }

        private void EditorCaja_AutoSizeChanged(object sender, EventArgs e)
        {
            try
            {


                if (uic.DistanciaSplitPrincipal != 0)
                {
                    splitContainer1.SplitterDistance = uic.DistanciaSplitPrincipal;
                }

             


                if (uic.DistanciaSplitMiniaturas != 0)
                {
                    visorImagenes1.SetSplitDistance(uic.DistanciaSplitMiniaturas);
                }
            }
            catch (Exception ex)
            {


            }
        }

        private void EditorCaja_SizeChanged(object sender, EventArgs e)
        {
            try
            {
                

                if (uic.DistanciaSplitPrincipal != 0) {
                    splitContainer1.SplitterDistance = uic.DistanciaSplitPrincipal;
                }

            

                if (uic.DistanciaSplitMiniaturas != 0)
                {
                    visorImagenes1.SetSplitDistance(uic.DistanciaSplitMiniaturas);
                }
            }
            catch (Exception ex)
            {
                
                
            }
        }

        private void SaveConfig()
        {
            ServicioAlmacenamiento.SaveUIConfig(uic, Application.StartupPath);
        }

        private void VisorImagenes1_SplitterMoved(object sender, SplitterEventArgs e)
        {
            uic.DistanciaSplitMiniaturas = e.X;
        }

        private void SplitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {
            uic.DistanciaSplitPrincipal = splitContainer1.SplitterDistance;

        }



        private void TxtMetaExpediente_GotFocus(object sender, EventArgs e)
        {
            TxtMetaExpediente.BackColor = System.Drawing.SystemColors.Info;
            buscando = true;
        }



        public void EstablecePredictivo(string texto, char stopChar)
        {

            string tmp = "";


            for (int i = 0; i < texto.Length; i++) {
                if (i < LastText.Length) {
                    if (texto[i] == LastText[i])
                    {
                        tmp += texto[i];
                    }
                    else {
                        break;
                    }
                }
            }

            if (tmp.Length >= 3)
            {
                if (tmp.IndexOf(stopChar) > 0) {
                    if (!tmp.EndsWith(stopChar.ToString()))
                    {
                        try
                        {
                            tmp = tmp.Substring(0, tmp.LastIndexOf(stopChar) + 1);
                        }
                        catch (Exception ex)
                        {

                            tmp = tmp.Substring(0, tmp.LastIndexOf(stopChar) );
                        }
                
                    }
                }
               
                PredictText = tmp;
                LastText = texto;
            }
            else {
                PredictText = "";
                LastText = texto;
            }
        }

        private void TxtMetaExpediente_KeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyCode.ToString().ToLower() == "return")
            {

                if (TxtMetaExpediente.Text.TrimEnd().TrimStart() != "")
                {

                    string path = (string)LvRutasExpediente.SelectedItems[0].Tag;
                    string id = this.cajaActual.Rutas.Where(x => x.Ruta == path).First().IdExpediente.ToString();

                    EstablecePredictivo(TxtMetaExpediente.Text, txtPredictChar.Text[0]);
                    AsignarNOmbreExpediente(TxtMetaExpediente.Text);
                    //buscando = false;
                    //TxtMetaExpediente.BackColor = System.Drawing.SystemColors.ControlLight;
                }
                else
                {
                    Program.MainForm.SetStatus("El nombre no puede estar vacío", Form1.EstadoMensaje.msg_warning);
                }

            }

            if (e.KeyCode == Keys.Escape)
            {
                TxtMetaExpediente.BackColor = System.Drawing.SystemColors.ControlLight;
                buscando = false;
            }
        }

        private void TxtCmbfilter_KeyDown(object sender, KeyEventArgs e)
        {
            //buscando = true;
            //if (e.KeyCode.ToString().ToLower() == "return") {
            //    if (AsignarExpediente()) {
            //        buscando = false;
            //    }
            //}
        }

        private void LvRutasExpediente_MouseDown(object sender, MouseEventArgs e)
        {
        }

        private void TxtCmbfilter_GotFocus(object sender, EventArgs e)
        {
            //buscando = true;
        }

        private void TxtCmbfilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void TxtCmbfilter_KeyUp(object sender, KeyEventArgs e)
        {
            buscando = false;
            MuestraExpedientesDisponibles();
        }

        private void EditorCaja_Load(object sender, EventArgs e)
        {

        }

        private bool buscando = false;

        private void EditorCaja_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!buscando) {


                switch (e.KeyChar)
                {
                   

                    case '1':
                        MarcaExpedienteOK();
                        SeleccionaExpedienteDelta(1);
                        break;

                    case '2':
                        //MarcaExpedienteIncorrecto();
                        //SeleccionaExpedienteDelta(1);
                        break;


                    case '3':
                        //AsignarExpediente();
                        break;


                    case '9':
                        SeleccionaExpedienteDelta(1);
                        break;

                    case '0':
                        SeleccionaExpedienteDelta(-1);
                        break;

                    case 'A':
                    case 'a':
                        visorImagenes1.Rleft();
                        break;


                    case 'D':
                    case 'd':
                        visorImagenes1.RRight();
                        break;

                    case 'E':
                    case 'e':
                        //AddExpediente();
                        break;

                    case 'I':
                    case 'i':
                        visorImagenes1.NivelZoom = TipoZoom.fit;
                        break;



                    case 'O':
                    case 'o':
                        visorImagenes1.NivelZoom = TipoZoom.h;
                        break;

                    case 'P':
                    case 'p':
                        visorImagenes1.NivelZoom = TipoZoom.w;
                        break;

                    case 'Q':
                    case 'q':
                        DividirFolder();
                        break;


                    case 'S':
                    case 's':
                        visorImagenes1.RFlip();
                        break;


                    case 'W':
                    case 'w':
                        UnirFolder();
                        break;

                    case 'z':
                    case 'Z':
                        this.visorImagenes1.SetSelectionMode();
                        break;

                    case 'V':
                    case 'v':
                        this.visorImagenes1.AlignTopL();
                        break;

                    case 'b':
                    case 'B':
                        this.visorImagenes1.AlignTopR();
                        break;

                    case 'm':
                    case 'M':
                        this.visorImagenes1.AlignBotR();
                        break;

                    case 'N':
                    case 'n':
                        this.visorImagenes1.AlignBotL();
                        break;

                    case '+':
                        NextPage();
                        break;

                    case '-':
                        PrevPage();
                        break;

                        
                }
            }
          

        }

        private void NextPage() {
            visorImagenes1.NextPage();
        }

        private void PrevPage()
        {
            visorImagenes1.PrevPage();
        }

        private void visorImagenes1_Load(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        #endregion

        private bool FisicoConciliado;
        private ServicioImagenes ServicioImagenes;
        private List<TemplateInfo> Templates;
        private SepararFolder WSepararFolder;
        private UnirFolder WUnirFolder;
        private CreaExpediente WCrearExpediente;
        private WindowEsperar WEsperar = new WindowEsperar();

        private bool DetectarPatch;
        public int Id { get; set; }

        private string Etapa;
        private RevisionCaja cajaActual;
        private CajaAgente currCaja;
        private string LocalDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        private void logLocalDir(string info ) {
            try
            {
                File.AppendAllText(LocalDir.TrimEnd('\\')  + "\\qa.txt", info + "\r\n");

            }
            catch (Exception ex)
            {

            }
        }

        public void SetCaja(CajaAgente c, string Etapa, bool forzarConciliado) {
            this.AddTemplate(TipoTemplate.patch1, TipoResolucion._300);
            this.currCaja = c;
            this.Etapa = Etapa;
            this.Text = "Editando " + c.CodigoInterno + "@" + c.IdHistorialProceso + "-" + c.IdInstanciaPlugin;
            this.lblCaja.Text = "Caja: " + c.CodigoInterno;
            this.Id = c.IdCaja;
            this.lblexpreportedos.Text = c.Expedientes.Count().ToString();
            this.lblTotalImagenes.Text = c.CantidadArchivos.ToString();
            this.visorImagenes1.clearConteo();
            c.CodigoInterno = c.CodigoInterno.Replace(" *", "");
            LblProcCaptura.Text = c.IdInstanciaPlugin.ToString();


            PredictText = "";
            LastText = "";

            //if (ConfigurationManager.AppSettings["DetectarPatch"] == "1")
            //{
            //    DetectarPatch = true;
            //}
            //else
            //{
            //    DetectarPatch = false;
            //}

            WEsperar.Texto = "Preparando caja";
            WEsperar.Show();

            Application.DoEvents();


            cajaActual = ServicioAlmacenamiento.LoadRevisionCaja(Application.StartupPath, c.IdCaja, c.CodigoInterno);

            this.CapturaExistente = new List<DuplaKiosko>();


            try
            {
                this.CapturaExistente = ApiService.CapturasExistentes((int)currCaja.IdCaja);
            }
            catch (Exception ex)
            {

                MessageBox.Show("Ocurrió un error al obtener la captura, cierre la caja y ábrala nuevamente", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
            
            if (cajaActual == null)
            {

                cajaActual = new RevisionCaja(c, Application.StartupPath);
                cajaActual.Save();

            }

            cajaActual.NombreLote = c.IdSitioLaboral;
            //Obtiene las rutas de bsuqueda de cajas/expedientes

            this.Cursor = Cursors.WaitCursor;
            CargaRutas();

            string rutaserror = "";
            foreach (string s in ObtieneRutas()) {
                try
                {
                    List<string> d = Directory.GetDirectories(s).ToList();
                }
                catch (Exception ex)
                {
                    rutaserror += s + "\r\n"; 
                    
                }
            }

            if (rutaserror != "")
            {
                MessageBox.Show($"No es posible acceder a \r\n{rutaserror}");

                this.Cursor = Cursors.Default;
                WEsperar.Hide();
                this.Close();
                return;
            }
           

            logLocalDir($"R='{c.CodigoInterno}'=" + cajaActual.Ruta);
            if (cajaActual.Ruta == "")
            {
                logLocalDir("Caja vacía");
                Program.MainForm.SetStatus("Localizando caja", Form1.EstadoMensaje.msg_warning);
                List<DuplaKiosko> Rutas = new List<DuplaKiosko>();

                logLocalDir($"Localizando caja {""}");
                bool preload = false;



                foreach (string s in ObtieneRutas())
                {

                  
                    if (!string.IsNullOrEmpty(cajaActual.NombreLote)) {
                        string tmpdir= Path.Combine(s, cajaActual.NombreLote, cajaActual.CodigoInterno);

                      
                        int count = 0;
                        while (count < 5) {
                            try
                            {
                                if (Directory.Exists(tmpdir))
                                {
                                    Rutas.Add(new DuplaKiosko() { Id = tmpdir, Name = "0" });
                                    preload = true;
                                    break;
                                }
                            }
                            catch (Exception ex)
                            {
                                logLocalDir(ex.ToString());
                                MessageBox.Show(ex.ToString());
                                System.Threading.Thread.Sleep(1500);

                            }
                            count++;
                        }
                    }
                   
                    if (preload) {
                        break;
                    }
          

                }

                if (!preload) {
                    if (MessageBox.Show("La ruta no fu encontrada ¿desea analizar todos los directorios?", 
                        "Advertencia", MessageBoxButtons.YesNo) == DialogResult.No) {
                        this.Cursor = Cursors.Default;
                        WEsperar.Hide();
                        this.Close();
                        return;

                    }

                }

                foreach (string s in ObtieneRutas())
                {

                    if (!preload)
                    {

                        logLocalDir($"Explorando{s}");
                        List<DuplaKiosko> temp = FindBoxPaths(s, cajaActual.CodigoInterno);
                        if (temp != null)
                        {
                            Rutas.AddRange(temp);
                        }
                    }
                }
                logLocalDir($"Rutas caja {Rutas.Count}");

                switch (Rutas.Count)
                {
                    case 1:
                        cajaActual.Ruta = Rutas[0].Id;
                        break;

                    case 0:
                        cajaActual.Ruta = "";
                        break;

                    default:
                        MessageBox.Show("La caja seleccionada tiene varias rutas elimine las no válidas y vuelva a abrir la caja. Las rutas se abriran al aceptar esta ventana.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        foreach (DuplaKiosko d in Rutas)
                        {
                            Process.Start("explorer.exe", d.Id);
                        }
                        this.Close();
                        break;
                }
            }



            ApiService.EstablecEstadoCaja((int)cajaActual.IdCaja, (short)EstadoCaja.ninguno);

            
            if (cajaActual.Ruta == "")
            {
              
                Program.MainForm.SetStatus("No pudo localizarse la caja", Form1.EstadoMensaje.msg_warning);
            }
            else
            {
                Program.MainForm.SetStatus("Caja encontrada en " + cajaActual.Ruta, Form1.EstadoMensaje.msg_warning);
 
                ComparaRutas();
  

                if (!cajaActual.ExpedientesPreasignados)
                {
                    AsignaExpedienteRuta();
                    cajaActual.ExpedientesPreasignados = true;
                    cajaActual.Save();
                }
                MuestraExpedientesDisponibles();
            }

            if (lblExpedientesFisicos.Text == lblexpreportedos.Text)
            {
                cajaActual.FisicoConciliado = true;
                cajaActual.Save();
            }
            else {

                MessageBox.Show("Los expedientes físicos no coinciden con los declarados, añada o elimine expedientes antes de comenzar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //if (forzarConciliado) {
                //    cajaActual.FisicoConciliado = true;
                //    cajaActual.Save();
                //}
                cajaActual.FisicoConciliado = false;
                cajaActual.Save();
            }

            this.FisicoConciliado = cajaActual.FisicoConciliado;

            ApiService.EstablecRutaCaja((int)cajaActual.IdCaja, cajaActual.Ruta);
 
            for (int i = 0; i < cajaActual.Rutas.Count; i++) {
                List<DuplaKiosko> existentes = CapturaExistente.
                    Where(x => x.Id == cajaActual.Rutas[i].IdExpediente.ToString()).ToList()
                    .Select(x=>new DuplaKiosko() { Id = x.Id, Name = x.Name.Split('|')[0] })
                    .ToList() ;

                List<DuplaKiosko> conteo = existentes.GroupBy(x => x.Name)
                    .Select(x => new DuplaKiosko() { Id = x.Key, Name = x.Count().ToString() })
                    .Where(x => int.Parse(x.Name) >= 2).ToList();

                //Todas las capturas coinciden
                if (conteo.Count == 1 && (int.Parse(conteo[0].Name) == existentes.Count))  {
                    cajaActual.Rutas[i].CodigoExpediente = conteo[0].Id;
                    cajaActual.Rutas[i].EstadoProceso = RevisionRuta.EstadoRuta.validado;
                }

                string locprevia = "";
                existentes = CapturaExistente.Where(x => x.Id == cajaActual.Rutas[i].IdExpediente.ToString()).ToList();
                foreach (DuplaKiosko d in existentes) {
                    if (d.Name.IndexOf("|") > 0) {
                        locprevia += d.Name.Split('|')[1] + ",";
                    }
                }
                locprevia = locprevia.TrimEnd(',');
                cajaActual.Rutas[i].LocalizacionPrevia = locprevia;
            }


 
            MuestraEstadoCaja();

            this.Cursor = Cursors.Default;
            WEsperar.Hide();

            SetUI(this.FisicoConciliado);


        }


        private void SetUI(bool fisicoConciliado) {

            toolStripButton3.Enabled = fisicoConciliado;
            toolStripButton6.Enabled = fisicoConciliado;
            tsbExpedienteOK.Enabled = fisicoConciliado;
            tsbExpeeitneIncorrecto.Enabled = fisicoConciliado;
            tsbAsignarExpediente.Enabled = fisicoConciliado;
            btnAutorizarfisico.Enabled = !fisicoConciliado;
            btnRecalc.Enabled = !fisicoConciliado;
        }




        #region Opraciones con folders

        private void tsbSplitFolder_Click(object sender, EventArgs e)
        {
         
        }

        private void DividirFolder() {
            RevisionRuta r = RutaSeleccionada();

            if (r != null)
            {
                string path = (string)LvRutasExpediente.SelectedItems[0].Tag;
                if (this.visorImagenes1.SelectedFile != "")
                {
                    this.Cursor = Cursors.WaitCursor;
                    SplitFolder(path, this.visorImagenes1.SelectedFile);

                    this.Cursor = Cursors.Default;
                }
                else
                {
                    Program.MainForm.SetStatus("No hay un archivo de imagen seleccionado", Form1.EstadoMensaje.msg_warning);
                }
            }
            else
            {
                Program.MainForm.SetStatus("No hay un folder seleccionado", Form1.EstadoMensaje.msg_warning);
            }
        }

        private RevisionRuta SplitFolder(string path, string file)
        {

            RevisionRuta r = null;
            if (this.WSepararFolder == null)
            {
                this.WSepararFolder = new SepararFolder();
            }

            this.WSepararFolder.Path = path;
            this.WSepararFolder.File = file;

            if (this.WSepararFolder.ShowDialog() == DialogResult.OK)
            {

                this.visorImagenes1.Clear();

                string ruta = ServicioImagenes.SplitFolderAtEnd(path, new FileInfo(file).Name, true, ServicioImagenes.SortMethod.alpha, ".JPG");


                if (ruta != "")
                {
                    RevisionRuta nuevoConteo = ObtieneRevisionRuta(path, ".JPG");
                    for (int i = 0; i < cajaActual.Rutas.Count; i++) {
                        if (cajaActual.Rutas[i].Ruta.ToLower()== path.ToLower()) {
                            cajaActual.Rutas[i].Paginas = nuevoConteo.Paginas;
                            break;
                        }
                    }

                    ExpedienteAgente ea = cajaActual.Expedientes.Where(x => x.Indice == (cajaActual.Rutas.Count + 1)).Take(1).SingleOrDefault();

                    if (ea != null)
                    {
                        r = ObtieneRevisionRuta(ruta, ".JPG");
                        r.IdExpediente = ea.IdExpediente;
                        cajaActual.Rutas.Add(r);
                    }
                    else {

                        MessageBox.Show("NO pudo asignarse el ID de expediente, contacte con el desarrollador", "ERROR GRAVE", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                  
                    cajaActual.Save();
                    MuestraEstadoCaja();
                    Program.MainForm.SetStatus("El folder ha sido dividido", Form1.EstadoMensaje.msg_ok);
                }
                else
                {
                    Program.MainForm.SetStatus("Error al dividir: " + ServicioImagenes.UltimoError, Form1.EstadoMensaje.msg_error);
                }
            }

            return r;

        }



        private void tsbJoinfOlder_Click(object sender, EventArgs e)
        {
         
        }

        private void UnirFolder() {
            RevisionRuta r = RutaSeleccionada();

            if (r != null)
            {
                string path = r.Ruta;
                JoinFolder(path);
            }
            else
            {
                Program.MainForm.SetStatus("No hay un folder seleccionado", Form1.EstadoMensaje.msg_warning);
            }
        }

        private void JoinFolder(string path)
        {
            if (this.WUnirFolder == null)
            {
                this.WUnirFolder = new UnirFolder();
            }

            this.WUnirFolder.SourcePath = path;
            this.WUnirFolder.setCajasDestino(getFolderNames());

            if (this.WUnirFolder.ShowDialog() == DialogResult.OK)
            {

                this.visorImagenes1.Clear();

                if (ServicioImagenes.JoinFoldersRenameNumeric(WUnirFolder.SourcePath, getFolderPathByName(WUnirFolder.DestPath), ServicioImagenes.SortMethod.alpha, ".JPG", true, true, WUnirFolder.DeletePatch))
                {
                    RevisionRuta r = ObtieneRevisionRuta(getFolderPathByName(WUnirFolder.DestPath), ".JPG");
                    cajaActual.RemovePath(WUnirFolder.SourcePath);
                    cajaActual.UpdatePathContent(r);
                    MuestraEstadoCaja();
                    Program.MainForm.SetStatus("El folder ha sido unido", Form1.EstadoMensaje.msg_ok);
                }
                else {
                    Program.MainForm.SetStatus("El no ha sido unido " + ServicioImagenes.UltimoError, Form1.EstadoMensaje.msg_ok);
                }

            }

        }




        #endregion

        #region Administración de operacion

        private void tsbAsignarExpediente_Click(object sender, EventArgs e)
        {
            
            AsignarExpediente();
        }


        private void tsbExpedienteOK_Click(object sender, EventArgs e)
        {

            MarcaExpedienteOK();
            SeleccionaExpedienteDelta(1);
        }

        private void tsbExpeeitneIncorrecto_Click(object sender, EventArgs e)
        {
            MarcaExpedienteIncorrecto();
            SeleccionaExpedienteDelta(1);
        }

        private bool AsignarNOmbreExpediente(string Nombre)
        {

            RevisionRuta r = RutaSeleccionada();


            if (r != null)
            {
                

                this.Cursor = Cursors.WaitCursor;
                r.CodigoExpediente = Nombre;
                r = cajaActual.ActualizaestadoRuta(r.Ruta, RevisionRuta.EstadoRuta.validado, "Validado", Nombre, visorImagenes1.SelectedFile);

                cajaActual.Save();
                ActualizaEstadoFolderUI(r);
              
                SeleccionaExpedienteDelta(+1);

                if ((PredictText != "") && ChkPredict.Checked)
                {
                    TxtMetaExpediente.Text = PredictText;
                    try
                    {
                        TxtMetaExpediente.SelectionStart = PredictText.Length;
                    }
                    catch (Exception ex)
                    {

                        TxtMetaExpediente.SelectionStart = PredictText.Length-1;
                    }
                  
                }
                else {
                    TxtMetaExpediente.Text = "";
                }

                if (RevisionFinalizada())
                {
                    this.Cursor = Cursors.Default;
                    FinalizarCaja();
                }

                TxtMetaExpediente.Focus();
                //buscando = true;
                this.Cursor = Cursors.Default;
                return true;


            }
            else
            {
                Program.MainForm.SetStatus("Debe seleccionar un folder", Form1.EstadoMensaje.msg_warning);
                return false;
            }
        }


        private bool AsignarExpediente()
        {
            buscando = false;
            if (!PermitirOperacionexpediente())
            {
                return false ;
            }

            RevisionRuta r = RutaSeleccionada();


            if (r != null)
            {
                int index = 0;

                ExpedienteAgente exp = OtieneExpedienteDisponible();
                if (exp != null)
                {
                    this.Cursor = Cursors.WaitCursor;
                    r.IdExpediente = exp.IdExpediente;
                    r.CodigoExpediente = exp.CodigoInterno;
                    r = cajaActual.ActualizaestadoRuta(r.Ruta, RevisionRuta.EstadoRuta.validado, "Validado");
                    cajaActual.Save();
                    ActualizaEstadoFolderUI(r);
                    index = cmbExpedientesDisponibles.SelectedIndex;
                    index--;
                    if (index < 0) {
                        index = 0;
                    }
                    MuestraExpedientesDisponibles();
                    SeleccionaExpedienteDelta(+1);

                 
                    try
                    {
                        cmbExpedientesDisponibles.Text = "";
                        txtCmbfilter.Text = "";
                        cmbExpedientesDisponibles.SelectedIndex = index;
                    }
                    catch (Exception)
                    {

                         
                    }
                   
                    if (RevisionFinalizada())
                    {
                        this.Cursor = Cursors.Default;
                        FinalizarCaja();
                    }

                    
                    this.Cursor = Cursors.Default;
                    return true;
                }
                else
                {
                    Program.MainForm.SetStatus("No ha seleccionado un expediente disponible", Form1.EstadoMensaje.msg_warning);
                    return false;
                }

            }
            else
            {
                Program.MainForm.SetStatus("Debe seleccionar un folder", Form1.EstadoMensaje.msg_warning);
                return false;
            }
        }

        private RevisionRuta RutaSeleccionada() {

            if (LvRutasExpediente.SelectedItems.Count > 0)
            {
                RevisionRuta r = cajaActual.Rutas.Where(x => x.Ruta == ((string)LvRutasExpediente.SelectedItems[0].Tag)).SingleOrDefault();

                return r;
            }
            else {
                return null;
            }
        }

 
        private const int COL_FOLDER_STATUS = 3;
        private const int COL_FOLDER_EXPEDIENTE = 2;
        private const int COL_FOLDER_FILECOUNT = 1;

        

        private void ActualizaEstadoFolderUI(RevisionRuta r) {
            int RevisadosOK = 0;
            int paginasTotales = 0;
            for (int i = 0; i < LvRutasExpediente.Items.Count; i++) {
                if (((string)LvRutasExpediente.Items[i].Tag) == r.Ruta) {
                    LvRutasExpediente.Items[i].SubItems[COL_FOLDER_FILECOUNT].Text = r.Paginas.Count.ToString();
                    LvRutasExpediente.Items[i].SubItems[COL_FOLDER_STATUS].Text = r.TextoEstadoProceso;
                    LvRutasExpediente.Items[i].SubItems[COL_FOLDER_EXPEDIENTE].Text = r.CodigoExpediente;
                  

                    switch (r.EstadoProceso) {
                        case RevisionRuta.EstadoRuta.validado:
                            LvRutasExpediente.Items[i].StateImageIndex = 1;
                            RevisadosOK++;
                            break;

                        case RevisionRuta.EstadoRuta.sin_expediente:
                            LvRutasExpediente.Items[i].StateImageIndex = 2;
                            break;

                        case RevisionRuta.EstadoRuta.multiples_parches:
                            LvRutasExpediente.Items[i].StateImageIndex = 4;
                            break;

                        default:
                            LvRutasExpediente.Items[i].StateImageIndex = 0;
                            break;
                    }
                }
            }


            foreach (RevisionRuta rr in cajaActual.Rutas)
            {
                paginasTotales += rr.Paginas.Count();
            }
                //lblTotalImagenes.Text = paginasTotales.ToString();

        }

        private bool RevisionFinalizada()
        {


            //if (lblExpedientesFisicos.Text != lblexpreportedos.Text) {
            //    MessageBox.Show("El numero reportado difiere del crudo, contacte al administrador", "Imposible finalizar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    return false;
            //}


            int RevisadosOK = 0;
            for (int i = 0; i < LvRutasExpediente.Items.Count; i++)
            {
                RevisionRuta r = cajaActual.Rutas.Where(x => x.Ruta == ((string)LvRutasExpediente.Items[i].Tag)).SingleOrDefault();
                if (r != null) {
                    switch (r.EstadoProceso)
                    {
                        case RevisionRuta.EstadoRuta.validado:
                            LvRutasExpediente.Items[i].StateImageIndex = 1;
                            RevisadosOK++;
                            break;

                        case RevisionRuta.EstadoRuta.sin_expediente:
                            LvRutasExpediente.Items[i].StateImageIndex = 2;
                            break;

                        case RevisionRuta.EstadoRuta.multiples_parches:
                            LvRutasExpediente.Items[i].StateImageIndex = 4;
                            break;

                        default:
                            LvRutasExpediente.Items[i].StateImageIndex = 0;
                            break;
                    }
                }

            }


            if (RevisadosOK == LvRutasExpediente.Items.Count)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        private void FinalizarCaja() {
            try
            {
                

                if (MessageBox.Show("Desea finalizar la caja en este momento", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) {
                    return;
                }

                this.WEsperar.Texto = "Finalizando caja " + cajaActual.CodigoInterno;
                this.WEsperar.Show();
                System.Threading.Thread.Sleep(250);
                Application.DoEvents();
                System.Threading.Thread.Sleep(250);
                this.Cursor = Cursors.WaitCursor;

                List<ActualizacionExpediente> updates = new List<ActualizacionExpediente>();
                int faltantesCaptura = 0;
                int indice = 0;
                foreach (RevisionRuta r in cajaActual.Rutas)
                {
                    indice++;
                    Program.MainForm.SetStatus($"Actualizando expediente {r.CodigoExpediente}", Form1.EstadoMensaje.msg_ok);
                    updates.Add(new ActualizacionExpediente() { IdExpediente = r.IdExpediente, Indice = indice, Codigo = r.CodigoExpediente, Path = r.Ruta, filecount = r.Paginas.Count, Localizacion = r.Localizacion });
                    if (string.IsNullOrEmpty(r.CodigoExpediente)) faltantesCaptura++;
                }

 
              
                if (faltantesCaptura > 0) {
                    this.Cursor = Cursors.Default;
                    this.WEsperar.Hide();
                    MessageBox.Show($"Hay {faltantesCaptura} expedientes sin datos capturados", "Error de captura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                Program.MainForm.SetStatus($"Actualizando expedientes {updates.Count}", Form1.EstadoMensaje.msg_ok);

                try
                {
                    EstadoCaptura r= ApiService.ActualizaIndiceExpedienteBulk(updates, (int)cajaActual.IdCaja , cajaActual.IdHistorialProceso , cajaActual.IdEstadoActual , cajaActual.IdInstanciaPlugin);
                    if (r != EstadoCaptura.Finalizada) {
                        string msg = "";
                        switch (r) {
                            case EstadoCaptura.Incompleta:
                                msg = "Los expedientes capturados no coinciden con los de la caja, verifique con el administrador";
                                break;

                            case EstadoCaptura.Inexistente:
                                msg = "El proceso de captura no existe en el servidor";
                                break;

                            default:
                                msg = "Error de captura desconocido, verifique con el administrador";
                                break;
                        }
                        this.Cursor = Cursors.Default;
                        this.WEsperar.Hide();
                        MessageBox.Show(msg, "Error de captura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    this.Cursor = Cursors.Default;
                    this.WEsperar.Hide();
                    logLocalDir(ex.ToString());
                    ShowWarning("Ocrurrió un error al actualizar, reintente la operación", "Error de comunicaciones");
                   
                    return;
                    
                }
                


                Program.MainForm.SetStatus($"Finalizando caja", Form1.EstadoMensaje.msg_ok);
                
                try
                {
                    //EstadoFinalizacion estado = EstadoFinalizacion.caja_invalida;
                 EstadoFinalizacion estado=   ApiService.FinalizarProcesoPlugin((int)cajaActual.IdCaja, AppCache.EmpleadoSesion.IdEmpleado,  this.Etapa, true, currCaja.IdInstanciaPlugin, currCaja.IdHistorialProceso, currCaja.IdEstadoActual);
                    string msg = "";
                    if (estado != EstadoFinalizacion.finalizado)
                    {
                        switch (estado)
                        {
                            case EstadoFinalizacion.caja_invalida:
                                msg = "Caja no válida";
                                break;

                            case EstadoFinalizacion.caja_novalida_empleado:
                                msg = "La caja no está asignad al empleado";
                                break;

                            case EstadoFinalizacion.empelado_inexistente:
                                msg = "Empleado inexistente";
                                break;

                            case EstadoFinalizacion.error_sistema:
                                msg = "Error de sistema, cosulte con el administrador";
                                break;

                            default:
                                msg = "Error de sistema, cosulte con el administrador";
                                break;
                        }
                        this.Cursor = Cursors.Default;
                        this.WEsperar.Hide();
                        MessageBox.Show(msg, "Error de captura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                    else {


                        ServicioAlmacenamiento.EliminaCaja(Application.StartupPath, cajaActual.IdCaja, cajaActual.CodigoInterno);
                    }
                    
                }
                catch (Exception ex)
                {
                    this.Cursor = Cursors.Default;
                    this.WEsperar.Hide();
                    ShowWarning("Ocrurrió un error al actualizar, reintente la operación", "Error de comunicaciones");
                    return;

                }

                this.Cursor = Cursors.Default;
                this.WEsperar.Hide();

                MessageBox.Show("La caja ha sido finaliza", "Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                this.WEsperar.Hide();
                MessageBox.Show("Ocurrió un error al finalizar, verifique la conexión a internet e intente de nuevo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


        private void ShowWarning(string info, string title) {
            MessageBox.Show(info, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


        private void MarcaExpedienteOK() {

            if (!PermitirOperacionexpediente())
            {
                return;
            }

            RevisionRuta r = RutaSeleccionada();
            if (r != null)
            {
                if (r.IdExpediente != 0)
                {
                    this.Cursor = Cursors.WaitCursor;
                    r = cajaActual.ActualizaestadoRuta(r.Ruta, RevisionRuta.EstadoRuta.validado, "Validado");
                    cajaActual.Save();
                    ActualizaEstadoFolderUI(r);

                    if (RevisionFinalizada()) {
                        this.Cursor = Cursors.Default;
                        FinalizarCaja();

                        this.Cursor = Cursors.Default;
                        this.WEsperar.Hide();
                    }

                    this.Cursor = Cursors.Default;
                }
                else {
                    Program.MainForm.SetStatus("El folder no tiene un expediente asignado", Form1.EstadoMensaje.msg_warning);
                }


            }
            else {
                Program.MainForm.SetStatus("Debe seleccionar un folder", Form1.EstadoMensaje.msg_warning);
            }

        }

        private void MarcaExpedienteIncorrecto()
        {

            if (!PermitirOperacionexpediente())
            {
                return;
            }

            RevisionRuta r = RutaSeleccionada();
            if (r != null)
            {

                if (r != null)
                {
                    this.Cursor = Cursors.WaitCursor;
                    r = cajaActual.ActualizaestadoRuta(r.Ruta, RevisionRuta.EstadoRuta.sin_expediente, "Sin Expediente");
                    cajaActual.Save();
                    ActualizaEstadoFolderUI(r);
                    MuestraExpedientesDisponibles();
                    Program.MainForm.SetStatus("El folder ha sido marcado como incorrecto", Form1.EstadoMensaje.msg_ok);
                    this.Cursor = Cursors.Default;
                }
                else
                {
                    Program.MainForm.SetStatus("El folder no tiene un expediente asignado", Form1.EstadoMensaje.msg_warning);
                }
            }
            else
            {
                Program.MainForm.SetStatus("Debe seleccionar un folder", Form1.EstadoMensaje.msg_warning);
            }

        }


        private bool PermitirOperacionexpediente() {
            if (!this.FisicoConciliado)
            {
                MessageBox.Show("Debe conciliar el físico de la caja", "Adveretencia", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                
            }
            return this.FisicoConciliado;
        }

        private ExpedienteAgente OtieneExpedienteDisponible() {
            if (cmbExpedientesDisponibles.ComboBox.SelectedItem != null)
            {
                return (ExpedienteAgente)cmbExpedientesDisponibles.ComboBox.SelectedItem;
            }
            else {
                return null;
            }
        }

        private void MuestraExpedientesDisponibles() {
            cmbExpedientesDisponibles.ComboBox.DataSource = null;
            cmbExpedientesDisponibles.ComboBox.DropDownStyle = ComboBoxStyle.DropDown;
            cmbExpedientesDisponibles.Items.Clear();
            cmbExpedientesDisponibles.ComboBox.DisplayMember = "CodigoInterno";
            cmbExpedientesDisponibles.ComboBox.ValueMember = "IdExpediente";

            for (int i = cajaActual.Expedientes.Count - 1; i >= 0; i--) {
                 
                if (cajaActual.Rutas.Where(x => x.IdExpediente == cajaActual.Expedientes[i].IdExpediente).SingleOrDefault() == null)
                {
                    if (txtCmbfilter.Text == "")
                    {
                        cmbExpedientesDisponibles.ComboBox.Items.Add(cajaActual.Expedientes[i]);
                    }
                    else {
                        if (cajaActual.Expedientes[i].CodigoInterno.ToLower().IndexOf(txtCmbfilter.Text.ToLower()) >= 0) {
                            cmbExpedientesDisponibles.ComboBox.Items.Add(cajaActual.Expedientes[i]);
                        }
                    }
                   
                }
            }

            if (cmbExpedientesDisponibles.Items.Count > 0) {
                cmbExpedientesDisponibles.SelectedIndex = 0;
            }

            
        }

        private void MuestraEstadoCaja() {


            
            LblRutaCaja.Text = this.cajaActual.Ruta;

            switch ((EstadoCaja)this.cajaActual.Estado) {
                case EstadoCaja.incompleta:
                    lblestadoCaja.Text = "Incompleta";
                    break;

                case EstadoCaja.inexistente:
                    lblestadoCaja.Text = "Inexistente";
                    break;

                case EstadoCaja.mal_digitalizada :
                    lblestadoCaja.Text = "Mal digitalizada";
                    break;

                case EstadoCaja.ninguno:
                    lblestadoCaja.Text = "Correcta";
                    break;

                case EstadoCaja.otro:
                    lblestadoCaja.Text = "Otro defecto";
                    break;

            }

            LvRutasExpediente.Items.Clear();
            int total = 0;
            foreach (RevisionRuta r in cajaActual.Rutas.OrderBy(x=>x.Ruta).ToList()) {


                ListViewItem li = new ListViewItem(r.Nombre);
                li.Tag = r.Ruta;
                switch (r.EstadoProceso) {
                    case RevisionRuta.EstadoRuta.validado:
                        li.StateImageIndex = 1;

                        break;

                    case RevisionRuta.EstadoRuta.sin_expediente:
                        li.StateImageIndex = 2;
                        break;

                    case RevisionRuta.EstadoRuta.multiples_parches:
                        li.StateImageIndex = 4;
                        break;

                    default:
                        li.StateImageIndex = 0;
                        break;
                }

                li.SubItems.Add(new ListViewItem.ListViewSubItem(li, r.Paginas.Count.ToString()));
                li.SubItems.Add(new ListViewItem.ListViewSubItem(li, r.CodigoExpediente.ToString()));
                li.SubItems.Add(new ListViewItem.ListViewSubItem(li, r.TextoEstadoProceso));
                li.SubItems.Add(new ListViewItem.ListViewSubItem(li, r.Paginas.Count.ToString()));
                total += r.Paginas.Count;
                LvRutasExpediente.Items.Add(li);

                //template_oWorker.RunWorkerAsync();
            }
            //this.lblTotalImagenes.Text = total.ToString();


        }


        private void AsignaExpedienteRuta()
        {


            int i = 0;
            foreach (ExpedienteAgente e in cajaActual.Expedientes)
            {
                if (cajaActual.Rutas.Count > i)
                {
                    cajaActual.Rutas[i].IdExpediente = e.IdExpediente;
                    cajaActual.Rutas[i].CodigoExpediente = e.CodigoInterno;
                }
                i++;
            }
            cajaActual.Save();
        }

        private void ComparaRutas()
        {

            Program.MainForm.SetStatus("Analizando directorio", Form1.EstadoMensaje.msg_warning);
            List<string> Directorios = new List<string>();


            foreach (string d in Directory.GetDirectories(cajaActual.Ruta).ToList())
            {
                Directorios.Add(d.ToLower());
            }

            this.lblExpedientesFisicos.Text = Directorios.Count.ToString();

            List<RevisionRuta> ToAdd = new List<RevisionRuta>();
            List<RevisionRuta> ToDelete = new List<RevisionRuta>();

            foreach (string d in Directorios)
            {
                RevisionRuta r = cajaActual.Rutas.Where(x => x.Ruta == d).SingleOrDefault();
                if (r == null)
                {
                    Program.MainForm.SetStatus("Añadiendo ruta " + d, Form1.EstadoMensaje.msg_warning);
                    ToAdd.Add(ObtieneRevisionRuta(d, ".JPG"));
                }
            }

            foreach (RevisionRuta r in cajaActual.Rutas)
            {
                if (Directorios.IndexOf(r.Ruta) < 0)
                {
                    ToDelete.Add(r);
                }
            }

            List<RevisionRuta> temp = new List<RevisionRuta>();
            foreach (RevisionRuta r in cajaActual.Rutas)
            {
                RevisionRuta rr = ToDelete.Where(x => x.Ruta == r.Ruta).SingleOrDefault();
                if (rr == null)
                {
                    temp.Add(r);
                }
            }

            foreach (RevisionRuta r in ToAdd)
            {
                temp.Add(r);
            }

            cajaActual.Rutas = temp;
            cajaActual.Save();

        }

        private RevisionRuta ObtieneRevisionRuta(string Path, string Extension)
        {
            DirectoryInfo di = new DirectoryInfo(Path);
            RevisionRuta tempr = new RevisionRuta() { Ruta = Path, Nombre = di.Name };
            List<string> files = new List<string>();  //Directory.GetFiles(Path, "*" + Extension).ToList();

            int indice = 1;
            foreach (string s in files)
            {
                FileInfo Fi = new FileInfo(s);

                tempr.Paginas.Add(new RevisionPagina() { NombreArchivo = Fi.Name, FullPath = Fi.FullName, Indice = indice });
                indice++;
            }

            return tempr;
        }


        private void LvRutasExpediente_SelectedIndexChanged(object sender, EventArgs e)
        {
            buscando = false;
            if (LvRutasExpediente.SelectedItems.Count > 0)
            {
                
                cmbExpedientesDisponibles.SelectedIndex = -1;
                cmbExpedientesDisponibles.Text = "";


                string path = (string)LvRutasExpediente.SelectedItems[0].Tag;
                RevisionRuta r = this.cajaActual.Rutas.Where(x => x.Ruta == path).First();
                string file = r.LocalizacionPrevia;
                if (file.Length > 0) {
                    if (file.IndexOf(',') > 0) {
                        List<string> files = file.Split(',').ToList();
                        file = files[0].TrimStart().TrimEnd();
                    }
                }

                this.visorImagenes1.LoadFromPath(path, ".JPG", this.cajaActual.IdCaja, file);
                
                tslExpediente.Text = r.CodigoExpediente;
                TxtMetaExpediente.Text = this.cajaActual.Rutas.Where(x => x.Ruta == path).First().CodigoExpediente;

                LblInfoCapturaPrevia.Text = "";
                LblInfoCaptura.Text = "";
                if (r.Localizacion != "") {
                    LblInfoCaptura.Text = $"{LOC_LABEL}{r.Localizacion}";
                } else {
                    LblInfoCaptura.Text = $"Sin localizar";
                };
                if (r.LocalizacionPrevia != "") LblInfoCapturaPrevia.Text = $"{PREV_LOC_LABEL}{r.LocalizacionPrevia}";
            }

        }

        private void TsRotateLeft_Click(object sender, EventArgs e)
        {
            visorImagenes1.Rleft();
        }

        private void toolStrTsRotateRightipButton4_Click(object sender, EventArgs e)
        {
            visorImagenes1.RRight();
        }

        private void Tsotat180_Click(object sender, EventArgs e)
        {
            visorImagenes1.RFlip();
        }




        #endregion


        #region Rutas de busqueda

        private void toolStripButton1_Click_1(object sender, EventArgs e)
        {
            this.openFileDialog1.CheckFileExists = false;
            this.openFileDialog1.CheckPathExists = true;
            this.openFileDialog1.FileName = "dir.txt";
            this.openFileDialog1.InitialDirectory = Application.StartupPath;
            if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileInfo fi = new FileInfo(this.openFileDialog1.FileName);
                string path = fi.DirectoryName;


                LvPaths.Items.Add(new ListViewItem(path));

                ServicioAlmacenamiento.SaveRutas(ObtieneRutas(), Application.StartupPath, this.cajaActual.IdProyecto.ToString());

            }


        }



        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (LvPaths.SelectedItems.Count > 0)
            {
                LvPaths.Items.RemoveAt(LvPaths.SelectedIndices[0]);
                ServicioAlmacenamiento.SaveRutas(ObtieneRutas(), Application.StartupPath, this.cajaActual.IdProyecto.ToString());
            }
        }


        private void CargaRutas()
        {
            LvPaths.Items.Clear();
            List<string> l = ServicioAlmacenamiento.LoadRutas(Application.StartupPath, this.cajaActual.IdProyecto.ToString());
            foreach (string s in l)
            {
                LvPaths.Items.Add(new ListViewItem(s));
            }
        }

        private List<string> ObtieneRutas()
        {
            List<string> l = new List<string>();
            for (int i = 0; i < LvPaths.Items.Count; i++)
            {
                l.Add(LvPaths.Items[i].Text);
            }
            return l;
        }

        private string EncuentraRutaCaja(string CodigoCaga)
        {
            if (ObtieneRutas().Count() == 0)
            {
                Program.MainForm.SetStatus("No hay rutas  para localizarse la caja", Form1.EstadoMensaje.msg_warning);
                return "";
            }

            string ruta = "";
            foreach (string s in ObtieneRutas())
            {
                Program.MainForm.SetStatus("Buscando en " + s, Form1.EstadoMensaje.msg_warning);
                System.Diagnostics.Debug.Print("S=" + s.TrimEnd('\\') + "\\" + CodigoCaga);


                string dircaja = s.TrimEnd('\\') + "\\" + CodigoCaga;

                if (Directory.Exists(dircaja))
                {

                    if (Directory.GetDirectories(dircaja).Length > 0)
                    {

                        ruta = dircaja + "\\";
                        break;
                    }

                }

            }

            return ruta;
        }


        private int ContarJpgs(string path)
        {
            int conteo = 0;

            //conteo = Directory.GetFiles(path, "*.jpg").Length;
            //if (conteo >= 2)
            //{
            //    conteo = conteo - 2;
            //}

            //foreach (string dir in Directory.GetDirectories(path))
            //{
            //    conteo = conteo + ContarJpgs(dir);
            //}

            return conteo;
        }


        private List<DuplaKiosko> FindBoxPaths(string basepath, string caja)
        {
            

            List<DuplaKiosko> paths = new List<DuplaKiosko>();

            if (basepath.ToUpper().IndexOf("RECYCLE.BIN") > 0)
            {
                return paths;
            }

            if (basepath.ToUpper().IndexOf("SYSTEM VOLUME INFORMATION") > 0)
            {
                return paths;
            }

                       
            string testpath = basepath.TrimEnd('\\') + "\\" + caja;

            if (Directory.Exists(testpath))
            {
                
                paths.Add(new DuplaKiosko() { Id = testpath, Name = this.ContarJpgs(testpath).ToString() });

            }

            try
            {
                List<string> dirs = Directory.GetDirectories(basepath).ToList();
                foreach (string d in dirs)
                {
                    if(d.IndexOf("\\00")<0)
                    {
                        List<DuplaKiosko> subdirs = FindBoxPaths(d, caja);

                        if (subdirs != null)
                        {
                            paths.AddRange(subdirs);
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                 
            }
                


            
            return paths;
        }



        #endregion




        //------------------------------------------------------------------------------------
        //------------------------------------------------------------------------------------
        //------------------------------------------------------------------------------------




        private void TsbSearchBoxPath_Click(object sender, EventArgs e)
        {

        }




        #region Reconocimiento formas

        public void AddTemplate(TipoTemplate Tipo, TipoResolucion Resolucion)
        {
            string nombre = "";
            string res = "";
            switch (Tipo)
            {
                case TipoTemplate.patch1:
                    nombre = "Patch1";
                    break;
            }

            switch (Resolucion)
            {
                case TipoResolucion._300:
                    res = "300";
                    break;
            }
            ServicioImagenes.CrearTemplate(nombre, res);
        }


        private BackgroundWorker template_oWorker;

        private void SetupTemplateWorker()
        {
       
            template_oWorker = new BackgroundWorker();
            template_oWorker.DoWork += Template_oWorker_DoWork;
            template_oWorker.ProgressChanged += Template_oWorker_ProgressChanged;
            template_oWorker.RunWorkerCompleted += Template_oWorker_RunWorkerCompleted;
            template_oWorker.WorkerReportsProgress = true;
            template_oWorker.WorkerSupportsCancellation = true;
        }


        private void Template_oWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            System.Diagnostics.Debug.Print("Finalizado");
        }

        private void Template_oWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            for (int i = 0; i < LvRutasExpediente.Items.Count; i++)
            {
                LvRutasExpediente.Invoke((MethodInvoker)delegate
                {
                    if (((string)LvRutasExpediente.Items[i].Tag).ToUpper() == this.currentAnalysisPath.ToUpper())
                    {

                        if (e.ProgressPercentage != 100)
                        {
                            LvRutasExpediente.Items[i].SubItems[COL_FOLDER_STATUS].Text = $"{e.ProgressPercentage}% analizado";
                        }
                        else {
                            LvRutasExpediente.Items[i].SubItems[COL_FOLDER_STATUS].Text = "Análisis finalzado";
                        }


                    }

                });
            }

        }



        private void UpdateFolderStatus(RevisionFolder Revision) {
            for (int i = 0; i < LvRutasExpediente.Items.Count; i++) {

                LvRutasExpediente.Invoke((MethodInvoker)delegate {
                    if (((string)LvRutasExpediente.Items[i].Tag).ToUpper() == Revision.Path.ToUpper())
                    {
                        string warning = "Análisis finalzado";
                        if (Revision.PathcFiles.Count == 0)
                        {
                            warning = "Sin patch";
                        }
                        else
                        {
                            if (Revision.PathcFiles.Count > 1)
                            {
                                warning = "Multiples patch en: ";
                                foreach (string p in Revision.PathcFiles)
                                {
                                    warning += p + ",";
                                }
                                warning = warning.TrimEnd(',');
                            }
                        }


                        LvRutasExpediente.Items[i].SubItems[COL_FOLDER_FILECOUNT].Text = Revision.FileCount.ToString();

                        LvRutasExpediente.Items[i].SubItems[COL_FOLDER_STATUS].Text = warning;

                    }
                });


            }
        }


        string currentAnalysisPath = "";
        private void Template_oWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            //System.Diagnostics.Debug.Print("Procesando " + _Caja.Vinculos.Count.ToString());
            //RevisionFolder Revision;

            //foreach (VinculoCrudo vinculo in _Caja.Vinculos) {

            //    string ruta = vinculo.Path;
            //    this.currentAnalysisPath = vinculo.Path;
            //    System.Diagnostics.Debug.Print("Procesando " + ruta);
            //    Revision = ServicioAlmacenamiento.LoadRevisionFolder(Application.StartupPath, this._Caja.IdCaja.ToString(), ruta);

            //    if (Revision != null)
            //    {
            //        System.Diagnostics.Debug.Print("DONE " + ruta);
            //        template_oWorker.ReportProgress(100);

            //    }
            //    else {

            //        System.Diagnostics.Debug.Print("START " + ruta);
            //        List<string> files = Directory.GetFiles(ruta, "*.jpg").ToList();
            //        Revision = new RevisionFolder(ruta);
            //        Revision.FileCount = files.Count;

            //        int total = files.Count;
            //        int i = 0;
            //        int percent;
            //        int samples = 0;
            //        string ocrtext = "";
            //        String DictPath = Application.StartupPath.TrimEnd('\\') + "\\Templates\\ocr\\";

            //        if (DetectarPatch) {

            //            foreach (string s in files)
            //            {
            //                FileInfo fi = new FileInfo(s);

            //                if (fi.Length < 200000)
            //                {
            //                    TemplateCercano t = ServicioImagenes.ObtieneTipoDocumento(s);

            //                    if (t.Confidence > 85)
            //                    {
            //                        System.Diagnostics.Debug.Print("PATCH  " + s);
            //                        Revision.PathcFiles.Add(s);
            //                    }
            //                    else
            //                    {
            //                        if (samples < 0)
            //                        {
            //                            string tmp = ServicioImagenes.OCRImagen(s, "SPA", DictPath);
            //                            if (tmp != "")
            //                            {
            //                                ocrtext += tmp;
            //                                samples++;
            //                            }
            //                        }
            //                    }

            //                }

            //                i++;
            //                percent = (int)(((double)i / (double)total) * 100);
            //                template_oWorker.ReportProgress(percent);

            //                if (template_oWorker.CancellationPending)
            //                {
            //                    System.Diagnostics.Debug.Print($"Cancelando");
            //                    e.Cancel = true;
            //                    return;
            //                }

            //            }

            //            Revision.OCR = ocrtext;
            //        }


            //        ServicioAlmacenamiento.SaveRevisionFolder(Revision, Application.StartupPath, this._Caja.IdCaja.ToString());
            //        System.Diagnostics.Debug.Print("END " + ruta);


            //    }

            //    UpdateFolderStatus(Revision);
            //    template_oWorker.ReportProgress(100);
            //}

            //template_oWorker.ReportProgress(100);
        }


        public void CancelTemplateWorker()
        {
            if (template_oWorker.IsBusy)
            {
                template_oWorker.CancelAsync();
            }
        }





        #endregion

        private string getFolderSeleccionado() {

            if (LvRutasExpediente.SelectedItems.Count > 0)
            {
                string path = (string)LvRutasExpediente.SelectedItems[0].Tag;
                return path;

            }

            return "";
        }


        private List<string> getFolderNames()
        {
            List<string> lista = new List<string>();
            for (int i = 0; i < LvRutasExpediente.Items.Count; i++) {
                lista.Add(new FileInfo((string)LvRutasExpediente.Items[i].Tag).Name);
            }

            return lista;
        }

        private string getFolderPathByName(string Name)
        {
            string folder = "";
            for (int i = 0; i < LvRutasExpediente.Items.Count; i++)
            {
                if (new FileInfo((string)LvRutasExpediente.Items[i].Tag).Name.ToUpper() == Name) {
                    folder = (string)LvRutasExpediente.Items[i].Tag;
                    break;
                }
            }

            return folder;
        }





        private void tsbFolderOK_Click(object sender, EventArgs e)
        {

        }

        private void tsAddExpediente_Click(object sender, EventArgs e)
        {

            AddExpediente();
        }

        private void AddExpediente() {

            if (!PermitirOperacionexpediente())
            {
                return;

            }

            if (!cajaActual.RevisadoCompleto()) {
                MessageBox.Show("Debe revisar todos los expedientes\r\n y marcarlos como correctos o incurrectos", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (this.WCrearExpediente == null)
            {
                this.WCrearExpediente = new CreaExpediente();
            }

            this.WCrearExpediente.IdCaja = cajaActual.IdCaja;
            this.WCrearExpediente.ClearText(cmbExpedientesDisponibles.Text);

            if (this.WCrearExpediente.ShowDialog() == DialogResult.OK)
            {
                if (this.WCrearExpediente.Expediente != null)
                {
                    //cajaActual.Expedientes.Add( this.WCrearExpediente.Expediente);
                    //cajaActual.Save();
                    MuestraExpedientesDisponibles();
                }
                else {

                }
            }

        }

        private void tsbNextExp_Click(object sender, EventArgs e)
        {
            SeleccionaExpedienteDelta(+1);
        }

        private void tsbanteriorExp_Click(object sender, EventArgs e)
        {
            SeleccionaExpedienteDelta(-1);
        }

        private void SeleccionaExpedienteDelta(int delta) {

            if (LvRutasExpediente.Items.Count > 0)
            {

                if (LvRutasExpediente.SelectedItems.Count > 0)
                {
                    int i = LvRutasExpediente.SelectedIndices[0];
                    i = i + (delta);

                    if (i < 0) { i = LvRutasExpediente.Items.Count - 1; };
                    ;
                    if (i >= LvRutasExpediente.Items.Count) { i = 0; };

                    LvRutasExpediente.SelectedItems.Clear();
                    LvRutasExpediente.Items[i].Selected = true;
                    LvRutasExpediente.EnsureVisible(i);
                }
                else
                {
                    LvRutasExpediente.Items[0].Selected = true;
                    LvRutasExpediente.EnsureVisible(0);
                }

            }

            

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (!PermitirOperacionexpediente()) {
                return;
            }

            if (RevisionFinalizada()) {
                FinalizarCaja();
            }
        }

        private void ShiftExpedienteUp_Click(object sender, EventArgs e)
        {
           
        }

        private void ShiftExpedienteDown_Click(object sender, EventArgs e)
        {
          
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            SaveConfig();
        }

        private void btnZoomAll_Click(object sender, EventArgs e)
        {
           
        }

        private void btnZoomW_Click(object sender, EventArgs e)
        {
           
        }

        private void btnZoomH_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            PrevPage();
        }

        private void pnelInfo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tsbfindBarcodes_Click(object sender, EventArgs e)
        {
            this.WEsperar.Texto = "Analizando parches múltiples ";
            this.WEsperar.Show();
          
            this.Cursor = Cursors.WaitCursor;

            BuscarParches();

            this.Cursor = Cursors.Default;
            this.WEsperar.Hide();
        }


        private void BuscarParches() {
            List<RevisionRuta> parches = new List<RevisionRuta>();

            for (int i = 0; i < LvRutasExpediente.Items.Count; i++) {
                RevisionRuta r = cajaActual.Rutas.Where(x => x.Ruta == ((string)LvRutasExpediente.Items[i].Tag)).SingleOrDefault();
                System.Diagnostics.Debug.Print(r.Ruta);

                this.WEsperar.Texto = $"Analizando parches múltiples ({i+1}/{LvRutasExpediente.Items.Count})";

                List<string> files = Directory.GetFiles(r.Ruta, "*.jpg").ToList();
                int index = 0;

                foreach (string s in files) {
                    System.Diagnostics.Debug.Print(s);
                    index++;
                    Application.DoEvents();
                    if (index > 2) {
                        FileInfo fi = new FileInfo(s);
                        System.Diagnostics.Debug.Print(">>>" + s);
                        if (fi.Length < 200000)
                        {
                            System.Diagnostics.Debug.Print(s);
                            TemplateCercano t = ServicioImagenes.ObtieneTipoDocumento(s);

                            if (t.Confidence > 85)
                            {
                                parches.Add(r);
                            }
                            
                        }
                    }
                }
            }

            foreach (RevisionRuta r in parches) {
                RevisionRuta rcopia = cajaActual.ActualizaestadoRuta(r.Ruta, RevisionRuta.EstadoRuta.multiples_parches , "Parches múltiples");
                cajaActual.Save();
                ActualizaEstadoFolderUI(r);
                MuestraExpedientesDisponibles();
            }

        }

        private void btnRecalc_Click(object sender, EventArgs e)
        {
            ServicioAlmacenamiento.EliminaCaja(Application.StartupPath, cajaActual.IdCaja, cajaActual.CodigoInterno);
            SetCaja(this.currCaja, this.Etapa, false);

            //ComparaRutas();
            //cajaActual.FisicoConciliado = false;
            //if (lblExpedientesFisicos.Text == lblexpreportedos.Text)
            //{
            //    cajaActual.FisicoConciliado = true;

            //}

            //cajaActual.Save();
            //this.FisicoConciliado = cajaActual.FisicoConciliado;



            //SetUI(this.FisicoConciliado);
        }

        private void btnAutorizarfisico_Click(object sender, EventArgs e)
        {
            ServicioAlmacenamiento.EliminaCaja(Application.StartupPath, cajaActual.IdCaja, cajaActual.CodigoInterno);
            SetCaja(this.currCaja, this.Etapa, true);
        }

        private void ShiftExpedienteUpTodos_Click(object sender, EventArgs e)
        {
            cajaActual.ShiftExpedientes(-1, true,0);
            MuestraEstadoCaja();
        }

        private void ShiftExpedienteDowntodos_Click(object sender, EventArgs e)
        {
            cajaActual.ShiftExpedientes(1, true,0);
            MuestraEstadoCaja();
        }

        private void ShiftExpedienteUpSeleccion_Click(object sender, EventArgs e)
        {
         
            if (LvRutasExpediente.SelectedItems.Count > 0)
            {
                int index = LvRutasExpediente.SelectedIndices[0];
                cajaActual.ShiftExpedientes(-1, false, index);
                MuestraEstadoCaja();
                MuestraExpedientesDisponibles();
                LvRutasExpediente.EnsureVisible(index);
                LvRutasExpediente.Items[index].Selected = true;
            }

           
        }

        private void ShiftExpedienteDownSeleccion_Click(object sender, EventArgs e)
        {
           
            if (LvRutasExpediente.SelectedItems.Count > 0)
            {
                int index = LvRutasExpediente.SelectedIndices[0];
                cajaActual.ShiftExpedientes(1, false, index);
                MuestraEstadoCaja();
                MuestraExpedientesDisponibles();
                LvRutasExpediente.Items[index].Selected = true;
                LvRutasExpediente.EnsureVisible(index);
            }
          
        }

        private void txtCmbfilter_Click(object sender, EventArgs e)
        {

        }

        private void cmbExpedientesDisponibles_Click(object sender, EventArgs e)
        {
            //buscando = true;
        }

        private void aLaHojaIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            visorImagenes1.NivelZoom = TipoZoom.fit;
        }

        private void altoOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            visorImagenes1.NivelZoom = TipoZoom.h;
        }

        private void anchoPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            visorImagenes1.NivelZoom = TipoZoom.w;
        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            ServicioAlmacenamiento.EliminaCaja(Application.StartupPath, cajaActual.IdCaja, cajaActual.CodigoInterno);
            SetCaja(this.currCaja, this.Etapa, true);
        }

        private void inexistenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetEstadoCaja(EstadoCaja.inexistente);
        }

        private void incompletaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetEstadoCaja(EstadoCaja.incompleta);
        }

        private void malDigitalizadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetEstadoCaja(EstadoCaja.mal_digitalizada);
        }

        private void otroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetEstadoCaja(EstadoCaja.otro);
        }

        public enum EstadoCaja {
            ninguno=0, inexistente=1, incompleta=2, mal_digitalizada=3, otro=10
        }

        private void SetEstadoCaja(EstadoCaja estado) {
            try
            {
                ApiService.EstablecEstadoCaja((int)cajaActual.IdCaja, (short)estado);
                this.cajaActual.Estado = (short)estado;
                this.cajaActual.Save();
                MuestraEstadoCaja();
                MessageBox.Show("La caja ha sido actualizada", "Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowWarning("Ocrurrió un error al actualizar, reintente la operación", "Error de comunicaciones");
                return;

            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SetEstadoCaja(EstadoCaja.ninguno);
        }

        private void dividirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DividirFolder();
        }

        private void unirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UnirFolder();
        }

        private void LblRutaCaja_Click(object sender, EventArgs e)
        {
            
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (LblRutaCaja.Text != "") {
                Process.Start("explorer.exe", LblRutaCaja.Text);
            }
            
        }

        private void SplitDocsMetadata_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void TxtMetaExpediente_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void TsbAddExpediente_Click(object sender, EventArgs e)
        {
            bool updated = false;
            this.Cursor = Cursors.WaitCursor;
            this.WEsperar.Texto = "Adicionando 1 expediente a " + cajaActual.CodigoInterno;
            this.WEsperar.Show();
            Application.DoEvents();
            System.Threading.Thread.Sleep(250);
            Application.DoEvents();
            try
            {
                List<DuplaKiosko> l= ApiService.AdicionarExpediente((int)cajaActual.IdCaja);
                updated = true;
            }
            catch (Exception ex)
            {
                Program.MainForm.SetStatus($"Error al adicionar expediente {ex.Message}", Form1.EstadoMensaje.msg_error);
              
            }

            if (updated) {
                ServicioAlmacenamiento.EliminaCaja(Application.StartupPath, cajaActual.IdCaja, cajaActual.CodigoInterno);
                currCaja.Expedientes = ApiService.ObtieneExpedientesCaja(currCaja.IdCaja).ToArray();
                SetCaja(this.currCaja, this.Etapa, true);
            }

            this.Cursor = Cursors.Default;
            this.WEsperar.Hide();
        }

        private void TsbDelExpediente_Click(object sender, EventArgs e)
        {
            bool updated = false;
            this.Cursor = Cursors.WaitCursor;
            this.WEsperar.Texto = "Eliminando 1 expediente a " + cajaActual.CodigoInterno;
            this.WEsperar.Show();
            Application.DoEvents();
            System.Threading.Thread.Sleep(250);
            Application.DoEvents();
            try
            {
                List<DuplaKiosko> l = ApiService.EliminarExpediente((int)cajaActual.IdCaja);
                updated = true;
            }
            catch (Exception ex)
            {
                Program.MainForm.SetStatus($"Error al eliminar expediente {ex.Message}", Form1.EstadoMensaje.msg_error);

            }

            if (updated)
            {
                ServicioAlmacenamiento.EliminaCaja(Application.StartupPath, cajaActual.IdCaja, cajaActual.CodigoInterno);
                currCaja.Expedientes = ApiService.ObtieneExpedientesCaja(currCaja.IdCaja).ToArray();
                SetCaja(this.currCaja, this.Etapa, true);
            }

            this.Cursor = Cursors.Default;
            this.WEsperar.Hide();

        }

        private void toolStripButton8_Click(object sender, EventArgs e)
        {
            NextPage();
        }

        private void toolStripButton5_Click_1(object sender, EventArgs e)
        {

        }

        private void toolStripButton5_Click_2(object sender, EventArgs e)
        {
            this.visorImagenes1.SetSelectionMode();
        }

        private void TsbAligTopL_Click(object sender, EventArgs e)
        {
            this.visorImagenes1.AlignTopL();
        }

        private void TsbAligTopR_Click(object sender, EventArgs e)
        {
            this.visorImagenes1.AlignTopR();
        }

        private void TsbAligBotR_Click(object sender, EventArgs e)
        {
            this.visorImagenes1.AlignBotR();
        }

        private void TsbAligBotL_Click(object sender, EventArgs e)
        {
            this.visorImagenes1.AlignBotL();
        }
    }
}
