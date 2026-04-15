var TablaLotes = new PluginTabla();
TablaLotes.SortColumn = "Nombre";
TablaLotes.SortDirection = "ASC";
TablaLotes.InitialColumns = "Nombre,FechaCreacion,EstadoString,Proyecto,TipoLote,MetaProduccion,Cajas,Expedientes,Paginas";
TablaLotes.item_pageindex = "paginas";
TablaLotes.item_pagesize = "tamanopagina";
TablaLotes.modal_columnas = "modalcolumnasLotes";
TablaLotes.div_columnas = 'columnpicker';
TablaLotes.STORAGE_KEY_COLUMNS = 'lotescolumnsv1';
TablaLotes.tablePageFunction = "GetTablePageLotes";
TablaLotes.div_tabla = "listaLotes";

$(document).ready(function () {
    EventosLote();
    TablaLotes.ResetGridColumns();
    GetTablePageLotes();
});




//Almacena el lote actual en edición
var LoteActual = null;



//Especifica si el cotneo de elementos debe notificarse al desplegar la tabla
var NotificarConteo = true;

function EventosLote() {
    $("#lotes").on('click', "#BtnAddLote", function (event) {
        event.preventDefault();
        MostrarEditorLote(null);
    });

    $("#lotes").on('click', "#BtnEditLote", function (event) {
        event.preventDefault();
        var items = TablaLotes.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un lote");
            return;
        }
        EditLoteById(TablaLotes.GetSelectedIds()[0]);
    });

    $("#lotes").on('click', "#BtnDelLote", function (event) {
        event.preventDefault();
        var items = TablaLotes.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un lote");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar los lotes seleccionados?", "La eliminación será permanente", EliminarLotes);
    });

    $("#lotes").on('click', "#BtnPickColumn", function (event) {
        $("#" + TablaLotes.modal_columnas + "").modal("show");
    });

    $("#" + TablaLotes.modal_columnas).on('click', "#BtnSetColumns", function (event) {
        event.preventDefault();
        TablaLotes.SetGridColumns();
    });

    $("#lotes").on('click', "#BtnResumeLote", function () {
        event.preventDefault();
        var items = TablaLotes.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un lote");
            return;
        }
        MuestraResumenLote(items[0]);
    });

    $("#lotes").on('click', "#BtnContentLote", function () {
        event.preventDefault();
        var items = TablaLotes.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un lote");
            return;
        }
        MuestraContenidoLote(items[0]);
    });

    $("#lotes").on('click', "#BtnDetalleLote", function () {
        event.preventDefault();
        var items = TablaLotes.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un lote");
            return;
        }
        MuestraDetalleLote(items[0]);
    });

}

function m(id) {
    MuestraDetalleLote(id);
}

