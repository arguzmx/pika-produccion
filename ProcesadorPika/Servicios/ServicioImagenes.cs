using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GdPicture;
using System.IO;
using System.Collections.Specialized;

namespace ProcesadorPika.Servicios
{
    public class TemplateCercano
    {
        public TemplateCercano() {
            Confidence = 0;
            TemplateName = "";
        }

        public double Confidence { get; set; }

        public string TemplateName { get; set; }



    }


    public class ServicioImagenes : IDisposable
    {
        private const string GDILIC = "411897669724499821116142492193218";
        private GdPictureImaging g;
        private string _AppPath = "";

        private StringDictionary Templates;

        public string UltimoError { get; set; }

        public enum SortMethod {
            alpha = 1, date = 2
        }

        public ServicioImagenes(string AppPath)
        {
            g = new GdPictureImaging();
            g.SetLicenseNumber(GDILIC);
            _AppPath = AppPath;
            Templates = new StringDictionary();
        }

        public void Dispose()
        {
            g.Dispose();

        }

        public string OCRImagen(string Path, string OCRLang, string OCRDictPath)
        {
            string ocr = "";



            int id = g.CreateGdPictureImageFromFile(Path);
            if (id != 0)
            {
                if (!g.IsBlank(id)) {
                    g.OCRTesseractReinit();
                    ocr = g.OCRTesseractDoOCR(id, OCRLang, OCRDictPath, "");
                    g.OCRTesseractClear();
                    g.ReleaseGdPictureImage(id);
                }
            }

            return ocr;

        }


        public TemplateCercano ObtieneTipoDocumento(string ImagePath)
        {
            TemplateCercano doc = new TemplateCercano();
            int id = 0;
            id = g.ADRGetCloserTemplateForFile(ImagePath);

            if (id > 0)
            {
                doc.Confidence = g.ADRGetLastConfidence();
                doc.TemplateName = Templates[id.ToString()];

            }


            return doc;
        }

        public void CrearTemplate(string Nombre, string Resolucion)
        {
            if (!Templates.ContainsValue(Nombre + "_" + Resolucion))
            {

                int id = g.ADRCreateTemplateEmpty();

                string dir = _AppPath.TrimEnd('\\') + "\\Templates\\" + Nombre + "\\" + Resolucion + "\\";
                foreach (string s in Directory.GetFiles(dir))
                {
                    int imgid = g.CreateGdPictureImageFromFile(s);
                    if (imgid > 0)
                    {
                        g.ADRAddGdPictureImageToTemplate(id, imgid);
                        g.ReleaseGdPictureImage(imgid);
                    }
                }

                Templates.Add(id.ToString(), Nombre + "_" + Resolucion);
            }
        }


