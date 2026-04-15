var TablaTipoLote = new PluginTabla();
TablaTipoLote.SortColumn = "Nombre";
TablaTipoLote.SortDirection = "ASC";
TablaTipoLote.InitialColumns = "Nombre,Descripcion";
TablaTipoLote.item_pageindex = "paginas";
TablaTipoLote.item_pagesize = "tamanopagina";
TablaTipoLote.modal_columnas = "modalcolumnas";
TablaTipoLote.div_columnas = 'columnpicker';
TablaTipoLote.STORAGE_KEY_COLUMNS = 'tipolotecolumns';
TablaTipoLote.tablePageFunction = "GetTablePageTipoLote";
TablaTipoLote.div_tabla = "listaTipoLote";

$(document).ready(function () {
    EventosTipoLote();
    TablaTipoLote.ResetGridColumns();
    GetTablePageTipoLote();
});


//Almacena el tipolote en edición
var TipoLoteActual = null;



//Especifica si el cotneo de elementos debe notificarse al desplegar la tabla
var NotificarConteo = true;

function EventosTipoLote() {
    $("#tipolotes").on('click', "#BtnAddTipoLote", function (event) {
        event.preventDefault();
        $('#frmTipoLote').trigger("reset");

        $('#btnAUTipoLote').off('click');
        $('#btnAUTipoLote').text("Crear");
        $('#btnAUTipoLote').on('click', AddTipoLote);

        $("#lblTipoLote").text("Crear tipo de lote");
        $("#modalTipoLote").modal("show");
    });

    $("#tipolotes").on('click', "#BtnEditTipoLote", function (event) {
        event.preventDefault();
        var items = TablaTipoLote.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un tipo de lote");
            return;
        }
        EditTipoLoteById(items[0]);
    });

    $("#tipolotes").on('click', "#BtnDelTipoLote", function (event) {
        event.preventDefault();
        var items = TablaTipoLote.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un tipo de lote");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar los tipos de lote seleccionados?", "La eliminación será permanente", EliminarTipoLote);
    });

    $("#tipolotes").on('click', "#BtnWorkFlow", function (event) {
        event.preventDefault();
        var items = TablaTipoLote.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un tipo de lote");
            return;
        }

        
        window.location.href = baseurl + "/../bpm?id=" + items[0];

    });

    //WORKFLOW EVENT BtnWorkFlow
}
//CRUD DE ROLES
{

    function AddTipoLote() {

        var data = CreaTipoLoteUI();

        if (ValidaTipoLote(data, true) == "") {

            var url = baseurl + "/AddTipoLote";

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        $("#modalTipoLote").modal("hide");
                        toastr.success("El tipo de lote ha sido adicionado");
                        GetTablePageTipoLote();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        }
    }

    function UpdateTipoLote() {
        var tl = ActualizaTipoLoteUI(TipoLoteActual);

        if (ValidaTipoLote(tl, true) == "") {

            var url = baseurl + "/UpdateTipoLote";

            tl.__RequestVerificationToken = token;

            var data = {
                __RequestVerificationToken: token,
                id: tl.IdTipoLote,
                tl: tl
            };

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        toastr.success("El tipolote ha sido actualizado");
                        $("#modalTipoLote").modal("hide");
                        GetTablePageTipoLote();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        };

    }

    function EliminarTipoLote(ids) {
        var url = baseurl + "/DeleteTipoLote";
        var data = {
            __RequestVerificationToken: token,
            ids: ids
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("Los tipolotes han sido eliminados");
                    GetTablePageTipoLote();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function EditTipoLoteById(id) {

        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        var url = baseurl + "/GetTipoLoteById";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    MostrarTipoLoteUI(data);
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );


    }

    function ValidaTipoLote(data, toast) {
        var errores = "";

        if (data.Nombre == "") {
            errores = errores + "Debe introducir un nombre, ";
        }

        if (data.Descripcion == "") {
            errores = errores + "<br />Debe introducir una descripción, ";
        }

        if (errores.length > 0) {
            errores = errores.substring(0, errores.length - 2);
            if (toast) {
                toastr.warning(errores);
            }
        }


        return errores;
    }

    function ActualizaTipoLoteUI(tipolote) {

        tipolote.IdTipoLote = $("#modalTipoLote #tipoloteid").val();
        tipolote.Nombre = $("#modalTipoLote #Nombre").val();
        tipolote.Descripcion = $("#modalTipoLote #Descripcion").val();


        return tipolote;
    }

    function CreaTipoLoteUI() {

        var data = {
            __RequestVerificationToken: token,
            IdTipoLote: $("#frmTipoLote #tipoloteid").val(),
            Nombre: $("#frmTipoLote #Nombre").val(),
            Descripcion: $("#frmTipoLote #Descripcion").val()
        };

        if (!data.IdTipoLote) {
            data.IdTipoLote = "";
        }

        return data;
    }

    function MostrarTipoLoteUI(tipolote) {
        
        TipoLoteActual = tipolote;
        $('#frmTipoLote').trigger("reset");
        $("#frmTipoLote #tipoloteid").val(tipolote.IdTipoLote);
        $("#frmTipoLote #Nombre").val(tipolote.Nombre);
        $("#frmTipoLote #Descripcion").val(tipolote.Descripcion);

        $('#btnAUTipoLote').off('click');
        $('#btnAUTipoLote').text("Actualizar");
        $('#btnAUTipoLote').on('click', UpdateTipoLote);

        $("#lblTipoLote").text("Editar tipolote " + tipolote.Nombre);
        $("#modalTipoLote").modal("show");
    }

}



// Control de la tabla
{
    function ClearFilter() {
        NotificarConteo = true;
        $('#frmfilter').trigger("reset");
        GetTablePageTipoLote();
    }

    function ApplyFilter() {
        NotificarConteo = true;
        GetTablePageTipoLote();
    }

    function GetTablePageTipoLote() {

        var url = baseurl + "/GetPageResults";
        var data = {
            __RequestVerificationToken: token,
            Buscar: GetTextoBusqueda(),
            page: TablaTipoLote.GetPageIndex(),
            pagesize: TablaTipoLote.GetPageSize(),
            SortColumn: TablaTipoLote.GetSortColumn(),
            SortDirection: TablaTipoLote.GetSortDirection(),
            Columnas: TablaTipoLote.GetColumns(),
            Params: GetSearchParams()
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#" + TablaTipoLote.div_tabla + "").html(data);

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

    function GetTextoBusqueda() {
        return $("#SContenido").val();
    }

    function GetSearchParams() {
        var p = {};


        return p;
    }

}



