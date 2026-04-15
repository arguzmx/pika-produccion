var TablaMetasProduccion = new PluginTabla();
TablaMetasProduccion.SortColumn = "Nombre";
TablaMetasProduccion.SortDirection = "Asc";
TablaMetasProduccion.InitialColumns = "Nombre,Inicio,Fin,TipoObjetoNombre,Cantidad";
TablaMetasProduccion.item_pageindex = "paginas";
TablaMetasProduccion.item_pagesize = "tamanopagina";
TablaMetasProduccion.modal_columnas = "";
TablaMetasProduccion.div_columnas = 'columnpicker';
TablaMetasProduccion.STORAGE_KEY_COLUMNS = 'metasprodcolumns';
TablaMetasProduccion.tablePageFunction = "GetTablePageMP";
TablaMetasProduccion.div_tabla = "listametasprod";

var SitioActual;

$(document).ready(function () {
    EventosMetaProduccion();
    TablaMetasProduccion.ResetGridColumns();
});

function EventosMetaProduccion() {
    $("#metasprod").on('click', "#BtnEditMP", function (event) {
        event.preventDefault();

        var items = TablaMetasProduccion.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar una meta de producción");
            return;
        }

        EditMP(items[0]);
    });

    $("#metasprod").on('click', "#BtnAddMP", function (event) {
        event.preventDefault();
        AddMP();
    });


    $("#metasprod").on('click', "#BtnDelMP", function (event) {
        event.preventDefault();

        var items = TablaMetasProduccion.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar una meta de producción");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea remover del proyecto la meta seleccionada?", "La meta será removida de manera permanente y no será posible recuperarla", EliminaMetaProduccion);
    });

}

function GetTablePageMP() {

    var url = baseurl + "/GetPageResultsMetaProduccion";
    var data = {
        __RequestVerificationToken: token,
        Buscar: GetTextoBusquedaMP(),
        page: TablaMetasProduccion.GetPageIndex(),
        pagesize: TablaMetasProduccion.GetPageSize(),
        SortColumn: TablaMetasProduccion.GetSortColumn(),
        SortDirection: TablaMetasProduccion.GetSortDirection(),
        Columnas: TablaMetasProduccion.GetColumns(),
        Params: GetSearchParamsMP(),
        IdProyecto: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaMetasProduccion.div_tabla + "").html(data);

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

function GetTextoBusquedaMP() {
    return "";
}

function GetSearchParamsMP() {
    var p = {};
    return p;
}


//CRUD Horarios
function EditMP(id) {

    var url = baseurl + "/GetMetaById";
    var data = {
        __RequestVerificationToken: token,
        Id: id,
        IdProyecto: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $("#btnSubmitMetaProd").text("Actualizar");
                $('#btnSubmitMetaProd').off('click');
                $('#btnSubmitMetaProd').on('click', UpdateMetaProduccion);

                $("#lblmetaprod").text("Actualizar meta de producción");
                $("#frm-meta-produccion-proyecto").html(data);
                $("#modalmetaproduccion").modal('show');

               

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}


function AddMP() {

    var url = baseurl + "/GetMetaById";
    var data = {
        __RequestVerificationToken: token,
        Id: 0
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $("#btnSubmitMetaProd").text("Añadir");
                $('#btnSubmitMetaProd').off('click');
                $('#btnSubmitMetaProd').on('click', AddMetaProduccion);

                $("#lblmetaprod").text("Crear meta de producción");
                $("#frm-meta-produccion-proyecto").html(data);
                $("#modalmetaproduccion").modal('show');



            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}


function CreaMetaProdUI() {
    
    var data = {
        __RequestVerificationToken: token,
        IdProyecto: idproyecto,
        Id: $("#frmMetaProduccion #Id").val(),
        TipoObjetoNombre: "",
        Inicio: $("#frmMetaProduccion #Inicio").val(),
        Fin: $("#frmMetaProduccion #Fin").val(),
        Cantidad: $("#frmMetaProduccion #Cantidad").val(),
        TipoObjeto: $("#frmMetaProduccion #TipoObjeto").val(),
        Nombre: $("#frmMetaProduccion #Nombre").val()
    };

    
    return data;
}

function ValidaMetaProd(data, toast) {
    var errores = "";

    if (data.Inicio == "" || data.Fin=="") {
        errores = errores + "Debe especificar la fecha de inicio y fin";
    }

    if (isNaN(data.Cantidad)) {
        errores = errores + "La cantidad es un valor numérico mayor a 0";
    } else {
        if (data.Cantidad <= 0) {
            errores = errores + "La cantidad es un valor numérico mayor a 0";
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


function UpdateMetaProduccion() {
    PostMetaProduccion(true);
}

function AddMetaProduccion() {
    PostMetaProduccion(false);
}

function PostMetaProduccion(isUpdate) {

    var data = CreaMetaProdUI();

    if (ValidaMetaProd(data, true) == "") {

        var url = "";
        if (isUpdate) {
            url = baseurl + "/UpdateMetaProduccion ";
        } else {
            url = baseurl + "/AddMetaProduccion ";
        }
        

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    if (isUpdate) {
                        toastr.success("La meta ha sido actualizada");
                    } else {
                        toastr.success("La meta ha sido adicionada");
                    }
                    $("#modalmetaproduccion").modal('hide');
                    GetTablePageMP();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }
}


function EliminaMetaProduccion(ids) {

    var url = baseurl + "/DelMetaProduccion";
    var data = {
        __RequestVerificationToken: token,
        Id: ids[0],
        IdProyecto: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("La meta ha sido eliminada");
                GetTablePageMP();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

