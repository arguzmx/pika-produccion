$(document).ready(function () {
    $("#hdnIdObjetoTabla").val("");
    loadRolesEmpleados($("#tipoAcceso option:selected").val());

    $("#tipoAcceso").on('change', function () {
        var tipoAcceso = $("#tipoAcceso option:selected").val();
        loadRolesEmpleados(tipoAcceso);
    });

    $("#selectRolesEmpleados").on('click', function () {
        var IdObjeto = $("#selectRolesEmpleados option:selected").val();
        var tipoAcceso = $("#tipoAcceso option:selected").val();
        //console.log(IdObjeto);
        var texto = $("#selectRolesEmpleados option:selected").text();
        $("#nombreObjeto").html(texto);
        $("#labelPermisos").css("color", "black");

        loadPermisos(IdObjeto, tipoAcceso);
    });

    $("#selectTipoLote").on('change', function () {
        var IdObjeto = $("#selectRolesEmpleados option:selected").val();
        var tipoAcceso = $("#tipoAcceso option:selected").val();

        loadPermisos(IdObjeto, tipoAcceso);
    });

    $("#btnAsignar").on('click', function () {
        var permiso = $("#selectPermiso option:selected").val();
        var IdObjetoTabla = $("#hdnIdObjetoTabla").val();
        console.log(IdObjetoTabla);
        // Todos = 1, Lectura = 2, Escritura = 3, Eliminar =4
        if (IdObjetoTabla != "vacio" && IdObjetoTabla != "") {
            switch (permiso) {
                case "1":
                    $("#" + IdObjetoTabla + " .chkbLectura:checkbox").prop('checked', true);
                    $("#" + IdObjetoTabla + " .chkbEscritura:checkbox").prop('checked', true);
                    $("#" + IdObjetoTabla + " .chkbEliminar:checkbox").prop('checked', true);
                    break;
                case "2":
                    $("#" + IdObjetoTabla + " .chkbLectura:checkbox").prop('checked', true);
                    break;
                case "3":
                    $("#" + IdObjetoTabla + " .chkbEscritura:checkbox").prop('checked', true);
                    break;
                case "4":
                    $("#" + IdObjetoTabla + " .chkbEliminar:checkbox").prop('checked', true);
                    break;
            }
        } else {
            switch (permiso) {
                case "1":
                    $(".chkbLectura:checkbox").prop('checked', true);
                    $(".chkbEscritura:checkbox").prop('checked', true);
                    $(".chkbEliminar:checkbox").prop('checked', true);
                    break;
                case "2":
                    $(".chkbLectura:checkbox").prop('checked', true);
                    break;
                case "3":
                    $(".chkbEscritura:checkbox").prop('checked', true);
                    break;
                case "4":
                    $(".chkbEliminar:checkbox").prop('checked', true);
                    break;
            }
        }
    });

    $("#btnInvertir").on('click', function () {
        var IdObjetoTabla = $("#hdnIdObjetoTabla").val();
        var permiso = $("#selectPermiso option:selected").val();

        var chkbsLectura;
        var chkbsEscritura;
        var chkbsEliminar;

        if (IdObjetoTabla != "vacio" && IdObjetoTabla != "") {
            chkbsLectura = $("#" + IdObjetoTabla + " .chkbLectura:checkbox");
            chkbsEscritura = $("#" + IdObjetoTabla + " .chkbEscritura:checkbox");
            chkbsEliminar = $("#" + IdObjetoTabla + " .chkbEliminar:checkbox");

            switch (permiso) {
                case "1":
                    chkbsLectura.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });

                    chkbsEscritura.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });

                    chkbsEliminar.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });
                    break;
                case "2":
                    chkbsLectura.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });
                    break;
                case "3":
                    chkbsEscritura.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });
                    break;
                case "4":
                    chkbsEliminar.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });
                    break;
            }

        }
        else {
            chkbsLectura = $(".chkbLectura:checkbox");
            chkbsEscritura = $(".chkbEscritura:checkbox");
            chkbsEliminar = $(".chkbEliminar:checkbox");

            switch (permiso) {
                case "1":
                    chkbsLectura.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });

                    chkbsEscritura.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });

                    chkbsEliminar.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });
                    break;
                case "2":
                    chkbsLectura.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });
                    break;
                case "3":
                    chkbsEscritura.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });
                    break;
                case "4":
                    chkbsEliminar.each(function () {
                        $(this).prop("checked", !$(this).prop("checked"));
                    });
                    break;
            }
        }
    });

    $("#btnEliminar").on('click', function () {
        var permiso = $("#selectPermiso option:selected").val();
        var IdObjetoTabla = $("#hdnIdObjetoTabla").val();
        // Todos = 1, Lectura = 2, Escritura = 3, Eliminar =4

        if (IdObjetoTabla != "vacio" && IdObjetoTabla != "") {
            switch (permiso) {
                case "1":
                    $("#" + IdObjetoTabla + " .chkbLectura:checkbox").prop('checked', false);
                    $("#" + IdObjetoTabla + " .chkbEscritura:checkbox").prop('checked', false);
                    $("#" + IdObjetoTabla + " .chkbEliminar:checkbox").prop('checked', false);
                    break;
                case "2":
                    $("#" + IdObjetoTabla + " .chkbLectura:checkbox").prop('checked', false);
                    break;
                case "3":
                    $("#" + IdObjetoTabla + " .chkbEscritura:checkbox").prop('checked', false);
                    break;
                case "4":
                    $("#" + IdObjetoTabla + " .chkbEliminar:checkbox").prop('checked', false);
                    break;
            }
        } else {
            switch (permiso) {
                case "1":
                    $(".chkbLectura:checkbox").prop('checked', false);
                    $(".chkbEscritura:checkbox").prop('checked', false);
                    $(".chkbEliminar:checkbox").prop('checked', false);
                    break;
                case "2":
                    $(".chkbLectura:checkbox").prop('checked', false);
                    break;
                case "3":
                    $(".chkbEscritura:checkbox").prop('checked', false);
                    break;
                case "4":
                    $(".chkbEliminar:checkbox").prop('checked', false);
                    break;
            }
        }
    });

    $("#btnGuardarPermisos").on('click', function () {
        var arrayPermisos = guardarPermisos();
        var token = getAntiforgeryToken();
        var data = { permisos: arrayPermisos, __RequestVerificationToken: token };
        $.ajax({
            type: "POST",
            url: "guardarPermisos",
            data: data,
            success: function (data) {
                console.log("data: " + data);
                $("#lblPermGuardados").show();
                if (data == "ok") {
                    $("#lblPermGuardados").hide().html("Permisos guardados. &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;").fadeIn('slow').delay(3000).fadeOut('slow');
                }
                if (data == "error") {
                    $("#lblPermGuardados").removeClass("text-success");
                    $("#lblPermGuardados").addClass("text-danger");
                    $("#lblPermGuardados").hide().html("Ha ocurrido un error. &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;").fadeIn('slow').delay(3000).fadeOut('slow');
                }
                
                
            }
        });

    });
});

