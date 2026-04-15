
var NotificarConteo = false;

var TablaHorario = new PluginTabla();
TablaHorario.SortColumn = "Nombre";
TablaHorario.SortDirection = "Asc";
TablaHorario.InitialColumns = "Nombre,Detalle";
TablaHorario.item_pageindex = "paginas";
TablaHorario.item_pagesize = "tamanopagina";
TablaHorario.modal_columnas = "modalcolumnashorarios";
TablaHorario.div_columnas = 'columnpickerhorarios';
TablaHorario.STORAGE_KEY_COLUMNS = 'horarioscolumns';
TablaHorario.tablePageFunction = "GetTablePage";
TablaHorario.div_tabla = "listado";

$(document).ready(function () {
    Eventos();
    TablaHorario.ResetGridColumns();
    GetTablePage();
});


function Eventos() {

}

function GetTablePage() {
    var url = baseurl + "/GetPageResults";
    var data = {
        __RequestVerificationToken: token,
        page: TablaHorario.GetPageIndex(),
        pagesize: TablaHorario.GetPageSize(),
        SortColumn: TablaHorario.GetSortColumn(),
        SortDirection: TablaHorario.GetSortDirection(),
        Columnas: TablaHorario.GetColumns(),
        Params: GetSearchParams()
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {
                $("#" + TablaHorario.div_tabla + "").html(data);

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

function GetSearchParams() {
    return {};
}



//CRUD de horarios
{

    function Get1stSelected(alert) {
        var items = TablaHorario.GetSelectedIds();

        console.log(items);

        if (items == undefined || items == null || items.length == 0) {
            if (alert) {
                toastr.warning("Debe seleccionar un horario");
            }
            return 0;
        }

        return items[0];
    }

    function GetSelected(alert) {
        var items = TablaHorario.GetSelectedIds();

        console.log(items);

        if (items == undefined || items == null || items.length == 0) {
            if (alert) {
                toastr.warning("Debe seleccionar un horario");
            }
            return [];
        }

        return items;
    }

    function DeleteHorario() {
        var items = GetSelected(true);

        if (items.length==0) {
            return false;
        }

        ConfirmarEliminar(items, "¿Desea eliminar los horarios seleccionados?", "La eliminación será permanente", DoDeleteHorario);

    }

    function DoDeleteHorario(items) {
        console.log(items);

        var url = baseurl + "/DeleteHorario";
        var data = {
            __RequestVerificationToken: token,
            Ids: items
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {

                if (textStatus == "success") {
                    if (data == true) {
                        toastr.success("Los horarios han sido eliminados");
                    } else {
                        toastr.warning("Algunos horarios no pudieron ser eliminados");
                    }
                    
                    GetTablePage();

                } else {
                    toastr.error("Error al obtener el horario " + errorThrown);
                }
            });


        return false;

    }

    function EditHorario() {
        var id = Get1stSelected(true);
        if (id == 0) {
            return;
        }

        var url = baseurl + "/GetHorarioById";
        var data = {
            __RequestVerificationToken: token,
            Id: id
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
            
                if (textStatus == "success") {

                    $('#frmhorario').trigger("reset");
                    FillHorarioUIFromModel(data);
                    $('#BtnAddHorario').off('click');
                    $('#BtnAddHorario').text("Actualizar");
                    $('#BtnAddHorario').on('click', DoUpdateHorario);

                    $("#lblhorariostitle").text("Adicionar horario");
                    $("#modaleditorhorario").modal("show");

                } else {
                    toastr.error("Error al obtener el horario " + errorThrown);
                }
            });
      

        return false;
    }

    function FillHorarioUIFromModel(data) {
        $("#frmhorario #IdHorarioLaboral").val(data.IdHorarioLaboral);
        $("#frmhorario #Nombre").val(data.Nombre);

        $.each(data.DiaHorarioLaboral, function (i, dia) {

            console.log(dia);
            var target = 0;

            if (parseInt(dia.Dia) == 0) {
                target = 6;
            } else {
                target = parseInt(dia.Dia) - 1; 
            }

            console.log(ToDate(dia.HoraInicio));
            $('#frmhorario #dtpi' + target).data("DateTimePicker").date(ToDate(dia.HoraInicio));
            $('#frmhorario #dtpf' + target).data("DateTimePicker").date(ToDate(dia.HoraFinal));

        });

    }

    function ToDate(strdate) {
        var milli = strdate.replace(/\/Date\((-?\d+)\)\//, '$1');
        var d = new Date(parseInt(milli));
        return d;
    }

    function DoUpdateHorario() {
 
        var url = baseurl + "/UpdateHorario";


        postdata = $("#frmhorario").serialize();

        AjaxPost(url, postdata,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("El horario ha sido actualizado");
                    $('#BtnAddHorario').off('click');
                    $('#BtnAddHorario').text("Crear");
                    $("#modaleditorhorario").modal("hide");
                    GetTablePage();
                } else {
                    toastr.error("Error al crear horario " + errorThrown);
                }
            }
        );
    }


    function Addhorario() {
        $('#frmhorario').trigger("reset");

        $('#BtnAddHorario').off('click');
        $('#BtnAddHorario').text("Crear");
        $('#BtnAddHorario').on('click', DoAddhorario);

        $("#lblhorariostitle").text("Adicionar horario");
        $("#modaleditorhorario").modal("show");

        return false;
    }



    function DoAddhorario() {

        var url = baseurl + "/AddHorario";
        

        postdata = $("#frmhorario").serialize();

        AjaxPost(url, postdata,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    toastr.success("El horario ha sido creado");
                    $('#BtnAddHorario').off('click');
                    $('#BtnAddHorario').text("Crear");
                    $("#modaleditorhorario").modal("hide");
                    GetTablePage();
                } else {
                    toastr.error("Error al crear horario " + errorThrown);
                }
            }
        );
    }


    function CopiarHorario() {
        var fi = $("#fi0").val();
        var ff = $("#ff0").val();

        for (i = 1; i < 7; i++) {
            $("#fi" + i).val(fi);
            $("#ff" + i).val(fi);
        }
        return false;
    }


}