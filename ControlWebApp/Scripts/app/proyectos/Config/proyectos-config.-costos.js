var TablaCostos = new PluginTabla();
TablaCostos.SortColumn = "";
TablaCostos.SortDirection = "";
TablaCostos.InitialColumns = "Fecha,Descripcion,Categoria,Costo,Cantidad,Total,Desechable,Moneda,EsRecurrente,Periodo";
TablaCostos.item_pageindex = "paginas";
TablaCostos.item_pagesize = "tamanopagina";
TablaCostos.modal_columnas = "";
TablaCostos.div_columnas = 'columnpicker';
TablaCostos.STORAGE_KEY_COLUMNS = 'costoscolumnsv2';
TablaCostos.tablePageFunction = "GetTablePageCostos";
TablaCostos.div_tabla = "listacostos";

var SitioActual;

$(document).ready(function () {
    EventosCostos();
    TablaCostos.ResetGridColumns();
});

function EventosCostos() {
    $("#costos").on('click', "#BtnEdicosto", function (event) {
        event.preventDefault();

        var items = TablaCostos.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un costo");
            return;
        }

        ShowEditICosto(items[0]);
    });

    $("#costos").on('click', "#BtnAddCosto", function (event) {
        event.preventDefault();
        ShowEditICosto(0);
    });



    $("#costos").on('click', "#BtnRemoveCosto", function (event) {
        event.preventDefault();

        var items = TablaCostos.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar uno o más costos");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea remover del proyecto los costos seleccionados?", "Los costos será removidos de manera permanente y será posible recuperarlos.", EliminaCostoPry);
    });

}

function GetTablePageCostos() {

    var url = baseurl + "/GetPageResultsCostos";
    var data = {
        __RequestVerificationToken: token,
        Buscar: GetTextoBusquedaCostos(),
        page: TablaCostos.GetPageIndex(),
        pagesize: TablaCostos.GetPageSize(),
        SortColumn: TablaCostos.GetSortColumn(),
        SortDirection: TablaCostos.GetSortDirection(),
        Columnas: TablaCostos.GetColumns(),
        Params: GetSearchParamsCostos(),
        IdProyecto: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaCostos.div_tabla + "").html(data);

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

function GetTextoBusquedaCostos() {
    return "";
}

function GetSearchParamsCostos() {
    var p = {};
    return p;
}

function ShowEditICosto(id) {

    var url = baseurl + "/EditCosto";
    var data = {
        __RequestVerificationToken: token,
        ProyectoId: idproyecto,
        Id: id
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $('#btnSubmitCostoProy').off('click');

                if (id == 0) {
                    $("#btnSubmitCostoProy").text("Crear");
                    $("#lblModalCostoPry").text("Crear costo");
                    $('#btnSubmitCostoProy').on('click', AddCostoProyecto);
                } else {
                    $("#lblModalCostoPry").text("Actualizar costo");
                    $("#btnSubmitCostoProy").text("Actualizar");
                    $('#btnSubmitCostoProy').on('click', UpdateCostoPry);
                }
                
                
                $("#frm-costo-proyecto").html(data);
                $("#modalcosto").modal('show');



            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}



function UpdateActivosInventario() {

    var url = baseurl + "/ObtieneInventario";
    var data = {
        __RequestVerificationToken: token,
        ProyectoId: idproyecto,
        CategoriaId: $("#modalcosto #CategoriaId").val()
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $('#modalcosto #ActivoInventarioId').html(' ');
                $.each(data, function (i, item) {
                    var texto = item.Marca + ' ' + item.Modelo + ' ' + item.NoSerie + ' ' +  item.Descripcion;
                    $('#modalcosto #ActivoInventarioId').append($('<option>').text(texto).attr('value', item.Id));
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


function CreaCostoUI() {

    var data = {
        __RequestVerificationToken: token,
        IdProyecto: idproyecto,
        Id: $("#frmCostoPry #Id").val(),
        MonedaId: $("#frmCostoPry #MonedaId").val(),
        Costo: $("#frmCostoPry #Costo").val(),
        Descripcion: $("#frmCostoPry #Descripcion").val(),
        Desechable: $("#frmCostoPry #Desechable").is(':checked'),
        EsRecurrente: $("#frmCostoPry #EsRecurrente").is(':checked'),
        PeriodoPagoId: $("#frmCostoPry #PeriodoPagoId").val(),
        Cantidad: $("#frmCostoPry #Cantidad").val(),
    };


    return data;
}

function ValidaCostoPry(data, toast) {
    var errores = "";


    if (data.Costo<0) {
        errores = errores + "El costo debe ser mayor o igual a cero<br/>";
    }

    if (data.Cantidad <= 0) {
        errores = errores + "La cantidad debe ser mayor a cero<br/>";
    }

    if (data.Descripcion.replace(/ /g, '') == "") {
        errores = errores + "Debe proporcionar una descripción<br/>";
    }

    if (data.EsRecurrente && data.PeriodoPagoId=="P0") {
        errores = errores + "Debe proporcionar un periodo para la recurrencia<br/>";
    }
    

    if (errores.length > 0) {
        errores = errores.substring(0, errores.length - 2);
        if (toast) {
            toastr.warning(errores);
        }
    }

    return errores;
}


function UpdateCostoPry() {
    PostCostoPry(true);
}

function AddCostoProyecto() {
   PostCostoPry(false);
}

function PostCostoPry(isUpdate) {

    
    var data = CreaCostoUI();


    if (ValidaCostoPry(data, true) == "") {

        var url = baseurl + "/AddUpdateCosto";


        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    if (isUpdate) {
                        toastr.success("El costo ha sido actualizado");
                    } else {
                        toastr.success("El vosto ha sido adicioando");
                    }
                    $("#modalcosto").modal('hide');
                    GetTablePageCostos();
                    GetCostoVariosProyecto();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }
}


function EliminaCostoPry(ids) {

    var url = baseurl + "/RemoveCostos";
    var data = {
        __RequestVerificationToken: token,
        Ids: ids
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("Los costos han sido eliminados");
                GetTablePageCostos();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

