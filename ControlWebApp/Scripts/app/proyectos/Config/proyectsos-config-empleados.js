var TablaEmpleados = new PluginTabla();
TablaEmpleados.SortColumn = "Nombre";
TablaEmpleados.SortDirection = "Asc";
TablaEmpleados.InitialColumns = "Nombre,IdUnico,Sitio,Rol,Horario,FechaInicio,FechaFinalizacion";
TablaEmpleados.item_pageindex = "paginas";
TablaEmpleados.item_pagesize = "tamanopagina";
TablaEmpleados.modal_columnas = "";
TablaEmpleados.div_columnas = 'columnpicker';
TablaEmpleados.STORAGE_KEY_COLUMNS = 'pconfig-emp-columns';
TablaEmpleados.tablePageFunction = "GetTablePageEmpleados";
TablaEmpleados.div_tabla = "listaEmpleados";

var SitioActual;

$(document).ready(function () {
    EventosEmpleados();
    TablaEmpleados.ResetGridColumns();
});

function EventosEmpleados() {

    $("#empleados").on('click', "#BtnAddEmpleado", function (event) {
        event.preventDefault();
 
        ShowAddEmpleado(0, false);
    });

 $("#empleados").on('click', "#BtnSearcempleado", function (event) {
        event.preventDefault();
        NotificarConteo = true;
        GetTablePageEmpleados();
    });


    $("#empleados").on('click', "#BtnBarcode", function (event) {
        event.preventDefault();
        var items = TablaEmpleados.GetSelectedAttr("idempleado");
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un empleado");
            return false;
        }
        GetBarcode(items[0]);
    });

    $("#empleados").on('click', "#BtneditEmpleado", function (event) {
        event.preventDefault();
        var items = TablaEmpleados.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un empleado");
            return false;
        }

        ShowAddEmpleado(items[0], true);
    });


    $("#modaladdempleado").on('click', "#btnSumbmitEmpleado", function (event) {
        event.preventDefault();
        if ($("#modaladdempleado #IdEmpleado").val() != "") {
            AddEmpleados();

        } else {
            toastr.warning("Debe seleccionar al menos una persona");
        }
        
    });

 

    $("#empleados").on('click', "#BtnDelEmpleado", function (event) {
        event.preventDefault();
 
        var items = TablaEmpleados.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un empleado");
            return;
        }
   
        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea remover del proyecto los empleados seleccionados?", "El empleado sólo será removido del proyecto pero se mantendrá disponible en la aplicación", EliminaEmpleados);
    });


    $("#empleados").on('click', "#BtnChangePass", function (event) {
        event.preventDefault();

        var items = TablaEmpleados.GetSelectedAttr("idempleado");
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un empleado");
            return;
        }
   
        $("#frmpasschange").trigger("reset");
        $("#modalpass").modal("show");

    });


    $("#modalpass").on('click', "#BtnApplyPassChange", function (event) {
        event.preventDefault();
        ChangePass();
    });


}

function GetBarcode(id) {
    var data = {
        __RequestVerificationToken: token,
        id: id
    };

    var url = "../Empleados/GetBarCodeEmpleado";
    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $("#modalbarcode #barcode").html(data);
                $("#modalbarcode").modal("show");
              

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}

function ChangePass() {

    if ($("#newpass").val() == "" || $("#newpass").val().length<4) {
        toastr.warning("La contraseña no es válida, debe tener al menos 4 caracteres");
        return false;
    }

    if ($("#newpass").val() != $("#passconf").val()) {
        toastr.warning("La contraseña y su confirmación no coinciden");
        return false;
    }

    var url = baseurl + "/ChangePassEmpleados";
    var data = {
        __RequestVerificationToken: token,
        ids: TablaEmpleados.GetSelectedAttr("idempleado"),
        pass: $("#newpass").val() 
    }

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $("#modalpass").modal("hide");
                toastr.success("La contraseña ha sido actualizada");

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}

