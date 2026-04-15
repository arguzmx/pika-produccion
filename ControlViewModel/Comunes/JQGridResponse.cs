using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Comunes
{
    public class JQGridResponse
    {

        public JQGridResponse()
        {
            _rows = new List<object>();
        }

        private int _total;

        //PAginas totales del Query
        public int total
        {
            get { return _total; }
            set { _total = value; }
        }


        private int _page;

        public int page
        {
            get { return _page; }
            set { _page = value; }
        }


        private int _records;
        //Numero total de regitros del query
        public int records
        {
            get { return _records; }
            set { _records = value; }
        }


        private List<object> _rows;
        /// <summary>
        /// Lista de objetos del query
        /// </summary>
        public List<object> rows
        {
            get { return _rows; }
            set { _rows = value; }
        }


    }
}
