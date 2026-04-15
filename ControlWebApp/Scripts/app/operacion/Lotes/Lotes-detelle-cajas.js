var TablaCajas = new PluginTabla();
TablaCajas.SortColumn = "CodigoInterno";
TablaCajas.SortDirection = "ASC";
TablaCajas.InitialColumns = "CodigoInterno";
TablaCajas.item_pageindex = "paginas";
TablaCajas.item_pagesize = "tamanopagina";
TablaCajas.modal_columnas = "modalcolumnasCajas";
TablaCajas.div_columnas = 'columnpicker';
TablaCajas.STORAGE_KEY_COLUMNS = 'cajascolumns';
TablaCajas.tablePageFunction = "GetTablePageCajas";
TablaCajas.div_tabla = "listaCajas";

//$(document).ready(function () {
//    EventosCaja();
//    TablaCajas.ResetGridColumns();
//    GetTablePageCajas();
//});

function ReadyCajas(IdLote) {
    $(".panel-left").resizable({
        handleSelector: ".splitter",
        resizeHeight: false
    });
    
    if (IdLote > 0) {
        EventosCaja();
        TablaCajas.ResetGridColumns();
        GetTablePageCajas(IdLote);
    } else {
        toastr("Seleccione un lote");
    }
    
}

//Almacena el caja actual en edición
var CajaActual = null;

//Especifica si el cotneo de elementos debe notificarse al desplegar la tabla
var NotificarConteo = true;

function EventosCaja() {
    $("#cajas").on('click', "#BtnAddCajas", function (event) {
        event.preventDefault();
        MostrarAddCajas();
    });

    $("#cajas").on('click', "#BtnRenameCaja", function (event) {
        event.preventDefault();
        var items = TablaCajas.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un caja");
            return;
        }
        EditCajaById(TablaCajas.GetSelectedIds()[0]);
    });

    $("#cajas").on('click', "#BtnDeleteCaja", function (event) {
        event.preventDefault();
        var items = TablaCajas.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un caja");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar las cajas seleccionadas?", "La eliminación será permanente", EliminarCajas);
    });

    $("#cajas").on('click', "#BtnExportarCajas", function (event) {
        event.preventDefault();
        GetFile();
    });

    $("#cajas").on('change', ".select-rowid", function (event) {
        event.preventDefault();
        var items = TablaCajas.GetSelectedIds();
        if (items[0]) {
            MostrarDetalleCaja(items[0]);
        }
    });

}

function MuestraModalGeneral(titulo, icono, htmlData, textoBoton, funcionBoton) {
    $("#LblTituloModalGeneral").text(titulo);
    $("#IconTituloModalGeneral").removeClass("").addClass("fa fa-" + icono + " text-warning");

    $("#modalgeneralbody").html("");
    $("#modalgeneralbody").html(htmlData);

    $("#BtnSubmitModalGeneral").off('click');
    $("#BtnSubmitModalGeneral").text(textoBoton);
    $("#BtnSubmitModalGeneral").on('click', funcionBoton);

    $("#modalgeneral").modal('show');
}