var loadRolesEmpleados = function (tipoAcceso) {
    //tipoAcceso: 1 Empleados, 2 Roles
    var token = getAntiforgeryToken();
    var data = { tipoAcceso: tipoAcceso, __RequestVerificationToken: token };
    $.ajax({
        type: "POST",
        url: "obtieneRolesEmpleados",
        data: data,
        success: function (data) {
            $("#selectRolesEmpleados").html("");
            if (data) {
                $('#selectRolesEmpleados').prop('size', data.length)
                for (var i = 0; i < data.length; i++) {
                    $("#selectRolesEmpleados").append("<option value = '" + data[i].IdObjeto + "' >" + data[i].NombreObjeto + "</option>");
                }
            }
        }
    });

    //loadTipoLotes 
    //hdnTipoPermiso: 1 Modulo, 2 Etapa
    var IdProyecto = "";
    IdProyecto = $("#hdnIdProyectoPermisos").val();
    var tipoPermiso = $("#hdnTipoPermiso").val();
    if (tipoAcceso == "2") {
        $.ajax({
            type: "POST",
            url: "obtieneLotes",
            data: { IdProyecto: IdProyecto, __RequestVerificationToken: token },
            success: function (data) {
                $("#selectTipoLote").html("");
                if (data) {
                    for (var i = 0; i < data.length; i++) {
                        $("#selectTipoLote").append("<option value = '" + data[i].IdObjeto + "' >" + data[i].NombreObjeto + "</option>");
                    }
                }
            }
        });
    }
}

var loadPermisos = function (IdObjeto, tipoAcceso) {
    //hdnTipoPermiso: 1 Modulo, 2 Etapa
    var tipoPermiso = $("#hdnTipoPermiso").val();
    var IdTipoLote = $("#selectTipoLote").val();
    var data = { IdObjeto: IdObjeto, tipoAcceso: tipoAcceso, tipoPermiso: tipoPermiso, IdTipoLote: IdTipoLote };
    $.ajax({
        type: "GET",
        url: "tablaModuloEtapa",
        data: data,
        success: function (data) {
            $("#divTablaModuloSistema").html("");
            $("#divTablaModuloSistema").html(data);
            bindTablaModuloEtapa();
        }
    });
}

var getAntiforgeryToken = function () {
    return $("input[name='__RequestVerificationToken']").val();
}

