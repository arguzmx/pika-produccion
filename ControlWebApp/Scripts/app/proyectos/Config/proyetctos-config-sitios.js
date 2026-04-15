var TablaSitios = new PluginTabla();
TablaSitios.SortColumn = "Nombre";
TablaSitios.SortDirection = "Asc";
TablaSitios.InitialColumns = "Nombre,Direccion";
TablaSitios.item_pageindex = "paginas";
TablaSitios.item_pagesize = "tamanopagina";
TablaSitios.modal_columnas = "";
TablaSitios.div_columnas = 'columnpicker';
TablaSitios.STORAGE_KEY_COLUMNS = 'sitioscolumns';
TablaSitios.tablePageFunction = "GetTablePageSitios";
TablaSitios.div_tabla = "listaSitios";

var SitioActual;

$(document).ready(function () {
    EventosSitio();
    TablaSitios.ResetGridColumns();
    //GetTablePageSitios();
});

function EventosSitio() {
    $("#sitios").on('click', "#BtnAddSitio", function (event) {
        event.preventDefault();
        $('#frmSitio').trigger("reset");

        $('#btnAddSitio').off('click');
        $('#btnAddSitio').text("Crear");
        $('#btnAddSitio').on('click', AddSitio);

        $("#lblsitioop").text("Crear nuevo sitio");

        $("#modalsitio").modal("show");
    });

    $("#sitios").on('click', "#BtnDelSitio", function (event) {
        event.preventDefault();
        var items = TablaSitios.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar al menos un sitio");
            return;
        }

        //La función confirmar está definirida en el js *-principal.js
        ConfirmarEliminar(items, "¿Desea eliminar los sitios seleccionados?", "La eliminación será permanente", EliminaSitios);
    });

    $("#sitios").on('click', "#BtnEditSitio", function (event) {
        event.preventDefault();
        var items = TablaSitios.GetSelectedIds();
        if (items == undefined || items == null || items.length == 0) {
            toastr.warning("Debe seleccionar un sitio");
            return;
        }
        EditSitioById(TablaSitios.GetSelectedIds()[0]);
    });
}

function GetTablePageSitios() {

    var url = baseurl + "/GetPageResultsSitios";
    var data = {
        __RequestVerificationToken: token,
        Buscar: GetTextoBusquedaSitios(),
        page: TablaSitios.GetPageIndex(),
        pagesize: TablaSitios.GetPageSize(),
        SortColumn: TablaSitios.GetSortColumn(),
        SortDirection: TablaSitios.GetSortDirection(),
        Columnas: TablaSitios.GetColumns(),
        Params: GetSearchParamsSitios(),
        ProyectoId: idproyecto
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaSitios.div_tabla + "").html(data);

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

function GetTextoBusquedaSitios() {
    return "";
}

function GetSearchParamsSitios() {
    var p = {};
    return p;
}


//CRUD Sitios

function CreaSitioUI() {

    var data = {
        __RequestVerificationToken: token,
        IdProyecto: idproyecto,
        Nombre: $("#modalsitio #Nombre").val(),
        Direccion: $("#modalsitio #Direccion").val()
    };


    return data;
}

function ValidaSitio(data, toast) {
    var errores = "";

    if (data.Nombre == "") {
        errores = errores + "Debe introducir un nombre, ";
    }

    if (data.Direccion == "") {
        errores = errores + "<br />Debe introducir una dirección, ";
    }

   
    if (errores.length > 0) {
        errores = errores.substring(0, errores.length - 2);
        if (toast) {
            toastr.warning(errores);
        }
    }


    return errores;
}

function AddSitio() {

    var data = CreaSitioUI();

    if (ValidaSitio(data, true) == "") {

        var url = baseurl + "/AddSitio ";

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#modalsitio").modal("hide");
                    toastr.success("El sitio ha sido adicionado");
                    GetTablePageSitios();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }
}

function EliminaSitios(ids) {
    var url = baseurl + "/DeleteSitios";
    var data = {
        __RequestVerificationToken: token,
        ids: ids
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("Los proyectos han sido eliminados");
                GetTablePageSitios();
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}



function EditSitioById(id) {

    var data = {
        __RequestVerificationToken: token,
        id: id
    };

    var url = baseurl + "/GetSitioById";
    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                MuestraSitioUI(data);
            } else {
                toastr.error("Error:" + errorThrown);
                return;
            }
        }
    );


}


function MuestraSitioUI(sitio) {

    SitioActual = sitio;
    $('#frmSitio').trigger("reset");

    $("#modalsitio #IdProyecto").val(sitio.IdProyecto);
    $("#modalsitio #Nombre").val(sitio.Nombre);
    $("#modalsitio #Direccion").val(sitio.Direccion);
    $("#modalsitio #IdSitioLaboral").val(sitio.IdSitioLaboral);

    $('#btnAddSitio').off('click');
    $('#btnAddSitio').text("Actualizar");
    $('#lblsitioop').text("Editar " + sitio.Nombre);
    $('#btnAddSitio').on('click', UpdateSitio);

    $("#modalsitio").modal("show");
}

function ActualizaSitioUI(sitio) {

    sitio.IdProyecto = idproyecto;
    sitio.Nombre = $("#modalsitio #Nombre").val();
    sitio.Direccion = $("#modalsitio #Direccion").val();

    return sitio;
}

function UpdateSitio() {
    var c = ActualizaSitioUI(SitioActual);

    if (ValidaSitio(c, true) == "") {

        var url = baseurl + "/UpdateSitio";

      
        var data = {
            __RequestVerificationToken: token,
            id: c.IdSitioLaboral,
            c: c
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("El sitio ha sido actualizado");
                    $("#modalsitio").modal("hide");
                    GetTablePageSitios();
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    };

}