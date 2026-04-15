using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcesadorPika.Modelo
{
    public class RevisionFolder
    {
        public RevisionFolder(string Path) {
            this.Path = Path;
            PathcFiles = new List<string>();
            OCR = "";
            FileCount = 0;
        }
        public string Path { get; set; }
        public List<String> PathcFiles { get; set; }
        public string OCR { get; set; }

        public int FileCount { get; set; }


    }
}
