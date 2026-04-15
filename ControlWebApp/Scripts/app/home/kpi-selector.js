var testconfigurl = "";
var spinner = "<div class='panel panel-default' id='%ID%' > <div class='panel-heading'>&nbsp;</div> <div class='panel-body loader-demo'> <div class='ball-scale-ripple'> <div></div> </div> </div> </div> ";
var widgetdefaulth = 6;
var widgetdefaultw = 6;
var selectedkpi = "";
var grid;
var loading = false;
var userkpis = [];

$.jgrid.defaults.styleUI = 'Bootstrap';
$.jgrid.defaults.responsive = false;
$.jgrid.styleUI.Bootstrap.base.headerTable = "table table-bordered table-condensed";
$.jgrid.styleUI.Bootstrap.base.rowTable = "table table-bordered table-condensed";
$.jgrid.styleUI.Bootstrap.base.footerTable = "table table-bordered table-condensed";
$.jgrid.styleUI.Bootstrap.base.pagerTable = "table table-condensed";


$(document).ready(function () {
    var datepicker = $.fn.datepicker.noConflict();
    $.fn.bootstrapDP = datepicker;  


 

    $("#header").on('click', "#btnaddkpispace", function (event) {
        event.preventDefault();
        InsertRows(widgetdefaulth);
    });

    $('.grid-stack').gridstack({
        animate: true,
        item_class: 'grid-stack-item',
        handle: '.grid-stack-item-content',
        float: true,
        cell_height: 10,
    });


    grid = $('.grid-stack').data('gridstack');
    grid.enableMove(true, true)

    $('.grid-stack').on('change', function (event, items) {

        if (items) {
            for (var i = 0; i < items.length; i++) {
                var w = grid.cellWidth() * items[i].width;
                var h = grid.cellHeight() * items[i].height + grid.opts.verticalMargin * items[i].height - grid.opts.verticalMargin;

                var divid = "#body-content-" + items[i].id;

                var canvasid = "#chart-" + items[i].id;
                var tableid = "#table-" + items[i].id;
                $(canvasid).height(h - 100);
                $(canvasid).width(w - 50);


                $(tableid).height(h - 100);
                $(tableid).width(w - 50);


                $(divid).height(h - 100);
            }

            if (!loading) {
                if (items && items.length == 1) {
                    RefreshKPI(items[0].id);
                };
                saveGrid();
            }
        }


    });

    GetUserKPIs();

});


//Obtiene la dimensión del widget
function GetGridItemSize(id) {
    var w = 0;
    var h = 0;

    var serializedData = _.map($('.grid-stack > .grid-stack-item:visible'), function (el) {
        el = $(el);
        var node = el.data('_gridstack_node');
        if (node.id == id) {
            w = grid.cellWidth() * node.width;
            h = grid.cellHeight() * node.height + grid.opts.verticalMargin * node.height - grid.opts.verticalMargin;
        }
        return false;

    }, this);
    return { "w": w, "h": h };
}



function SetWidgetSize(id) {
    var serializedData = _.map($('.grid-stack > .grid-stack-item:visible'), function (el) {
        el = $(el);
        var node = el.data('_gridstack_node');
        if (node.id == id) {
            var w = grid.cellWidth() * node.width;
            var h = grid.cellHeight() * node.height + grid.opts.verticalMargin * node.height - grid.opts.verticalMargin;
            var divid = "#body-content-" + node.id;
            $(divid).height(h - 100);
        }
        return false;

    }, this);
}


function UpdateUserKPIs() {
    var url = baseurl + "/home/dashboard/GetUserKPIs";

    var data = {
        __RequestVerificationToken: token,
    };

    use_wait_modal = false;
    AjaxPost(url, data, null, function (data, textStatus, jqXHR) {
       
        userkpis = data;

    }, function (jqXHR, textStatus, errorThrown) {
    });
    return false;
}

