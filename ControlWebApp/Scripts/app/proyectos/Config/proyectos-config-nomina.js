var TablaNomina = new PluginTabla();
TablaNomina.SortColumn = "Rol";
TablaNomina.SortDirection = "Asc";
TablaNomina.InitialColumns = "Rol,Headcount,Costo,Total,Periodo,Moneda";
TablaNomina.item_pageindex = "paginas";
TablaNomina.item_pagesize = "tamanopagina";
TablaNomina.modal_columnas = "";
TablaNomina.div_columnas = 'columnpicker';
TablaNomina.STORAGE_KEY_COLUMNS = 'horariocolumns';
TablaNomina.tablePageFunction = "GetTablePageNomina";
TablaNomina.div_tabla = "listnomina";

var SitioActual;

$(document).ready(function () {
    EventosNomina();
    TablaNomina.ResetGridColumns();
});


function EventosNomina() {
    $("#modalnomina").on('click', "#btnSubmitNomina", function (event) {
        event.preventDefault();
        UpdateCosto();
    });




    $("#nomina").on('click', "#BtnEditNomina", function (event) {
        event.preventDefault();

        var items = TablaNomina.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un rol");
            return;
        }

        GetCosto(items[0])

    });

}

function GetCosto(id) {
    var data = {
        __RequestVerificationToken: token,
        Id: id,
        IdProyecto: idproyecto
    };

    var url = baseurl + "/GetNominaById ";

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#modalnomina #frm-nomina-proyecto").html(data);
                $("#modalnomina").modal("show");
                
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}


function GetTablePageNomina() {

    var url = baseurl + "/GetPageResultsNomina";
    var data = {
        __RequestVerificationToken: token,
        Buscar: GetTextoBusquedaNomina(),
        page: TablaNomina.GetPageIndex(),
        pagesize: TablaNomina.GetPageSize(),
        SortColumn: TablaNomina.GetSortColumn(),
        SortDirection: TablaNomina.GetSortDirection(),
        Columnas: TablaNomina.GetColumns(),
        Params: GetSearchParamsNomina(),
        IdProyecto: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaNomina.div_tabla + "").html(data);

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

function GetTextoBusquedaNomina() {
    return "";
}

function GetSearchParamsNomina() {
    var p = {};
    return p;
}


function UpdateCosto() {
    var data = CreaCostoNominaUI();

    if (ValidaCostoNomina(data, true) == "") {

        var url = baseurl + "/UpdateNomina ";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("El costo ha sido actualizado");
                    $("#modalnomina").modal("hide");
                    GetTablePageNomina();
                    GetCostoactual();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

}

function CreaCostoNominaUI() {

    var data = {
        __RequestVerificationToken: token,
        Costo: $("#frmNomina #Costo").val(),
        MonedaId: $("#frmNomina #MonedaId").val(),
        PeriodoPagoId: $("#frmNomina #PeriodoPagoId").val(),
        IdRol: $("#frmNomina #IdRol").val(),
        IdProyecto: idproyecto
    };

    return data;
}


function ValidaCostoNomina(data, toast) {
    var errores = "";

    if (data.Costo < 0) {
        errores = errores + "El costo debe ser mayor o igual a 0";
    }

    if (errores.length > 0) {
        errores = errores.substring(0, errores.length - 2);
        if (toast) {
            toastr.warning(errores);
        }
    }

    return errores;
}

