var BusquedaCajasController = {
    ZonaCRUD: "divTableExpedientes",
    ElementoAdd: "",
    ElementoDel: "",
    ElementoEdit: "",
    ElementoUpdate: "",
    grid: null,
    gridPagina: 0,
    idSeleccionado: 0,
    tablaPrincipal: "tablaExpedientes",
    definicionGridPostData: function () {

        var IdProyecto = $("#divSideLotes #selectIdProyecto").val();
        var IdTipoLote = $("#divSideLotes #selectIdTipoLote option:selected").val();
        var IdLote = $("#IdLote option:selected").val();
        var Estado = "";

        var data = {
            __RequestVerificationToken: getAFToken(),
            IdProyecto: IdProyecto,
            IdTipoLote: IdTipoLote,
            Estado: Estado,
            IdLote: IdLote
        }
        return data;
    },

    eventoUsuarioSeleccionado: function (cfdi) {
        //$.event.trigger({ type: "cfdi_seleccionado", cfdi: cfdi });
    },

    muestraAdvertencia: function (mensaje) {
        //$.event.trigger({ type: "info_advertencia", mensaje: mensaje });
    },

    muestraExito: function (mensaje) {
        //$.event.trigger({ type: "info_exito", mensaje: mensaje });
    },

    muestraError: function (mensaje) {
        //$.event.trigger({ type: "info_error", mensaje: mensaje });
    },


    onSelectRowCallback: function (id, parent) {
        //Esta rutina es llamada al dar click sobre un registro del grid
        //parent.inhabilitarActualizacion();
        parent.idSeleccionado = id;
        //Llama al evento de cambio de usuario
        //parent.eventoUsuarioSeleccionado(JQGridController.obtieneRegistro(parent.tablaPrincipal, parent.idSeleccionado));
    },

    ondblClickRowCallback: function (id, parent) {
        //Esta rutina es llamada al dar doble click sobre un registro del grid
        //parent.inhabilitarActualizacion();
        parent.idSeleccionado = id;
        //OBtiene los datos para edición
        //parent.obtieneUsuarioPorID();
        //Llama l evento de cambio de usuario
        //parent.eventoUsuarioSeleccionado(JQGridController.obtieneRegistro(parent.tablaPrincipal, parent.idSeleccionado));
    },

    beforeProcessingCallback: function (data, parent) {

    },

    gridCompleteCallBack: function (parent) {

    },
    baseUrl: window.location.protocol + "//" + window.location.host + "/" + window.location.pathname.split('/')[1] + "/Tasks/bookmarks",

    vinculaUI: function () {
        var self = this;



        //$("#IdProyecto").on('change', function (event) {
        //    event.preventDefault();
        //    var IdProyecto = $("#IdProyecto option:selected").val();
        //    loadTipoLotesExp(IdProyecto);

        //});

        //$("#IdTipoLote").on('change', function (event) {
        //    event.preventDefault();
        //    loadLotesExp($("#IdTipoLote option:selected").val());
        //});

        $("#searchButton").on('click', function (event) {
            event.preventDefault();
            self.buscar();
        });

        //$("#Estado").on('change', function (event) {
        //    event.preventDefault();
        //    self.buscar();
        //});

        $("#contentModalOperacion").on('click', "#sbtOperacion", function (evt) {
            evt.preventDefault();
            var valor = $(this).prop('value');
            var formSerialized = $(this).closest("#formOperacionCaja").serialize();

            var url = "";
            if (valor == "Asignar") {
                url = $("#linkAsignarCaja").attr('href');
                postOperacionCaja(url, formSerialized);
            }

            if (valor == "Finalizar") {
                url = $("#linkFinalizarCaja").attr('href');
                postOperacionCaja(url, formSerialized);
            }
        });


        //self.inhabilitarActualizacion();

        //Al vincular se carga la página inicial de grid
        //self.obtieneCFDIs();

    },

    //OBtiene el listado paginado de usuarios y crea la tabla de JQGrid Asociada
    obtieneElementosEtapa: function () {
        if (this.grid == null) {
            var pageSize = $("#hdnPageSize").val();

            $("#" + this.tablaPrincipal).jqGrid('GridUnload');
            this.grid = JQGridController.creaGridJSON("gridElementosEtapa", this.tablaPrincipal, "pagerTablaElementos",
                ["IdExpediente", "Expediente", "Caja", "Etapa", ""],
                [
                    { name: "IdExpediente", width: 15, align: "left", hidden: true },
                    { name: "ExpCodigoInterno", width: 30, align: "left", formatter: 'text' },
                    { name: "CajaCodigoInterno", width: 40, align: "left", formatter: 'text' },
                    { name: "Etapa", width: 40, align: "left", formatter: 'text' },
                    { name: "IdExpediente", width: 40, align: "left", formatter: formatterLinkBookmarks },
                ]
                , "CodigoInterno", "asc", this.baseUrl + "/ListaExpedientes", "es",
                this.onSelectRowCallback, this.ondblClickRowCallback, this.beforeProcessingCallback, this.gridCompleteCallBack, this, this.definicionGridPostData(), pageSize
            );
        }
    },
    //Crea un objeto usuario desde la UI
    creaBusquedaDesdeUI: function () {
        var b = new BusquedaExpediente();

        b.IdProyecto = $("#divSideLotes #selectIdProyecto").val();
        b.IdTipoLote = $("#divSideLotes #selectIdTipoLote option:selected").val();
        b.IdLote = $("#IdLote option:selected").val();

        return b;
    },
    //Valida los datos para la búsqueda
    validaBusqueda: function (busqueda) {
        var respuesta = "";


        if (busqueda.IdProyecto == "") {
            respuesta += "Proyecto, ";
        }
        if (busqueda.IdTipoLote == "") {
            respuesta += "Tipo de Lote, ";
        }
        if (busqueda.IdLote == "") {
            respuesta += "Lote. ";
        }

        //if (busqueda.Estado == "") {
        //    respuesta += "Estado. ";
        //}

        if (busqueda != "") {
            respuesta = respuesta.substring(0, respuesta.length - 2);
        }

        if (busqueda.IdProyecto != "" && busqueda.IdTipoLote != ""
            && busqueda.IdLote != "" /*&& busqueda.Estado > 0*/) {
            $("#divMensaje").hide();
            $("#divTableExpedientes").show();
        } else {
            $("#divMensaje").show();
            $("#divTableExpedientes").hide();
        }

        return respuesta;
    },

    //Inserta un nuevo registro en JQGrid
    insertaUsuarioFromUI: function (id) {
        //JQGridController.insertaRegistro(this.tablaPrincipal, "ID", [this.creaJsonTablaDesdeUI(id)], "first")
    },

    //Elimina los datos previos de la UI de captura
    clearUI: function () {
        $("#IdLote").val($("#IdEtapaProceso option:eq(1)").val());
        //$("#Estado").val($("#Estado option:eq(1)").val());
    },

    buscar: function () {
        this.grid = null;
        var b = this.creaBusquedaDesdeUI();
        var respuesta = this.validaBusqueda(b);
        this.obtieneElementosEtapa();
    },
}