//Botiene los KPI desde el endpoint y prepara el render
function GetUserKPIs() {
    var url = baseurl + "/home/dashboard/GetUserKPIs";

    var data = {
        __RequestVerificationToken: token,
    };

    use_wait_modal = false;
    AjaxPost(url, data, null, function (data, textStatus, jqXHR) {
        if (data.length > 0) {
            $(".mainheader").slideUp();
        }

        userkpis = data;
        loading = true;
        $.each(data, function (i, kpi) {
            var id = kpi.Indicator.Id + "-" + kpi.Id;
            AddWidgetToGrid($('<div><div class="grid-stack-item-content" id="' + id + '">' + spinner.replace("%ID%", id) + '<div/><div/>'), kpi.X, kpi.Y, kpi.Width, kpi.Height, id, false);

        });
        loading = false;

        FillContent(data, false);
    }, function (jqXHR, textStatus, errorThrown) {
        toastr.error("Error al obtener indicadores " + errorThrown);
    });
    return false;
}


function FillContent(data, refresh) {
    
    $.each(data, function (i, kpi) {
        ShowKPIRaw(kpi.Indicator.Id, kpi.Id, "", refresh);
    });
}


function ShowKPIRaw(KPIId, KPIinstance, ConfigData, refresh) {

    var id = KPIId + "-" + KPIinstance;
    var template = rawwidget;
    var kpi = GetKPIDefById(KPIinstance);

    template = template.replace(/@id/g, id);
    template = template.replace("@name", kpi.Title);

    $(".grid-stack-item #" + id).html(template);
 
    $("#static-content-kpi-" + id).hide();

    if (kpi.Indicator.RequireUIConfig == true) {

        $("#btn-config-" + id).show();
    }

 
    switch (kpi.Indicator.ChartType.Id) {
        case "pivot":
            $("#div-dyntable-" + id).show();
            SetWidgetSize(id);
            GetAjaxTablePivotData(KPIinstance, KPIId, null, refresh);
            break;


        case "table":
            $("#div-dyntable-" + id).show();
            SetWidgetSize(id);
            GetAjaxTableData(KPIinstance, KPIId, null, refresh);
            
            break;

        default:
            SetWidgetSize(id);
            GetAjaxData(KPIinstance, KPIId, ConfigData, refresh);
            
            break;
    }
  
  
    
}


function GetAjaxTablePivotData(id, tipo, data, refresh) {

    var itemid = tipo + "-" + id;
    var DefUrl = baseurl + "home/dashboard/TableDef";
    var TableUrl = baseurl + "home/dashboard/Pivot";

    data = {
        id: id
    }

    $.ajax({
        method: "GET",
        url: DefUrl,
        data: data
    })
        .done(function (data, textStatus, jqXHR) {
            CreatePivotTable(id, itemid, data, TableUrl, "dyntable-" + itemid, "dynpager-" + itemid);
        })
        .fail(function (jqXHR, textStatus, errorThrown) {

        })
        .always(function (data, textStatus, errorThrown) {

        });
}



