var TablaProyectos = new PluginTabla();
TablaProyectos.SortColumn = "Nombre";
TablaProyectos.SortDirection = "Desc";
TablaProyectos.InitialColumns = "Nombre,FechaCreacion,NombreSupervisor,Status";
TablaProyectos.item_pageindex = "paginas";
TablaProyectos.item_pagesize = "tamanopagina";
TablaProyectos.modal_columnas = "modalcolumnasProyectos";
TablaProyectos.div_columnas = 'columnpicker';
TablaProyectos.STORAGE_KEY_COLUMNS = 'proyectoscolumns';
TablaProyectos.tablePageFunction = "GetTablePageProyectos";
TablaProyectos.div_tabla = "listaProyectos";

$(document).ready(function () {
    EventosProyecto();
    TablaProyectos.ResetGridColumns();
    GetTablePageProyectos();
});




//Almacena el proyecto actual en edición
var ProyectoActual = null;



//Especifica si el cotneo de elementos debe notificarse al desplegar la tabla
var NotificarConteo = true;

function EventosProyecto() {
    $("#proyectos").on('click', "#BtnAddProyecto", function (event) {
        event.preventDefault();
        $('#frmProyectos').trigger("reset");

        $('#btnAUProyectos').off('click');
        $('#btnAUProyectos').text("Crear");
        $('#btnAUProyectos').on('click', AddProyecto);

        $("#lblProyecto").text("Crear nuevo proyecto");
        BindDTPSProyectos();
        $("#modalProyectos").modal("show");
    });

    $("#proyectos").on('click', "#BtnEditProyecto", function (event) {
        event.preventDefault();
        var items = TablaProyectos.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un proyecto");
            return;
        }
        EditProyectoById(TablaProyectos.GetSelectedIds()[0]);
    });

    $("#proyectos").on('click', "#BtnDelProyecto", function (event) {
        event.preventDefault();
        var items = TablaProyectos.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un proyecto");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar los proyectos seleccionados?", "La eliminación será permanente", EliminarProyectos);
    });

    $("#proyectos").on('click', "#BtnPickColumn", function (event) {
        $("#" + TablaProyectos.modal_columnas + "").modal("show");
    });
    $("#" + TablaProyectos.modal_columnas).on('click', "#BtnSetColumns", function (event) {
        event.preventDefault();
        TablaProyectos.SetGridColumns();
    });

    $("#proyectos").on('click', "#BtnDetailsProyecto",function () {
        event.preventDefault();
        var items = TablaProyectos.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un proyecto");
            return;
        }
        MuestraDetalleProyecto(items[0]);
    });

}

