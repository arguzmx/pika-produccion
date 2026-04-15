var TablaCostoInv = new PluginTabla();
TablaCostoInv.SortColumn = "FechaInicio";
TablaCostoInv.SortDirection = "Desc";
TablaCostoInv.InitialColumns = "Marca,Modelo,NoSerie,Costo,Moneda,PeriodoPago,Descripcion";
TablaCostoInv.item_pageindex = "paginas";
TablaCostoInv.item_pagesize = "tamanopagina";
TablaCostoInv.modal_columnas = "modalcolumnasinv";
TablaCostoInv.div_columnas = 'columnpickerdiv';
TablaCostoInv.STORAGE_KEY_COLUMNS = 'costcolumnsinv';
TablaCostoInv.tablePageFunction = "GetTablePageInv";
TablaCostoInv.div_tabla = "listadoinv";

 

$(document).ready(function () {
    EventosCostoInvenntario();
    TablaCostoInv.ResetGridColumns();
    GetTablePageInv();
});

function EventosCostoInvenntario() {

    $("#costos").on('click', "#BtnAddCostoInventario", function (event) {
        event.preventDefault();
        ShowModalCostoInvetario();
    });

    $("#costos").on('click', "#BtnEditCostoInv", function (event) {
        event.preventDefault();
        var items = TablaCostoInv.GetSelectedAttr("tipo");
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un costo de inventario");
            return;
        }
        EditCostoInv(TablaCostoInv.GetSelectedIds()[0], items[0]);
     
    });   


    $("#costos").on('click', "#BtnDelCostosInv", function (event) {
        event.preventDefault();
        var items = TablaCostoInv.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un costo de inventario");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar los costos seleccionados?", "La eliminación será permanente", EliminarCostosInv);
    });



    $("#costos").on('click', "#BtnPickColumnInv", function (event) {
        $("#" + TablaCostoInv.modal_columnas + "").modal("show");
    });


    $("#" + TablaCostoInv.modal_columnas).on('click', "#BtnSetColumns", function (event) {
        event.preventDefault();
        TablaCostoInv.SetGridColumns();
    });

    $("#modals").on('change', "#PeriodoProyecto", function (event) {
        var checked = $("#costoinventario #PeriodoProyecto").prop("checked");

        if (checked){
            $("#costoinventario #dtpfechaicostoinv").data("DateTimePicker").date(null);
            $("#costoinventario #dtpfechafcostoinv").data("DateTimePicker").date(null);
        }
        $("#costoinventario #FechaInicio").prop("disabled", checked);
        $("#costoinventario #FechaFin").prop("disabled", checked);
    });

}


