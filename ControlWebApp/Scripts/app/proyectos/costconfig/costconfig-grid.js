
var TablaCostobasico = new PluginTabla();
TablaCostobasico.SortColumn = "Fecha";
TablaCostobasico.SortDirection = "Desc";
TablaCostobasico.InitialColumns = "Fecha,Descripcion,Costo,Moneda";
TablaCostobasico.item_pageindex = "paginas";
TablaCostobasico.item_pagesize = "tamanopagina";
TablaCostobasico.modal_columnas = "modalcolumnas";
TablaCostobasico.div_columnas = 'columnpicker';
TablaCostobasico.STORAGE_KEY_COLUMNS = 'costcolumns';
TablaCostobasico.tablePageFunction = "GetTablePage";
TablaCostobasico.div_tabla = "listado";

$(document).ready(function () {
    Eventos();
    TablaCostobasico.ResetGridColumns();
    GetTablePage();
    RefreshKPICostos();
});




//Almacena el tipo actual en edición
var TipoActual = TIPO_SINCLASIFICAR;
var CostoActual = null;

 

//Especifica si el cotneo de elementos debe notificarse al desplegar la tabla
var NotificarConteo = true;

function Eventos() {
    $("#costos").on('click', "#BtnAddCostoSinClasificar", function (event) {
        event.preventDefault();
        TipoActual = TIPO_SINCLASIFICAR;
        $('#frmcostosin').trigger("reset");

        $('#BtnAUCostoSin').off('click');
        $('#BtnAUCostoSin').text("Crear");
        $('#BtnAUCostoSin').on('click', AddCostoBasico);

        $("#lblcostosin").text("Adicionar costo sin clasificar");
        $("#modalcostosinclasificar").modal("show");
    });

    $("#costos").on('click', "#BtnAddCostoClasificado", function (event) {
        event.preventDefault();
        if (GetSelectedTreeNodeText() == "") {

            toastr.warning("Debe seleccionar una categoría o tipo");
            return;
        }
        TipoActual = TIPO_CATALOGOCOSTO;
        $('#frmcostosin').trigger("reset");
        $("#lblcostosin").text("Adicionar costo a " + GetSelectedTreeNodeText());
        $("#modalcostosinclasificar").modal("show");
    });


    $("#costos").on('click', "#BtnEditCosto", function (event) {
        event.preventDefault();
        var items = TablaCostobasico.GetSelectedAttr("tipo");
        if (items == undefined || items==null || items.length == 0) {
            toastr.warning("Debe seleccionar una compra");
            return;
        }
        EditCostoById(TablaCostobasico.GetSelectedIds()[0], items[0]);
    });

    $("#costos").on('click', "#BtnDelCostos", function (event) {
        event.preventDefault();
        var items = TablaCostobasico.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos una compra");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar los costos seleccionados?", "La eliminación será permanente", EliminarCostos);
    });

    $("#costos").on('click', "#BtnPickColumn", function (event) {
        $("#" + TablaCostobasico.modal_columnas + "").modal("show");
    });


    $("#" + TablaCostobasico.modal_columnas).on('click', "#BtnSetColumns", function (event) {
        event.preventDefault();
        TablaCostobasico.SetGridColumns();
    });

    $("#costos").on('click', "#BtnAddCostoUsuario", function (event) {
        event.preventDefault();
       
    });

    $("#costos").on('click', "#BtnAddCostoURol", function (event) {
        event.preventDefault();
    });

    $("#costos").on('click', "#BtnRecalcCostos", function (event) {
        ConfirmarAceptar(null, "¿Desea eliminar recalcular los costos variales?", "Los datos anteriores serán eliminados y sustituidos por el nuevo cálculo", RecalcularCostos);
    });

}


