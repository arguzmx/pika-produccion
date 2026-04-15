var TablaCPanelTareas = new PluginTabla();
TablaCPanelTareas.SortColumn = "FechaInicio";
TablaCPanelTareas.SortDirection = "Desc";
TablaCPanelTareas.InitialColumns = "Etapa,Caja,FechaInicio,FechaFinalizacion,Abierta,Empleado,Lote,TipoLote";
TablaCPanelTareas.item_pageindex = "paginas";
TablaCPanelTareas.item_pagesize = "tamanopagina";
TablaCPanelTareas.modal_columnas = "modalcolumnas";
TablaCPanelTareas.div_columnas = 'columnpicker';
TablaCPanelTareas.STORAGE_KEY_COLUMNS = 'cpanel-tareas-columns';
TablaCPanelTareas.tablePageFunction = "GetTablePageCPanelTareas";
TablaCPanelTareas.div_tabla = "listatareas";

$(document).ready(function () {
    EventosCPanleTareas();
    TablaCPanelTareas.ResetGridColumns();
    ConfigureFilter();
    //GetTablePageCPanelTareas();
});




//Almacena el proyecto actual en edición
var ProyectoActual = null;



//Especifica si el cotneo de elementos debe notificarse al desplegar la tabla
var NotificarConteo = true;

