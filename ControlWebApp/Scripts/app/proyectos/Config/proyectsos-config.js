var baseurl = $("#baseurl").attr("href");
var token = "";
var idproyecto = "";
var waiting = false;
var use_wait_modal = true;
var NotificarConteo = false;
var ProyectoActual;

//Configura el despligue de la ventana de espera 
//para operaciones largas
{
    $(document).ajaxStart(function () {
        waiting = true;
        setTimeout(ShowWait, 500);
    }).ajaxStop(function () {
        waiting = false;
        use_wait_modal = true;
        $("#modalwait").modal("hide");
    });

    function ShowWait() {
        if (waiting && use_wait_modal) {
            $("#modalwait").modal("show");
        }
    }

}


$(document).ready(function () {

    idproyecto = $(".hide #idproyecto").val();

    token = $('input[name="__RequestVerificationToken"]').val();

    toastr.options = {
        closeButton: true,
        debug: false,
        progressBar: false,
        positionClass: 'toast-bottom-right',
        onclick: null
    };

    $('.dtpick-date').datetimepicker({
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


    $("#content-heading").on('change', "#idmoneda", function (event) {
        event.preventDefault();
        GetCostoactual();
        GetCostoactualInv();
        GetGetCostoTotalProyecto();
    });

    $("#content-heading").on('click', "#toggleindicadores", function (event) {
        event.preventDefault();
        $("#indicadores").slideToggle();
    });


    $("#content-heading").on('click', "#GoBack", function (event) {
        event.preventDefault();
        window.location.href = baseurl;
    });

    $("#content-heading").on('click', "#editproyecto", function (event) {
        event.preventDefault();
        //window.location.href = baseurl;
        EditProyectoById(idproyecto);
    });

    RefreshKPIS();

    setTimeout(() => {
        $.each($(".tab-pane"), (i, item) => {

            switch ($(item).attr("id")) {
                case "tabconfig":
                    GetTablePageHorarios();
                    GetTablePageSitios()
                    break;

                case "tablemp":
                    ShowBusquedaEmpleado();
                    GetTablePageEmpleados();
                    break;

                case "tabprod":
                    GetTablePageMP();
                    GetTablePageTiposLote();
                    break;


                case "tabnomina":
                    GetTablePageNomina();
                    break;

                case "tabinvetario":
                    GetTablePageInventario();
                    break;

                case "tabcostos":
                    GetTablePageCostos();
                    break;
            }


        });
    }, 1500);

  

});



//Edición del proyecto
{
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

                        setTimeout(function () { location.reload(); }, 1500);
                        
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        };

    }


}


//Generales
{

    function ConfirmarEliminar(data, title, text, callback) {
        swal({
            title: title,
            text: text,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Eliminar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: true,
            closeOnCancel: true
        }, function (isConfirm) {
            if (isConfirm) {
                callback(data);
            }
        });
    }

    function ConfirmarAceptar(data, title, text, callback) {
        swal({
            title: title,
            text: text,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Aceptar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: true,
            closeOnCancel: true
        }, function (isConfirm) {
            if (isConfirm) {
                callback(data);
            }
        });
    }


    $('#modalmetaproduccion').on('shown.bs.modal', function () {
        $('.dtpick-date').datetimepicker({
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

    });


    $('#modaladdempleado').on('shown.bs.modal', function () {

        $('.s2').select2({
            language: "es",
            ajax: {
                delay: 500,
                url: baseurl + "/GetEmpleado",
                dataType: 'json'
            }
        });

        $('.dtpick-date').datetimepicker({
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

        if ($(".hide #fechainicio").val() != "") {
            $('#modaladdempleado #dtpfechainicio').data("DateTimePicker").minDate(new Date($(".hide #fechainicio").val()));
            $('#modaladdempleado #dtpfechafinalizacion').data("DateTimePicker").minDate(new Date($(".hide #fechainicio").val()));
        }


        if ($(".hide #fechafinalizacion").val() != "") {
            $('#modaladdempleado #dtpfechafinalizacion').data("DateTimePicker").maxDate(new Date($(".hide #fechafinalizacion").val()));
            $('#modaladdempleado #dtpfechainicio').data("DateTimePicker").maxDate(new Date($(".hide #fechafinalizacion").val()));
        }

        SetRoleDates();
    });

    
    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        var target = $(e.target).attr("href") // tab activo

        if (target == "#tabconfig") {
            GetTablePageHorarios();
            GetTablePageSitios()
        }

        if (target == "#tablemp") {
            ShowBusquedaEmpleado();
            GetTablePageEmpleados();
        }

        if (target == "#tabprod") {
            GetTablePageMP();
            GetTablePageTiposLote();
        }

        if (target == "#tabnomina") {
            GetTablePageNomina();
        }

        if (target == "#tabinvetario") {
            GetTablePageInventario();
        }

        if (target == "#tabcostos") {
             GetTablePageCostos();
        }

    });
}


//Indicadores
{

    function RefreshKPIS() {

        if ($("#indicadores").length > 0) {
            GetGetCostoTotalProyecto();
            GetHeadCount();
            GetCostoactual(true);
            GetCostoactualInv(true);
            GetCostoVariosProyecto(true);
        }
        
    }


    function GetHeadCount() {


        var data = {
            __RequestVerificationToken: token,
            IdProyecto: idproyecto

        };

        var url = baseurl + "/GetHeadCount ";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#headcount").text(data);
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function GetCostoactual(NoUpdate) {


        var data = {
            __RequestVerificationToken: token,
            MonedaId: $("#content-heading #idmoneda").val(),
            IdProyecto: idproyecto

        };

        var url = baseurl + "/GetCostoActual ";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {

                    $("#widgetcosto #costototal").text(data);
                    if (!NoUpdate) {
                        GetGetCostoTotalProyecto();
                    }
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function GetCostoactualInv(NoUpdate) {


        var data = {
            __RequestVerificationToken: token,
            MonedaId: $("#content-heading #idmoneda").val(),
            IdProyecto: idproyecto

        };

        var url = baseurl + "/GetCostoInventario ";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {

                    $("#widgetcostoinv #costototalinv").text(data);
                    if (!NoUpdate) {
                        GetGetCostoTotalProyecto();
                    }
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function GetCostoVariosProyecto(NoUpdate) {


        var data = {
            __RequestVerificationToken: token,
            MonedaId: $("#content-heading #idmoneda").val(),
            IdProyecto: idproyecto

        };

        var url = baseurl + "/CostoVariosProyecto ";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {

                    $("#widgetcostovarios #costototalvarios").text(data);
                    if (!NoUpdate) {
                        GetGetCostoTotalProyecto();
                    }
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function GetGetCostoTotalProyecto() {

        

        var data = {
            __RequestVerificationToken: token,
            MonedaId: $("#content-heading #idmoneda").val(),
            IdProyecto: idproyecto

        };

        var url = baseurl + "/GetCostoTotalProyecto ";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {

                    $("#widgettotal #total").text(data);
                   
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }


}