function CreatePivotTable(Id, ItemId, tabledef, url, gridid, pagerid) {
    
    kpi = GetKPIDefById(Id);
    console.log(kpi);

    var size = GetGridItemSize(ItemId);

    try {
        $('#' + gridid).jqGrid("clearGridData");
        $('#' + gridid).jqGrid('GridDestroy');
    }
    catch (error) {
    }

    var groupingView = {};
    var groupField = [];
    var groupColumnShow = [];
    var groupText = [];
    var groupOrder = [];
    var groupSummaryDef = [];
    var groupSummaryPosDef = [];


    var len = kpi.Indicator.TableColuns.length;
    for (i = 0; i < len; i++) {
        //console.log(kpi.Indicator.TableColuns[i]);

        $.each(kpi.Indicator.TableColuns, function (k, col) {
            if (col.IsXDimension && (col.DimensionIndex == (i + 1))) {
                groupField.push(col.ColumnName);
                groupColumnShow.push(true);
                groupText.push("<b>{0}</b>");
                groupOrder.push("asc");
                groupSummaryDef.push(false);
                groupSummaryPosDef.push("header");
            }
        });
    }



    groupingView = {
        groupField: groupField,
        groupColumnShow: groupColumnShow,
        groupText: groupText,
        groupOrder: groupOrder,
        groupSummary: groupSummaryDef,
        groupSummaryPos: groupSummaryPosDef,
        groupCollapse: false,
        hideFirstGroupCol: true,
        showSummaryOnHide: true,
        groupCollapse: true
    }

 

    var ColModel = [];
    $.each(tabledef.Columns, function (i, col) {

     
        var column = {
            name: col.Label, align: col.Align,
            resizable: col.Resizable, sortable: col.Sortable,
            hidden: col.Hidden, fixed: col.Fixed, Width: col.Width, search: col.Search,
            sorttype: col.SortType,

        };

        if (col.IsDate) {
            column.formatter = 'date';
            column.formatoptions = {
                newformat: col.Format
            };

            column.searchoptions = {
                dataInit: function (el) {
                    $(el).bootstrapDP({
                        language: "es",
                        format: "dd/mm/yyyy",
                        orientation: "bottom left",
                        autoclose: true
                    });
                }
            }
        } else {

            if (col.Format) {
                switch (col.Format) {
                    case "integer":
                        column.formatter = col.Format;
                        column.formatoptions = { defaultValue: '-', thousandsSeparator: ',' };
                        break;

                    default:
                        column.formatter = col.Format;
                        break;
                }
                
            }

        }

        $.each(kpi.Indicator.TableColuns, function (i, coli) {
            if (col.Label == coli.ColumnName) {
                if (coli.IsAggregate) {
                    column.summaryTpl = "<b>{0}</b>",
                    column.summaryType = coli.AggregateOp;
                }

                if (coli.IsXDimension) {
                    column.sorttype = coli.SortType;
                }

            }
        });

        ColModel.push(column);
    });


    var tableOptions = {
        url: url,
        datatype: "json",
        mtype: "GET",
        colModel: ColModel,
        pager: "#" + pagerid,
        rowNum: 10000,
        rowList: [],
        sortname: tabledef.DefaultSortColumn,
        sortorder: tabledef.DefaultSortOrder,
        viewrecords: false,
        gridview: true,
        autoencode: true,
        caption: "",
        height: size.h - 225,
        width: size.w - 75,
        grouping: true,
        groupingView: groupingView,
        postData: {
            id: Id
        },
        beforeProcessing: function (data, status, xhr) {
            $.each(data.rows, function (index, row) {
                for (const key in row) {
                    let value = row[key];
                    if (String(value).indexOf("/Date") >= 0) {
                        row[key] = new Date(new Date(parseInt(String(row[key]).substr(6))));
                    }
                }
            });
        }
    }

    console.log(tableOptions);

    $("#" + gridid).jqGrid(tableOptions);
    //$('#' + gridid).jqGrid('filterToolbar');
    $('#' + gridid).navGrid("#" + pagerid, {
        search: true, // show search button on the toolbar
        add: false,
        edit: false,
        del: false,
        refresh: true
    },
        {}, // edit options
        {}, // add options
        {}, // delete options
        { multipleSearch: true } // search options - define multiple search
    );
   
    $("#kpi-" + ItemId + " #btnexport").show();
    $("#kpi-" + ItemId + " #btnrefresh").hide();
    $("#kpi-" + ItemId + " #btntable").hide();
    $("#kpi-" + ItemId + " #btn-config-" + ItemId).hide();

}



