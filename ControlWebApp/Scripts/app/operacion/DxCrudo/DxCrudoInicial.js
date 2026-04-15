var DxCrudo = {
    baseUrl: window.location.protocol + "//" + window.location.host + "/" + window.location.pathname.split('/')[1] + "/Operacion/DxCrudo",
    grid: null,
    tabla: "TablaCaja",
    pager: "pagerTablaCaja",
    page:0,
    pageSize: 20,
    tipoConsulta: 0,
    idSeleccionado: 0,
    onSelectRowCallback: function (id, parent) {
        //Esta rutina es llamada al dar click sobre un registro del grid
        //parent.inhabilitarActualizacion();
        parent.idSeleccionado = id;
        //Llama al evento de cambio de usuario
        //parent.eventoUsuarioSeleccionado(JQGridController.obtieneRegistro(parent.tablaPrincipal, parent.idSeleccionado));
    },

    ondblClickRowCallback: function (id, parent) {
        //Esta rutina es llamada al dar doble click sobre un registro del grid
        //parent.inhabilitarActualizacion();
        parent.idSeleccionado = id;
        //OBtiene los datos para edición
        //parent.obtieneUsuarioPorID();
        //Llama l evento de cambio de usuario
        //parent.eventoUsuarioSeleccionado(JQGridController.obtieneRegistro(parent.tablaPrincipal, parent.idSeleccionado));
    },

    beforeProcessingCallback: function (data, parent) {

    },

    gridCompleteCallBack: function (parent) {

    },
    definicionGridPostData: function () {

     
        var IdProyecto = $("#hidproyecto").val();
        var IdMeta = $("#IdEntrega option:selected").val();
        var Estado = $("#Estado option:selected").val();
        var IdLote = $("#IdLote option:selected").val();

        var data = {
            __RequestVerificationToken: getAFToken(),
            IdProyecto: IdProyecto,
            IdMeta: IdMeta,
            IdLote: IdLote,
            Estado:Estado
        }


        return data;
    },
    bindGrid: function () {
     
        if (this.grid == null) {
           

            $("#" + this.tabla).jqGrid('GridUnload');

            this.grid = JQGridController.creaGridJSON("gridDxCajas", this.tabla, this.pager,
                    ["IdCaja", "IdLote", "Caja", "Localizada", "Ruta", "Imagenes", "Expedientes"],
                    [
                        { name: "IdCaja", width: 15, align: "left", hidden: true },
                        { name: "IdLote", width: 30, align: "left", hidden: true },
                        { name: "Caja", width: 40, align: "left", formatter: 'text' },
                        { name: "Localizada", width: 40, align: "left", formatter: 'text' },
                        { name: "Ruta", width: 40, align: "left", formatter: 'text' },
                        { name: "Imagenes", width: 40, align: "left", formatter: 'text' },
                        { name: "Expedientes", width: 40, align: "left", formatter: 'text' },
                    ]
                    , "Caja", "asc", this.baseUrl + "/Consulta", "es",
                    this.onSelectRowCallback, this.ondblClickRowCallback,
                    this.beforeProcessingCallback, this.gridCompleteCallBack, this,
                    this.definicionGridPostData(), this.pageSize
                );

        }

    }

}

function getAFToken() {
    return $('input[name="__RequestVerificationToken"]').val();
}
//--------

console.log("aaaaaaaaaaaaaa");
DxCrudo.bindGrid();
console.log("------------");
