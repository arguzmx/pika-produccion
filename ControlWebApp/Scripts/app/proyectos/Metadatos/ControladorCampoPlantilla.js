var clienteCampoPlantilla = new ClienteCRUD('frmCampoPlantilla', 'ZonaMetadatos', 'Campo', 'IdCampoPlantillaMetadatos', 'operacion', 'btnUpdateCampo');
var enumTipoLista = 7;
var valueFechaComparacion;
var searchBasic;
var searchAdvanced;
var resultValueTipoBusqueda;

clienteCampoPlantilla.delete = function (element) {
    if (this.Ejecutando == true) { return false; }

    if (this.IdEnEdicion() == 0) {
        this.AlertaSinSeleccion();
    } else {
        this.BotonActual = $(element).attr("id");
        swal({
            title: "¿Esta seguro?",
            text: "No será posible recuperar un elemento eliminado",
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Eliminar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: true
        },
            function (isConfirm) {
                if (isConfirm) {
                    clienteCampoPlantilla.doDelete();
                }
            }
        );
    }
}

clienteCampoPlantilla.IdEnEdicion = function () {
    var valor = $("#" + this.ZonaHTML + " #" + this.CampoIdObjeto).val();
    if (valor != undefined) {
        if (isNaN(valor)) {
            return 0;
        } else {
            return valor;
        }
    } else {
        return 0;
    }

}

clienteCampoPlantilla.RecargaContenidoEnlazado = function () {
    //loadIndicesDocumento();
    var IdPlantilla = $("#" + clienteCampoPlantilla.IDSubmitForma + " #IdPlantillaMetadatos").val();
    var data = { IdPlantilla: IdPlantilla }
    console.log(IdPlantilla);
    loadMetadatosListado(data, "divListaCamposPlantilla");
}