function GetAjaxTableData(id, tipo, data, refresh) {

    var itemid = tipo + "-" + id;
    var DefUrl = baseurl + "home/dashboard/TableDef";
    var TableUrl = baseurl + "home/dashboard/Table";

    data = {
        id: id
    }

    $.ajax({
        method: "GET",
        url: DefUrl,
        data: data
    })
        .done(function (data, textStatus, jqXHR) {
            CreateTable(id, itemid , data, TableUrl, "dyntable-" + itemid, "dynpager-" + itemid);
        })
        .fail(function (jqXHR, textStatus, errorThrown) {

        })
        .always(function (data, textStatus, errorThrown) {

        });
}

 
function CreateTable(Id, ItemId, tabledef, url, gridid, pagerid) {


 
    var size = GetGridItemSize(ItemId);

    try {
        $('#' + gridid).jqGrid("clearGridData");
        $('#' + gridid).jqGrid('GridDestroy');
    }
    catch (error) {
    }

    var ColModel = [];
    $.each(tabledef.Columns, function (i, col) {

        var column = {
            name: col.Label, align: col.Align,
            resizable: col.Resizable, sortable: col.Sortable,
            hidden: col.Hidden, fixed: col.Fixed, Width: col.Width, search: col.Search,
            sorttype: col.SortType
        };

        if (col.IsDate) {
            column.formatter = 'date';
            column.formatoptions = {
                newformat: col.Format
            };

            column.searchoptions= {
                dataInit: function(el) {


                    $(el).bootstrapDP({
                        language: "es",
                        format: "dd/mm/yyyy",
                        orientation: "bottom left",
                        autoclose: true
                    });
                }
            }
        
            
        }

       

        ColModel.push(column);
    });

    var tableOptions = {
        url: url,
        datatype: "json",
        mtype: "GET",
        colModel: ColModel,
        pager: "#" + pagerid,
        rowNum: 10,
        rowList: [10, 20, 30],
        sortname: tabledef.DefaultSortColumn,
        sortorder: tabledef.DefaultSortOrder,
        viewrecords: true,
        gridview: true,
        autoencode: true,
        caption: "",
        height: size.h - 225,
        width: size.w - 75,
        postData: {
            id: Id
        },
        beforeProcessing: function (data, status, xhr) {
            $.each(data.rows, function (index, row) {
                for (const key in row) {
                    let value = row[key];
                    if (String(value).indexOf("/Date") >= 0) {
                        row[key] = new Date(new Date(parseInt(String(row[key]).substr(6))));
                    }
                }
            });
        }
    }
    

    $("#" + gridid).jqGrid(tableOptions);
    //$('#' + gridid).jqGrid('filterToolbar');
    $('#' + gridid).navGrid("#" + pagerid, {
        search: true, // show search button on the toolbar
        add: false,
        edit: false,
        del: false,
        refresh: true
    },
        {}, // edit options
        {}, // add options
        {}, // delete options
        { multipleSearch: true } // search options - define multiple search
    );

    $("#kpi-" + ItemId + " #btnexport").show();
    $("#kpi-" + ItemId + " #btnrefresh").hide();
    $("#kpi-" + ItemId + " #btntable").hide();
    $("#kpi-" + ItemId + " #btn-config-" + ItemId).hide();

}



function GetAjaxData(id, tipo, data, refresh) {

    var itemid = tipo + "-" + id;

    var url = baseurl + GetKpiAjaxDataUrl(tipo);

    var data = {
        __RequestVerificationToken: token,
        data: data,
        Id: id,
        refresh: refresh
    };

    AjaxPost(url, data, null, function (data, textStatus, jqXHR) {

        var ctype = GetKpiChartType(tipo);

        var StaticId = "#static-content-" + itemid;
        var ChartId = "#chart-" + itemid;
        var TableId = "#table-" + itemid;
        var LegendDiv = "legend-" + itemid;
        var tamano = GetGridItemSize(tipo + "-" + id);
      
        switch (ctype) {
            case "doughnut":
            case "pie":
                $(TableId).CreateChartTable(data.Table);
                $(ChartId).CreateDoughnutChart(data, tamano.w, tamano.h);
                break;

            case "knobs":
                $(TableId).CreateChartTable(data.Table);
                $(StaticId).CreateKnobs(data, tamano.w, tamano.h);
                break;

            case "labels":
                $(TableId).CreateChartTable(data.Table);
                $(StaticId).CreateLabels(data, tamano.w, tamano.h);
                break;

            case "bars-stacked":
                $(TableId).CreateChartTable(data.Table);
                $(ChartId).CreateChartStackedBars(data, tamano.w, tamano.h);
                break;

            case "bars-categories":
                break;

            case "lines":
                $(TableId).CreateChartTable(data.Table);
                $(ChartId).CreateLineChart(data, tamano.w, tamano.h);
                break;

            case "pie":
                break;
        }




    }, function (jqXHR, textStatus, errorThrown) {
        toastr.error("Error al obtener indicadores " + errorThrown);
    });
    return false;


}

function ExportData(code) {

   
    var tipo = code.split('-')[0];
    var id = code.split('-')[1];
    var url = "";
    var kpi = GetKPIDefById(id);

    switch (kpi.Indicator.ChartType.Id) {

      
        case "pivot":
        case "table":
            var post = $('#dyntable-' + code).jqGrid("getGridParam", "postData");

            url = baseurl + "home/dashboard/TableExport?Id=" + id;
            url = url + "&nd=" + post.nd;
            url = url + "&page=" + post.page;
            url = url + "&rows=" + post.rows;
            url = url + "&searchField=" + post.searchField;
            url = url + "&searchOper=" + post.searchOper;
            url = url + "&searchString=" + post.searchString;
            url = url + "&sidx=" + encodeURI(post.sidx);
            url = url + "&sord=" + post.sord;
            url = url + "&_search=" + post._search;
            url = url + "&filters=" + encodeURI(post.filters);
            break;


        default:
            url = baseurl + GetKpiAjaxDataUrl(tipo) + "?id=" + id;
            break;

    }

    if (url != "") {
       $("#iframeexport").attr("src", url);
    }
   

}

