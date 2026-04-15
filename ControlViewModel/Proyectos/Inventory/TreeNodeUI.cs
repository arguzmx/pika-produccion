using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Inventory
{
    public class TreeNodeUI
    {

        public TreeNodeUI() {
            children = new List<TreeNodeUI>();
        }

        public string text { get; set; }
        public string id { get; set; }

        private string _imageHtml;

        public string imageHtml
        {
            get { return _imageHtml; }
            set { _imageHtml = $"<i class='fa fa-{value} text-warning'></i>"; }
        }


       public List<TreeNodeUI> children { get; set; }

    }
}
