var TablaExpedientes = new PluginTabla();
TablaExpedientes.SortColumn = "CodigoInterno";
TablaExpedientes.SortDirection = "ASC";
TablaExpedientes.InitialColumns = "CodigoInterno,Indice,ConteoArchivos,Ruta,IdImportacion";
TablaExpedientes.item_pageindex = "paginas";
TablaExpedientes.item_pagesize = "tamanopagina";
TablaExpedientes.modal_columnas = "modalcolumnasExpedientes";
TablaExpedientes.div_columnas = 'columnpicker';
TablaExpedientes.STORAGE_KEY_COLUMNS = 'lote-detail-expedientescolumns';
TablaExpedientes.tablePageFunction = "GetTablePageExpedientes";
TablaExpedientes.div_tabla = "listaExpedientes";

//$(document).ready(function () {
//    EventosExpediente();
//    TablaExpedientes.ResetGridColumns();
//    GetTablePageExpedientes();
//});

function ReadyExpedientes(IdCaja) {
    IdCajaActual = IdCaja;
    EventosExpediente();
    TablaExpedientes.ResetGridColumns();
    GetTablePageExpedientes();
}


//Alacemna la caja actual del exp
var IdCajaActual = 0;
//Almacena el expediente actual en edición
var ExpedienteActual = null;

//Especifica si el cotneo de elementos debe notificarse al desplegar la tabla
var NotificarConteo = true;

function EventosExpediente() {
    $("#expedientes").on('click', "#BtnAddExp", function (event) {
        event.preventDefault();
        $("#frmAddExpCaja").trigger("reset");
        $("#idcajaexp").val(IdCajaActual);
        $('#btnaddexp').off('click');
        $('#btnaddexp').text("Crear");
        $('#btnaddexp').on('click', AddExpedienteCaja);

        $("#lblAddExpCaja").text("Añadir expedientes a " + GetCICaja());
        $("#modelAddExpe").modal("show");
    });

    $("#expedientes").on('click', "#BtnAddExpLista", function (event) {
        event.preventDefault();
        $("#frmAddExpLista").trigger("reset");
        $("#idlotelista").val(GetIdLote());
        $('#BtnSubmitAddExpLista').off('click');
        $('#BtnSubmitAddExpLista').text("Crear");
        $('#BtnSubmitAddExpLista').on('click', AddElementosLote);

        $("#lblAddExpLista").text("Crear expedientes del lote " + GetNombreLote());
        $("#modalExpLista").modal("show");
    });

    $("#expedientes").on('click', "#BtnEditExp", function (event) {
        event.preventDefault();
        var items = TablaExpedientes.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un expediente");
            return;
        }
        EditExpById(TablaExpedientes.GetSelectedIds()[0]);
    });

    $("#expedientes").on('click', "#BtnDelExp", function (event) {
        event.preventDefault();
        var items = TablaExpedientes.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un expediente");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar los expedientes seleccionados?", "La eliminación será permanente", DeleteExpedientes);
    });
}

