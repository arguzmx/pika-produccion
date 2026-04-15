using ProcesadorPika.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProcesadorPika.pika.api;
using ProcesadorPika.Modelo;

namespace ProcesadorPika.Formas
{
    public partial class SelectorCaja : Form
    {

        private UIConfig uic;

        private CajaAgente _CajaSeleccionada;

        public CajaAgente CajaSeleccionada
        {
            get { return _CajaSeleccionada; }
            set { _CajaSeleccionada = value; }
        }

        private string _Etapa;

        public string Etapa
        {
            get { return _Etapa; }
            set { _Etapa = value; }
        }


        public SelectorCaja()
        {
            InitializeComponent();
            uic = ServicioAlmacenamiento.LoadUIConfig(Application.StartupPath);
            if (uic == null)
            {
                uic = new UIConfig();
            }
        }

        private void SelectorCaja_Load(object sender, EventArgs e)
        {
            CmbCantidad.SelectedIndex = 0;
            CmbCaja.DataSource = null;
            CargaProyectos();
            CargaTiposLote();
        }

        #region Nueva Version

        private void SaveConfig() {
            ServicioAlmacenamiento.SaveUIConfig(uic, Application.StartupPath);
        }

        private void CargaProyectos() {
            CmbProyectos.DataSource = null;
            CmbProyectos.DisplayMember = "Name";
            CmbProyectos.ValueMember = "Id";
            if (AppCache.EmpleadoProyectos.Count > 0) {
                CmbProyectos.DataSource = AppCache.EmpleadoProyectos;
            }

            if (CmbProyectos.Items.Count > 0) {
                int index = 0;

                
                if (uic.ProyectoId != "")
                {
                    for (int i = 0; i < CmbProyectos.Items.Count; i++)
                    {
                        if (((DuplaKiosko)CmbProyectos.Items[i]).Id == uic.ProyectoId) {
                            index = i;
                            break;
                        }
                    }
                }

                CmbProyectos.SelectedIndex = index;
            
            }
            
        }

        public void CargaTiposLote() {
            CmbTipoLote.DataSource = null;
            CmbTipoLote.DisplayMember = "Name";
            CmbTipoLote.ValueMember = "Id";
            CmbTipoLote.DataSource = AppCache.LotesQA;
            if (CmbTipoLote.Items.Count > 0)
            {

                int index = 0;


                if (uic.TipoLoteId != "")
                {
                    for (int i = 0; i < CmbTipoLote.Items.Count; i++)
                    {
                        if (((ListaDuplas)CmbTipoLote.Items[i]).Id == uic.TipoLoteId)
                        {
                            index = i;
                            break;
                        }
                    }
                }

                CmbTipoLote.SelectedIndex = index;

            }
            DisplayEtapasLote();
        }


        private void DisplayEtapasLote() {
            CmbEtapas.DataSource = null;
            CmbEtapas.DisplayMember = "Name";
            CmbEtapas.ValueMember = "Id";
            if (CmbTipoLote.SelectedItem != null) {
                ListaDuplas l = (ListaDuplas)CmbTipoLote.SelectedItem;
                List<DuplaKiosko> etapas = l.Items.OrderBy(x => x.Name).ToList();
                CmbEtapas.DataSource = etapas;
            }
            if (CmbEtapas.Items.Count > 0)
            {

                int index = 0;
                if (uic.EtapaProcesoId != "")
                {
                    for (int i = 0; i < CmbEtapas.Items.Count; i++)
                    {
                        if (((DuplaKiosko)CmbEtapas.Items[i]).Id == uic.EtapaProcesoId)
                        {
                            index = i;
                            break;
                        }
                    }
                }

                CmbEtapas.SelectedIndex = index;
               
                ObtieneLotes();
            }

        }


        #endregion

    
        private void CmbProyectos_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            ObtieneLotes();
        }

