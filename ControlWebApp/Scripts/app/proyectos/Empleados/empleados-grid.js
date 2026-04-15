var TablaEmpleados = new PluginTabla();
TablaEmpleados.SortColumn = "Apellidos";
TablaEmpleados.SortDirection = "Asc";
TablaEmpleados.InitialColumns = "IdUnico,Nombre,Apellidos,DeSistema,Email,AdministradorSistema,Estado";
TablaEmpleados.item_pageindex = "paginas";
TablaEmpleados.item_pagesize = "tamanopagina";
TablaEmpleados.modal_columnas = "modalcolumnasEmp";
TablaEmpleados.div_columnas = 'columnpicker';
TablaEmpleados.STORAGE_KEY_COLUMNS = 'empcolumns';
TablaEmpleados.tablePageFunction = "GetTablePageEmp";
TablaEmpleados.div_tabla = "listaEmps";

//Tipos operacion editar
var EDITAR_CUENTA = "1";
var EDITAR_INFO = "2";
var EDITAR_FOTO = "3";

$(document).ready(function () {
    EventosEmpleado();
    EventosCambioPassword();
    EventosBarCode();
    EventosCsv();

    TablaEmpleados.ResetGridColumns();
    GetTablePageEmp();
});

//Almacena empleado en edición
var EmpleadoActual = null;

//Especifica si el cotneo de elementos debe notificarse al desplegar la tabla
var NotificarConteo = true;

function EventosEmpleado() {
    $("#empleados").on('click', "#BtnAddEmpUnico", function (event) {
        event.preventDefault();
        $("#modalEmp #divPass").show();
        $("#modalEmp #divConfPass").show();

        $('#frmEmpUnico').trigger("reset");

        $('#btnAUEmpUnico').off('click');
        $('#btnAUEmpUnico').text("Crear");
        $('#btnAUEmpUnico').on('click', AddEmpleado);

        $("#lblempunico").text("Adicionar empleado");
        $("#modalEmp").modal("show");
    });

    //Editar datos de la cuenta
    $("#empleados").on('click', "#BtnEditCuenta", function (event) {
        event.preventDefault();
        var items = TablaEmpleados.GetSelectedAttr("DeSistema");
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un empleado");
            return;
        }
        EditEmpleadoById(TablaEmpleados.GetSelectedIds()[0], EDITAR_CUENTA);
    });

    //Editar información adicional
    $("#empleados").on('click', "#BtnEditAdicional", function (event) {
        event.preventDefault();
        var items = TablaEmpleados.GetSelectedAttr("DeSistema");
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un empleado");
            return;
        }
        EditEmpleadoById(TablaEmpleados.GetSelectedIds()[0], EDITAR_INFO);
    });

    //Editar foto
    $("#empleados").on('click', "#BtnEditFoto", function (event) {
        event.preventDefault();
        var items = TablaEmpleados.GetSelectedAttr("DeSistema");
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un empleado");
            return;
        }
        EditEmpleadoById(TablaEmpleados.GetSelectedIds()[0], EDITAR_FOTO);
    });

    $("#empleados").on('click', "#BtnDelEmp", function (event) {
        event.preventDefault();
        var items = TablaEmpleados.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un empleado");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar los empleados seleccionados?", "La eliminación será permanente", EliminarEmpleados );
    });

    $("#empleados").on('click', "#BtnPickColumn", function (event) {
        $("#" + TablaEmpleados.modal_columnas + "").modal("show");
    });

    $("#" + TablaEmpleados.modal_columnas).on('click', "#BtnSetColumns", function (event) {
        event.preventDefault();
        TablaEmpleados.SetGridColumns();
    });


    $("#empleados").on('click', "#BtnReactivar", function (e) {
        e.preventDefault();
        var items = TablaEmpleados.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un empleado");
            return;
        }
        
        ReactivarEmpleados(items);
    });
}

