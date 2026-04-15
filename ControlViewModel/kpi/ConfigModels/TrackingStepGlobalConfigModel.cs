using ControlDefiniciones.enums;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.ConfigModels
{
    public class TrackingStepGlobalConfigModel
    {

        public TrackingStepGlobalConfigModel()
        {
            this.Etapas = new List<EtapaProceso>();
            this.TipoLote = new List<TipoLote>();
            this.Lotes = new List<Lote>();
            this.Metas = new List<MetaProduccion>();
            this.Seleccion = new TrackingStepGlobalConfigModelSelection();
        }

        public List<TipoLote> TipoLote { get; set; }
        public List<Lote> Lotes { get; set; }
        public List<EtapaProceso> Etapas { get; set; }
        public List<MetaProduccion> Metas { get; set; }

        public TrackingStepGlobalConfigModelSelection Seleccion { get; set; }

    }


    public class TrackingStepGlobalConfigModelSelection
    {

        public TrackingStepGlobalConfigModelSelection()
        {
            this.SelectedMeta = 0;
            this.Selectedlote = 0;
            this.SelectedEtapas = new List<string>();
            this.SelectedTipoLote = "0";
            this.ColorFinalizado = "#90EE90";
            this.ColorPendiente = "#F08080";
            this.ColorEnProceso = "#FFFFE0";
        }
        public string SelectedTipoLote { get; set; }
        public int Selectedlote { get; set; }
        public List<string> SelectedEtapas { get; set; }

        public int SelectedMeta { get; set; }


        public string ColorFinalizado { get; set; }
        public string ColorEnProceso { get; set; }
        public string ColorPendiente { get; set; }



    }
}
