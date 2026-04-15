var TablaHorarios = new PluginTabla();
TablaHorarios.SortColumn = "Nombre";
TablaHorarios.SortDirection = "Asc";
TablaHorarios.InitialColumns = "Nombre";
TablaHorarios.item_pageindex = "paginas";
TablaHorarios.item_pagesize = "tamanopagina";
TablaHorarios.modal_columnas = "";
TablaHorarios.div_columnas = 'columnpicker';
TablaHorarios.STORAGE_KEY_COLUMNS = 'horariocolumns';
TablaHorarios.tablePageFunction = "GetTablePageHorarios";
TablaHorarios.div_tabla = "listaSHorarios";

var SitioActual;

$(document).ready(function () {
    EventosHorario();
    TablaHorarios.ResetGridColumns();
    //GetTablePageHorarios();
});

function EventosHorario() {
    $("#horarios").on('click', "#BtnAddHorario", function (event) {
        event.preventDefault();
 
        AddHorario();
    });

    $("#horarios").on('click', "#BtnDelHorario", function (event) {
        event.preventDefault();

        console.log(TablaHorarios.GetSelectedIds());
   
        var items = TablaHorarios.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un horario");
            return;
        }
   
        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea remover del proyecto el horario seleccionados?", "El horario sólo será removido del proyecto pero se mantendrá disponible en la aplicación", EliminaHorarios);
    });
 
}

function GetTablePageHorarios() {

    var url = baseurl + "/GetPageResultsHorarios";
    var data = {
        __RequestVerificationToken: token,
        Buscar: GetTextoBusquedaHorarios(),
        page: TablaHorarios.GetPageIndex(),
        pagesize: TablaHorarios.GetPageSize(),
        SortColumn: TablaHorarios.GetSortColumn(),
        SortDirection: TablaHorarios.GetSortDirection(),
        Columnas: TablaHorarios.GetColumns(),
        Params: GetSearchParamsHorarios(),
        IdProyecto: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaHorarios.div_tabla + "").html(data);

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

function GetTextoBusquedaHorarios() {
    return "";
}

function GetSearchParamsHorarios() {
    var p = {};
    return p;
}


//CRUD Horarios

function CreaHorarioUI() {

    var data = {
        __RequestVerificationToken: token,
        IdHorario: $("#horarioid").val(),
        IdProyecto: idproyecto
    };

    if (!data.IdHorario) {
        data.IdHorario = 0;
    }
    return data;
}

function ValidaHorario(data, toast) {
    var errores = "";

    if (data.IdHorario == "0") {
        errores = errores + "No hay un horario seleccionado ";
    }
 

    if (errores.length > 0) {
        errores = errores.substring(0, errores.length - 2);
        if (toast) {
            toastr.warning(errores);
        }
    }

    return errores;
}

function AddHorario() {

    var data = CreaHorarioUI();

    if (ValidaHorario(data, true) == "") {

        var url = baseurl + "/AddHorario ";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("El horario ha sido adicionado");
                    GetTablePageHorarios();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }
}

function EliminaHorarios(ids) {
    var url = baseurl + "/DeleteHorarios";
    var data = {
        __RequestVerificationToken: token,
        id: ids[0],
        IdProyecto: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("El horario ha sido removido");
                GetTablePageHorarios();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