//CRUD DE Empleados
{

    function ReactivarEmpleados(Ids) {
        var data = {
            __RequestVerificationToken: token,
            Ids:Ids
        }
        var url = baseurl + "/ReactivarEmpleados";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#modalEmp").modal("hide");
                    toastr.success("Los empledos han sido reactivados");
                    GetTablePageEmp();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );

    }

    function AddEmpleado() {
        var data = CreaEmpleadoUI();
        if (ValidaEmpleado(data, true, true) == "") {

            var url = baseurl + "/AddEmpleado";

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        $("#modalEmp").modal("hide");
                        toastr.success("El empleado ha sido adicionado");
                        GetTablePageEmp();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        }
    }

    function CreaEmpleadoUI() {

        var data = {
            __RequestVerificationToken: token,
            IdEmpleado: $("#modalEmp #empleadoid").val(),
            IdUnico: $("#modalEmp #IdUnico").val(),
            Nombre: $('#modalEmp #Nombre').val(),
            Apellidos: $("#modalEmp #Apellidos").val(),
            Contrasena: $("#modalEmp #Contrasena").val(),
            ConfContrasena: $("#modalEmp #ConfContrasena").val(),
            Email: $("#modalEmp #Email").val(),
            DeSistema: $("#modalEmp #DeSistema").prop("checked"),
            AdministradorSistema: $("#modalEmp #AdministradorSistema").prop("checked"),
            Estado: $("#modalEmp #Estado").prop("checked")
        };

        if (isNaN(data.IdEmpleado)) {
            data.IdEmpleado = 0;
        }

        return data;
    }

    function ValidaEmpleado(data, toast, validaPassword) {

        var errores = "";
        if (data.IdUnico == null || data.IdUnico == undefined || data.IdUnico == "")
            errores += "Debe introducir un RFC, <br/>";

        if (data.Nombre == null || data.Nombre == undefined || data.Nombre == "")
            errores = errores + "Debe introducir un nombre,<br/> ";

        if (data.Apellidos == "")
            errores = errores + "Debe introducir apellidos, <br/>";

        if (data.Email == "")
            errores = errores + "Debe introducir un email, <br/>";
        else {
            //valida dirección de email
            //if (!esEmail(data.Email)) {
            //    errores += "Debe introducir un email válido, <br/>";
            //}
        }

        if (data.Contrasena == "") {
            errores = errores + "Debe introducir una contraseña, ";
        } else if (validaPassword) {
            if (data.Contrasena !== data.ConfContrasena) {
                errores += "La contraseña y su confirmación deben coincidir, ";
            }
        }

        if (errores.length > 0) {
            errores = errores.substring(0, errores.length - 2);
            if (toast) {
                toastr.warning(errores);
            }
        }

        return errores;
    }

    function esEmail(email) {
        var emailReg = /^([\w-\.]+@([\w-]+\.)+[\w-]{2,6})?$/;
        return emailReg.test(email);
    }

    function EditEmpleadoById(id, tipoOperacion) {

        var infoAdicional = tipoOperacion === "2" ? true : false;
        var data = {
            __RequestVerificationToken: token,
            opcionales: infoAdicional,
            id: id
        };

        var url = baseurl + "/GetEmpleadoById";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    switch (tipoOperacion) {
                        case EDITAR_CUENTA: MuestraEmpleadoBasicoUI(data); break;
                        case EDITAR_INFO: MuestraEmpleadoInfoAdicUI(data); break;
                        case EDITAR_FOTO: MuestraFotoEmpleadoUI(data); break;
                    }
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );


    }

    function MuestraEmpleadoBasicoUI(empleado) {
        EmpleadoActual = empleado;
        $('#frmEmpUnico').trigger("reset");

        $("#modalEmp #empleadoid").val(empleado.IdEmpleado);
        $("#modalEmp #IdUnico").val(empleado.IdUnico);
        $('#modalEmp #Nombre').val(empleado.Nombre);
        $("#modalEmp #Apellidos").val(empleado.Apellidos);
        $("#modalEmp #divPass").hide();
        $("#modalEmp #divConfPass").hide();
        $("#modalEmp #Email").val(empleado.Email);
        $("#modalEmp #DeSistema").prop("checked", empleado.DeSistema);
        $("#modalEmp #AdministradorSistema").prop("checked", empleado.AdministradorSistema);
        $("#modalEmp #Estado").prop("checked", empleado.Estado);

        if (empleado.DeSistema) {
            $("#modalEmp #IdUnico").prop("disabled", true);
            $("#modalEmp #Email").prop("disabled", true);
            $("#modalEmp #DeSistema").prop("disabled", true);
        }

        $("#lblempunico").text("Editar cuenta de: " + empleado.Nombre + " " + empleado.Apellidos);
        $('#btnAUEmpUnico').off('click');
        $('#btnAUEmpUnico').text("Actualizar");
        $('#btnAUEmpUnico').on('click', UpdateEmpleadoCuenta);

        $("#modalEmp").modal("show");
    }

    function MuestraEmpleadoInfoAdicUI(empleado) {
        EmpleadoActual = empleado;
        $('#frmEmpInfoAdic').trigger("reset");

        $("#modalEmpInfoAd #empleadoidA").val(empleado.IdEmpleado);
        $("#modalEmpInfoAd #EstadoCivil").val(empleado.EstadoCivil);
        $('#modalEmpInfoAd #Genero').val(empleado.Genero);
        //$('#modalEmpInfoAd dtpfechanac').data("DateTimePicker").date(ToJavaScriptDate(empleado.FechaNamiento));
        $("#modalEmpInfoAd #LugarNacimiento").val(empleado.LugarNacimiento);
        $("#modalEmpInfoAd #Nss").val(empleado.Nss);
        $("#modalEmpInfoAd #Curp").val(empleado.Curp);
        $("#modalEmpInfoAd #Calle").val(empleado.Calle);
        $("#modalEmpInfoAd #Numero").val(empleado.Numero);
        $("#modalEmpInfoAd #Colonia").val(empleado.Colonia);
        $("#modalEmpInfoAd #CP").val(empleado.CP);
        $("#modalEmpInfoAd #Municipio").val(empleado.Municipio);
        $("#modalEmpInfoAd #EstadoDireccion").val(empleado.EstadoDireccion);

        $("#lblempAdic").text("Información adicional de: " + empleado.Nombre + " " + empleado.Apellidos);
        $('#btnEditInfoAdic').off('click');
        $('#btnEditInfoAdic').on('click', UpdateEmpleadoInfoAdicional);

        $("#modalEmpInfoAd").modal("show");

    }

    function MuestraFotoEmpleadoUI(empleado) {
        EmpleadoActual = empleado;
        var data = {
            __RequestVerificationToken: token,
            id: empleado.IdEmpleado
        };

        var url = baseurl + "/_ImagenEmpleado";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    MostrarModalGeneral(data, "Editar foto de: " + empleado.Nombre + " " + empleado.Apellidos, "fa fa-camera",
                        "Actualizar", UpdateEmpleadoFoto);
                    EventosFoto();
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );

    }

    function UpdateEmpleadoCuenta() {
        var e = ActualizaEmpleadoCuentaUI(EmpleadoActual);

        if (ValidaEmpleado(e, true, false) == "") {

            var url = baseurl + "/UpdateEmpleado";

            e.__RequestVerificationToken = token;

            var data = {
                __RequestVerificationToken: token,
                e: e,
                id: EmpleadoActual.IdEmpleado,
                opcionales: false
            };

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        toastr.success("El empleado ha sido actualizado");
                        $("#modalEmp").modal("hide");
                        GetTablePageEmp();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );
        }
    }

    function UpdateEmpleadoInfoAdicional() {
        var e = ActualizaEmpleadoInfoAdic(EmpleadoActual);
        var url = baseurl + "/UpdateEmpleado";

        e.__RequestVerificationToken = token;

        var data = {
            __RequestVerificationToken: token,
            e: e,
            id: EmpleadoActual.IdEmpleado,
            opcionales: true
        };
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("El empleado ha sido actualizado");
                    $("#modalEmpInfoAd").modal("hide");
                    GetTablePageEmp();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function UpdateEmpleadoFoto() {
        var e = EmpleadoActual;
        SavePictureEmpleado(e.IdEmpleado);
    }

    function ActualizaEmpleadoCuentaUI(empleado) {

        empleado.IdEmpleado = $('#modalEmp #empleadoid').val();
        empleado.IdUnico = $('#modalEmp #IdUnico').val();
        empleado.Nombre = $('#modalEmp #Nombre').val();
        empleado.Apellidos = $('#modalEmp #Apellidos').val();
        empleado.MonedaId = $("#modalEmp #MonedaId").val();
        empleado.Email = $("#modalEmp #Email").val();
        empleado.DeSistema = $("#modalEmp #DeSistema").prop("checked");
        empleado.AdministradorSistema = $("#modalEmp #AdministradorSistema").prop("checked");
        empleado.Estado = $("#modalEmp #Estado").prop("checked");

        return empleado;
    }

    function ActualizaEmpleadoInfoAdic(empleado) {

        empleado.IdEmpleado = $('#modalEmpInfoAd #empleadoidA').val();
        empleado.EstadoCivil = $("#modalEmpInfoAd #EstadoCivil").val();
        empleado.Genero = $('#modalEmpInfoAd #Genero').val();
        //empleado.FechaNamiento = $('#modalEmpInfoAd dtpfechanac').data("datetimepicker").date();
        empleado.LugarNacimiento = $("#modalEmpInfoAd #LugarNacimiento").val();
        empleado.Nss = $("#modalEmpInfoAd #Nss").val();
        empleado.Curp = $("#modalEmpInfoAd #Curp").val();
        empleado.Calle = $("#modalEmpInfoAd #Calle").val();
        empleado.Numero = $("#modalEmpInfoAd #Numero").val();
        empleado.Colonia = $("#modalEmpInfoAd #Colonia").val();
        empleado.CP = $("#modalEmpInfoAd #CP").val();
        empleado.Municipio = $("#modalEmpInfoAd #Municipio").val();
        empleado.EstadoDireccion = $("#modalEmpInfoAd #EstadoDireccion").val();


        return empleado;

    }

    function EliminarEmpleados(ids) {
        var url = baseurl + "/DeleteEmps";
        var data = {
            __RequestVerificationToken: token,
            ids: ids
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("Los costos han sido eliminados");
                    GetTablePageEmp();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }
}


function EventosCsv() {

    $("#empleados").on('click', "#BtnUploadCSV", function (e) {
        UploadCsv();
    });

    $("#empleados").on('click', "#BtnAddDownloadCSV", function (e) {
        

    });
}
//Control de csv
{
    function UploadCsv() {
      
        var url = baseurl + "/_UploadCsvEmpleados";
        var data = {
            __RequestVerificationToken: token
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    MostrarModalGeneral(data, "Subir CSV de empleados", "fa fa-upload", "Procesar", ProcesaCsv);
                    
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
        });
        
    }

    function ProcesaCsv() {
        var name = $("#divCsvEmp #inputCsv").val();
        console.log(name);
        if (validaCsv(name, true) == "") {
            var dataFile = $('#divCsvEmp #inputCsv').prop('files')[0];

            var url = baseurl + "/ProcesaCsvEmpleados";
            var formData = new FormData($("#formCsvEmpleados"));
            FormData.append("__RequestVerificationToken", token);

            //var data = {
            //    __RequestVerificationToken: token,
            //    //csv: dataFile
            //};

            AjaxPost(url, data,
                function (data, textSatus, errorThrown) {
                    if (textSatus == "success") {
                        if (data !== "") {
                            toastr.warning(data);
                        } else {
                            CerrarModalGeneral();
                            toastr.success("El archivo fue procesado con éxito");
                        }
                    } else {
                        toastr.error("Error:" + errorThrown);
                        return;
                    }
                });
        }
    }

    function validaCsv(filePath, toast) {
        var errores = "";
        var aux = filePath.split('\\');
        console.log(aux.length);
        var auxName = aux[aux.length-1];
        var name = auxName.split('.');
        console.log(name[1]);

        if (name[1] !== "csv") {
            errores += "La extensión del archivo debe ser '.csv'<br/>";
        }

        if (errores.length > 0) {
            errores = errores.substring(0, errores.length - 2);
            if (toast) {
                toastr.warning(errores);
            }
        }

        return errores;
    }

}

