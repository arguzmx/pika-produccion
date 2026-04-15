using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.Tables
{
    public class TablePage
    {

        public TablePage()
        {
      
        }



        public PageQuery Query { get; set; }

        public int TotalRows { get; set; }

        public string Md5 { get; set; }

        //page=2
        //records=1000000

        //Toal de registros en el set
        public int records { get; set; }

        //Página actual
        public int page { get; set; }

        //Total de páginas de acuerdo al tamaño del set
        public int total { get; set; }

        //Datos
        public List<Dictionary<string, object>> rows { get; set; }


      

    }
}