//CRUD DE COSTOS
{
    function AddProyecto() {

        var data = CreaProyectoUI();

        if (ValidaProyecto(data, true) == "") {

            var url = baseurl + "/AddProyecto ";

            if (data.FechaInicio !== null) {
                data.FechaInicio = data.FechaInicio.toDate().toISOString();
            }

            if (data.FechaFinalizacion !== null) {
                data.FechaFinalizacion = data.FechaFinalizacion.toDate().toISOString();
            }

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        $("#modalProyectos").modal("hide");
                        toastr.success("El proyecto ha sido adicionado");
                        GetTablePageProyectos();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        }
    }

    function EditProyectoById(id) {

        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        var url = baseurl + "/GetProyectoById";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    BindDTPSProyectos();
                    MuestraProyectoUI(data);
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );


    }

    function UpdateProyecto() {
        var c = ActualizaProyectoUI(ProyectoActual);

        if (ValidaProyecto(c, true) == "") {

            var url = baseurl + "/UpdateProyecto";

            c.__RequestVerificationToken = token;

            if (c.FechaInicio !== null) {
                c.FechaInicio = c.FechaInicio.toDate().toISOString();
            }

            if (c.FechaFinalizacion !== null) {
                c.FechaFinalizacion = c.FechaFinalizacion.toDate().toISOString();
            }

            var data = {
                __RequestVerificationToken: token,
                id: c.IdProyecto,
                c: c
            };

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        toastr.success("El proyecto ha sido actualizado");
                        $("#modalProyectos").modal("hide");
                        GetTablePageProyectos();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        };

    }

    function EliminarProyectos(ids) {
        var url = baseurl + "/DeleteProyectos";
        var data = {
            __RequestVerificationToken: token,
            ids: ids
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("Los proyectos han sido eliminados");
                    GetTablePageProyectos();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function ValidaProyecto(data, toast) {
        var errores = "";

        if (data.Nombre == "") {
            errores = errores + "Debe introducir un nombre, ";
        }

        if (data.Direccion == "") {
            errores = errores + "<br />Debe introducir una dirección, ";
        } 

        if (data.NombreSupervisor == "") {
            errores = errores + "<br />Debe introducir un nombre de supervisor, ";
        } 

        if (data.Telefono == "") {
            errores = errores + "<br />Debe introducir un teléfono, ";
        } 

        if (data.Email == "") {
            errores = errores + "<br />Debe introducir un email, ";
        }

        if (errores.length > 0) {
            errores = errores.substring(0, errores.length - 2);
            if (toast) {
                toastr.warning(errores);
            }
        }


        return errores;
    }

    function ActualizaProyectoUI(proyecto) {


        proyecto.IdProyecto = $("#modalProyectos #proyectoid").val();
        proyecto.Nombre = $("#modalProyectos #Nombre").val();
        proyecto.Direccion = $("#modalProyectos #Direccion").val();
        proyecto.NombreSupervisor = $("#modalProyectos #NombreSupervisor").val();
        proyecto.Email = $("#modalProyectos #Email").val();
        proyecto.Telefono = $("#modalProyectos #Telefono").val();

        if (proyecto.FechaInicio !== null) {
            proyecto.FechaInicio = $('#modalProyectos #dtpfechaiproyecto').data("DateTimePicker").date();
        }

        if (proyecto.FechaInicio !== null) {
            proyecto.FechaFinalizacion = $('#modalProyectos #dtpfechafproyecto').data("DateTimePicker").date();
        }



        return proyecto;
    }

    function CreaProyectoUI() {

        var data = {
            __RequestVerificationToken: token,
            IdProyecto: $("#modalProyectos #proyectoid").val(),
            Nombre: $("#modalProyectos #Nombre").val(),
            Direccion: $("#modalProyectos #Direccion").val(),
            NombreSupervisor: $("#modalProyectos #NombreSupervisor").val(),
            Email: $("#modalProyectos #Email").val(),
            Telefono: $("#modalProyectos #Telefono").val(),
            FechaInicio: $('#modalProyectos #dtpfechaiproyecto').data("DateTimePicker").date(),
            FechaFinalizacion: $('#modalProyectos #dtpfechafproyecto').data("DateTimePicker").date()
        };

        if (!data.IdProyecto) {
            data.IdProyecto = "";
        }

        return data;
    }

    function MuestraProyectoUI(proyecto) {
        ProyectoActual = proyecto;
        $('#frmProyectos').trigger("reset");

        $("#modalProyectos #proyectoid").val(proyecto.IdProyecto);
        $("#modalProyectos #Nombre").val(proyecto.Nombre);
        $("#modalProyectos #Direccion").val(proyecto.Direccion);
        $("#modalProyectos #NombreSupervisor").val(proyecto.NombreSupervisor);
        $("#modalProyectos #Email").val(proyecto.Email);
        $("#modalProyectos #Telefono").val(proyecto.Telefono);
        if (proyecto.FechaInicio !== null) {
            $('#modalProyectos #dtpfechaiproyecto').data("DateTimePicker").date(ToJavaScriptDate(proyecto.FechaInicio));
        }
        if (proyecto.FechaFinalizacion !== null) {
            $('#modalProyectos #dtpfechafproyecto').data("DateTimePicker").date(ToJavaScriptDate(proyecto.FechaFinalizacion));
        }
        

        $('#btnAUProyectos').off('click');
        $('#btnAUProyectos').text("Actualizar");
        $('#lblProyecto').text("Editar " + proyecto.Nombre);
        $('#btnAUProyectos').on('click', UpdateProyecto);

        $("#modalProyectos").modal("show");
    }

    function MuestraDetalleProyecto(id) {
        var url = "./proyectos/Config";
      
        
        window.location.href = url + "?IdProyecto=" + id + "&frommgr=true";
    }
}



function BindDTPSProyectos() {
    $('.dtpick-date-modal').datetimepicker({
        icons: {
            time: 'fa fa-clock-o',
            date: 'fa fa-calendar',
            up: 'fa fa-chevron-up',
            down: 'fa fa-chevron-down',
            previous: 'fa fa-chevron-left',
            next: 'fa fa-chevron-right',
            today: 'fa fa-crosshairs',
            clear: 'fa fa-trash'
        },
        format: 'DD/MM/YYYY',
        locale: 'es'
    });
}


// Control de la tabla
{
    function ClearFilter() {
        NotificarConteo = true;
        $('#frmfilter').trigger("reset");
        $('#SFechaC').data("DateTimePicker").date(null);
        GetTablePageProyectos();
    }

    function ApplyFilter() {
        NotificarConteo = true;
        GetTablePageProyectos();
    }

    function GetTablePageProyectos() {
        var url = baseurl + "/GetPageResults";
        var data = {
            __RequestVerificationToken: token,
            Buscar: GetTextoBusqueda(),
            page: TablaProyectos.GetPageIndex(),
            pagesize: TablaProyectos.GetPageSize(),
            SortColumn: TablaProyectos.GetSortColumn(),
            SortDirection: TablaProyectos.GetSortDirection(),
            Columnas: TablaProyectos.GetColumns(),
            Params: GetSearchParams()
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#" + TablaProyectos.div_tabla + "").html(data);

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

        if ($("#SStatus").prop("checked") === true) {
            p.Status = true;
        } else {
            p.Status = false;
        }

        return p;
    }

}