function EventosCambioPassword() {
    $("#empleados").on('click', "#BtnChangePass", function (e) {
        e.preventDefault();
        var items = TablaEmpleados.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un empleado");
            return;
        }
        $('#frmChangePass').trigger("reset");
        ChangePasswordById(items[0]);
    });

}
// Cambio de contraseña
{
    function ChangePasswordById(id) {
        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        var url = baseurl + "/GetEmpleadoById";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    EmpleadoActual = data;
                    if (!EmpleadoActual.DeSistema) {
                        MostrarModalGeneral($("#divChangePass").html(), "Cambiar contraseña de: " + data.Nombre + " " + data.Apellidos,
                            "fa fa-unlock",
                            "Actualizar contraseña",
                            changePassword);
                    } else {
                        toastr.warning("No puede modificar la contraseña de este usuario.");
                    }
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );
    }

    function changePassword() {
        var id = EmpleadoActual.IdEmpleado;
        var newPass = $("#modalgeneralbody #newPass").val();
        var confPass = $("#modalgeneralbody #confPass").val();

        if (newPass === confPass) {
            var url = baseurl + "/ChangePasswordEmpleado";
            var data = {
                __RequestVerificationToken: token,
                newPass: newPass,
                confPass: confPass,
                id: id
            };

            AjaxPost(url, data,
                function (data, textStatus, errorThrown) {
                    if (textStatus == "success") {
                        toastr.success("La contraseña ha sido actualizada");
                        CerrarModalGeneral();
                    } else {
                        toastr.error("Error:" + errorThrown);
                    }
                }
            );

        } else {
            toastr.warning("La nueva contraseña y su confirmación deben coincidir");
        }

    }

}


