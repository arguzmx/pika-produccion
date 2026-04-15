var urlIndex = $("#linkIndexEmpleados").prop('href');

$(document).ready(function () {

    $("#divTodos").on('click', '#chbTodos', function () {
        var todos = $("#chbTodos").is(':checked');

        window.location.href = urlIndex + "?todos=" + todos;
    });



});