function AddWidgetFromSelector(id, name) {

    $("li.dropdown.kpimenu a").parent().toggleClass('open');
    var item = GetKPIDefById(id);

    $("#modaladdkpi #title").val(name);
    $("#modaladdkpi #id").val(id);
    $("#modaladdkpi").modal("show");


}

function AddKPI() {
    var url = baseurl + "home/dashboard/AddKPIWidget";
    var title = $("#modaladdkpi #title").val();
    var id = $("#modaladdkpi #id").val();
    var pos = $('input[name=pos]:checked', '#formaddkpi').val()

    var data = {
        __RequestVerificationToken: token,
        Id: id,
        Title: title,
        Pos: pos
    };

    AjaxPost(url, data, null, function (data, textStatus, jqXHR) {

        $("#modaladdkpi #title").val("");
        $("#modaladdkpi #id").val("");
        $("#modaladdkpi").modal("hide");


        var added = [];
        added.push(data);
        userkpis.push(data);

        loading = true;

        if (pos == "0") {
            InsertRows(widgetdefaulth);
            AddWidgetToGrid($('<div><div class="grid-stack-item-content" id="' + data.Indicator.Id + "-" + data.Id + '">' + spinner.replace("%ID%", data.Indicator.Id + "-" + data.Id) + '<div/><div/>'), 0, 0, widgetdefaultw, widgetdefaulth, data.Indicator.Id + "-" + data.Id, false);
        } else {
            var posy = GetLastRowIndex() + 1;
            AddWidgetToGrid($('<div><div class="grid-stack-item-content" id="' + data.Indicator.Id + "-" + data.Id + '">' + spinner.replace("%ID%", data.Indicator.Id + "-" + data.Id) + '<div/><div/>'), 0, posy, widgetdefaultw, widgetdefaulth, data.Indicator.Id + "-" + data.Id, false);
        }

        loading = false;

        UpdateUserKPIs();

        FillContent(added, true);


    }, function (jqXHR, textStatus, errorThrown) {
        toastr.error("Error al crar indicador" + errorThrown);
    });
    return false;

}



function ConfigKPI(code) {

    var tipo = code.split('-')[0];
    var id = code.split('-')[1];
    if (GetKpiRequireConfig(id)) {

        var url = baseurl + GetKpiConfigUrl(tipo);
        var data = {
            __RequestVerificationToken: token,
            Id: id
        };

        selectedkpi = "";
        use_wait_modal = false;
        AjaxPost(url, data, null, function (data, textStatus, jqXHR) {

            selectedkpi = code;

            $("#modalkpiparams #placeholderkpiparams").html(data);
            $("#modalkpiparams").modal("show");

        }, function (jqXHR, textStatus, errorThrown) {
            toastr.error("Error al obtener indicadores " + errorThrown);
        });
        return false;

    }
}


function ApplyConfig() {

    var code = selectedkpi;
    var tipo = code.split('-')[0];
    var id = code.split('-')[1];

    if (GetKpiRequireAjaxData(id)) {
        var formdata = $("#modalkpiparams #formmodalkpiparams").serialize();

        var kpi = GetKPIDefById(id);
        if (kpi != null) {
            ShowKPIRaw(kpi.Indicator.Id, kpi.Id, formdata, true);
        }

    }

    $("#modalkpiparams #placeholderkpiparams").html("<span>nbsp;</span>");
    $("#modalkpiparams").modal("hide");

}

function AddWidgetToGrid(data, x, y, w, h, id, auto) {

    grid.addWidget(data, x, y, w, h, auto, null, null, null, null, id);
}



function CloseKPI(selectedkpi) {

    var code = selectedkpi;
    var tipo = code.split('-')[0];
    var id = code.split('-')[1];

    var url = baseurl + "/home/dashboard/RemoveUserKPI";

    var data = {
        __RequestVerificationToken: token,
        Id: id
    };



    use_wait_modal = false;
    AjaxPost(url, data, null, function (data, textStatus, jqXHR) {

        var widget = null;
        var items = _.map($('.grid-stack > .grid-stack-item:visible'), function (el) {
            el = $(el);
            var node = el.data('_gridstack_node');
            if (node.id == selectedkpi) {
                widget = el;
            }
            return 0;
        }, this);

        if (widget != null) {
            grid.removeWidget(widget);
        }


    }, function (jqXHR, textStatus, errorThrown) {
        toastr.error("Error eliminar indicador " + errorThrown);
    });

}