//CRUD DE LOTES
{
    function MostrarEditorLote(Lote) {

        

        var url = baseurl + "/EditorLote ";
        var titulo, textoBoton;
        var IdLote = Lote !== null ? Lote.IdLote : 0;

        console.log(IdLote);

        var data = {
            __RequestVerificationToken: token,
            id: IdLote
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    MuestraLoteUI(data, IdLote > 0 ? true : false);

                } else {
                    toastr.error("Error: " + errorThrown);
                }
            }
        );

    }


    function AddLote() {

        var data = CreaLoteUI();

        if (ValidaLote(data, true) == "") {

            var url = baseurl + "/AddLote ";

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        $("#modalLotes").modal("hide");
                        toastr.success("El lote ha sido adicionado");
                        GetTablePageLotes();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        }
    }

    function UpdateLote() {
        var c = ActualizaLoteUI(LoteActual);

        if (ValidaLote(c, true) == "") {

            var url = baseurl + "/UpdateLote";

            c.__RequestVerificationToken = token;

            var data = {
                __RequestVerificationToken: token,
                id: c.IdLote,
                l: c
            };

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        toastr.success("El lote ha sido actualizado");
                        $("#modalLotes").modal("hide");
                        GetTablePageLotes();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        };

    }

    function EditLoteById(id) {

        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        var url = baseurl + "/GetLoteById";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    MuestraLoteUI(data, true);
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );


    }

    function EliminarLotes(ids) {
        var url = baseurl + "/DeleteLotes";
        var data = {
            __RequestVerificationToken: token,
            ids: ids
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("Los lotes han sido eliminados");
                    GetTablePageLotes();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function ValidaLote(data, toast) {
        var errores = "";

        if (data.Nombre == "") {
            errores = errores + "Debe introducir un nombre, ";
        }

        if (data.IdProyecto == "") {
            errores = errores + "<br />Debe elegir un lote, ";
        }

        if (data.IdSitioLaboral == "") {
            errores = errores + "<br />Debe elegir un sitio laboral, ";
        }

        if (data.IdTipoLote == "") {
            errores = errores + "<br />Debe elegir un tipo de lote, ";
        }

        if (data.IdMetaProduccion == "") {
            errores = errores + "<br />Debe elegir una entrega, ";
        }

        if (errores.length > 0) {
            errores = errores.substring(0, errores.length - 2);
            if (toast) {
                toastr.warning(errores);
            }
        }


        return errores;
    }

    function ActualizaLoteUI(lote) {


        lote.IdLote = $("#modalLotes #loteid").val();
        lote.Nombre = $("#modalLotes #Nombre").val();
        lote.IdProyecto = $("#modalLotes #IdProyecto").val();
        lote.IdSitioLaboral = $("#modalLotes #IdSitioLaboral").val();
        lote.IdTipoLote = $("#modalLotes #IdTipoLote").val();
        lote.IdMetaProduccion = $("#modalLotes #IdMetaProduccion").val();
        lote.OrdenServicio = $("#modalLotes #OrdenServicio").prop("checked");


        return lote;
    }

    function CreaLoteUI() {

        var data = {
            __RequestVerificationToken: token,
            IdLote: $("#modalLotes #loteid").val(),
            Nombre: $("#modalLotes #Nombre").val(),
            IdProyecto: $("#modalLotes #IdProyecto").val(),
            IdSitioLaboral: $("#modalLotes #IdSitioLaboral").val(),
            IdTipoLote: $("#modalLotes #IdTipoLote").val(),
            IdMetaProduccion: $("#modalLotes #IdMetaProduccion").val(),
            OrdenServicio: $('#modalLotes #OrdenServicio').prop("checked")
        };

        if (!data.IdLote) {
            data.IdLote = 0;
        }

        return data;
    }

    function MuestraLoteUI(lote, editar) {
        LoteActual = lote;
        $('#frmLotes').trigger("reset");
        $("#modalLotes #loteid").val(lote.IdLote);
        $("#modalLotes #Nombre").val(lote.Nombre);
        $("#modalLotes #IdProyecto").val(lote.IdProyecto !== "" ? lote.IdProyecto : $("#modalLotes #IdProyecto option:first").val());
        $("#modalLotes #IdSitioLaboral").val(lote.IdSitioLaboral !== "" ? lote.IdSitioLaboral : $("#modalLotes #IdSitioLaboral option:first").val());
        $("#modalLotes #IdTipoLote").val(lote.IdTipoLote !== "" ? lote.IdTipoLote : $("#modalLotes #IdTipoLote option:first").val());
        $("#modalLotes #IdMetaProduccion").val(lote.IdMetaProduccion !== null ? lote.IdMetaProduccion : $("#modalLotes #IdMetaProduccion option:first").val());

        if (lote.OrdenServicio === true) {
            $("#modalLotes #OrdenServicio").prop("checked", true);
        }

        if (editar) {
            $('#btnAULotes').off('click');
            $('#btnAULotes').text("Actualizar");
            $('#lblLotes').text("Editar " + lote.Nombre);
            $('#btnAULotes').on('click', UpdateLote);
        } else {
            $("#modalLotes #IdProyecto").prop("disabled", true);
            $('#btnAULotes').off('click');
            $('#btnAULotes').text("Crear");
            $('#lblLotes').text("Crear nuevo lote");
            $('#btnAULotes').on('click', AddLote);
        }
        

        $("#modalLotes").modal("show");
    }

    function MuestraResumenLote(id) {
        var url = baseurl + "/Details";

        window.location.href = url + "?id=" + id;;
    }

    function MuestraContenidoLote(id) {
        var url = baseurl + "/ElementosLote";

        window.location.href = url + "?id=" + id;
    }

    function MuestraDetalleLote(id) {
        var url = baseurl + "/_DetalleLote";
        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus === "success") {
                    
                    $("#mainrow").hide('500');
                    $("#detalleLoteRow").html("");
                    $("#detalleLoteRow").html(data);
                    $("#detalleLoteRow").show('700');

                    ReadyCajas(id);

                    $("#BtnRegresar").on('click', function () {
                        $("#detalleLoteRow").html("");
                        $("#detalleLoteRow").hide('500');
                        $("#mainrow").show('500');
                    });

                }
            });
    }
}


// Control de la tabla
{
    function ClearFilter() {
        NotificarConteo = true;
        $('#frmfilter').trigger("reset");
        $('#SFechaC').data("DateTimePicker").date(null);
        GetTablePageLotes();
    }

    function ApplyFilter() {
        NotificarConteo = true;
        GetTablePageLotes();
    }

    function GetTablePageLotes() {

        var url = baseurl + "/GetPageResults";
        var data = {
            __RequestVerificationToken: token,
            Buscar: GetTextoBusqueda(),
            page: TablaLotes.GetPageIndex(),
            pagesize: TablaLotes.GetPageSize(),
            SortColumn: TablaLotes.GetSortColumn(),
            SortDirection: TablaLotes.GetSortDirection(),
            Columnas: TablaLotes.GetColumns(),
            Params: GetSearchParams()
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#" + TablaLotes.div_tabla + "").html(data);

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

        if ($('#SFechaC').data("DateTimePicker").date() != null) {
            p.fechaCreacion = $('#SFechaC').data("DateTimePicker").date().toDate().toISOString();
        }

        p.EstadoLote = $("#EstadoLote").val();
        p.IdMetaProduccion = $("#metaproduccionid").val();
        p.Caja = $("#caja").val();
        p.Expediente = $("#expediente").val();
        p.CajasVacias = $("#boxEmpty").prop("checked");
       

        return p;
    }

}



