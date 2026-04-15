using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GdPicture;
using System.IO;
using ProcesadorPika.Modelo;
using ProcesadorPika.Servicios;

namespace ProcesadorPika.Controles
{



   
    public partial class VisorImagenes : UserControl
    {

        private List<ConteoPagina> HistorialPaginas;

        public delegate void SplitterMovedHandler(object sender, SplitterEventArgs e);

        public event SplitterMovedHandler SplitterMoved;

        public delegate void OCRDoneHandler(object sender, string e);

        public event OCRDoneHandler OCRDone;


        public delegate void PageIndexChangeHandler(object sender, string e);

        public event PageIndexChangeHandler PageIndexChange;


        public delegate void ThumbDoubleClickedHandler(object sender, string e);

        public event ThumbDoubleClickedHandler ThumbDoubleClicked;

        private GdPictureImaging g;
        public void SetSelectionMode()
        {
            gdViewer.MouseMode = ViewerMouseMode.MouseModeAreaSelection;
        }

        protected virtual void OnThumbDoubleClicked(string e)
        {
            if (ThumbDoubleClicked != null)
                ThumbDoubleClicked(this, e);
        }

        protected virtual void OnOCRDone(string e)
        {
            if (OCRDone != null)
                OCRDone(this, e);
        }

        protected virtual void OnPageIndexChange(string e)
        {
            if (PageIndexChange != null)
                PageIndexChange(this, e);
        }

        public void AlignTopR() {
            this.gdViewer.DocumentAlignment = ViewerDocumentAlignment.DocumentAlignmentTopRight;
        }

        public void AlignBotR()
        {
            this.gdViewer.DocumentAlignment = ViewerDocumentAlignment.DocumentAlignmentBottomRight;
        }

        public void AlignTopL()
        {
            this.gdViewer.DocumentAlignment = ViewerDocumentAlignment.DocumentAlignmentTopLeft;
        }

        public void AlignBotL()
        {
            this.gdViewer.DocumentAlignment = ViewerDocumentAlignment.DocumentAlignmentBottomLeft;
        }


        protected virtual void OnSplitterMoved(SplitterEventArgs e)
        {
            if (SplitterMoved != null)
                SplitterMoved(this, e);
        }

        #region Setup



        private const string GDILIC = "411897669724499821116142492193218";
        private string CurrentPath = "";
        private int CurrentItemIdx = 0;
        private string Path;
        private string Extension;
        private long IdCaja = 0;


        private string _SelectedFile;

        public string SelectedFile
        {
            get { return _SelectedFile; }
            set { _SelectedFile = value; }
        }


        private void DoOCR(int x, int y, int w, int h) {
        
            g.OCRTesseractReinit();
            g.OCRTesseractSetPassCount(1);
            string ocr = "";

            int id = g.CreateGdPictureImageFromFile(CurrentPath);
            if (id != 0)
            {
                g.SetROI(x, y, w, h);

                ocr = g.OCRTesseractDoOCR(id, "spa", Application.StartupPath, "");
                g.ReleaseGdPictureImage(id);

            }
            

            if (ocr != "")
            {
                OnOCRDone(ocr);
            }
           
        

        }

        public VisorImagenes()
        {
            InitializeComponent();

            HistorialPaginas = new List<ConteoPagina>();
            thumbnailEx1.SetLicenseNumber(GDILIC);
            gdViewer.SetLicenseNumber(GDILIC);
            thumbnailEx1.ItemClicked += ThumbnailEx1_ItemClicked;
            splitContainer1.SplitterMoved += SplitContainer1_SplitterMoved;
            gdViewer.MouseUp += GdViewer_MouseUp;
            gdViewer.AfterZoomChange += GdViewer_AfterZoomChange;

            g = new GdPictureImaging();
            g.SetLicenseNumber(GDILIC);

        }


        private double MyZoom=0;
        private void GdViewer_AfterZoomChange()
        {
            MyZoom = gdViewer.Zoom;
        }

