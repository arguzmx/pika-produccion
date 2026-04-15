
var BusquedaCajasController = {
    ZonaCRUD: "divTableElementos",
    ElementoAdd: "",
    ElementoDel: "",
    ElementoEdit: "",
    ElementoUpdate: "",
    grid: null,
    gridPagina: 0,
    idSeleccionado: 0,
    tablaPrincipal: "tablaElementosEtapa",
    definicionGridPostData: function () {

        var IdProyecto = GetGlobalSelectedProjectId(); // $("#divSideLotes #selectIdProyecto").val();
        var IdTipoLote = GetGlobalSelecteddTipoLoteId();  //$("#divSideLotes #selectIdTipoLote option:selected").val();
        var IdEtapaProceso = $("#IdEtapaProceso option:selected").val();
        var Estado = $("#Estado option:selected").val();
        var IdLote = $("#IdLote option:selected").val();
   
        var data = {
            __RequestVerificationToken: getAFToken(),
            IdProyecto: IdProyecto,
            IdTipoLote: IdTipoLote,
            IdEtapaProceso: IdEtapaProceso,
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
    baseUrl: window.location.protocol + "//" + window.location.host + "/" + window.location.pathname.split('/')[1] + "/Operacion/ElementosEtapa",

    vinculaUI: function () {
        var self = this;


        $("#IdProyecto").on('change', function (event) {
            event.preventDefault();
            var IdProyecto = GetGlobalSelectedProjectId();
            loadLotes(IdProyecto);
        });

        $("#IdEtapaProceso").on('change', function (event) {
            event.preventDefault();
            //self.buscar();
        });

        $("#IdTipoLote").on('change', function (event) {
            event.preventDefault();
            loadEtapas($("#IdTipoLote").val());
            loadLotesTipo($("#IdTipoLote").val());
        });

        $("#searchButton").on('click', function (event) {
            event.preventDefault();
            self.buscar();
        });

        $("#Estado").on('change', function (event) {
            event.preventDefault();
            self.buscar();
        });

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
            var tipoConsulta = $("#Estado").val();
            
            $("#" + this.tablaPrincipal).jqGrid('GridUnload');
            if (tipoConsulta != 2) {//GRid diferente de en proceso
                this.grid = JQGridController.creaGridJSON("gridElementosEtapa", this.tablaPrincipal, "pagerTablaElementos",
                    ["IdCaja", "Caja", "Asignación"],
                    [
                        { name: "IdCaja", width: 15, align: "left", hidden: true },
                        { name: "CodigoInterno", width: 30, align: "left", formatter: 'text' },
                        { name: "IdEmpleado", width: 40, align: "left", formatter: formatterAsignacion },
                    ]
                    , "CodigoInterno", "asc", this.baseUrl + "/Consulta", "es",
                    this.onSelectRowCallback, this.ondblClickRowCallback, this.beforeProcessingCallback, this.gridCompleteCallBack, this, this.definicionGridPostData(), pageSize
                );
            }
            else {//Grid en proceso
                this.grid = JQGridController.creaGridJSON("gridElementosEtapa", this.tablaPrincipal, "pagerTablaElementos",
                    ["IdCaja", "Caja", "Asignación", "Fecha", ""],
                    [
                        { name: "IdCaja", width: 15, align: "left", hidden: true },
                        { name: "CodigoInterno", width: 30, align: "left", formatter: 'text' },
                        { name: "IdEmpleado", width: 40, align: "left", formatter: formatterAsignacion },
                        { name: "FechaAsignacion", width: 40, align: "left", formatter: formatterDateTime},
                        { name: "IdEmpleado", width: 40, align: "left", formatter: formatterAsignacion },
                    ]
                    , "CodigoInterno", "asc", this.baseUrl + "/Consulta", "es",
                    this.onSelectRowCallback, this.ondblClickRowCallback, this.beforeProcessingCallback, this.gridCompleteCallBack, this, this.definicionGridPostData(), pageSize
                );
            }
            
          
        }
    },
    //Crea un objeto usuario desde la UI
    creaBusquedaDesdeUI: function () {
        var b = new BusquedaElementoEtapa();

        //usuario.ID = this.idSeleccionado;

        b.IdProyecto = GetGlobalSelectedProjectId();
        b.IdTipoLote = GetGlobalSelecteddTipoLoteId(); 
        console.log("IdP" + b.IdProyecto);
        console.log("IdL" + b.IdTipoLote);
        b.IdEtapaProceso = $("#IdEtapaProceso option:selected").val();
        b.Estado = $("#Estado option:selected").val();
        b.IdLote = $("#IdLote option:selected").val();

        return b;
    },
    //Valida los datos para la búsqueda
    validaBusqueda: function (busqueda) {
        var respuesta = "";


        if (busqueda.IdProyecto  == "") {
            respuesta += "Proyecto, ";
        }
        if (busqueda.IdTipoLote == "") {
            respuesta += "Lote, ";
        }
        if (busqueda.IdEtapaProceso == "") {
            respuesta += "Etapa, ";
        }

        if (busqueda.Estado == "") {
            respuesta += "Estado. ";
        }

        if (busqueda != "") {
            respuesta = respuesta.substring(0, respuesta.length - 2);
        }

        if (busqueda.IdProyecto != "" && busqueda.IdTipoLote != ""
            && busqueda.IdEtapaProceso != "" && busqueda.Estado > 0) {
            $("#divMensaje").hide();
            $("#divTableElementos").show();
        } else {
            $("#divMensaje").show();
            $("#divTableElementos").hide();
        }

        return respuesta;
    },

    //Inserta un nuevo registro en JQGrid
    insertaUsuarioFromUI: function (id) {
        //JQGridController.insertaRegistro(this.tablaPrincipal, "ID", [this.creaJsonTablaDesdeUI(id)], "first")
    },

    //Elimina los datos previos de la UI de captura
    clearUI: function () {
        $("#IdProyecto").val(GetGlobalSelectedProjectId());
        $("#IdTipoLote").val(GetGlobalSelecteddTipoLoteId());
        $("#IdEtapaProceso").val($("#IdEtapaProceso option:eq(1)").val());
        $("#Estado").val($("#Estado option:eq(1)").val());

    },
 
    buscar: function () {
        this.grid = null;
        var b = this.creaBusquedaDesdeUI();
        var respuesta = this.validaBusqueda(b);
        this.obtieneElementosEtapa();
     },
}

function formatterAsignacion(cellvalue, options, rowObject) {
    if (cellvalue) {
        if (~cellvalue.indexOf("Asignar")) {
            var url = $("#linkAsignarCaja").attr('href');
            var IdCaja = cellvalue.split('|')[1];
            var IdEtapaProceso = cellvalue.split('|')[2];
            var IdProyecto = GetGlobalSelectedProjectId();
            return "<a class='linkAjax' href='#' onclick = 'showModalOperacionCaja(this)' url = '" + url + "/" + IdCaja + "?origin=dashboard&idetapa=" + IdEtapaProceso + "&IdProyecto=" + IdProyecto + "' >Asignar</a>";
            //return "<a class='linkAjax' href='#' onclick = 'showModalOperacionCaja(this)' url = '" + url + "/" + IdCaja + "?origin=dashboard&idetapa=" + IdEtapaProceso + "' >Asignar</a>";

        } else {
            if (~cellvalue.indexOf("EnProceso")) {
                var url = $("#linkFinalizarCaja").attr('href');
                var nombreEmpleado = cellvalue.split('|')[1];
                var IdCaja = cellvalue.split('|')[2];
                var IdEtapaProceso = cellvalue.split('|')[3];
                if (options.pos == 2) {
                    return "<b>" + nombreEmpleado + "</b>";
                }
                if (options.pos == 4) {
                    return " <a class='linkAjax' href= '#' onclick = 'showModalOperacionCaja(this)' url = '" + url + "/" + IdCaja + "?origin=dashboard&idetapa=" + IdEtapaProceso + "'>Finalizar</a>";

                }
                
            } else {
                return cellvalue;
            }

        }
    } else {
        return "";
    }
} 

function formatterDateTime(cellValue, option, rowObject) {
    var time = cellValue.substring(cellValue.lastIndexOf("(") + 1, cellValue.lastIndexOf(")"))
    var fechaHora = new Date(parseInt(time));
    return fechaHora.toLocaleString();
}

function BusquedaElementoEtapa() {
    this.IdProyecto = "";
    this.IdTipoLote = "";
    this.IdEtapaProceso = "";
    this.Estado = 0;
    this.IdLote = 0;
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

var showModalOperacionCaja = function (element) {
    var url = $(element).attr('url');
    var spinner = $("#spinner").html();
    $("#contentModalOperacion").html(spinner);
    $("#modalOperacionCaja").appendTo("body").modal('show');
    $("#contentModalOperacion").load(url);
}

var postOperacionCaja = function (url, form) {
    console.log(form);
    $.ajax({
        type: "POST",
        url: url,
        data: form,
        success: function (data) {
            if (data == "Asignada" || data == "Finalizada") {
                $("#modalOperacionCaja").modal('hide');
                showToast("Caja " + data.toLowerCase() + "con éxito", "Éxito", "success");
                setTimeout(function () {
                    BusquedaCajasController.buscar();
                }, 500);
            } else {
                $("#contentModalOperacion").html(data);
            }
        }
    });
}