function RefreshKPI(selectedkpi) {
    var code = selectedkpi;
    var tipo = code.split('-')[0];
    var id = code.split('-')[1];
    var kpi = GetKPIDefById(id);
    tempScrollTop = $(window).scrollTop();

    if (kpi != null) {
        ShowKPIRaw(kpi.Indicator.Id, kpi.Id, "", true);
    }


}


function GetKpiDisplayUrl(id) {
    var id = "kpiselector-" + id;

    return $("#" + id).attr("data-content");

}

function GetKpiChartType(id) {
    var id = "kpiselector-" + id;

    return $("#" + id).attr("data-charttype");

}


function GetKPIDefById(id) {
    var item = null;
    $.each(userkpis, function (i, kpi) {

        if (kpi.Id == id) {
            item = kpi;
            return false;
        }
    });

    return item;
}

function GetKpiAjaxDataUrl(id) {
    var id = "kpiselector-" + id;

    return $("#" + id).attr("data-ajaxurl");

}

function GetKpiConfigUrl(id) {
    var id = "kpiselector-" + id;
    return $("#" + id).attr("data-configurl");
}

function GetKpiRequireConfig(id) {
    if (GetKpiConfigUrl(id) != "") {
        return true;
    } else {
        return false;
    }
}

function GetKpiRequireAjaxData(id) {
    if (GetKpiAjaxDataUrl(id) != "") {
        return true;
    } else {
        return false;
    }
}

function InsertRows(rows) {
    var minimo = 100000;
    var a = _.map($('.grid-stack > .grid-stack-item:visible'), function (el) {
        el = $(el);
        var node = el.data('_gridstack_node');
        if (node.y < minimo) {
            minimo = node.y;
        }
    }, this);

    var b = _.map($('.grid-stack > .grid-stack-item:visible'), function (el) {
        el = $(el);
        var node = el.data('_gridstack_node');
        if (node.y == minimo) {
            grid.move(el, node.x, node.y + rows);
        }
    }, this);
}


function GetLastRowIndex(rows) {
    var index = 0;

    var nodes = _.map($('.grid-stack > .grid-stack-item:visible'), function (el) {
        el = $(el);
        var node = el.data('_gridstack_node');
        if ((node.y + node.height) > index) {
            index = node.y + node.height;
        }
        return false;
    }, this);

    return index;
}

function saveGrid() {

    try {
        var serializedData = _.map($('.grid-stack > .grid-stack-item:visible'), function (el) {
            el = $(el);
            var node = el.data('_gridstack_node');
            return {
                x: node.x,
                y: node.y,
                width: node.width,
                height: node.height,
                id: node.id
            };
        }, this);


        var url = baseurl + "/home/dashboard/UpdatePanelLocation";

        var data = {
            __RequestVerificationToken: token,
            locations: serializedData
        };


        use_wait_modal = false;
        AjaxPost(url, data, null, function (data, textStatus, jqXHR) {
        }, function (qXHR, textStatus, errorThrown) {

        })

    } catch (e) {

    }


    return false;
}

function ShowKPITable(uid) {

    tempScrollTop = $(window).scrollTop();

    var size = GetGridItemSize(uid);
    var tableid = "#table-" + uid;

    $(tableid).height(size.h - 100);
    $(tableid).width(size.w - 50);


    $("#" + uid + " #btnchart").slideDown();
    $("#" + uid + " #btnexport").slideDown();

    $("#chart-" + uid).slideUp();
    $("#static-content-" + uid).slideUp();

    $("#" + uid + " #btntable").slideUp();
    
    $("#table-" + uid).slideDown();

    ResetVertPos();
}


function ShowKPIChart(uid) {
    tempScrollTop = $(window).scrollTop();
    
    $("#" + uid + " #btntable").slideDown();
    $("#table-" + uid).slideUp();


    $("#" + uid + " #btnchart").slideUp();
    $("#" + uid + " #btnexport").slideUp();

    $("#chart-" + uid).slideDown();
    $("#static-content-" + uid).slideDown();
    ResetVertPos();
}



