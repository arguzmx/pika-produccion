var TablaCostoRol = new PluginTabla();
TablaCostoRol.SortColumn = "Rol";
TablaCostoRol.SortDirection = "Asc";
TablaCostoRol.InitialColumns = "Rol,PeriodoPago,Costo,Moneda";
TablaCostoRol.item_pageindex = "paginas";
TablaCostoRol.item_pagesize = "tamanopagina";
TablaCostoRol.modal_columnas = "modalcolumnasrol";
TablaCostoRol.div_columnas = 'columnpickerrol';
TablaCostoRol.STORAGE_KEY_COLUMNS = 'costcolumnsrol';
TablaCostoRol.tablePageFunction = "GetTablePageRol";
TablaCostoRol.div_tabla = "listadorol";

 

$(document).ready(function () {
    EventosCostoRol();
    TablaCostoRol.ResetGridColumns();
    GetTablePageRol();
});

function EventosCostoRol() {

    $("#costos").on('click', "#BtnAddCostoRol", function (event) {
        event.preventDefault();
        ShowModalCostoRol();
    });

    $("#costos").on('click', "#BtnEditCostoRol", function (event) {
        event.preventDefault();
        var items = TablaCostoRol.GetSelectedAttr("tipo");
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un costo de rol");
            return;
        }
        EditCostoRol(TablaCostoRol.GetSelectedIds()[0], items[0]);
     
    });   


    $("#costos").on('click', "#BtnDelCostosRol", function (event) {
        event.preventDefault();
        var items = TablaCostoRol.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un costo de inventario");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar los costos seleccionados?", "La eliminación será permanente", EliminarCostosRol);
    });



    $("#costos").on('click', "#BtnPickColumnRol", function (event) {
        $("#" + TablaCostoRol.modal_columnas + "").modal("show");
    });


    $("#" + TablaCostoRol.modal_columnas).on('click', "#BtnSetColumns", function (event) {
        event.preventDefault();
        TablaCostoRol.SetGridColumns();
    });

    $("#modals").on('change', "#costorol #PeriodoProyecto", function (event) {
        var checked = $("#costorol #PeriodoProyecto").prop("checked");

        if (checked) {
            $("#costorol #dtpfechaicostorol").data("DateTimePicker").date(null);
            $("#costorol #dtpfechafcostorol").data("DateTimePicker").date(null);
        }
        $("#costorol #FechaInicio").prop("disabled", checked);
        $("#costorol #FechaFin").prop("disabled", checked);
    });
}


 function EliminarCostosRol(ids) {
     var url = baseurl + "/DeleteCostosRol";
    var data = {
        __RequestVerificationToken: token,
        ids: ids
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("Los costos de roles han sido eliminados");
                GetTablePageRol();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

function EditCostoRol(id) {

    var rol = id.split(',')[0];
    var proy = id.split(',')[1];

    var data = {
        __RequestVerificationToken: token,
        IdRol: rol,
        IdProyecto: proy
    }

    //Evita que el modal de espera se ative y bloquee la UI
    use_wait_modal = false;

    var url = baseurl + "/ModalCostoRol";

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#modalgeneralbody").html(data);

                $('#BtnSubmitModalGeneral').off('click');
                $('#BtnSubmitModalGeneral').text("Actualizar");
                $('#BtnSubmitModalGeneral').on('click', UpdateCostoRol);
                $("#modalgeneral").modal("show");
                BindDTPSRol();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}

function UpdateCostoRol() {
    var data = GetCostoRolUI();
    if (ValidaCostoRol(data, true).length > 0) {
        return;
    }


 

    var url = baseurl + "/UpdateCostoRol";

    if (data.FechaInicio != undefined && data.FechaInicio != null) {
        data.FechaInicio = data.FechaInicio.toDate().toISOString();
    }

    if (data.FechaFin != undefined && data.FechaFin != null) {
        data.FechaFin = data.FechaFin.toDate().toISOString();
    }

    if (data.TomarDeBitacora) {
        data.Cantidad = 0;
    }

    
    var data = {
        __RequestVerificationToken: token,
        c: data,
        id: data.IdRol + ',' + data.IdProyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#modalgeneral").modal("hide");
                $("#modalgeneralbody").html("");
                $('#BtnSubmitModalGeneral').off('click');
                toastr.success("El costo ha sido actualizado");
                GetTablePageRol();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}


function GetTablePageRol() {

    var url = baseurl + "/GetPageResultsRol";
    var data = {
        __RequestVerificationToken: token,
        ProyectoId: GetIdProyectoRol(),
        Buscar: GetTextoBusquedaRol(),
        page: TablaCostoRol.GetPageIndex(),
        pagesize: TablaCostoRol.GetPageSize(),
        SortColumn: TablaCostoRol.GetSortColumn(),
        SortDirection: TablaCostoRol.GetSortDirection(),
        Columnas: TablaCostoRol.GetColumns(),
        Params: GetSearchParamsRol()
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaCostoRol.div_tabla + "").html(data);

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


function GetIdProyectoRol() {
    return GetGlobalSelectedProjectId();
}

function GetTextoBusquedaRol() {
    return "";
}

function GetSearchParamsRol() {
    var p = {};

   
    return p;
}

function ShowModalCostoRol() {
    var url = baseurl + "/ModalCostoRol";
    var data = {
        __RequestVerificationToken: token,
    };

    //Evita que el modal de espera se ative y bloquee la UI
    use_wait_modal = false;

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#modalgeneralbody").html(data);

                $('#BtnSubmitModalGeneral').off('click');
                $('#BtnSubmitModalGeneral').text("Adicionar");
                $('#BtnSubmitModalGeneral').on('click', AddCostoRol);
              
                $("#modalgeneral").modal("show");
       
                BindDTPSRol();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
    
}

 
function ValidaCostoRol(data, toast) {
    var errores = "";
    if (data.IdProyecto == null || data.IdProyecto == undefined || data.IdProyecto == "") {
        errores = "Debe seleccionar un proyecto, ";
    }

    if (data.IdRol == null || data.IdRol == undefined || data.IdRol == "") {
        errores = "Debe seleccionar un rol, ";
    }

    if (data.MonedaId == null || data.MonedaId == undefined || data.MonedaId == "") {
        errores = errores + "Debe seleccionar una moneda, ";
    }


    if (data.PeriodoPagoId == null || data.PeriodoPagoId == undefined || data.PeriodoPagoId == "") {
        errores = errores + "Debe seleccionar un periodo de pago, ";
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


    if (!data.TomarDeBitacora) {
        if (isNaN(data.Cantidad)) {

            if (data.Cantidad == "") {
                errores = errores + "Debe introducir una cantidad válido, ";
            }

        } else {

            if (parseFloat(data.Cantidad) <= 0) {
                errores = errores + "Debe introducir una cantidad mayor a 0, ";
            }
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

function GetCostoRolUI() {
 
    
    var data = {
        IdRol: $("#costorol #IdRol").val(),
        IdProyecto: GetGlobalSelectedProjectId(),
        PeriodoPagoId: $("#costorol #PeriodoPagoId").val(),
        MonedaId: $("#costorol #MonedaId").val(),
        Costo: $("#costorol #Costo").val(),
        FechaInicio: $('#dtpfechaicostorol').data("DateTimePicker").date(),
        FechaFin: $('#dtpfechafcostorol').data("DateTimePicker").date(),
        Cantidad: $("#costorol #Cantidad").val(),
        TomarDeBitacora: $("#costorol #TomarDeBitacora").prop("checked"),
        PeriodoProyecto: $("#costorol #PeriodoProyecto").prop("checked")
    } 
    return data;
}

function TakeFromLog() {
    if ($("#costorol #TomarDeBitacora").prop("checked")) {
        $("#costorol #Cantidad").val("0");
        $("#costorol #Cantidad").prop('disabled', true);
    } else {
        $("#costorol #Cantidad").prop('disabled', false);
    }
}

function AddCostoRol() {
    

    var data = GetCostoRolUI();
    if (ValidaCostoRol(data, true).length > 0) {
        return;
    }

    var url = baseurl + "/AddCostoRol";

    if (data.FechaInicio != undefined && data.FechaInicio != null) {
        data.FechaInicio = data.FechaInicio.toDate().toISOString();
    }

    if (data.FechaFin != undefined && data.FechaFin != null) {
        data.FechaFin = data.FechaFin.toDate().toISOString();
    }

    if (data.TomarDeBitacora) {
        data.Cantidad = 0;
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
                GetTablePageRol();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}



function BindDTPSRol() {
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