function EliminarCostosInv(ids) {
    var url = baseurl + "/DeleteCostsactivoInventario";
    var data = {
        __RequestVerificationToken: token,
        ids: ids
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("Los costos de inventario han sido eliminados");
                GetTablePageInv();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

function EditCostoInv(id) {
    var data = {
        __RequestVerificationToken: token,
        id: id
    };

    //Evita que el modal de espera se ative y bloquee la UI
    use_wait_modal = false;

    var url = baseurl + "/ModalAddCostoInventario";

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#modalgeneralbody").html(data);

                $('#BtnSubmitModalGeneral').off('click');
                $('#BtnSubmitModalGeneral').text("Actualizar");
                $('#BtnSubmitModalGeneral').on('click', UpdateCostoInventario);
                $("#modalgeneral").modal("show");
                BindDTPSInv();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}

function UpdateCostoInventario() {
    var data = GetCostoInvetarioUI();
    if (ValidaCostoInventario(data, true).length > 0) {
        return;
    }

    var url = baseurl + "/UpdateCostoInvetario";

    if (data.FechaInicio != undefined && data.FechaInicio != null) {
        data.FechaInicio = data.FechaInicio.toDate().toISOString();
    }

    if (data.FechaFin != undefined && data.FechaFin != null) {
        data.FechaFin = data.FechaFin.toDate().toISOString();
    }

    var data = {
        __RequestVerificationToken: token,
        c: data, 
        id: data.Id
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#modalgeneral").modal("hide");
                $("#modalgeneralbody").html("");
                $('#BtnSubmitModalGeneral').off('click');
                toastr.success("El costo ha sido actualizado");
                GetTablePageInv();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}


function GetTablePageInv() {

    var url = baseurl + "/GetPageResultsInventario";
    var data = {
        __RequestVerificationToken: token,
        ProyectoId: GetIdProyectoInv(),
        Buscar: GetTextoBusquedaInv(),
        page: TablaCostoInv.GetPageIndex(),
        pagesize: TablaCostoInv.GetPageSize(),
        SortColumn: TablaCostoInv.GetSortColumn(),
        SortDirection: TablaCostoInv.GetSortDirection(),
        Columnas: TablaCostoInv.GetColumns(),
        Params: GetSearchParamsInv()
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaCostoInv.div_tabla + "").html(data);

                if (NotificarConteo) {
                    toastr.success("Nuevos registros encontrados")
                    NotificarConteo = false;
                }

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}


function GetIdProyectoInv() {
    return GetGlobalSelectedProjectId();
}

function GetTextoBusquedaInv() {
    return "";
}

function GetSearchParamsInv() {
    var p = {};

   
    return p;
}

function ShowModalCostoInvetario() {

    //Evita que el modal de espera se ative y bloquee la UI
    use_wait_modal = false;

    var url = baseurl + "/ModalAddCostoInventario";
    var data = {
        __RequestVerificationToken: token,
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#modalgeneralbody").html(data);

                $('#BtnSubmitModalGeneral').off('click');
                $('#BtnSubmitModalGeneral').text("Adicionar");
                $('#BtnSubmitModalGeneral').on('click', AddCostoInventario);
                $("#modalgeneral").modal("show");
       
                BindDTPSInv();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
    
}

 
function ValidaCostoInventario(data, toast) {
    var errores = "";
    if (data.IdProyecto == null || data.IdProyecto == undefined || data.IdProyecto == "") {
        errores = "Debe seleccionar un proyecto, ";
    }

    if (data.MonedaId == null || data.MonedaId == undefined || data.MonedaId == "") {
        errores = errores + "Debe seleccionar una moneda, ";
    }


    if (isNaN(data.Costo)) {

        if (data.Costo == "") {
            errores = errores + "Debe introducir un costo válido, ";
        }

    } else {

        if (parseFloat(data.Costo) <= 0) {
            errores = errores + "Debe introducir un costo mayor a 0, ";
        }

    }

    if (!data.PeriodoProyecto) {
        if (data.FechaInicio == null || data.FechaInicio == undefined || data.FechaInicio == "") {
            errores = errores + "Debe proporcionar una fecha de inicio, ";
        }

        if (data.FechaFin == null || data.FechaFin == undefined || data.FechaFin == "") {
            errores = errores + "Debe proporcionar una fecha de finalización, ";
        }
    }



    if (errores.length > 0) {
        errores = errores.substring(0, errores.length - 2);
        if (toast) {
            toastr.warning(errores);
        }
    }


    return errores;
}

function GetCostoInvetarioUI() {
    var data = {
        Id: $("#costoinventario #Id").val(),
        IdProyecto: GetGlobalSelectedProjectId(),
        PeriodoPagoId: $("#costoinventario #PeriodoPagoId").val(),
        MonedaId: $("#costoinventario #MonedaId").val(),
        Costo: $("#costoinventario #Costo").val(),
        ActivoInventarioId: $("#costoinventario #ActivoInventarioId").val(),
        FechaInicio: $('#dtpfechaicostoinv').data("DateTimePicker").date(),
        FechaFin: $('#dtpfechafcostoinv').data("DateTimePicker").date(),
        PeriodoProyecto: $("#costoinventario #PeriodoProyecto").prop("checked")
    } 

    return data;
}

function AddCostoInventario() {

    var data = GetCostoInvetarioUI();
    if (ValidaCostoInventario(data, true).length > 0) {
        return;
    }

    var url = baseurl + "/AddCostoInvetario";

    if (data.FechaInicio != undefined && data.FechaInicio != null) {
        data.FechaInicio = data.FechaInicio.toDate().toISOString();
    }

     if (data.FechaFin != undefined && data.FechaFin != null) {
        data.FechaFin = data.FechaFin.toDate().toISOString();
    }

    var data = {
        __RequestVerificationToken: token,
        c: data
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#modalgeneral").modal("hide");
                $("#modalgeneralbody").html("");
                $('#BtnSubmitModalGeneral').off('click');
                toastr.success("El costo ha sido adicionado");
                GetTablePageInv();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

function BindDTPSInv() {
    $('.dtpick-date-modal').datetimepicker({
        icons: {
            time: 'fa fa-clock-o',
            date: 'fa fa-calendar',
            up: 'fa fa-chevron-up',
            down: 'fa fa-chevron-down',
            previous: 'fa fa-chevron-left',
            next: 'fa fa-chevron-right',
            today: 'fa fa-crosshairs',
            clear: 'fa fa-trash'
        },
        format: 'DD/MM/YYYY',
        locale: 'es'
    });
}

