function PluginTabla() {

    //Coleccion de columnas para mostrar en CSV
    var Columns = [];

    //Columna de ordenamiento
    var SortColumn = ""

    //Método de ordenamiento
    var SortDirection = "";

    //CSV de columnas visibles al inicio
    var InitialColumns = "";

    //Elemento para obtener el valor de la página actual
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
    var tablePageFunction = "";

    var div_tabla = "";

    this.GetSortColumn = function () {
        return this.SortColumn;
    }

    this.GetSortDirection = function () {
        return this.SortDirection;
    }

    this.GetColumns = function () {
        return this.Columns;
    }

    this.GetPageIndex = function () {
        var item = $("#" + this.div_tabla + " #" + this.item_pageindex).val();
        if (item == null || item == undefined) {
            return 1;
        }

        return item;
    }

    this.GetPageSize = function () {
        var item = $("#" + this.div_tabla + " #" + this.item_pagesize).val();
        if (item == null || item == undefined) {
            return $("#pagesize").val();
        }
        return item;
    }


    this.SetGridColumns = function () {
        var me = this;
        this.Columns = [];
        var cols = "";
        $("#" + this.div_columnas + " :checkbox").each(function (index) {
            if ($(this).prop("checked")) {
                me.Columns.push(this.id);
                cols = cols + this.id + ",";
            }
        });

        if (this.Columns.length == 0) {
            toastr.warning("Debe seleccionar al menos una columna");
            ResetGridColumns();
        } else {
            localStorage.setItem(this.STORAGE_KEY_COLUMNS, cols);
            $("#" + this.modal_columnas + "").modal("hide");
            window[this.tablePageFunction]();
        }
    }

    this.ResetGridColumns = function ResetGridColumns() {
        var cols = this.InitialColumns;

        if (localStorage.getItem(this.STORAGE_KEY_COLUMNS) != null) {
            cols = localStorage.getItem(this.STORAGE_KEY_COLUMNS);
        }
        if (this.div_columnas != "") {
            this.Columns = cols.split(",");
            $("#" + this.div_columnas + " :checkbox").each(function (index) {
                if (cols.indexOf(this.id) >= 0) {
                    $(this).prop("checked", true);
                }
            });
        }
    }


    this.sortcolumn= function (column) {
        if (this.SortColumn == column) {
            if (this.SortDirection.toLowerCase() == "asc") {
                this.SortDirection = "Desc";
            } else {
                this.SortDirection = "Asc";
            }
        } else {
            this.SortColumn = column;
            this.SortDirection = "Asc";
        }

        window[this.tablePageFunction]();
    }

    this.ToggleSelection = function () {
        $('#' + this.div_tabla + ' .select-rowid').each(function (index, value) {
            if ($(this).prop('checked') == true) {
                $(this).prop('checked', false);
            } else {
                $(this).prop('checked', true);
            }
        });
    }

    this.GetSelectedIds= function GetSelectedIds() {
        var Selected = [];
        $('#' + this.div_tabla + ' .select-rowid').each(function (index, value) {
            if ($(this).prop('checked') == true) {
                if (this.id.split('-').length > 2) {
                    //El id es un GUID
                    var r = this.id.split('-')[0];
                    Selected.push(this.id.replace(r + "-",""));
                } else {
                    //El id es cualquier ostra cosa
                    Selected.push(this.id.split('-')[1]);
                }
                
            }
        });
        return Selected;
    }

    this.GetSelectedAttr = function (aname) {
        var Selected = [];
        $('#' + this.div_tabla + ' .select-rowid').each(function (index, value) {
            if ($(this).prop('checked') == true) {
                Selected.push($(this).attr(aname));
            }
        });
        return Selected;
    }

    this.ChangePageIndex = function () {
        window[this.tablePageFunction]();
    }


    this.ChangePageSize = function () {
        window[this.tablePageFunction]();
    }



}