        private void ObtieneLotes() {
            CmbLotes.DataSource = null;
            CmbLotes.DisplayMember = "Name";
            CmbLotes.ValueMember = "Id";


            if (CmbProyectos.SelectedItem != null && CmbTipoLote.SelectedItem != null) {

                ListaDuplas l = (ListaDuplas)CmbTipoLote.SelectedItem;
                DuplaKiosko p = (DuplaKiosko)CmbProyectos.SelectedItem;

               List<DuplaKiosko> lista=  ApiService.ObtieneLotes(p.Id, l.Id);

                lista.Insert(0, new DuplaKiosko() { Id = "0", Name = "Cualquier lote" }); 

                CmbLotes.DataSource = lista;
                if (CmbLotes.Items.Count > 0)
                {


                    int index = 0;
                    if (uic.LoteId != "")
                    {
                        for (int i = 0; i < CmbLotes.Items.Count; i++)
                        {
                            if (((DuplaKiosko)CmbLotes.Items[i]).Id == uic.LoteId)
                            {
                                index = i;
                                break;
                            }
                        }
                    }

                    CmbLotes.SelectedIndex = index;
                    
                }
            }
        }

        private void saveSelectorConfig() {
            if (CmbProyectos.SelectedItem != null) { 
                uic.ProyectoId = ((DuplaKiosko)CmbProyectos.SelectedItem).Id;
        }

            
            if (CmbTipoLote.SelectedItem != null)
            {
                uic.TipoLoteId = ((ListaDuplas)CmbTipoLote.SelectedItem).Id;
            }

            if (CmbEtapas.SelectedItem != null)
            {
                uic.EtapaProcesoId = ((DuplaKiosko)CmbEtapas.SelectedItem).Id;
            }

            if (CmbLotes.SelectedItem != null) {
                uic.EtapaProcesoId = ((DuplaKiosko)CmbLotes.SelectedItem).Id;
            }
            SaveConfig();
        }

        private void CmbLotes_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            //ObtieneCajasLote(long.Parse(((Dupla)CmbLotes.SelectedItem).Key));
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            saveSelectorConfig();

            _Etapa = "";
            CajaAgente currCaja = null;
            bool isnew = true;

            if (CmbCaja.SelectedItem != null)
            {
                currCaja = (CajaAgente)CmbCaja.SelectedItem;
                if (currCaja.CodigoInterno.EndsWith("*")) {
                    isnew = false;
                }
            }