        private void GdViewer_MouseUp(object sender, MouseEventArgs e)
        {
         
            if (gdViewer.MouseMode == ViewerMouseMode.MouseModeAreaSelection) {
           
                if (gdViewer.IsRect()) {
                    int x=-1;
                    int y = -1;
                    int w = -1;
                    int h = -1;
                    gdViewer.GetRectCoordinatesOnDocument(ref x,  ref y,  ref w, ref h);
                    if (x != -1) {
                        DoOCR(x, y, w, h);
                      
                    }

                }

                gdViewer.MouseMode = ViewerMouseMode.MouseModePan;
            }
        }

        private void SplitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {
            this.OnSplitterMoved(new SplitterEventArgs(splitContainer1.SplitterDistance, splitContainer1.SplitterDistance, splitContainer1.SplitterDistance, splitContainer1.SplitterDistance));
        }


        #endregion

        public void SetSplitDistance(int d) {
            if (d > 0) {
                splitContainer1.SplitterDistance = d;
            }
        }


        public void Clear() {
            this.thumbnailEx1.ClearAllItems();
            this.gdViewer.Clear();
        }

        #region Thumbnails e imagen principal

        public void clearConteo() {
            HistorialPaginas.Clear();
        }

        private void UpdateConteo(int P) {
            for (int i = 0; i < HistorialPaginas.Count; i++) {
                if (HistorialPaginas[i].Pagina == P.ToString()) {
                    HistorialPaginas[i].Cantidad = HistorialPaginas[i].Cantidad + 1;
                    return;
                }
            }

            ConteoPagina cp = new ConteoPagina() { Cantidad = 0, Pagina = P.ToString() };
            HistorialPaginas.Add(cp);
        }


        private int GetFrecPagina() {
            int i = 0;
            if (HistorialPaginas.Count > 0) {
                ConteoPagina cp =HistorialPaginas.OrderByDescending(x => x.Cantidad).Take(1).SingleOrDefault();
                if (cp != null) return int.Parse (cp.Pagina);
            }
            return i;
        }

        private void ThumbnailEx1_ItemClicked(int Idx, MouseButton Button)
        {
            FileInfo fi = new FileInfo(this.thumbnailEx1.GetItemFileSource(Idx));
            OnPageIndexChange($"{fi.Name}");
            UpdateConteo(Idx);

            CurrentItemIdx = Idx;
            CurrentPath = this.thumbnailEx1.GetItemFileSource(Idx);
            _SelectedFile = CurrentPath;
            ShowImage(this.thumbnailEx1.GetItemFileSource(Idx));

        }

        public enum TipoZoom {
            fit=0, w=1, h=2
        }

        private TipoZoom _NivelZoom = VisorImagenes.TipoZoom.w;

        public TipoZoom NivelZoom
        {
            get { return _NivelZoom ; }
            set { _NivelZoom = value;
                switch (value)
                {
                    case TipoZoom.fit:
                        gdViewer.SetZoomFitViewer();
                        
                        break;

                    case TipoZoom.h:
                        gdViewer.SetZoomHeightViewer();
                        break;

                    case TipoZoom.w:
                        gdViewer.SetZoomWidthViewer();
                        break;
                }
                MyZoom = gdViewer.Zoom;
            }
        }

        public void NextPage()
        {


            int index = 0;
            if (this.thumbnailEx1.ItemCount > 0)
            {
                for (int i = 0; i < this.thumbnailEx1.ItemCount; i++)
                {
                    if (this.thumbnailEx1.GetItemSelectState(i))
                    {
                        index = i + 1;
                        break;
                    }
                }
            }

            if (index >= this.thumbnailEx1.ItemCount)
            {
                index = this.thumbnailEx1.ItemCount - 1;
            }

            this.thumbnailEx1.SelectItem(index);
            ShowImage(this.thumbnailEx1.GetItemFileSource(index));
        }

