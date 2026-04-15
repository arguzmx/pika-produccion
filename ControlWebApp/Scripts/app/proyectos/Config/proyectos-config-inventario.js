var TablaInventario = new PluginTabla();
TablaInventario.SortColumn = "Marca";
TablaInventario.SortDirection = "Asc";
TablaInventario.InitialColumns = "Marca,Modelo,NoSerie,Descripcion,Costo,Moneda,Periodo";
TablaInventario.item_pageindex = "paginas";
TablaInventario.item_pagesize = "tamanopagina";
TablaInventario.modal_columnas = "";
TablaInventario.div_columnas = 'columnpicker';
TablaInventario.STORAGE_KEY_COLUMNS = 'metasprodcolumns';
TablaInventario.tablePageFunction = "GetTablePageInventario";
TablaInventario.div_tabla = "listainventario";

var SitioActual;

$(document).ready(function () {
    EventosInventario();
    TablaInventario.ResetGridColumns();
});

function EventosInventario() {
    $("#inventario").on('click', "#BtnEdiInventario", function (event) {
        event.preventDefault();

        var items = TablaInventario.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un activo del inventario");
            return;
        }

        ShowEditInventario(items[0]);
    });

    $("#inventario").on('click', "#BtnAddInvetario", function (event) {
        event.preventDefault();
        ShowAddInv();
    });

    $("#modalinventario").on('change', "#CategoriaId", function (event) {
        event.preventDefault();
        UpdateActivosInventario();
    });

    $("#inventario").on('click', "#BtnRemoveInventario", function (event) {
        event.preventDefault();

        var items = TablaInventario.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar uno o más activo del inventario");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea remover del proyecto los inventarios seleccionados?", "El activo será removido del proyecto pero estará disponile para la aplicación.", EliminaActivosInventario);
    });

}

function GetTablePageInventario() {

    var url = baseurl + "/GetPageResultsInventario";
    var data = {
        __RequestVerificationToken: token,
        Buscar: GetTextoBusquedaInv(),
        page: TablaInventario.GetPageIndex(),
        pagesize: TablaInventario.GetPageSize(),
        SortColumn: TablaInventario.GetSortColumn(),
        SortDirection: TablaInventario.GetSortDirection(),
        Columnas: TablaInventario.GetColumns(),
        Params: GetSearchParamsInv(),
        IdProyecto: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaInventario.div_tabla + "").html(data);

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

function GetTextoBusquedaInv() {
    return "";
}

function GetSearchParamsInv() {
    var p = {};
    return p;
}

function UpdateActivosInventario() {

    var url = baseurl + "/ObtieneInventario";
    var data = {
        __RequestVerificationToken: token,
        ProyectoId: idproyecto,
        CategoriaId: $("#modalinventario #CategoriaId").val()
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $('#modalinventario #ActivoInventarioId').html(' ');
                $.each(data, function (i, item) {
                    var texto = item.Marca + ' ' + item.Modelo + ' ' + item.NoSerie + ' ' +  item.Descripcion;
                    $('#modalinventario #ActivoInventarioId').append($('<option>').text(texto).attr('value', item.Id));
                });

                if (data.length == 0) {
                    toastr.warning("No hay activos disponibles");
                }

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

//CRUD Horarios
function ShowEditInventario(id) {

    var url = baseurl + "/EditInvetario";
    var data = {
        __RequestVerificationToken: token,
        ProyectoId: idproyecto,
        Id: id
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $("#btnSubmitInven").text("Actualizar");
                $('#btnSubmitInven').off('click');
                $('#btnSubmitInven').on('click', UpdateInventario);

                $("#lblModalInventario").text("Actualizar activo inventario");
                $("#frm-inventario-proyecto").html(data);
                $("#modalinventario").modal('show');



            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}


function ShowAddInv() {

    var url = baseurl + "/EditInvetario";
    var data = {
        __RequestVerificationToken: token,
        ProyectoId: idproyecto,
        Id: 0
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $("#btnSubmitInven").text("Añadir");
                $('#btnSubmitInven').off('click');
                $('#btnSubmitInven').on('click', AddInvetario);

                $("#lblModalInventario").text("Añadir activo inventario");
                $("#frm-inventario-proyecto").html(data);
                $("#modalinventario").modal('show');



            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}


function CreaInventerioUI() {

    var data = {
        __RequestVerificationToken: token,
        IdProyecto: idproyecto,
        ActivoInventarioId: $("#frmNomina #ActivoInventarioId").val(),
        Costo: $("#frmNomina #Costo").val(),
        MonedaId: $("#frmNomina #MonedaId").val(),
        PeriodoPagoId: $("#frmNomina #PeriodoPagoId").val(),
    };


    return data;
}

function ValidaInventario(data, toast) {
    var errores = "";


    if (data.Costo<0) {
        errores = errores + "El costo debe ser mayor o igual a cero";
    }

    if (data.ActivoInventarioId == undefined || data.ActivoInventarioId == "" || data.ActivoInventarioId=="") {
        errores = errores + "Debe seleccionar un activo del inventario";
    }
    

    if (errores.length > 0) {
        errores = errores.substring(0, errores.length - 2);
        if (toast) {
            toastr.warning(errores);
        }
    }

    return errores;
}


function UpdateInventario() {
    PostInvetario(true);
}

function AddInvetario() {

   PostInvetario(false);
}

function PostInvetario(isUpdate) {

    var data = CreaInventerioUI();

    if (ValidaInventario(data, true) == "") {

        var url = "";
        if (isUpdate) {
            url = baseurl + "/UpdateInvetario ";
        } else {
            url = baseurl + "/UpdateInvetario ";
        }


        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    if (isUpdate) {
                        toastr.success("El activo ha sido actualizado");
                    } else {
                        toastr.success("El activo ha sido adicioando");
                    }
                    $("#modalinventario").modal('hide');
                    GetTablePageInventario();
                    GetCostoactualInv();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }
}


function EliminaActivosInventario(ids) {

    var url = baseurl + "/RemoveInvetario";
    var data = {
        __RequestVerificationToken: token,
        Ids: ids,
        ProyectoId: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("Los activos han sido eliminados");
                GetTablePageInventario();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