function RefreshKPICostos() {
    var url = baseurl + "../../../kpi/cost/KPICurrencyResume";
    var data = {
        __RequestVerificationToken: token,
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#kpicost").html(data).slideDown();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

//CRUD DE COSTOS
{

    function RecalcularCostos() {
        var url = baseurl + "/ResetCostos";
        var data = {
            __RequestVerificationToken: token,
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    GetTablePage();
                    RefreshKPICostos();
                    toastr.success("Los costos han actualizados");
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }


    function EliminarCostos(ids) {
        var url = baseurl + "/DeleteCosts";
        var data = {
            __RequestVerificationToken: token,
            ids: ids
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("Los costos han sido eliminados");
                    GetTablePage();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function EditCostoById(id, tipo) {

        var data = {
            __RequestVerificationToken: token,
            tipo: tipo,
            id: id
        };

        var url = baseurl + "/GetCostoById";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {

                    switch (parseInt(data.TipoEntrada)) {
                        case TIPO_SINCLASIFICAR:
                        case TIPO_CATALOGOCOSTO:
                            MuestraCostoBasicoUI(data);
                            break;

                        case TIPO_INVETARIO:
                            break;

                        case TIPO_ROL:
                            break;

                        case TIPO_USUARIO:
                            break;
                    }
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );


    }

    function ValidaCosto(data, tipo, toast) {
        var errores = "";
        if (data.IdProyecto == null || data.IdProyecto == undefined || data.IdProyecto == "") {
            errores = "Debe seleccionar un proyecto, ";
        }

        if (data.MonedaId == null || data.MonedaId == undefined || data.MonedaId == "") {
            errores = errores + "Debe seleccionar una moneda, ";
        }


        if (data.Descripcion == "") {
            errores = errores + "Debe introducir una desripcion, ";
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

        if (data.Fecha == null || data.Fecha == undefined || data.Fecha == "") {
            errores = errores + "Debe proporcionar una fecha, ";
        }


        if (tipo == TIPO_CATALOGOCOSTO) {
            if (data.CategoriaCostoId == "" && data.TipoCostoId == "") {
                errores = errores + "Debe seleccionar una categoría o un tipo, ";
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

    function MuestraCostoBasicoUI(costo) {
        TipoActual = costo.TipoEntrada;
        CostoActual = costo;
        $('#frmcostosin').trigger("reset");
        $("#costoid").val(costo.Id);
        $('#dtpfechacostosin').data("DateTimePicker").date(ToJavaScriptDate(costo.Fecha));
        $("#MonedaId").val(costo.MonedaId);
        $("#Descripcion").val(costo.Descripcion);
        $("#Costo").val(costo.Costo);
        $("#tipocostoid").val(costo.TipoCostoId);
        $("#categoriacostoid").val(costo.CategoriaCostoId);
        $("#tipoentrada").val(costo.TipoEntrada);
        $("#Desechable").prop("checked", costo.Desechable);
        $("#lblcostosin").text("Editando costo " + costo.Descripcion);

        $('#BtnAUCostoSin').off('click');
        $('#BtnAUCostoSin').text("Actualizar");
        $('#BtnAUCostoSin').on('click', UpdateCostoBasico);

        $("#modalcostosinclasificar").modal("show");
    }

    function UpdateCostoBasico() {
        var c = ActualizaCostoBasicoUI(CostoActual);

        if (ValidaCosto(c, TipoActual, true) == "") {

            var url = baseurl + "/UpdateCosto ";

            c.__RequestVerificationToken = token;
            c.Fecha = c.Fecha.toDate().toISOString();

            var data = {
                __RequestVerificationToken: token,
                c: c,
                id: CostoActual.Id
            };

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        toastr.success("El costo ha sido actualizado");
                        $("#modalcostosinclasificar").modal("hide");
                        GetTablePage();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        };

    }

    function ActualizaCostoBasicoUI(costo) {

        costo.Fecha = $('#modalcostosinclasificar #dtpfechacostosin').data("DateTimePicker").date();
        costo.MonedaId = $("#modalcostosinclasificar #MonedaId").val();
        costo.Descripcion = $("#modalcostosinclasificar #Descripcion").val();
        costo.Costo = $("#modalcostosinclasificar #Costo").val();
        costo.Desechable = $("#modalcostosinclasificar #Desechable").prop("checked");

        return costo;
    }

    function CreaCostoBasicoUI(tipo) {

        var data = {
            __RequestVerificationToken: token,
            Id: $("#modalcostosinclasificar #costoid").val(),
            IdProyecto: GetIdProyecto(),
            Fecha: $('#modalcostosinclasificar #dtpfechacostosin').data("DateTimePicker").date(),
            MonedaId: $("#modalcostosinclasificar #MonedaId").val(),
            Descripcion: $("#modalcostosinclasificar #Descripcion").val(),
            Costo: $("#modalcostosinclasificar #Costo").val(),
            Desechable: $("#modalcostosinclasificar #Desechable").prop("checked"),
            TipoCostoId: GetSelectedTypeId(),
            CategoriaCostoId: GetSelectedCategoryId(),
            TipoEntrada: tipo
        };

        if (isNaN(data.Id)) {
            data.Id = 0;
        }

        return data;
    }

    function AddCostoBasico() {

        var data = CreaCostoBasicoUI(TipoActual);

        if (ValidaCosto(data, TipoActual, true) == "") {

            var url = baseurl + "/AddCosto ";

            data.Fecha = data.Fecha.toDate().toISOString();

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        $("#modalcostosinclasificar").modal("hide");
                        toastr.success("El costo ha sido adicionado");
                        GetTablePage();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        }
    }
}



// Control de la tabla
{
    function ClearFilter() {
        NotificarConteo = true;
        $('#frmfilter').trigger("reset");
        $('#SFechaI').data("DateTimePicker").date(null);
        $('#SFechaF').data("DateTimePicker").date(null);
        GetTablePage();
    }

    function ApplyFilter() {
        NotificarConteo = true;
        GetTablePage();
    }


    function GetTablePage() {

        var url = baseurl + "/GetPageResults";
        var data = {
            __RequestVerificationToken: token,
            ProyectoId: GetIdProyecto(),
            Buscar: GetTextoBusqueda(),
            page: TablaCostobasico.GetPageIndex(),
            pagesize: TablaCostobasico.GetPageSize(),
            SortColumn: TablaCostobasico.GetSortColumn(),
            SortDirection: TablaCostobasico.GetSortDirection(),
            Columnas: TablaCostobasico.GetColumns(),
            Params: GetSearchParams()
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#" + TablaCostobasico.div_tabla + "").html(data);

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


    function GetIdProyecto() {
        return GetGlobalSelectedProjectId();
    }

    function GetTextoBusqueda() {
        return $("#SContenido").val();
    }

    function GetSearchParams() {
        var p = {};

        if ($("#STipoCompraId").val() != "") {
            p.tipoentradacosto = $("#STipoCompraId").val();
        }

        if ($("#SMonedaId").val() != "") {
            p.monedaid = $("#SMonedaId").val();
        }

        if ($('#SFechaI').data("DateTimePicker").date() != null) {
            p.fechainicio = $('#SFechaI').data("DateTimePicker").date().toDate().toISOString();
        }

        if ($('#SFechaF').data("DateTimePicker").date() != null) {
            p.fechafin = $('#SFechaF').data("DateTimePicker").date().toDate().toISOString();
        }

        if (!(isNaN($("#SCostoI").val() ))) {
            p.costoi = $("#SCostoI").val();
        }

        if (!(isNaN($("#SCostoF").val()))) {
            p.costof = $("#SCostoF").val();
        }
        return p;
    }

}



  