var bindTablaModuloEtapa = function () {


    $('#tablaModuloEtapa tbody').on('click', 'tr', function () {
        if ($(this).hasClass('selected')) {
            $(this).removeClass('selected');
            $("#hdnIdObjetoTabla").val("vacio");
        }
        else {
            $('#tablaModuloEtapa tr.selected').removeClass('selected');
            $(this).addClass('selected');
            var IdObjeto = $(this).attr("id");
            $("#hdnIdObjetoTabla").val(IdObjeto);
        }

    });

}

var guardarPermisos = function () {
    var IdObjetoTabla = $("#hdnIdObjetoTabla").val();
    var IdDestinatario = $("#selectRolesEmpleados option:selected").val();
    var arrayPermisos = new Array();

    console.log(IdObjetoTabla);

    var chkbsLectura;
    var chkbsEscritura;
    var chkbsEliminar;

    if (IdObjetoTabla != "vacio" && IdObjetoTabla != "" ) {

        chkbsLectura = $("#" + IdObjetoTabla + " .chkbLectura:checkbox");
        chkbsEscritura = $("#" + IdObjetoTabla + " .chkbEscritura:checkbox");
        chkbsEliminar = $("#" + IdObjetoTabla + " .chkbEliminar:checkbox");
        
        var tipoPermiso = "";
        var lectura = false;
        var escritura = false;
        var eliminar = false;

        if (chkbsLectura.is(":checked")) lectura = true;
        if (chkbsEscritura.is(":checked")) escritura = true;
        if (chkbsEliminar.is(":checked")) eliminar = true;


        var tipoAcceso = $("#tipoAcceso option:selected").val();
        tipoPermiso = $("#hdnTipoPermiso").val();

        var permiso = {
            IdDestinatario: IdDestinatario,
            IdObjetoTabla: IdObjetoTabla,
            tipoAcceso: tipoAcceso,
            leer: lectura,
            escribir: escritura,
            eliminar: eliminar,
            tipoPermiso: tipoPermiso,
        }
        arrayPermisos.push(permiso);

    } else {

        chkbsLectura = $(".chkbLectura:checkbox");
        chkbsEscritura = $(".chkbEscritura:checkbox");
        chkbsEliminar = $(".chkbEliminar:checkbox");
        var valorPermiso = false;

        chkbsLectura.each(function () {
            if ($(this).is(":checked")) {
                valorPermiso = true
            } else {
                valorPermiso = false;
            }

            IdObjetoTabla = $(this).closest('tr').prop('id');
            arrayPermisos = agregarPermiso(IdObjetoTabla, IdDestinatario, "2", valorPermiso, arrayPermisos);
        });

        chkbsEscritura.each(function () {
            if ($(this).is(":checked")) {
                valorPermiso = true
            } else {
                valorPermiso = false;
            }

            IdObjetoTabla = $(this).closest('tr').prop('id');
            arrayPermisos = agregarPermiso(IdObjetoTabla, IdDestinatario, "3", valorPermiso, arrayPermisos);
        });

        chkbsEliminar.each(function () {
            if ($(this).is(":checked")) {
                valorPermiso = true
            } else {
                valorPermiso = false;
            }

            IdObjetoTabla = $(this).closest('tr').prop('id');
            arrayPermisos = agregarPermiso(IdObjetoTabla, IdDestinatario, "4", valorPermiso, arrayPermisos);
        });

    }
    return arrayPermisos;
}

var agregarPermiso = function (Id, IdDestinatario, tipoPermiso, valorPermiso, array) {
    var objPermiso = $.grep(array, function (e) { return (e.IdObjetoTabla === Id && e.IdDestinatario === IdDestinatario); });
    if (objPermiso.length == 1) {
        objPermiso[0].IdObjetoTabla = Id;

        switch (tipoPermiso) {
            case "1": break;
            case "2":
                objPermiso[0].leer = valorPermiso;
                break;
            case "3":
                objPermiso[0].escribir = valorPermiso;
                break;
            case "4":
                objPermiso[0].eliminar = valorPermiso;
                break;
        }

    } else {
        var tipoAcceso = $("#tipoAcceso option:selected").val();
        tipoPermisoBD = $("#hdnTipoPermiso").val();

        var permiso = {
            IdDestinatario: IdDestinatario,
            IdObjetoTabla: Id,
            tipoAcceso: tipoAcceso,
            leer: false,
            escribir: false,
            eliminar: false,
            tipoPermiso: tipoPermisoBD,
        }

        switch (tipoPermiso) {
            case "1": break;
            case "2":
                permiso.leer = valorPermiso;
                break;
            case "3":
                permiso.escribir = valorPermiso;
                break;
            case "4":
                permiso.eliminar = valorPermiso;
                break;
        }
        array.push(permiso);
    }

    return array;

}

//cambiar IdER x IdDest controll 2
