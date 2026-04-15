
$(document).ready(function () {
    EventosGrid();
    ResetGridColumns();
    //GetInventory("", "0","", 1);
});

var _InitialColumns = "Marca,Modelo,NoSerie,Descripcion";
var InvSortField = "Marca"
var InvSortDirection = "Asc";
var PageSize = $("#pagesize").val();
var _catid = "";
var _typeid = "0";
var _txtbuscar = "";
var _page = 1;
var _activoSeleccionado = 0;
var _activoSelectionMode = "mode-edit";
var _ProyectoId = "";
var _Asignacion = 0;
var _Columns = [];
var KEY_INVCOLUMNS = 'invcolumns';


function ToggleSelection() {
    $('.select-rowid').each(function (index, value) {
        if ($(this).prop('checked') == true) {
            $(this).prop('checked', false);
        } else {
            $(this).prop('checked', true);
        }
    });
}

function GetSelectedAssets() {
    var Selected = [];
    $('.select-rowid').each(function (index, value) {
        if ($(this).prop('checked') == true) {
            Selected.push(this.id.split('-')[1]);
        } 
    });
    return Selected;
}



function EditarActivo() {
    var assets = GetSelectedAssets();
    if (assets.length == 0) {
        toastr.warning("Debe seleccionar un activo");
        return;
    }
    _activoSeleccionado = assets[0];
    EditActivoById(_activoSeleccionado);
}

function EliminarActivos() {
    var assets = GetSelectedAssets();
    if (assets.length == 0) {
        toastr.warning("Debe seleccionar al menos un activo");
        return;
    }
    ConfirmarEliminar(assets, "¿Desea eliminar los activos seleccionados?", "La eliminación será permanente", EliminaActivo);
}

function ActivosAsignarAProyecto() {
    var assets = GetSelectedAssets();
    if (assets.length == 0) {
        toastr.warning("Debe seleccionar al menos un activo");
        return;
    }
    $("#modalproyectos").modal("show");
}