///inicializador de la aplicacion
$(document).ready(function () {
    configuraTipoUI();


    $("#FechaComparacion").datetimepicker({
        showTodayButton: true,
        showClose: true,
        showClear: true,
    });   
    $("#" + clienteCampoPlantilla.ZonaHTML).on("change", "#TipoDato", function (event) {
        event.preventDefault();
        configuraTipoUI();
        $("#FechaComparacion").datetimepicker({
            showTodayButton: true,
            showClose: true,
            showClear: true,
        });
        var IdTipoDato = $(this).val();
        var hdnIdTipoDato = $("#TipoDatoEdadEnum").val();
    });

    $("#" + clienteCampoPlantilla.ZonaHTML).on("click", "#btnAnteponerCampo", function (event) {
        event.preventDefault();
        if (plantillaSeleccionada())
            clienteCampoPlantilla.RuteadorBotones(this, CRUD.enums.Operacion.anteponer);
    });

    $("#" + clienteCampoPlantilla.ZonaHTML).on("click", "#btnPosponerCampo", function (event) {
        event.preventDefault();
        if (plantillaSeleccionada())
            clienteCampoPlantilla.RuteadorBotones(this, CRUD.enums.Operacion.posponer);
    });

    $("#" + clienteCampoPlantilla.ZonaHTML).on("click", "#btnUpdateCampo", function (event) {
        event.preventDefault();
        if (plantillaSeleccionada())
        {
            //$("#" + clienteCampoPlantilla.ZonaHTML + " #FechaComparacion").prop("disabled", false);
            //searchBasic = $("#searchBasic").prop('checked');
            //searchAdvanced = $("#searchAdvanced").prop('checked');
            //console.log("searchBasic:" + searchBasic + " searchAdvanced:" + searchAdvanced);
            //resultValueTipoBusqueda = operarionTipoBusqueda(searchBasic, searchAdvanced);
            //$("#" + clienteCampoPlantilla.IDSubmitForma + " #TipoBusqueda").val(resultValueTipoBusqueda);
            clienteCampoPlantilla.RuteadorBotones(this, CRUD.enums.Operacion.actualizacion);
        }            
    });

    $("#" + clienteCampoPlantilla.ZonaHTML).on("click", "#btnAddCampo", function (event) {
        event.preventDefault();
        if (plantillaSeleccionada())
        {
            //var long = $("#" + clienteCampoPlantilla.ZonaHTML + " #Longiitud").val();
            //console.log(long);
            //$("#" + clienteCampoPlantilla.ZonaHTML + " #FechaComparacion").prop("disabled", false);
            //searchBasic = $("#searchBasic").prop('checked');
            //searchAdvanced = $("#searchAdvanced").prop('checked'); 
            //console.log("searchBasic:" + searchBasic + " searchAdvanced:" + searchAdvanced);
            //resultValueTipoBusqueda = operarionTipoBusqueda(searchBasic, searchAdvanced);
            //$("#" + clienteCampoPlantilla.IDSubmitForma + " #TipoBusqueda").val(resultValueTipoBusqueda);
            clienteCampoPlantilla.RuteadorBotones(this, CRUD.enums.Operacion.adicion);
            //$("#FechaComparacion").datepicker();
        }         
    });

    $("#" + clienteCampoPlantilla.ZonaHTML).on("click", "#btnEditCampo", function (event) {
        event.preventDefault();
        if (plantillaSeleccionada())
        {            
            clienteCampoPlantilla.RuteadorBotones(this, CRUD.enums.Operacion.edicion);            
        }
        //$("#FechaComparacion").datepicker();
    });

    $("#" + clienteCampoPlantilla.ZonaHTML).on("click", "#btnDeleteCampo", function (event) {
        event.preventDefault();
        if (plantillaSeleccionada())
            clienteCampoPlantilla.RuteadorBotones(this, CRUD.enums.Operacion.eliminacion);
    });

    $("#" + clienteCampoPlantilla.ZonaHTML).on("change", "#TipoDato", function (event) {
        event.preventDefault();
        valorListadoMetadato($(this).val());
    });

    $("#" + clienteCampoPlantilla.ZonaHTML).on("click", "#chkHoy", function (event) {
        event.stopPropagation();
        chkHoyEstableceValor($(this).prop('checked'));
    });

    $("#FechaComparacion").datetimepicker();
});



function configuraTipoUI() {
    var IdTipo = $("#" + clienteCampoPlantilla.ZonaHTML + " #TipoDato").val();

    //ninguno=0, texto=1, entero=2, flotante=3, fecha=4, hora=5, fechahora=6, lista=7, booleano=8, edad=9, texto_limitado=10, folio=12

            
    $("#sectionForEdad").slideUp();
    $("#divLongitud").slideUp();
    $("#formatoFolio").slideUp();

    switch (parseInt(IdTipo)) {
        case 9:
            $("#sectionForEdad").slideDown();
            break;

        case 10:
            $("#divLongitud").slideDown();
            break;

        case 12:
            $("#formatoFolio").slideDown();
            break;

        default:
            
    }

}

function plantillaSeleccionada() {

    var IdPlantilla = clientePlantilla.IdEnEdicion();
    if (IdPlantilla > 0) {
        $("#" + clienteCampoPlantilla.ZonaHTML + " #IdPlantillaMetadatos").val(IdPlantilla);
        return true;
    }
    else
    {
        clientePlantilla.AlertaSinSeleccion();
        return false;
    }
        
}

function loadMetadatosListado(data,target)
{
    console.log("de donde vengo");
    var url = $("#linkMetadatos").prop('href');
    $.ajax({
        url: url + '/_ListaCamposPlantilla',
        dataType: 'html',
        data: data,
        success: function (data) {
            $("#" + target).html(data);
            bindTablaCampoPlantilla();
            recuperaCampoSeleccionado();
        }
    });
}