        public void PrevPage()
        {
            int index = 0;
            if (this.thumbnailEx1.ItemCount > 0)
            {
                for (int i = 0; i < this.thumbnailEx1.ItemCount; i++)
                {
                    if (this.thumbnailEx1.GetItemSelectState(i))
                    {
                        index = i - 1;
                        break;
                    }
                }
            }

            if (index <0)
            {
                index = 0;
            }

            this.thumbnailEx1.SelectItem(index);
            ShowImage(this.thumbnailEx1.GetItemFileSource(index)); 
        }

        private int SetImageIndex(string path) {
            int idx = 0;

            for (int i = 0; i < this.thumbnailEx1.ItemCount; i++) {
                if (this.thumbnailEx1.GetItemFileSource(i).ToLower() == path.ToLower()) {
                    this.thumbnailEx1.SelectItem(i); 
                }
            }

            return idx;
        }

        private void ShowImage(string path)
        {

            this.OnThumbDoubleClicked("");

            FileInfo fi = new FileInfo(path);
            _SelectedFile = fi.Name;

            this.CurrentPath = path;

            gdViewer.DisplayFromFile(path);
            if (MyZoom != 0)
            {
                gdViewer.Zoom = MyZoom;
            }
            else
            {
                switch (_NivelZoom)
                {
                    case TipoZoom.fit:
                        gdViewer.SetZoomFitViewer();
                        break;

                    case TipoZoom.h:
                        gdViewer.SetZoomHeightViewer();
                        break;

                    case TipoZoom.w:
                        gdViewer.SetZoomWidthViewer();
                        break;
                }
            }

            SetImageIndex(path);
        }

       
        public void LoadFromPath(string Path, string Extension, long IdCaja, string FileName)
        {

            _SelectedFile = "";
            this.IdCaja = IdCaja;
            CurrentPath = "";
            CurrentItemIdx = 0;
            this.Extension = Extension.TrimStart('.');
            this.Path = Path;
            thumbnailEx1.PreloadAllItems = true;
            thumbnailEx1.LoadFromDirectory(Path, false, "*." + Extension.TrimStart('.'));
           
            try
            {

                
                string img = "";
                if (FileName == "")
                {
                    int previsto = GetFrecPagina();
                    if (previsto != 0)
                    {
                        try
                        {
                            img = Directory.GetFiles(Path, "*." + Extension.TrimStart('.'))[previsto];
                        }
                        catch (Exception  ex)
                        {
                            img = "";
                        }
                    }


                    if (img == "") {
                        img = Directory.GetFiles(Path, "*." + Extension.TrimStart('.'))[0];
                        FileInfo fi = new FileInfo(img);

                        img = "";
                        if (fi.Length < 200000)
                        {
                            img = Directory.GetFiles(Path, "*." + Extension.TrimStart('.'))[2];
                        }
                        else
                        {
                            img = Directory.GetFiles(Path, "*." + Extension.TrimStart('.'))[0];

                        }
                    }
                    

                }
                else {
                    img = System.IO.Path.Combine(Path, FileName);
                    if (!File.Exists(img)) {
                        img = Directory.GetFiles(Path, "*." + Extension.TrimStart('.'))[0];
                    }
                }


                if (img != "") {
                    this.ShowImage(img);
                }

                

            }
            catch (Exception ex)
            {

            }
           

        }


        private void Rotate(float angle)
        {
      
            if (CurrentPath != "")
            {
       
                int id = g.CreateGdPictureImageFromFile(CurrentPath);
                if (id != 0)
                {
                    g.RotateAngle(id, angle);
                    g.SaveAsJPEG(id, CurrentPath, 90);
                    g.ReleaseGdPictureImage(id);
                }

     
                ShowImage(CurrentPath);

                this.thumbnailEx1.ReloadThumbnails();
            }

        }

        public void Rleft()
        {
            Rotate(-90);
        }


        public void RRight()
        {
            Rotate(90);
        }


        public void RFlip()
        {
            Rotate(180);
        }


        private void Thumbnail_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void thumbnailEx1_Load(object sender, EventArgs e)
        {

        }

        private void gdViewer_Load(object sender, EventArgs e)
        {

        }
        #endregion


    }
}
