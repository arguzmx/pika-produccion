namespace ProcesadorPika.Controles
{
    partial class VisorImagenes
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.thumbnailEx1 = new GdPicture.ThumbnailEx();
            this.gdViewer = new GdPicture.GdViewer();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.thumbnailEx1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gdViewer);
            this.splitContainer1.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel2_Paint);
            this.splitContainer1.Size = new System.Drawing.Size(1212, 678);
            this.splitContainer1.SplitterDistance = 404;
            this.splitContainer1.TabIndex = 0;
            // 
            // thumbnailEx1
            // 
            this.thumbnailEx1.AllowDropFiles = false;
            this.thumbnailEx1.AllowMoveItems = false;
            this.thumbnailEx1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.thumbnailEx1.CheckBoxes = false;
            this.thumbnailEx1.CheckBoxesMarginLeft = 0;
            this.thumbnailEx1.CheckBoxesMarginTop = 0;
            this.thumbnailEx1.DisplayAnnotations = true;
            this.thumbnailEx1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.thumbnailEx1.HotTracking = false;
            this.thumbnailEx1.Location = new System.Drawing.Point(0, 0);
            this.thumbnailEx1.LockGdViewerEvents = false;
            this.thumbnailEx1.MultiSelect = false;
            this.thumbnailEx1.Name = "thumbnailEx1";
            this.thumbnailEx1.PauseThumbsLoading = false;
            this.thumbnailEx1.PreloadAllItems = true;
            this.thumbnailEx1.Size = new System.Drawing.Size(404, 678);
            this.thumbnailEx1.TabIndex = 2;
            this.thumbnailEx1.ThumbnailBackColor = System.Drawing.Color.Gray;
            this.thumbnailEx1.ThumbnailSize = new System.Drawing.Size(64, 64);
            this.thumbnailEx1.Load += new System.EventHandler(this.thumbnailEx1_Load);
            // 
            // gdViewer
            // 
            this.gdViewer.AnimateGIF = false;
            this.gdViewer.BackColor = System.Drawing.Color.Black;
            this.gdViewer.BackgroundImage = null;
            this.gdViewer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.gdViewer.ContinuousViewMode = true;
            this.gdViewer.Cursor = System.Windows.Forms.Cursors.Default;
            this.gdViewer.DisplayQuality = GdPicture.DisplayQuality.DisplayQualityBicubicHQ;
            this.gdViewer.DisplayQualityAuto = false;
            this.gdViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gdViewer.DocumentAlignment = GdPicture.ViewerDocumentAlignment.DocumentAlignmentMiddleCenter;
            this.gdViewer.DocumentPosition = GdPicture.ViewerDocumentPosition.DocumentPositionMiddleCenter;
            this.gdViewer.EnabledProgressBar = true;
            this.gdViewer.EnableMenu = true;
            this.gdViewer.EnableMouseWheel = true;
            this.gdViewer.ForceScrollBars = false;
            this.gdViewer.ForceTemporaryModeForImage = false;
            this.gdViewer.ForceTemporaryModeForPDF = false;
            this.gdViewer.ForeColor = System.Drawing.Color.Black;
            this.gdViewer.Gamma = 1F;
            this.gdViewer.HQAnnotationRendering = true;
            this.gdViewer.IgnoreDocumentResolution = false;
            this.gdViewer.KeepDocumentPosition = false;
            this.gdViewer.Location = new System.Drawing.Point(0, 0);
            this.gdViewer.LockViewer = false;
            this.gdViewer.MagnifierHeight = 90;
            this.gdViewer.MagnifierWidth = 160;
            this.gdViewer.MagnifierZoomX = 2F;
            this.gdViewer.MagnifierZoomY = 2F;
            this.gdViewer.MouseButtonForMouseMode = GdPicture.MouseButton.MouseButtonLeft;
            this.gdViewer.MouseMode = GdPicture.ViewerMouseMode.MouseModePan;
            this.gdViewer.MouseWheelMode = GdPicture.ViewerMouseWheelMode.MouseWheelModeZoom;
            this.gdViewer.Name = "gdViewer";
            this.gdViewer.OptimizeDrawingSpeed = false;
            this.gdViewer.PdfDisplayFormField = true;
            this.gdViewer.PdfEnableLinks = true;
            this.gdViewer.PDFShowDialogForPassword = true;
            this.gdViewer.RectBorderColor = System.Drawing.Color.Black;
            this.gdViewer.RectBorderSize = 1;
            this.gdViewer.RectIsEditable = true;
            this.gdViewer.RegionsAreEditable = true;
            this.gdViewer.ScrollBars = true;
            this.gdViewer.ScrollLargeChange = ((short)(50));
            this.gdViewer.ScrollSmallChange = ((short)(1));
            this.gdViewer.SilentMode = true;
            this.gdViewer.Size = new System.Drawing.Size(804, 678);
            this.gdViewer.TabIndex = 0;
            this.gdViewer.Zoom = 1D;
            this.gdViewer.ZoomCenterAtMousePosition = false;
            this.gdViewer.ZoomMode = GdPicture.ViewerZoomMode.ZoomMode100;
            this.gdViewer.ZoomStep = 25;
            this.gdViewer.Load += new System.EventHandler(this.gdViewer_Load);
            // 
            // VisorImagenes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "VisorImagenes";
            this.Size = new System.Drawing.Size(1212, 678);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

    



        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private GdPicture.ThumbnailEx thumbnailEx1;
        private GdPicture.GdViewer gdViewer;
    }
}