function EventosCPanleTareas() {
  

    $("#mainrow").on('change', "#IdEstado", function (event) {
        ConfigureFilter();
    });

  $("#mainrow").on('click', "#BntAssignarTarea", function (event) {
        AsignarCaja();
    });


    $("#mainrow").on('click', "#BtnPickColumn", function (event) {
        $("#" + TablaCPanelTareas.modal_columnas + "").modal("show");
    });

    $("#mainrow").on('click', "#BtnPickColumn", function (event) {
        $("#" + TablaCPanelTareas.modal_columnas + "").modal("show");
    });


    $("#stateModal").on('click', "#BtnSetState", function (event) {
        Asignaretapa();
    });


    $("#mainrow").on('click', "#BtnAsignarEstado", function (event) {
        event.preventDefault();
        MuetraAsignarEstado();
    });

  
    $("#mainrow").on('click', "#BtnFinalizarTarea", function (event) {
        var items = TablaCPanelTareas.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar una tarea");
            return;
        }

        ConfirmarAceptar(items, "¿Desea finalizar las tareas selecciondas?", "La finalización no podrá revertirse", FinalizarCajas);


    });


 


    
}


 
// Control 
{

    function MuetraAsignarEstado() {
        var IdCaja = null;
        var IdEmpleado = null;
        var IdEtapaProceso = null;

        if (TablaCPanelTareas.GetSelectedAttr("caja").length == 0) {
            toastr.warning("Debe seleccionar una caja");
            return;
        } else {
            IdCaja = TablaCPanelTareas.GetSelectedAttr("caja")[0];
        }

        $("#stateModal").modal("show");

    }


    function Asignaretapa() {

               

        if (TablaCPanelTareas.GetSelectedAttr("caja").length == 0) {
            toastr.warning("Debe seleccionar al menos un elemento");
            return false;
        }

        var data = {
            IdEtapaProceso: $("#IdNuevaEtapa").val(),
            IdCaja: TablaCPanelTareas.GetSelectedAttr("caja"),
            __RequestVerificationToken: token
        }

        $.ajax({
            type: 'post',
            url: baseurl + '/AsignarEtapa',
            data: data,
            success: function (data) {
                $("#stateModal").modal("hide");
                toastr.success("La etapa ha sido asignada satisfactoriamente");
                ApplyFilter();
            }, 
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                toastr.error("Error al asignar la etapa: " + textStatus);
            } 
        });


    }


    function ConfigureFilter() {

        $("#listatareas").html("<span>&nbsp;</span>");

        ClearFilter(false);

        $(".st").slideUp();



        switch (parseInt( $("#IdEstado").val())) {
            case 0:
                $(".st0").slideDown()
                break;
           
            case 2:
                $(".st2").slideDown()
                break;

            case 1:
                $(".st1").slideDown()
                break;

        }

        return false;
    }

    function ClearFilter(reload) {
        NotificarConteo = true;
        $('#frmfilter').trigger("reset");
        $('#DTPFechaI').data("DateTimePicker").date(null);
        $('#DTPFechaF').data("DateTimePicker").date(null);

        $("#IdEtapaProceso").val(null).trigger('change');
        $("#IdLote").val(null).trigger('change');
        $("#IdEmpleado").val(null).trigger('change');

        if (reload) {
            GetTablePageCPanelTareas();
        }
    }

    function ApplyFilter() {
        NotificarConteo = true;
        GetTablePageCPanelTareas();
    }

    function GetTablePageCPanelTareas() {

        var url = baseurl + "/GetPageResultsTAsks";
        var data = {
            __RequestVerificationToken: token,
            IdProyecto: global_idproyecto,
            Buscar: GetTextoBusquedaTareas(),
            page: TablaCPanelTareas.GetPageIndex(),
            pagesize: TablaCPanelTareas.GetPageSize(),
            SortColumn: TablaCPanelTareas.GetSortColumn(),
            SortDirection: TablaCPanelTareas.GetSortDirection(),
            Columnas: TablaCPanelTareas.GetColumns(),
            Params: GetSearchParamsTareas(),
            Status: GetStatus()
        };

    

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#" + TablaCPanelTareas.div_tabla + "").html(data);

                    if (NotificarConteo) {
                        toastr.success("Nuevos registros encontrados");
                        NotificarConteo = false;
                    }

                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function GetTextoBusquedaTareas() {
        return "";
    }

    function GetStatus() {
        return $("#IdEstado").val();
    }

    function GetSearchParamsTareas() {
        var result;
   
        switch (parseInt( $("#IdEstado").val())) {
            case 0:
                result = ConfigPendientes();
                break;

            case 2:
                //en proceso
                result = ConfigEnProceso(false);
                break;

            case 1:
                //Finalizados
                result= ConfigEnProceso(true);
                break;
        }
        return result;
    }

    function ConfigPendientes() {
        var p = {};

        var etapas = $("#IdEtapaProceso").val();
        var filtroetapas = "";
        var lotes = $("#IdLote").val();
        var filtrolotes = "";
     

        if (lotes != null) {
            $.each(lotes, function (index, value) {
                filtrolotes = filtrolotes + "|" + value;
            });
        }

        if (etapas != null) {
            $.each(etapas, function (index, value) {
                filtroetapas = filtroetapas + "|" + value;
            });
        }

       

        p.FiltroEtapas = filtroetapas;
        p.FiltroLotes = filtrolotes;
    
        p.Abierta = 1;
 

        return p;
    } 

    function ConfigEnProceso(finalizados) {
        var p = {};

        var etapas = $("#IdEtapaProceso").val();
        var filtroetapas = "";
        var lotes = $("#IdLote").val();
        var filtrolotes = "";
        var empleados = $("#IdEmpleado").val();
        var filtroempleados = "";

        if (lotes != null) {
            $.each(lotes, function (index, value) {
                filtrolotes = filtrolotes + "|" + value;
            });
        }

        if (etapas != null) {
            $.each(etapas, function (index, value) {
                filtroetapas = filtroetapas + "|" + value;
            });
        }

        if (empleados != null) {
            $.each(empleados, function (index, value) {
                filtroempleados = filtroempleados + "|" + value;
            });
        }

        p.FiltroEtapas = filtroetapas;
        p.FiltroLotes = filtrolotes;
        p.FiltroEmpleados = filtroempleados;

        if (finalizados) {
            p.Abierta = 0;
        } else {
            p.Abierta = 1;
        }



        if ($('#DTPFechaI').data("DateTimePicker").date() != null) {
            p.FechaInicio = $('#DTPFechaI').data("DateTimePicker").date().toDate().toISOString();
        }

        if ($('#DTPFechaF').data("DateTimePicker").date() != null) {
            p.FechaFin = $('#DTPFechaF').data("DateTimePicker").date().toDate().toISOString();
        }

        p.IdCaja = $("#idcaja").val();


        return p;
    } 


    function FinalizarCajas() {
        var IdCaja = null;
        var IdEmpleado = null;
        var IdEtapaProceso = null;

        if (TablaCPanelTareas.GetSelectedAttr("caja").length == 0) {
            toastr.warning("Debe seleccionar una caja");
            return;
        } else {
            IdCaja = TablaCPanelTareas.GetSelectedAttr("caja")[0];
        }


        switch (parseInt($("#IdEstado").val())) {

            case 2:
                //en proceso
                IdEtapaProceso = TablaCPanelTareas.GetSelectedAttr("etapa");
                IdEmpleado = TablaCPanelTareas.GetSelectedAttr("empleado");
                break;
        }

 
        var url = baseurl + "/FinalizarCaja";
        var data = {
            __RequestVerificationToken: token,
            IdCaja: IdCaja,
            IdEmpleado: IdEmpleado,
            IdEtapaProceso: IdEtapaProceso,
        };



        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("La caja ha sido finalizada");
                    GetTablePageCPanelTareas();

                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function AsignarCaja() {
        var IdCaja = null;
        var IdEmpleado = null;
        var IdEtapaProceso = null;
        var reasignar = false;

        if (TablaCPanelTareas.GetSelectedAttr("caja").length == 0) {
            toastr.warning("Debe seleccionar una caja");
            return;
        } else {
            IdCaja = TablaCPanelTareas.GetSelectedAttr("caja")[0];
        }

        IdEmpleado = $("#IdEmpleadoAsignar").val();
        if (IdEmpleado == null) {
            toastr.warning("Debe seleccionar un empleado");
            return;
        }

        switch (parseInt($("#IdEstado").val())) {

            case 0:
                IdEtapaProceso = $("#IdEtapaProceso").val();
                break;


            case 2:
                //en proceso
                IdEtapaProceso = TablaCPanelTareas.GetSelectedAttr("etapa");
                reasignar = true;
                break;
        }

        if (IdEtapaProceso == null) {
            toastr.warning("Debe seleccionar una etapa");
            return;
        }

             
        
        var url = baseurl + "/AsignarCaja";
        var data = {
            __RequestVerificationToken: token,
            IdCaja: IdCaja,
            IdEmpleado: IdEmpleado,
            IdEtapaProceso: IdEtapaProceso,
            Reasignar: reasignar
        };



        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("La caja ha sido asignada");
                    GetTablePageCPanelTareas();

                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );

    }

}