function valorListadoMetadato(tipoSeleccionado) {
    if (tipoSeleccionado == enumTipoLista) {
        $("#" + clienteCampoPlantilla.ZonaHTML + " #arealistavaloresmetadatos").show();
    }
    else {
        $("#" + clienteCampoPlantilla.ZonaHTML + " #arealistavaloresmetadatos").hide();
    }
}

$(document).ready(function () {
    bindTablaCampoPlantilla();    
});

bindTablaCampoPlantilla = function () {

    tablaTipoModelo = $('#tableCamposPlantilla').DataTable({        
        "paging": true,
        "searching": false,
        "pagingType": "numbers",
        "iDisplayLength": 10,
        "lengthMenu": [[5, 10, -1], [5, 10, "Todas"]],
        "language": {
            "url": "../Content/plugins/dataTables/i18n/spanish.json"
        },
        "order": [[2, "asc"]],
    });


    $('#tableCamposPlantilla tbody').on('click', 'tr', function () {

        if ($(this).hasClass('selected')) {
            $(this).removeClass('selected');
        }
        else {
            //tablaTipoModelo.
            $('#tableCamposPlantilla tr.selected').removeClass('selected');
            $(this).addClass('selected');
        }

        $("#" + clienteCampoPlantilla.IDSubmitForma + " #IdCampoPlantillaMetadatos").val($(this).attr("id"));        
        clienteCampoPlantilla.VisibilidadBotonUpdate(false);
    });
}

function recuperaCampoSeleccionado()
{
    var operacion = $("#" + clienteCampoPlantilla.ZonaHTML + " #operacion").val();
    var IdCampoPlantilla = clienteCampoPlantilla.IdEnEdicion();

    if (CRUD.enums.Operacion.anteponer == operacion ||
        CRUD.enums.Operacion.posponer == operacion)
    {
        console.log("valor: ");
        $("#" + clienteCampoPlantilla.ZonaHTML + " #tableCamposPlantilla #" + IdCampoPlantilla).addClass('selected');
    }
    
}

function operarionTipoBusqueda(basicSearch, advancedSearch)
{
    //1=>busquedaBasica 2=>busquedaAvanzada
    var valueTipoBusqueda = 0;
    if (searchBasic == true && searchAdvanced == true) {
        valueTipoBusqueda = 3;// ---> 1+2=3
    }
    else if (searchBasic == false && searchAdvanced == true) {
        valueTipoBusqueda = 2;// ---> 0+2=2
    }
    else if (searchBasic == true && searchAdvanced == false) {
        valueTipoBusqueda = 1; // --> 1+0=1
    }
    else {
        valueTipoBusqueda = 0;
    }
    return valueTipoBusqueda;
}

function chkHoyEstableceValor(isChecked)
{
    if(isChecked)
    {
        $("#" + clienteCampoPlantilla.ZonaHTML + " #FechaComparacion").val("01/01/01 12:00 PM");
        $("#" + clienteCampoPlantilla.ZonaHTML + " #FechaComparacion").prop("disabled", true);
    }

    else
    {
        $("#" + clienteCampoPlantilla.ZonaHTML + " #FechaComparacion").val("");
        $("#" + clienteCampoPlantilla.ZonaHTML + " #FechaComparacion").prop("disabled", false);
    }
}

function chkHoyEstablece()
{
    var fecha = $("#" + clienteCampoPlantilla.ZonaHTML + " #FechaComparacion").val();
    console.log(fecha.indexOf("1/1/2001"));

    if (fecha.indexOf("1/1/2001") == 0)
    {
        $("#" + clienteCampoPlantilla.ZonaHTML + " #FechaComparacion").prop("disabled", true);
        $("#" + clienteCampoPlantilla.ZonaHTML + " #chkHoy").prop("checked", true);
    }
    else
    {
        $("#" + clienteCampoPlantilla.ZonaHTML + " #FechaComparacion").prop("disabled", false);
    }
}

clienteCampoPlantilla.OnSuccess = function()
{
    //chkHoyEstablece();
}