function ShowBusquedaEmpleado() {

    var url = baseurl + "/BuscarEmpleado?IdProyecto=" + idproyecto;

    AjaxPost(url, null,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $("#buscarempleado").html(data);
              

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}

function ShowAddEmpleado(idrol, isupdate) {

    var url = baseurl + "/EmpleadoProyecto?IdProyecto=" + idproyecto + "&IdRol=" + idrol;
  
    AjaxPost(url, null,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $("#frm-empleados-proyecto").html(data);
                if (isupdate) {
                    $("#modaladdempleado #btnSumbmitEmpleado").text("Actualizar");
                } else {
                    $("#modaladdempleado #btnSumbmitEmpleado").text("Adicionar");
                }
                
                $("#modaladdempleado").modal("show");

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}

function GetTablePageEmpleados() {

    var url = baseurl + "/GetPageResultsEmpleado";
    var data = {
        __RequestVerificationToken: token,
        Buscar: GetTextoBusquedaEmpleado(),
        page: TablaEmpleados.GetPageIndex(),
        pagesize: TablaEmpleados.GetPageSize(),
        SortColumn: TablaEmpleados.GetSortColumn(),
        SortDirection: TablaEmpleados.GetSortDirection(),
        Columnas: TablaEmpleados.GetColumns(),
        Params: GetSearchParamsEmpleado(),
        IdProyecto: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaEmpleados.div_tabla + "").html(data);

                if (NotificarConteo) {
                    toastr.success("Resultados actualizados");
                    NotificarConteo = false;
                }

            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

function GetTextoBusquedaEmpleado() {
    return $("#searchempleado").val();
}

function GetSearchParamsEmpleado() {
    var p = {};

    p.HorarioId = $("#horario_search").val();
    p.SitioId = $("#sitio_search").val();
    p.RolId = $("#rol_search").val();

   return p;
}


//CRUD Empleados

function CreaEmpleadoUI() {

    var data = {
        __RequestVerificationToken: token,
        IdProyecto: idproyecto,
        IdEmpleados: $("#modaladdempleado #IdEmpleado").val(),
        IdHorario: $("#modaladdempleado #IdHorario").val(),
        IdSitio: $("#modaladdempleado #IdSitioLaboral").val(),
        IdRol: $("#modaladdempleado #IdRol").val(),
        FechasProyecto: $("#modaladdempleado #FechasProyecto").prop("checked")
    };

    if (!data.FechasProyecto) {
        data.FechaInicio = $('#modaladdempleado #dtpfechainicio').data("DateTimePicker").date().toDate().toISOString();
        data.FechaFinalizacion = $('#modaladdempleado #dtpfechafinalizacion').data("DateTimePicker").date().toDate().toISOString();
    } else {
        data.FechaInicio = new Date();
        data.FechaFinalizacion = new Date();
    }

    
    
     
    return data;
}


function SetRoleDates() {
    if ($("#FechasProyecto").prop("checked")) {
        $("#FechaInicio").prop("disabled", true);
        $("#FechaFinalizacion").prop("disabled", true);
    } else {
        $("#FechaInicio").prop("disabled", false);
        $("#FechaFinalizacion").prop("disabled", false);
    }

}

function Invalid(data) {
    if (data == null || data == undefined || data=="") {
        return true;
    } else {
        return false;
    }
}

function ValidaEmpleados(data, toast) {
    var errores = "";

    if (Invalid(data.IdProyecto)) {
        errores = errores + "No hay un proyecto seleccionado ";
    }

    if (Invalid(data.IdEmpleados)) {
        errores = errores + "Debe seleccionar al menos una persona";
    }

    if (Invalid(data.IdHorario)) {
        errores = errores + "Debe seleccionar un horario";
    }

    if (Invalid(data.IdSitio)) {
        errores = errores + "Debe seleccionar un sitio laboral";
    }

    if (Invalid(data.IdRol)) {
        errores = errores + "Debe seleccionar un IdRol laboral";
    }

    if (errores.length > 0) {
        errores = errores.substring(0, errores.length - 2);
        if (toast) {
            toastr.warning(errores);
        }
    }

    return errores;
}



function AddEmpleados() {

    var data = CreaEmpleadoUI();

 
    if (ValidaEmpleados(data, true) == "") {

        var url = baseurl + "/AddEmpleados ";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("Los empleados han sido añadidos");
                    $("#modaladdempleado").modal("hide");
                    GetTablePageEmpleados();
                    RefreshKPIS();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }
}

function EliminaEmpleados(ids) {
    var url = baseurl + "/DeleteEmpleados";
    var data = {
        __RequestVerificationToken: token,
        ids: ids
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("Los empleados han sido removidos");
                GetTablePageEmpleados();
                RefreshKPIS();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

