
//Coleccion de columnas para mostrar en CSV
var Columns = [];

//Columna de ordenamiento
var SortColumn = ""

//Método de ordenamiento
var SortDirection = "";

//CSV de columnas visibles al inicio
var InitialColumns = "";

//Elemento para obtener el valro de la página actual
var item_pageindex = "paginas";

//Elemento para obtener el valor del tamaño de página
var item_pagesize = "tamanopagina";

//especifica el modal a activar/ocultar para la seleccón de columnas
var modal_columnas = "modalcolumnas";

//Especifica el div qu contiene los checkbox para mostrar las colu
var div_columnas = 'columnpicker';

//Constante para el almacenamiento  de las columnas selecionada 
var STORAGE_KEY_COLUMNS = '';

//Esepcifica la función para el lenado de la tabla
//cuando la operación requiere refrecar
var tablePageFunction = null;

function GetSortColumn() {
    return SortColumn;
}

function GetSortDirection() {
    return SortDirection;
}

function GetColumns() {
    return Columns;
}

function GetPageIndex() {

    if ($("#" + item_pageindex).val() == null || $("#" + item_pageindex).val() == undefined) {
        return 1;
    }

    return $("#" + item_pageindex).val();
}

function GetPageSize() {

    if ($("#" + item_pagesize).val() == null || $("#" + item_pagesize).val() == undefined) {
        return $("#pagesize").val();
    }
    return $("#" + item_pagesize).val();
}


function SetGridColumns() {
    Columns = []
    var cols = "";
    $("#" + div_columnas + " :checkbox").each(function (index) {
        if ($(this).prop("checked")) {
            Columns.push(this.id);
            cols = cols + this.id + ",";
        }
    });

    if (Columns.length == 0) {
        toastr.warning("Debe seleccionar al menos una columna");
        ResetGridColumns();
    } else {
        localStorage.setItem(STORAGE_KEY_COLUMNS, cols);
        $("#" + modal_columnas + "").modal("hide");
        tablePageFunction();
    }

}

function ResetGridColumns() {
    var cols = InitialColumns;

    if (localStorage.getItem(STORAGE_KEY_COLUMNS) != null) {
        cols = localStorage.getItem(STORAGE_KEY_COLUMNS);
    }

    Columns = cols.split(",");

    $("#" + div_columnas + " :checkbox").each(function (index) {
        if (cols.indexOf(this.id) >= 0) {
            $(this).prop("checked", true);
        }
    });
}


function sortcolumn(column) {
    if (SortColumn == column) {
        if (SortDirection.toLowerCase() == "asc") {
            SortDirection = "Desc";
        } else {
            SortDirection = "Asc";
        }
    } else {
        SortColumn = column;
        SortDirection = "Asc";
    }

    tablePageFunction();
}

function ToggleSelection() {
    $('.select-rowid').each(function (index, value) {
        if ($(this).prop('checked') == true) {
            $(this).prop('checked', false);
        } else {
            $(this).prop('checked', true);
        }
    });
}

function GetSelectedIds() {
    var Selected = [];
    $('.select-rowid').each(function (index, value) {
        if ($(this).prop('checked') == true) {
            Selected.push(this.id.split('-')[1]);
        }
    });
    return Selected;
}

function GetSelectedAttr(aname) {
    var Selected = [];
    $('.select-rowid').each(function (index, value) {
        if ($(this).prop('checked') == true) {
            Selected.push($(this).attr(aname));
        }
    });
    return Selected;
}

function ChangePageIndex() {
    tablePageFunction();
}


function ChangePageSize() {
    tablePageFunction();
}