function BusquedaExpediente() {
    this.IdProyecto = "";
    this.IdTipoLote = "";
    this.IdLote = "";
    this.Estado = 0;
}

function getAFToken() {
    return $('input[name="__RequestVerificationToken"]').val();
}

function showToast(msg, title, type) {

    //Type : success, info, warning, error

    var shortCutFunction = type;
    var showDuration = 200;
    var hideDuration = 200;
    var timeOut = 3000;
    var extendedTimeOut = 1000;
    var showEasing = 'swing';
    var hideEasing = 'linear';
    var showMethod = 'fadeIn';
    var hideMethod = 'fadeOut';
    //var toastIndex = toastCount++;
    toastr.options = {
        closeButton: true,
        debug: false,
        progressBar: false,
        positionClass: 'toast-bottom-right',
        onclick: null
    };

    toastr.options.showDuration = showDuration;
    toastr.options.hideDuration = hideDuration;
    toastr.options.timeOut = timeOut;
    toastr.options.extendedTimeOut = extendedTimeOut;
    toastr.options.showEasing = showEasing;
    toastr.options.hideEasing = hideEasing;
    toastr.options.showMethod = showMethod;
    toastr.options.hideMethod = hideMethod;

    var $toast = toastr[shortCutFunction](msg, title); // Wire up an event handler to a button in the toast, if it exists

    if ($toast.find('#okBtn').length) {
        $toast.delegate('#okBtn', 'click', function () {
            $toast.remove();
        });
    }
    if ($toast.find('#surpriseBtn').length) {
        $toast.delegate('#surpriseBtn', 'click', function () {
        });
    }
}

function formatterLinkBookmarks(cellvalue, options, rowObject) {
    console.log("FORMATTER: " + cellvalue);
    if (cellvalue > 0) {
        var IdExpediente = cellvalue;
        var url = $("#linkAsignarBookmarks").prop('href');
        return "<a class = 'linkAjax' target='_blank' href = '" + url + "?IdExpediente=" + IdExpediente + "'>Bookmarks</a>";
    }
}

