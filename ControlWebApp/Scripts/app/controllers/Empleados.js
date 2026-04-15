//console.log("Empleoas");

function cambiaProyecto(element) {

    console.log();
    window.location.href = $("#create_link").attr("href") + "?id=" + $(element).val();
        
}