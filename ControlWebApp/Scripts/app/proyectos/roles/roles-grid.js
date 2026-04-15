var TablaRoles = new PluginTabla();
TablaRoles.SortColumn = "Nombre";
TablaRoles.SortDirection = "ASC";
TablaRoles.InitialColumns = "Nombre,Descripcion,EsSupervisor,Costo,Moneda,Periodo";
TablaRoles.item_pageindex = "paginas";
TablaRoles.item_pagesize = "tamanopagina";
TablaRoles.modal_columnas = "modalcolumnas";
TablaRoles.div_columnas = 'columnpicker';
TablaRoles.STORAGE_KEY_COLUMNS = 'rolcolumns';
TablaRoles.tablePageFunction = "GetTablePageRoles";
TablaRoles.div_tabla = "listaRoles";

$(document).ready(function () {
    EventosRol();
    TablaRoles.ResetGridColumns();
    GetTablePageRoles();
});


//Almacena el rol en edición
var RolActual = null;



//Especifica si el cotneo de elementos debe notificarse al desplegar la tabla
var NotificarConteo = true;

function EventosRol() {
    $("#roles").on('click', "#BtnAddRol", function (event) {
        event.preventDefault();
        $('#frmRoles').trigger("reset");

        $('#btnAURoles').off('click');
        $('#btnAURoles').text("Crear");
        $('#btnAURoles').on('click', AddRol);

        $("#lblRoles").text("Crear rol");
        $("#modalRoles").modal("show");
    });


    $("#roles").on('click', "#BtnEditRol", function (event) {
        event.preventDefault();
        var items = TablaRoles.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un rol");
            return;
        }
        EditRolById(items[0]);
    });

    $("#roles").on('click', "#BtnDelRol", function (event) {
        event.preventDefault();
        var items = TablaRoles.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un rol");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar los roles seleccionados?", "La eliminación será permanente", EliminarRoles);
    });

    $("#roles").on('click', "#BtnPickColumn", function (event) {
        $("#" + TablaRoles.modal_columnas + "").modal("show");
    });


    $("#" + TablaRoles.modal_columnas).on('click', "#BtnSetColumns", function (event) {
        event.preventDefault();
        TablaRoles.SetGridColumns();
    });
}
//CRUD DE ROLES
{

    function AddRol() {

        var data = CreaRolUI();

        if (ValidaRol(data, true) == "") {

            var url = baseurl + "/AddRol";

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        $("#modalRoles").modal("hide");
                        toastr.success("El rol ha sido adicionado");
                        GetTablePageRoles();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        }
    }

    function UpdateRol() {
        var r = ActualizaRolUI(RolActual);

        if (ValidaRol(r, true) == "") {

            var url = baseurl + "/UpdateRol";

            r.__RequestVerificationToken = token;

            var data = {
                __RequestVerificationToken: token,
                id: r.IdRol,
                r: r
            };

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        toastr.success("El rol ha sido actualizado");
                        $("#modalRoles").modal("hide");
                        GetTablePageRoles();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        };

    }

    function EliminarRoles(ids) {
        var url = baseurl + "/DeleteRoles";
        var data = {
            __RequestVerificationToken: token,
            ids: ids
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("Los roles han sido eliminados");
                    GetTablePageRoles();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function EditRolById(id) {

        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        var url = baseurl + "/GetRolById";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    MuestraRolUI(data);
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );


    }

    function ValidaRol(data, toast) {
        var errores = "";

        if (data.Nombre == "") {
            errores = errores + "Debe introducir un nombre, ";
        }

        if (data.Descripcion == "") {
            errores = errores + "<br />Debe introducir una descripción,";
        }

        if (data.Costo < 0) {
            errores = errores + "<br />El costo debe ser mayor o igual a 0,";
        }

        if (errores.length > 0) {
            errores = errores.substring(0, errores.length - 2);
            if (toast) {
                toastr.warning(errores);
            }
        }

       
        return errores;
    }

    function ActualizaRolUI(rol) {

        rol.IdRol = $("#modalRoles #rolid").val();
        rol.Nombre = $("#modalRoles #Nombre").val();
        rol.Descripcion = $("#modalRoles #Descripcion").val();
        rol.EsSupervisor = $("#modalRoles #EsSupervisor").prop("checked");
        rol.Costo = $("#modalRoles #Costo").val();
        rol.MonedaId = $("#modalRoles #MonedaId").val();
        rol.PeriodoPagoId = $("#modalRoles #PeriodoPagoId").val();

        return rol;
    }

    function CreaRolUI() {

        var data = {
            __RequestVerificationToken: token,
            IdRol: $("#frmRoles #rolid").val(),
            Nombre: $("#frmRoles #Nombre").val(),
            Descripcion: $("#frmRoles #Descripcion").val(),
            EsSupervisor: $("#frmRoles #EsSupervisor").prop("checked"),
            Costo : $("#modalRoles #Costo").val(),
            MonedaId : $("#modalRoles #MonedaId").val(),
            PeriodoPagoId : $("#modalRoles #PeriodoPagoId").val()
        };

        if (!data.IdRol) {
            data.IdRol = "";
        }

        return data;
    }

    function MuestraRolUI(rol) {
        RolActual = rol;
        $('#frmRoles').trigger("reset");
        $("#frmRoles #rolid").val(rol.IdRol);
        $("#frmRoles #Nombre").val(rol.Nombre);
        $("#frmRoles #Descripcion").val(rol.Descripcion);
        $("#frmRoles #Costo").val(rol.Costo);
        $("#frmRoles #MonedaId").val(rol.MonedaId);
        $("#frmRoles #PeriodoPagoId").val(rol.PeriodoPagoId);
        if (rol.EsSupervisor === true) {
            $("#modalRoles #EsSupervisor").prop("checked", true);
        }

        $('#btnAURoles').off('click');
        $('#btnAURoles').text("Actualizar");
        $('#btnAURoles').on('click', UpdateRol);

        $("#lblRoles").text("Editar rol " + rol.Nombre);
        $("#modalRoles").modal("show");
    }

}



// Control de la tabla
{
    function ClearFilter() {
        NotificarConteo = true;
        $('#frmfilter').trigger("reset");
        GetTablePageRoles();
    }

    function ApplyFilter() {
        NotificarConteo = true;
        GetTablePageRoles();
    }


    function GetTablePageRoles() {

        var url = baseurl + "/GetPageResults";
        var data = {
            __RequestVerificationToken: token,
            Buscar: GetTextoBusqueda(),
            page: TablaRoles.GetPageIndex(),
            pagesize: TablaRoles.GetPageSize(),
            SortColumn: TablaRoles.GetSortColumn(),
            SortDirection: TablaRoles.GetSortDirection(),
            Columnas: TablaRoles.GetColumns(),
            Params: GetSearchParams()
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#" + TablaRoles.div_tabla + "").html(data);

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

  
        return p;
    }

}