        public bool ExisteTemplate(string Nombre, string Resolucion)
        {
            if (Templates.ContainsValue(Nombre + "_" + Resolucion))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public bool JoinFoldersRenameNumeric(string FolderFrom, string FolderTo, SortMethod Ordernamiento, string Extension, bool AtEnd, bool DeleteFromFolder, bool RemovePatch) {

            List<RenameFolderResult> folders = new List<RenameFolderResult>();
                 
            Extension = "." + Extension.TrimStart('.');
            List<FileInfo> aFrom = GetDirContent(FolderFrom, Extension, Ordernamiento);
            int index = 1;

            FolderTo = FolderTo.TrimEnd('\\') + "\\";

            //El renombrado en en dos pasos paa evirta colision de nombres
            index = AtEnd ? 1 : aFrom.Count + 1;

            if (RemovePatch && !AtEnd) {
                index = index - 2;
            }

            List<FileInfo> aTo = GetDirContent(FolderTo, Extension, Ordernamiento);
            foreach (FileInfo fi in aTo) {
                File.Move(fi.FullName, fi.Directory.FullName.TrimEnd('\\') + "\\" + "tmp_" + index.ToString().PadLeft(8, '0') + Extension);
                index++;
            }

            aTo = GetDirContent(FolderTo, Extension, Ordernamiento);
            foreach (FileInfo fi in aTo)
            {
                File.Move(fi.FullName, fi.Directory.FullName.TrimEnd('\\') + "\\" + fi.Name.Replace("tmp_", ""));
            }


            //Copia en la posicion adecuada
            index = AtEnd ? aTo.Count + 1 : 1;
            int patchcount = 0;
            bool allowInsert = false;

            if (!RemovePatch) {
                allowInsert = true;
            }


            foreach (FileInfo fi in aFrom)
            {
                if (RemovePatch) {
                    patchcount++;

                    System.Diagnostics.Debug.Print("++++++++++++++++++++++++");
                    if (patchcount > 2) {
                        allowInsert = true;
                    }
                }

                if (allowInsert) {
                    System.Diagnostics.Debug.Print("Filing");
                    if (DeleteFromFolder)
                    {
                        System.Diagnostics.Debug.Print(fi.FullName + "\t-M>\t" + FolderTo + index.ToString().PadLeft(8, '0') + Extension);
                        File.Move(fi.FullName, FolderTo + index.ToString().PadLeft(8, '0') + Extension);
                    }
                    else
                    {
                        System.Diagnostics.Debug.Print(fi.FullName + "\t-C>\t" + FolderTo + index.ToString().PadLeft(8, '0') + Extension);
                        File.Copy(fi.FullName, FolderTo + index.ToString().PadLeft(8, '0') + Extension);
                    }

                    index++;
                }

            }


            if (DeleteFromFolder) {
                Directory.Delete(FolderFrom, true);
            }


            return true;
        }


        /// <summary>
        /// Divide el folder y regresa la nuevo ruta
        /// </summary>
        /// <param name="SourcePath"></param>
        /// <param name="StartingFile"></param>
        /// <param name="AddPatch"></param>
        /// <param name="Ordernamiento"></param>
        /// <param name="Extension"></param>
        /// <returns></returns>
        public string SplitFolderAtEnd(string SourcePath, string StartingFile, bool AddPatch, SortMethod Ordernamiento, string Extension)
        {
            this.UltimoError = "";
            try
            {
                DirectoryInfo di = new DirectoryInfo(SourcePath);
                int folder;
                int index = 0;
                string DestPath = "";
                List<string> dirs = Directory.GetDirectories(new DirectoryInfo(SourcePath).Parent.FullName).ToList();

                foreach (string d in dirs)
                {
                    string name = new DirectoryInfo(d).Name;
                    if (int.TryParse(name, out folder))
                    {
                        if (folder > index)
                        {
                            index = folder;
                        }
                    }
                }


                folder = index + 1;

                DestPath = di.Parent.FullName.TrimEnd('\\') + "\\" + folder.ToString().PadLeft(8, '0');

                return SplitFolder(SourcePath, DestPath, StartingFile, AddPatch, Ordernamiento, Extension);

            }
            catch (Exception ex)
            {
                this.UltimoError = ex.Message;
                return "";
            }


        }


        public string SplitFolder(string SourcePath, string DestPath, string StartingFile, bool AddPatch, SortMethod Ordernamiento, string Extension) {

            try
            {
                DestPath = DestPath.TrimEnd('\\') + "\\";
                Extension = "." + Extension.TrimStart('.');

                if (!Directory.Exists(DestPath))
                {
                    Directory.CreateDirectory(DestPath);
                }

                List<FileInfo> archivos = GetDirContent(SourcePath, Extension, Ordernamiento);
                bool started = false;
                bool patched = false;
                int Index = 1;

                StartingFile = StartingFile.ToUpper();
                foreach (FileInfo fi in archivos)
                {
                    System.Diagnostics.Debug.Print(fi.FullName);
                    if (fi.Name.ToUpper() == StartingFile)
                    {
                        started = true;
                    }

                    if (started)
                    {
                        if (AddPatch && !patched)
                        {
                            foreach (string patch in Directory.GetFiles(this._AppPath.TrimEnd('\\') + "\\Templates\\Patch1\\base\\", "*." + Extension.TrimStart('.')))
                            {
                                System.Diagnostics.Debug.Print(patch);
                                System.Diagnostics.Debug.Print(DestPath);
                                File.Copy(patch, DestPath + new FileInfo(patch).Name);
                                Index++;
                            }
                            patched = true;
                        }
                        System.Diagnostics.Debug.Print("m>" + DestPath + Index.ToString().PadLeft(8, '0') + Extension);


                        bool moved = false;
                        int retrys = 0;
                        while (!moved)
                        {
                            try
                            {
                                File.Move(fi.FullName, DestPath + Index.ToString().PadLeft(8, '0') + Extension);
                                moved = true;
                            }
                            catch (Exception ex)
                            {
                                System.Threading.Thread.Sleep(10000);
                                retrys++;
                                if (retrys > 5)
                                {
                                    throw new Exception(ex.ToString());
                                }

                            }
                        }


                        Index++;
                    }
                }

                return DestPath;

            }
            catch (Exception ex)
            {
                this.UltimoError = ex.Message;
                return "";
            }


        }

        private List<FileInfo> GetDirContent(string SourcePath, string Extension, SortMethod Ordernamiento) {
            List<FileInfo> archivos = new List<FileInfo>();
            Extension = "." + Extension.TrimStart('.');
            foreach (string a in Directory.GetFiles(SourcePath, "*" + Extension))
            {
                archivos.Add(new FileInfo(a));
            }

            switch (Ordernamiento)
            {
                case SortMethod.alpha:
                    //Already done
                    break;

                case SortMethod.date:
                    archivos = archivos.OrderBy(x => x.LastWriteTime).ToList();
                    break;
            }

            return archivos;
        }



    }


    public class RenameFolderResult {

        public RenameFolderResult(string Path) {
            _OldPath = Path;
            _TempPath = "";
            _NewPath = "";
        }

        private string _OldPath;

        public string OldPath
        {
            get { return _OldPath; }
            set { _OldPath = value; }
        }


        private string _NewPath;

        public string NewPath
        {
            get { return _NewPath; }
            set { _NewPath = value; }
        }


        private string _TempPath;

        public string TempPath
        {
            get { return _TempPath; }
            set { _TempPath = value; }
        }


    }
}