function EventosBarCode() {
    $("#empleados").on('click', "#BtnBarCode", function (e) {
        e.preventDefault();
        var items = TablaEmpleados.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un empleado");
            return;
        }
        ShowBarCodeEmpleado(items[0]);
    });
}
//imprimir código qr
{
    function ShowBarCodeEmpleado(id) {

        var data = {
            __RequestVerificationToken: token,
            id: id
        };

        var url = baseurl + "/GetEmpleadoById";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    EmpleadoActual = data;
                    GenerateBarCodeEmpleado(data);
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );

    }

    function GenerateBarCodeEmpleado(empleado) {

        var data = {
            __RequestVerificationToken: token,
            id: empleado.IdEmpleado
        };

        var url = baseurl + "/GetBarCodeEmpleado";
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    MostrarModalGeneral(data, "Código de barras para " + empleado.Nombre + " " + empleado.Apellidos,
                        "fa fa-barcode",
                        "Ok",
                        function () {
                            CerrarModalGeneral();
                        });
                } else {
                    toastr.error("Error:" + errorThrown);
                    return;
                }
            }
        );

    }

}



// Control de la tabla
{
    function ClearFilter() {
        NotificarConteo = true;
        $('#frmfilter').trigger("reset");
        GetTablePageEmp();
    }

    function ApplyFilter() {
        NotificarConteo = true;
        GetTablePageEmp();
    }

    function GetTablePageEmp() {
        var url = baseurl + "/GetPageResults";
        var data = {
            __RequestVerificationToken: token,
            Buscar: GetTextoBusquedaEmp(),
            page: TablaEmpleados.GetPageIndex(),
            pagesize: TablaEmpleados.GetPageSize(),
            SortColumn: TablaEmpleados.GetSortColumn(),
            SortDirection: TablaEmpleados.GetSortDirection(),
            Columnas: TablaEmpleados.GetColumns(),
            Params: GetSearchParamsEmp()
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#" + TablaEmpleados.div_tabla + "").html(data);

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

    function GetTextoBusquedaEmp() {
        return $("#SContenido").val();
    }

    function GetSearchParamsEmp() {
        var p = {};

        if ($("#SGenero").val() !== "") {
            p.Genero = $("#SGenero").val();
        }

        if ($("#TipoAsignacion").val() !== "") {
            p.TipoAsignacion = $("#TipoAsignacion").val();
        }

        if ($("#isActive").prop("checked") === true) {
            p.Estado = true;
        } else {
            p.Estado = false;
        }

        return p;
    }

}
