var rawwidget = `
<div id="kpi-@id" class='panel panel-default kpi-panel'>
    <div class='panel-heading'>
        <span class="text-muted"><b><span id="title">@name</span></b></span>

        <a href="#" data-tool="panel-dismiss" data-toggle="tooltip" title="Cerrar Panel" class="pull-right" onclick="CloseKPI('@id')">
            <em class="fa fa-times"></em>
        </a>
       
       <a href="#" id="btn-config-@id" data-tool="panel-dismiss" data-toggle="tooltip" title="Configurar indicador" class="pull-right" onclick="ConfigKPI('@id')" style='display:none;'>
            <em class="fa fa-wrench"></em>
       </a>
       <a href="#" data-tool="panel-dismiss" id="btnexport" style="display:none;" data-toggle="tooltip" title="Exportar" data-spinner="standard" class="pull-right" onclick="ExportData('@id')">
            <em class="fa fa-file-text"></em>
        </a>
        <a href="#" data-tool="panel-dismiss" id="btntable" data-toggle="tooltip" title="Tabla" data-spinner="standard" class="pull-right" onclick="ShowKPITable('@id')">
            <em class="fa fa-table"></em>
        </a>
        <a href="#" data-tool="panel-dismiss" id="btnchart" style="display:none;"  data-toggle="tooltip" title="Gráfica" data-spinner="standard" class="pull-right" onclick="ShowKPIChart('@id')" style="display:none;">
            <em class="fa fa-bar-chart"></em>
        </a>
        <a href="#" data-tool="panel-refresh" id="btnrefresh" data-toggle="tooltip" title="Actualizar Panel" data-spinner="standard" class="pull-right" onclick="RefreshKPI('@id')">
            <em class="fa fa-refresh"></em>
        </a>

    </div>
    <div class='panel-wrapper'>
        <div class='panel-body'>
            <div id="body-content-@id" style="height:100px;">
                <span id="static-content-@id"></span>
                <canvas id="chart-@id" style="display:none;" width="10" height="10"></canvas>
                <div id="table-@id" style="display:none;overflow-y: auto;" width="10" height="10">
                </div>
                <div id="div-dyntable-@id" style="display:none;overflow-y: auto;" width="10" height="10">
                    <table class="table table-striped" id="dyntable-@id"></table>
                    <div id="dynpager-@id"></div>
                </div>
            </div>
        </div>
    </div>
</div>
`;


 