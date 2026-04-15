using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlDefiniciones.PantillaMetadatos;

namespace ControlViewModel.PlantillaMetadatos
{
    public class ListaTipoDatoCampo
    {
        private static List<ListItem> _TiposDatoCampo;
        public static List<ListItem> ListaTiposDatoCampo()
        {
            if (_TiposDatoCampo == null)
            {
                _TiposDatoCampo = new List<ListItem>();
                //_TiposDatoCampo.Add(new ListItem("Texto Limitado",TipoDatoCampo.texto_limitado.GetHashCode().ToString()));
                _TiposDatoCampo.Add(new ListItem("Texto", TipoDatoCampo.texto.GetHashCode().ToString()));
                _TiposDatoCampo.Add(new ListItem("Entero",TipoDatoCampo.entero.GetHashCode().ToString()));
                _TiposDatoCampo.Add(new ListItem("Decimal", TipoDatoCampo.flotante.GetHashCode().ToString()));
                _TiposDatoCampo.Add(new ListItem("Fecha", TipoDatoCampo.fecha.GetHashCode().ToString()));
                _TiposDatoCampo.Add(new ListItem("Hora", TipoDatoCampo.hora.GetHashCode().ToString()));
                _TiposDatoCampo.Add(new ListItem("Fecha hora", TipoDatoCampo.fechahora.GetHashCode().ToString()));
                _TiposDatoCampo.Add(new ListItem("Lista", TipoDatoCampo.lista.GetHashCode().ToString()));
                _TiposDatoCampo.Add(new ListItem("Lógico",TipoDatoCampo.booleano.GetHashCode().ToString()));
                //_TiposDatoCampo.Add(new ListItem("Edad", TipoDatoCampo.edad.GetHashCode().ToString()));
                //_TiposDatoCampo.Add(new ListItem("Folio", TipoDatoCampo.folio.GetHashCode().ToString()));
            }
            return _TiposDatoCampo;
        }

        private static List<ListItem> _IntervaloComparacion;

        public static List<ListItem> ListaIntervaloComparacion()
        {
            if (_IntervaloComparacion == null)
            {
                _IntervaloComparacion = new List<ListItem>();
                _IntervaloComparacion.Add(new ListItem("Año", IntervaloComparacion.ano.GetHashCode().ToString()));
                _IntervaloComparacion.Add(new ListItem("Mes", IntervaloComparacion.mes.GetHashCode().ToString()));
                _IntervaloComparacion.Add(new ListItem("Día", IntervaloComparacion.dia.GetHashCode().ToString()));
                _IntervaloComparacion.Add(new ListItem("Hora", IntervaloComparacion.hora.GetHashCode().ToString()));
                _IntervaloComparacion.Add(new ListItem("Minuto", IntervaloComparacion.minuto.GetHashCode().ToString()));
                _IntervaloComparacion.Add(new ListItem("Segundo", IntervaloComparacion.segundo.GetHashCode().ToString()));
            }
            return _IntervaloComparacion;
        }

        public static string getNombrePorTipo(int tipo)
        {
            switch ((TipoDatoCampo)tipo)
            {
                case TipoDatoCampo.texto_limitado:
                    return ("Texto limitado");

                case TipoDatoCampo.texto:
                    return ("Texto");

                case TipoDatoCampo.entero:
                    return ("Entero");

                case TipoDatoCampo.flotante:
                    return ("Decimal");

                case TipoDatoCampo.fecha:
                    return ("Fecha");

                case TipoDatoCampo.hora:
                    return ("Hora");

                case TipoDatoCampo.fechahora:
                    return ("Fecha hora");

                case TipoDatoCampo.lista:
                    return ("Lista");

                case TipoDatoCampo.booleano:
                    return ("Lógico");

                case TipoDatoCampo.edad:
                    return ("Edad");

                case TipoDatoCampo.folio:
                    return ("Folio");

            }

            return "Desconocido";
        }

        //public static string getNameTipoBusqueda(int TipoBusqueda)
        //{
        //    string namesTipoBusqueda = "";
        //    if (TipoBusqueda > 0)
        //    {
        //        if (TipoBusqueda == (short)AMDefiniciones.metadatos.MetadatosEnums.TipoBusqueda.basica)
        //            namesTipoBusqueda = "Básica";
        //        else if (TipoBusqueda == (short)AMDefiniciones.metadatos.MetadatosEnums.TipoBusqueda.avanzada)
        //            namesTipoBusqueda = "Avanzada";
        //        else
        //            namesTipoBusqueda = "Básica, Avanzada";
        //    }
        //    return namesTipoBusqueda;
        //}

        public static string getNameExternos(bool visible, bool captura)
        {
            string nameExternos = "";
            if (visible && captura)
                nameExternos = "Visible, Captura";
            else if (!visible && captura)
                nameExternos = "Captura";
            else if (visible && !captura)
                nameExternos = "Visible";
            else
                nameExternos = "";
            return nameExternos;
        }

        //public static string getFechaComparacion(long IdMetadatoClasificacion)
        //{
        //    AMEntities db = new AMEntities();
        //    string fechaComparacion = "";
        //    if (IdMetadatoClasificacion > 0)
        //    {
        //        MetadatoClasificacion mc = (from o in db.MetadatoClasificacion where (o.IdMetadatoClasificacion == IdMetadatoClasificacion) && (o.Tipo == (short)AMDefiniciones.metadatos.MetadatosEnums.TipoDatoCampo.edad) select o).SingleOrDefault();
        //        if (mc != null)
        //        {
        //            fechaComparacion = mc.FechaComparacion.ToString();
        //        }
        //    }
        //    return fechaComparacion;
        //}
    }

    public class ListItem
    {
        private string _Text;

        public string Text
        {
            get { return _Text; }
            set { _Text = value; }
        }

        private string _Value;

        public string Value
        {
            get { return _Value; }
            set { _Value = value; }
        }


        public ListItem(string Text, string Value)
        {
            this._Text = Text;
            this._Value = Value;
        }

        public ListItem()
        {
            this._Text = "";
            this._Value = "";
        }
    }
}
