var TablaHistorialCaja = new PluginTabla();
TablaHistorialCaja.SortColumn = "FechaInicio";
TablaHistorialCaja.SortDirection = "DESC";
TablaHistorialCaja.InitialColumns = "FechaInicio,FechaFinalizacion,Etapa,Empleado";
TablaHistorialCaja.item_pageindex = "paginas";
TablaHistorialCaja.item_pagesize = "tamanopagina";
TablaHistorialCaja.modal_columnas = "modalcolumnasHistorial";
TablaHistorialCaja.div_columnas = 'columnpicker';
TablaHistorialCaja.STORAGE_KEY_COLUMNS = 'historialcolumns';
TablaHistorialCaja.tablePageFunction = "GetTablePageHistorialCaja";
TablaHistorialCaja.div_tabla = "listaHistorialCaja";

var NotificarConteo = true;
var IdCajaActual = 0;

function MostrarDetalleCaja(IdCaja) {
    IdCajaActual = IdCaja;
    var url = baseurl + "/_DetalleCaja";
    var data = {
        __RequestVerificationToken: token,
        id: IdCaja
    };

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus === "success") {
                $("#divDetalleCaja").html(data);
                ReadyExpedientes(IdCajaActual);
                TablaHistorialCaja.ResetGridColumns();
                GetTablePageHistorialCaja();
            } else {
                toastr.error("Error: " + errorThrown);
            }
        }
    );

}


//Control de la tabla HistorialCaja
{
    function GetTablePageHistorialCaja() {
        var url = baseurl + "/GetPageResultsHistorialCaja";
        var data = {
            __RequestVerificationToken: token,
            IdCaja: IdCajaActual,
            page: TablaHistorialCaja.GetPageIndex(),
            pagesize: TablaHistorialCaja.GetPageSize(),
            SortColumn: TablaHistorialCaja.GetSortColumn(),
            SortDirection: TablaHistorialCaja.GetSortDirection(),
            Columnas: TablaHistorialCaja.GetColumns(),
        };

        AjaxPost(url, data,
            function (data, textStatus, errorThrown) {
                if (textStatus == "success") {
                    $("#" + TablaHistorialCaja.div_tabla + "").html(data);

                    if (NotificarConteo) {
                        toastr.success("Nuevos registros de historial encontrados");
                        NotificarConteo = false;
                    }

                } else {
                    toastr.error("Error:" + errorThrown);
                }
            }
        );
    }
}