function AsignarActivos() {

    var assets = GetSelectedAssets();

    var ProyectoId = $("#SetProyectoId").val();
    var Reemplazar = $("#AssetReasignar").prop("checked");
    var url = baseurl + "/SetProjectAssets";


    if (assets.length == 0) {
        toastr.warning("Debe seleccionar al menos un activo");
        return;
    }

    if (ProyectoId == null || ProyectoId == undefined) {
        toastr.warning("Debe seleccionar el proyecto para asociar");
        return;
    }

    var data = {
        __RequestVerificationToken: token,
        ids: assets,
        ProyectoId: ProyectoId,
        Reemplazar: Reemplazar
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#modalproyectos").modal("hide");
                toastr.success("Los activos han sido asociados al proyecto");
                GetInventory(_catid, _typeid, _txtbuscar, _page);
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

function ActivosRecuperarProyecto() {
    var assets = GetSelectedAssets();
    if (assets.length == 0) {
        toastr.warning("Debe seleccionar al menos un activo");
        return;
    }

    ConfirmarEliminar(assets, 'Recuperar activos',
        "¿Desea eliminar el vínculo con los proyectos de los activos seleccionados?", ActivosRecuperar);
}


function ActivosRecuperar(assets) {
 
    var url = baseurl + "/UnSetProjectAssets";
    if (assets.length == 0) {
        toastr.warning("Debe seleccionar al menos un activo");
        return;
    }

    var data = {
        __RequestVerificationToken: token,
        ids: assets
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                toastr.success("Los activos han sido recuperados");
                GetInventory(_catid, _typeid, _txtbuscar, _page);
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );
}

function EventosGrid() {
    $("#inventario").on('click', "#BtnPickColumn", function () {
        $("#modalcolinventario").modal("show");
    });

    $("#inventario").on('click', "#BtnDelActivo", function () {
        EliminarActivos();
    });

    $("#inventario").on('click', "#BtnEditActivo", function () {
        EditarActivo();
    });

    $("#inventario").on('click', "#BtnAddToProject", function () {
        ActivosAsignarAProyecto();
    });

     $("#inventario").on('click', "#BtnRemoveFromProject", function () {
        ActivosRecuperarProyecto();
    });

    $("#modalproyectos").on('click', "#BtnSetToProject", function () {
        AsignarActivos();
    });

    $("#modalcolinventario").on('click', "#BtnSetColumns", function () {
        SetGridColumns();
    });

}


function SetGridColumns() {
    _Columns = []
    var cols = "";
    $("#invcolumns :checkbox").each(function (index) {
        if ($(this).prop("checked")) {
            _Columns.push(this.id);
            cols = cols + this.id + ",";
        }
    });

    if (_Columns.length == 0) {
        toastr.warning("Debe seleccionar al menos una columna");
        ResetGridColumns();
    } else {
        localStorage.setItem(KEY_INVCOLUMNS, cols);
        $("#modalcolinventario").modal("hide");
        GetInventory(_catid, _typeid, _txtbuscar, _page);
    }

}

function ResetGridColumns() {
    var cols = _InitialColumns;

    if (localStorage.getItem(KEY_INVCOLUMNS) != null) {
        cols = localStorage.getItem(KEY_INVCOLUMNS);
    }

    $("#invcolumns :checkbox").each(function (index) {
        if (cols.indexOf(this.id) >= 0) {
            _Columns.push(this.id);
            $(this).prop("checked", true);
        }
    });
}


//CRUD ACtivos
{
    function EliminaActivo(ids) {
        var url = baseurl + "/DeleteActivoById";
        var data = {
            __RequestVerificationToken: token,
            ids: ids
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("Los activos han sido eliminados");
                    GetInventory(_catid, _typeid, _txtbuscar, _page);
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }


    function AddActivo() {

        var id = GetSelectedCategoryId();

        if (id == "") {
            toastr.warning("Debe selecionar una categoría")
            return;
        }

        var CatName = tree.getDataById(id).text;

        $("#actitle").text("Crear activo en " + CatName);
        SetConfigAddActivo();
        $('#BtnAddActivoSubmit').off('click');
        $('#BtnAddActivoSubmit').text("Crear");
        $('#BtnAddActivoSubmit').on('click', AddAsset);
        $("#modalactivoinventario").modal("show");
    }

    function SetConfigAddActivo() {
        $("#rengloncopias").show();
        $("#Copias").val(1);
        $('#frmactivo').trigger("reset");
        $("#id").val("0");
        $("#CategoriaInventarioId").val(GetSelectedCategoryId());
        $("#TipoActivoInventarioId").val(GetSelectedTypeId());
    }

    function ValidAsset() {
        var err = "";

        if (isNaN(parseInt($("#Copias").val()))) {
            err = "El número de copias debe ser un número entero";
            return err;
        };

        if (($("#Descripcion").val() == "") && ($("#NoSerie").val() == "")) {
            err = "Debe proporcionar al menos la descripción o el número de serie";
            return err;
        };

        return "";
    }

    function AddAsset() {
        var valid = ValidAsset();

        if (valid != "") {
            toastr.warning(valid);
            return;
        }

        var paramObj = {};
        $.each($('#frmactivo').serializeArray(), function (_, kv) {
            paramObj[kv.name] = kv.value;
        });

        var url = baseurl + "/AddActivoInventario";
        var data = {
            __RequestVerificationToken: token,
            Activo: paramObj,
            Copias: $("#Copias").val()
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#modalactivoinventario").modal("hide");
                    toastr.success("Los activos han sido adicionados");
                    GetInventory(_catid, _typeid, _txtbuscar, _page);
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );

    }


    function EditActivoById(id) {
        var url = baseurl + "/GetActivoById";
        var data = {
            __RequestVerificationToken: token,
            id: id
        };
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    UpdateActivo(data);
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }

    function UpdateActivo(asset) {
        $("#actitle").text("Actualizar " + asset.NoSerie);
        SetConfigUpdateActivo(asset);
        $('#BtnAddActivoSubmit').off('click');
        $('#BtnAddActivoSubmit').text("Actualizar");
        $('#BtnAddActivoSubmit').on('click', UpdateAsset);
        $("#modalactivoinventario").modal("show");

    }


    function SetConfigUpdateActivo(asset) {
        $("#rengloncopias").hide();
        $('#frmactivo').trigger("reset");
        $("#id").val(asset.Id);
        $("#CategoriaInventarioId").val(asset.CategoriaInventarioId);
        if (asset.TipoActivoInventarioId == null) {
            $("#TipoActivoInventarioId").val(0);
        } else {
            $("#TipoActivoInventarioId").val(asset.TipoActivoInventarioId);
        }
        $("#Descripcion").val(asset.Descripcion);
        $("#NoSerie").val(asset.NoSerie);
        $("#CodigoBarras").val(asset.CodigoBarras);
        $("#Marca").val(asset.Marca);
        $("#Modelo").val(asset.Modelo);
        $("#Modelo").val(asset.Modelo);


        if (asset.Desechable == true) {
            $('#Desechable').prop('checked', true);
        } else {
            $('#Desechable').prop('checked', false);
        }

        if (asset.Costeable == true) {
            $('#Costeable').prop('checked', true);
        } else {
            $('#Costeable').prop('checked', false);
        }


        if (asset.RequiereGarantia == true) {
            $('#RequiereGarantia').prop('checked', true);
        } else {
            $('#RequiereGarantia').prop('checked', false);
        }


        if (asset.RequiereMantenimiento == true) {
            $('#RequiereMantenimiento').prop('checked', true);
        } else {
            $('#RequiereMantenimiento').prop('checked', false);
        }
    }


    function UpdateAsset() {
        var valid = ValidAsset();

        if (valid != "") {
            toastr.warning(valid);
            return;
        }

        var paramObj = {};
        $.each($('#frmactivo').serializeArray(), function (_, kv) {
            paramObj[kv.name] = kv.value;
        });

        var url = baseurl + "/UpdateActivoInventario";
        var data = {
            __RequestVerificationToken: token,
            Activo: paramObj,
            id: _activoSeleccionado
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#modalactivoinventario").modal("hide");

                    toastr.success("El activo ha sido actualizado");
                    GetInventory(_catid, _typeid, _txtbuscar, _page);
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }
}

//GRID  de activos
{

    function sortcolumn(column) {
        if (InvSortField == column) {
            if (InvSortDirection.toLowerCase() == "asc") {
                InvSortDirection = "Desc";
            } else {
                InvSortDirection = "Asc";
            }
        } else {
            InvSortField = column;
            InvSortDirection = "Asc";
        }

        GetInventory(_catid, _typeid, _txtbuscar, _page);
    }


    function showPage(element) {
        GetInventory(_catid, _typeid, _txtbuscar, $(element).val());
    }

    function ApplyFilter() {
        GetInventory(_catid, _typeid, "", 1)
    }

    function GetInventory(CategoryId, TypeId, txtBuscar, page) {
        _catid = CategoryId;
        _typeid = TypeId;
        _txtbuscar = $("#Contenido").val();;
        _page = page;
        _ProyectoId = $("#ProyectoId").val();
        _Asignacion = $("#AsignacionId").val();

        var url = baseurl + "/GetInventory";
        var data = {
            __RequestVerificationToken: token,
            CategoryId: CategoryId,
            TypeId: TypeId,
            Buscar: _txtbuscar,
            page: page,
            pagesize: PageSize,
            SortColumn: InvSortField,
            SortDirection: InvSortDirection,
            ProyectoId: _ProyectoId,
            Asignacion: _Asignacion,
            Columnas: _Columns
        };
        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#listado").html(data);
                    SetGridMode()
                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );

    }

    function SetGridMode() {
        if (_activoSelectionMode == "mode-edit") {
            $(".mode-edit").show();
            $(".mode-select").hide();
        }

        if (_activoSelectionMode == "mode-select") {
            $(".mode-edit").hide();
            $(".mode-select").show();
        }
    }

}