//CRUD DE LOTES
{
    function AddExpedienteCaja() {

        var data = CreaExpCajaUI();

        if (ValidaExpedientesCaja(data, true) == "") {

            var url = baseurl + "/AddExpedientesACaja ";

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        $("#modelAddExpe").modal("hide");
                        if (data !== "") toastr.warning(data);
                        toastr.success("Los Expedientes han sido adicionados");
                        GetTablePageExpedientes();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        }
    }

    function AddElementosLote() {
        var data = {
            __RequestVerificationToken: token,
            IdLote: GetIdLote(),
            listado: $("#frmAddExpLista #listado").val()
        };
        var url = baseurl + "/AddExpedientesLista";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#modalExpLista").modal("hide");
                    if (data !== "") toastr.warning(data);
                    toastr.success("Los Expedientes han sido adicionados");
                    GetTablePageExpedientes();
                    GetTablePageCajas();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function EditExpById(id) {

        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        var url = baseurl + "/GetExpedienteById";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    MuestraExpedienteUI(data);
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );


    }

    function UpdateExpediente() {
        var e = ActualizaExpedienteUI(ExpedienteActual);

        if (ValidaCaja(e, true) == "") {

            var url = baseurl + "/UpdateExpediente";

            e.__RequestVerificationToken = token;

            var data = {
                __RequestVerificationToken: token,
                id: e.IdExpediente,
                e: e
            };

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        toastr.success("El expediente ha sido actualizado");
                        $("#modalRenameCaja").modal("hide");
                        GetTablePageExpedientes();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        };

    }

    function DeleteExpedientes(ids) {
        var url = baseurl + "/DeleteExpedientes";
        var data = {
            __RequestVerificationToken: token,
            ids: ids
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("Los expedientes han sido eliminados");
                    GetTablePageExpedientes();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function ValidaExpedientesCaja(data, toast) {
        var errores = "";

        if (data.start <= 0 || data.end <=0) {
            errores = errores + "El inicio y fin deben ser enteros mayores a cero";
        }

        if (errores.length > 0) {
            errores = errores.substring(0, errores.length - 2);
            if (toast) {
                toastr.warning(errores);
            }
        }


        return errores;
    }

    function ActualizaExpedienteUI(expediente) {

        expediente.IdExpediente = ExpedienteActual.IdExpediente;
        expediente.IdLote = GetIdLote();
        expediente.ConteoArchivos = $("#frmrenameCaja #Paginas").val();
        expediente.IdCaja = $("#frmrenameCaja #idcaja").val();
        expediente.CodigoInterno = $("#frmrenameCaja #CodigoInterno").val();

        return expediente;
    }

    function CreaExpCajaUI() {

        var data = {
            __RequestVerificationToken: token,
            IdCaja: $("#modelAddExpe #idcajaexp").val(),
            start: $("#modelAddExpe #expini").val(),
            end: $("#modelAddExpe #expfin").val(),
            dups: false
        };

        if (!data.IdCaja) {
            data.IdCaja = 0;
        }

        return data;
    }

    function MuestraExpedienteUI(expediente) {
        ExpedienteActual = expediente;

        console.log(expediente);


        //Se reutiliza el modal de renombrar caja para renombrar CI de expediente
        $('#frmLotes').trigger("reset");
        $("#modalRenameCaja #idcaja").val(expediente.IdCaja);
        $("#modalRenameCaja #CodigoInterno").val(expediente.CodigoInterno);
        $("#lblRenombrar").text("Expediente");
        $("#modalRenameCaja #PaginasExp").show();
        $("#modalRenameCaja #Paginas").val(expediente.ConteoArchivos);
        

        $("#btnSubmitRenameCaja").off('click');
        $("#btnSubmitRenameCaja").text("Actualizar");
        $("#btnSubmitRenameCaja").on('click', UpdateExpediente);

        $("#lblRenameCaja").text("Editar expediente " + expediente.CodigoInterno);
        $("#modalRenameCaja").modal("show");
    }
}


// Control de la tabla
{
    function GetCICaja() {
        return $("#divDetalleCaja #hdnCICaja").val();
    }

    function GetFiltroExpedientes() {
        return $("#expediente").val();
    }

    function GetTablePageExpedientes() {
        var url = baseurl + "/GetPageResultsExpedientes";
        var data = {
            __RequestVerificationToken: token,
            IdCaja: IdCajaActual,
            page: TablaExpedientes.GetPageIndex(),
            pagesize: TablaExpedientes.GetPageSize(),
            SortColumn: TablaExpedientes.GetSortColumn(),
            SortDirection: TablaExpedientes.GetSortDirection(),
            Columnas: TablaExpedientes.GetColumns(),
            FiltroExpedientes: GetFiltroExpedientes
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#" + TablaExpedientes.div_tabla + "").html(data);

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



