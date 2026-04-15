console.log("Lotes");

function cambiaProyecto(element) {

    console.log();
    window.location.href = $("#create_link").attr("href") + "?idproyecto=" + $(element).val();

}


$(document).ready(function () {

});