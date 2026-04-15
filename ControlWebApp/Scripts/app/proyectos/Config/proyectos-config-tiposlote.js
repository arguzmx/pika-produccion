var TablaTiposLote = new PluginTabla();
TablaTiposLote.SortColumn = "Nombre";
TablaTiposLote.SortDirection = "Asc";
TablaTiposLote.InitialColumns = "Nombre";
TablaTiposLote.item_pageindex = "paginas";
TablaTiposLote.item_pagesize = "tamanopagina";
TablaTiposLote.modal_columnas = "";
TablaTiposLote.div_columnas = 'columnpicker';
TablaTiposLote.STORAGE_KEY_COLUMNS = 'tipolotecolumns';
TablaTiposLote.tablePageFunction = "GetTablePageTiposLote";
TablaTiposLote.div_tabla = "listatiposlote";

var SitioActual;

$(document).ready(function () {
    EventosTipoLote();
    TablaTiposLote.ResetGridColumns();
});

function EventosTipoLote() {
    $("#tiposlote").on('click', "#BtnAddTipoLote", function (event) {
        event.preventDefault();

        AddTipoLote();
    });

    $("#tiposlote").on('click', "#BtnDelTipoLote", function (event) {
        event.preventDefault();

        var items = TablaTiposLote.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un tipo de lote");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea remover del proyecto el tipo de lote seleccionado?", "El tipo de lote sólo será removido del proyecto pero se mantendrá disponible en la aplicación", EliminaTipoLote);
    });

}

function GetTablePageTiposLote() {

    var url = baseurl + "/GetPageResultsTipoLote";
    var data = {
        __RequestVerificationToken: token,
        Buscar: GetTextoBusquedaTipoLote(),
        page: TablaTiposLote.GetPageIndex(),
        pagesize: TablaTiposLote.GetPageSize(),
        SortColumn: TablaTiposLote.GetSortColumn(),
        SortDirection: TablaTiposLote.GetSortDirection(),
        Columnas: TablaTiposLote.GetColumns(),
        Params: GetSearchParamsTipoLote(),
        IdProyecto: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaTiposLote.div_tabla + "").html(data);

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

function GetTextoBusquedaTipoLote() {
    return "";
}

function GetSearchParamsTipoLote() {
    var p = {};
    return p;
}


//CRUD Horarios

function CreaTipoLoteUI() {

    var data = {
        __RequestVerificationToken: token,
        IdTipoLote: $("#tipoloteid").val(),
        IdProyecto: idproyecto

    };

    if (!data.IdHorario) {
        data.IdHorario = 0;
    }
    return data;
}

function ValidaTipoLote(data, toast) {
    var errores = "";

    if (data.IdTipoLote == "0") {
        errores = errores + "No hay un tipo de lote seleccionado ";
    }


    if (errores.length > 0) {
        errores = errores.substring(0, errores.length - 2);
        if (toast) {
            toastr.warning(errores);
        }
    }

    return errores;
}

function AddTipoLote() {

    var data = CreaTipoLoteUI();

    if (ValidaTipoLote(data, true) == "") {

        var url = baseurl + "/AddTipoLote ";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("El tipo de lote ha sido adicionado");
                    GetTablePageTiposLote();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }
}

function EliminaTipoLote(ids) {
    var url = baseurl + "/DelTipoLote";
    var data = {
        __RequestVerificationToken: token,
        id: ids[0],
        IdProyecto: idproyecto

    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("El tipo de lote ha sido removido");
                GetTablePageTiposLote();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

