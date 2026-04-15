var baseurl = $("#baseurl").attr("href");
var token = "";
var waiting = false;
var use_wait_modal = true;
var diagramUrl = "";

$(document).ready(function () {
    $(".bpmn-icon-participant").hide();
    $(".bpmn-icon-group").hide();
    $(".bpmn-icon-data-store").hide();
    $(".bpmn-icon-subprocess-expanded").hide();
    $(".bpmn-icon-intermediate-event-none").hide();
    $(".bpmn-icon-gateway-none").hide();

    diagramUrl = baseurl + "/GetXMLdiagram?Id=" + $("#id").val();

    // load external diagram file via AJAX and open it
    $.get(diagramUrl, openDiagram, 'text');

});


// modeler instance
var bpmnModeler = new BpmnJS({
    container: '#canvas',
    keyboard: {
        bindTo: window
    }
});




var eventBus = bpmnModeler.get('eventBus');
var ElementRegistry = bpmnModeler.get('elementRegistry');
var ContextPad = bpmnModeler.get('contextPad');
var CommandStack = bpmnModeler.get('commandStack');
var Selection = bpmnModeler.get('selection');


var events = [
    'element.dblclick',
    'element.click',
    'element.changed',
    'shape.removed'
];

events.forEach(function (event) {

    eventBus.on(event, function (e) {


        switch (event) {
            case "element.dblclick":
                break;

            case "element.click":
                break;


            case "element.changed":
            case "shape.removed":
                parent.SetModifiedStatus(true);
                break;
        }

  
    });
});


function GetSelectedItem() {
    if (Selection.get().length > 0) {
        return Selection.get()[0];
    }
    return null;
}


function openDiagram(bpmnXML) {

    // import diagram
    bpmnModeler.importXML(bpmnXML, function (err) {

        if (err) {
            return console.error('could not import BPMN 2.0 diagram', err);
        }

        // access modeler components
        var canvas = bpmnModeler.get('canvas');

        // zoom to fit full viewport
        canvas.zoom('fit-viewport');

        if (!err) {
            var url = baseurl + "/GetEtapasActivas?Id=" + $("#id").val();
            $.get(url, MarkStepsInUse, "json");

        }

    });
}


function MarkStepsInUse(data) {

    var elementRegistry = bpmnModeler.get('elementRegistry');
    var overlays = bpmnModeler.get('overlays');

    $.each(data, (i, item) => {

        var name = item;
        var shape = elementRegistry.get(name);
        if (!shape) {
            name = "T" + name;
            shape = elementRegistry.get(name);
        }

        if (shape) {
            var $overlayHtml =
                $('<div class="highlight-overlay">')
                    .css({
                        width: shape.width - 20,
                        height: 5
                    });

            overlays.add(name, {
                position: {
                    top: 10,
                    left: 10
                },
                html: $overlayHtml
            });
        }


    });



}


function SaveDiagram() {
    bpmnModeler.saveXML({ format: true }, function (err, xml) {

        if (err) {
            parent.ShowError('No fue posible generar el archivo: ' + err);
        }

        parent.SaveDiagram(xml);

    });
}
