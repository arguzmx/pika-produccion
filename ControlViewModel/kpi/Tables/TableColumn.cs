using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.Tables
{
    public class TableColumn
    {

        public TableColumn(string Label, string ColName) {
            Align = "center";
            DefVal = "";
            Fixed = false;
            Hidden = false;
            Key = false;
            Resizable = true;
            Sortable = true;
            this.Label = Label;
            this.Name = ColName;
            this.Width = 50;
            Search = true;
            IsDate = false;
            IsCurrency = false;
            Format = "";
        }

        /// <summary>
        ///  left, center, right.
        /// </summary>
        public string Align { get; set; }

        /// <summary>
        /// Valor por default
        /// </summary>
        public string DefVal { get; set; }


        /// <summary>
        /// define si el acho no es actualizable
        /// </summary>
        public bool Fixed { get; set; }

        /// <summary>
        /// Determina si la columna es visible al inicio
        /// </summary>
        public bool Hidden { get; set; }

        /// <summary>
        /// Nómbre del índice para el ordenamiento
        /// </summary>
        public string Index { get; set; }


        /// <summary>
        /// Deterina si la columna es el ID, sólo pude exister una por tabla
        /// </summary>
        public bool Key { get; set; }


        /// <summary>
        /// Etiqueta par el encabezado
        /// </summary>
        public string Label { get; set; }


        /// <summary>
        /// Nombre único de la columna en la tabla
        /// </summary>
        public string Name { get; set; }


        /// <summary>
        /// Determina si la columna puede cambiar de tamaño
        /// </summary>
        public bool Resizable { get; set; }

        /// <summary>
        /// Determina si la columna es aftible de ordenamiento
        /// </summary>
        public bool Sortable { get; set; }

        /// <summary>
        /// Ancho de la columna en pixeles no se puede estalecer en %
        /// </summary>
        public int Width { get; set; }


        public string Type { get; set; }


        public bool Search { get; set; }


        /// <summary>
        /// tipo de ordenaiento/busqueda
        /// int/integer - for sorting integer 
        // float/number/currency - for sorting decimal numbers
        // date - for sorting date(see datefmt parameter)
        // text* - for text sorting.
        /// </summary>
        public string SortType { get; set; }


        public string Formatter { get; set; }

        public bool IsDate { get; set; }


        public bool IsCurrency { get; set; }

        public string Format { get; set; }

    }
}