//CRUD DE Cajas
{
    function MostrarAddCajas() {
        var url = baseurl + "/_EditorAddCajasLote";
        data = {};
        AjaxGet(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    MuestraModalGeneral("Añadir cajas al lote " + GetNombreLote(), "archive", data,
                        "Crear", AddCajas);
                } else {
                    toastr.error("Error: " + errorThrown);
                }
            }
        );
    }

    function AddCajas() {

        var data = CreaCajasUI();

        if (ValidaLote(data, true) == "") {

            //var url = baseurl + "/AddCajasLote";
            var url = baseurl + "/AddCajasALote";
            

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        $("#modalgeneral").modal("hide");
                        toastr.success("Las cajas han sido adicionadas al lote");
                        GetTablePageCajas();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        }
    }

    function EditCajaById(id) {

        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        var url = baseurl + "/GetCajaById";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    MuestraCajaUI(data);
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );


    }

    function UpdateCaja() {
        var c = ActualizaCajaUI(CajaActual);

        if (ValidaCaja(c, true) == "") {

            var url = baseurl + "/UpdateCaja";

            c.__RequestVerificationToken = token;

            var data = {
                __RequestVerificationToken: token,
                id: c.IdCaja,
                c: c
            };

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        toastr.success("La caja ha sido actualizada");
                        $("#modalRenameCaja").modal("hide");
                        GetTablePageCajas();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        };

    }

    function EliminarCajas(ids) {
        var url = baseurl + "/DeleteCajas";
        var data = {
            __RequestVerificationToken: token,
            ids: ids
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("Los cajas han sido eliminados");
                    GetTablePageCajas();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function ValidaCaja(data, toast) {
        var errores = "";

        if (data.CodigoInterno == "") {
            errores = errores + "Debe introducir un codigo, ";
        }

        if (errores.length > 0) {
            errores = errores.substring(0, errores.length - 2);
            if (toast) {
                toastr.warning(errores);
            }
        }


        return errores;
    }

    function ActualizaCajaUI(caja) {

        caja.IdLote = GetIdLote();
        caja.IdCaja = $("#frmrenameCaja #idcaja").val();
        caja.CodigoInterno = $("#frmrenameCaja #CodigoInterno").val();

        return caja;
    }

    function CreaCajasUI() {

        var data = {
            __RequestVerificationToken: token,
            IdLote: $("#frmAddCajasLote #idlote").val(),
            prefix: $("#frmAddCajasLote #prefix").val(),
            inicial: $("#frmAddCajasLote #inicial").val(),
            final: $("#frmAddCajasLote #final").val(),
            listado: $("#frmAddCajasLote #listado").val(),
        };

        if (!data.IdLote) {
            data.IdLote = GetIdLote();
        }

        return data;
    }

    function MuestraCajaUI(caja) {
        CajaActual = caja;
        $('#frmLotes').trigger("reset");
        $("#modalRenameCaja #idcaja").val(caja.IdCaja);
        $("#modalRenameCaja #CodigoInterno").val(caja.CodigoInterno);
        $("#lblRenombrar").text("Caja");

        $("#PaginasExp").hide();
        $("#Paginas").val(0);

        $("#btnSubmitRenameCaja").off('click');
        $("#btnSubmitRenameCaja").text("Actualizar");
        $("#btnSubmitRenameCaja").on('click', UpdateCaja);

        $("#lblRenameCaja").text("Renombrar caja " + caja.CodigoInterno);
        $("#modalRenameCaja").modal("show");
    }

    function GetFile() {
        var url = baseurl + "/ExportaElementosLote";
        var data = {
            __RequestVerificationToken: token,
            id: GetIdLote()
        };

        window.location.href = url + "?id=" + GetIdLote();

    }
}


// Control de la tabla
{
    function GetIdLote() {
        return $("#detalleLoteRow #hdnIdLote").val();
    }

    function GetNombreLote() {
        return $("#detalleLoteRow #hdnNombreLote").val();
    }

    function GetFiltroExpediente() {
        return $("#expediente").val();
    }

    function GetFiltroCaja() {
        return $("#caja").val();
    }

    function GetSearchCajaParams() {
        var p = {};

        p.CajasVacias = $("#boxEmpty").prop("checked");

        return p;
    }

    function GetTablePageCajas(IdLote) {
        var url = baseurl + "/GetPageResultsCaja";
        var data = {
            __RequestVerificationToken: token,
            //Buscar: GetTextoBusqueda(),
            IdLote: GetIdLote(),
            page: TablaCajas.GetPageIndex(),
            pagesize: TablaCajas.GetPageSize(),
            SortColumn: TablaCajas.GetSortColumn(),
            SortDirection: TablaCajas.GetSortDirection(),
            Columnas: TablaCajas.GetColumns(),
            FiltroCaja: GetFiltroCaja(),
            FiltroExpediente: GetFiltroExpediente(),
            Params: GetSearchCajaParams()
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#" + TablaCajas.div_tabla + "").html(data);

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
}



