using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.Models.agente
{
    public class ListaDuplas
    {
        public ListaDuplas() {
            Items = new List<DuplaKiosko>();
        }

        public string Id { get; set; }
        public string Name { get; set; }

        public List<DuplaKiosko> Items { get; set; }

    }
}