            if (currCaja != null)
            {
                

                _Etapa = ((DuplaKiosko)CmbEtapas.SelectedItem).Id;


                string msg="";
                Form1.EstadoMensaje estado = Form1.EstadoMensaje.msg_warning;

                AsignacionPlugin resp = new AsignacionPlugin();
                resp.Estado = EstadoAsignacion.caja_invalida;
                currCaja.Expedientes = ApiService.ObtieneExpedientesCaja(currCaja.IdCaja).ToArray();


                foreach (var x in CmbLotes.Items)
                {
                    DuplaKiosko d = (DuplaKiosko)x;
                    if (d.Id == currCaja.IdLote.ToString())
                    {

                        currCaja.IdSitioLaboral = d.Name;
                        break;
                    }
                }


                if (isnew)
                {
                    resp = ApiService.AsignarProcesoPlugin(currCaja.IdCaja, AppCache.EmpleadoSesion.IdEmpleado, _Etapa, true);
                    currCaja.IdEstadoActual = resp.IdEstadoActual;
                    currCaja.IdHistorialProceso = resp.IdHistorialProceso;
                    currCaja.IdInstanciaPlugin = resp.IdInstanciaPlugin;
                    currCaja.IdPlugin = resp.IdPlugin;
         
                }
                else {
                    resp=ApiService.ObtieneAsignacionPlugin(currCaja.IdCaja, AppCache.EmpleadoSesion.IdEmpleado, _Etapa, true);
                    currCaja.IdEstadoActual = resp.IdEstadoActual;
                    currCaja.IdHistorialProceso = resp.IdHistorialProceso;
                    currCaja.IdInstanciaPlugin = resp.IdInstanciaPlugin;
                    currCaja.IdPlugin = resp.IdPlugin;
                    resp.Estado = EstadoAsignacion.asignada;
           

                }

                this._CajaSeleccionada = null;
                switch (resp.Estado)
                {
                    case EstadoAsignacion.asignada:
                        this._CajaSeleccionada = currCaja;
                        msg = $"La caja {currCaja.CodigoInterno} ha sido asignada satisfactoriamente";
                        estado = Form1.EstadoMensaje.msg_ok;
                        return;


                    case EstadoAsignacion.caja_invalida:
                        msg = "El código de la caja no esta regisrado en el sistema";
                        break;

                    case EstadoAsignacion.empelado_inexistente:
                        msg = "El empleado no se encuentra registrado";
                        break;

                    case EstadoAsignacion.empleado_actividad_actual:
                        msg = "El empleado tiene actividades sin finalizar";
                        break;

                    case EstadoAsignacion.en_uso:
                        msg = "La caja esta siendo procesada por otro empleado";
                        break;

                    case EstadoAsignacion.sin_empleado:
                        msg = "El empleado no fue lozalizado";
                        break;
                }




                AppCache.UltimaEtapa = ((DuplaKiosko)CmbEtapas.SelectedItem).Id;
                AppCache.UltimoLote = int.Parse(((DuplaKiosko)CmbLotes.SelectedItem).Id);
                AppCache.UltimoTipoLote = ((DuplaKiosko)CmbProyectos.SelectedItem).Id; ;
                AppCache.UltimoProyecto = ((DuplaKiosko)CmbProyectos.SelectedItem).Id;

                Program.MainForm.SetStatus(msg, estado);
                if (estado == Form1.EstadoMensaje.msg_ok) {
                    this.Close();
                }

            }
            else
            {
                Program.MainForm.SetStatus("Debe seleccionar una caja para asignar", Form1.EstadoMensaje.msg_warning);
            }

        }


        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void rbProgramadas_CheckedChanged(object sender, EventArgs e)
        {
            SwapCajas(rbPorLote.Checked);
        }

        private void rbPorLote_CheckedChanged(object sender, EventArgs e)
        {
            SwapCajas(rbPorLote.Checked);
        }

        private void SwapCajas(bool porLote) {
            lblCajalote.Visible = porLote;
            CmbCaja.Visible = porLote;
            cmbCajasProgramadas.Visible = !porLote;
            lblCajaProgramada.Visible = !porLote;
        }

        private void CmbEtapas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private string GetIdProyecto() {

            if (CmbProyectos.SelectedItem != null) {
                DuplaKiosko d = (DuplaKiosko)CmbProyectos.SelectedItem;
                return d.Id;
            }
            return "";
        }

        private string GetIdTipoLote()
        {

            if (CmbTipoLote.SelectedItem != null)
            {
                ListaDuplas d = (ListaDuplas)CmbTipoLote.SelectedItem;
                return d.Id;
            }
            return "";
        }


        private string GetIdEtapa()
        {

            if (CmbEtapas.SelectedItem != null)
            {
                DuplaKiosko d = (DuplaKiosko)CmbEtapas.SelectedItem;
                return d.Id;
            }
            return "";
        }

        private int GetIdlote()
        {

            if (CmbLotes.SelectedItem != null)
            {
                DuplaKiosko d = (DuplaKiosko)CmbLotes.SelectedItem;
                return int.Parse( d.Id);
            }

            return 0;
        }


        private void BtnSearch_Click(object sender, EventArgs e)
        {
            saveSelectorConfig();
            btnOK.Enabled = false;
            if (CmbProyectos.SelectedItem != null)
            {

                if (CmbTipoLote.SelectedItem != null)
                {

                    if (CmbEtapas.SelectedItem != null)
                    {
                        int cantidad = int.Parse(CmbCantidad.SelectedItem.ToString());
                       

                        List<CajaAgente> cajas=ApiService.GetCajasPlugin(GetIdProyecto(), GetIdTipoLote(), GetIdlote(), GetIdEtapa(), cantidad);
                        CmbCaja.DataSource = null;
                        CmbCaja.ValueMember = "IdCaja";
                        CmbCaja.DisplayMember = "CodigoInterno";
                        string indicador = " *";
                        List<CajaAgente> cs = new List<CajaAgente>();
                        foreach (CajaAgente c in cajas) {

                            if (c.IdCaja == 0)
                            {
                                indicador =  "";
                            }
                            else {
                                c.CodigoInterno += indicador;
                                cs.Add(c);
                            }
                        }
                        CmbCaja.DataSource = cs;

                        if (CmbCaja.Items.Count > 0) {
                            btnOK.Enabled = true;
                        }
                    }
                    else
                    {
                        Program.MainForm.SetStatus("Debe seleccionar una etapa", Form1.EstadoMensaje.msg_warning);
                    }

                }
                else
                {
                    Program.MainForm.SetStatus("Debe seleccionar un tipo de lote", Form1.EstadoMensaje.msg_warning);
                }

            }
            else {
                Program.MainForm.SetStatus("Debe seleccionar un proyecto", Form1.EstadoMensaje.msg_warning);
            }
        }

        private void CmbTipoLote_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObtieneLotes();
        }
    }
}
