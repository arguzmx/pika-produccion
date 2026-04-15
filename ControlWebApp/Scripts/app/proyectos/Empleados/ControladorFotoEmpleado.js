var baseURL = window.location.href;

$(document).ready(function () {

    var $image = $("#logoImg");
    $($image).cropper({
        aspectRatio: 1/1,
        preview: ".img-preview",
        done: function (data) {
            // Output the result data for cropping image.
        }
    });

    var $inputImage = $("#inputImage");
    if (window.FileReader) {
        $inputImage.change(function () {
            var fileReader = new FileReader(),
                files = this.files,
                file;

            if (!files.length) {
                return;
            }

            file = files[0];

            if (/^image\/\w+$/.test(file.type)) {
                fileReader.readAsDataURL(file);
                fileReader.onload = function () {
                    $inputImage.val("");
                    $image.cropper("reset", true).cropper("replace", this.result);
                };
            } else {
                showMessage("Seleccione un archivo de imagen.");
            }
        });
    } else {
        $inputImage.addClass("hide");
    }

    $("#download").click(function () {
        //updateLogo($image.cropper("getDataURL"));
        agregarImgDatosEmpleado($image.cropper("getDataURL"));
    });

    $("#sbtCreateEmpleado").on("click", function (evt) {
        evt.preventDefault();

        var cropData = $image.cropper("getCropBoxData");
        var cropper = $image.data('cropper');

        if (cropper.dragger.width < 100 || cropper.dragger.height < 100) {
            showToast("La imagen seleccionada en el recuadro azul, es muy pequeña.", "Advertencia: imagen muy grande", "warning");
        } else {
            agregarImgDatosEmpleado($image.cropper("getDataURL"));
            var foto = $("#frmCreateEmpleado #Foto").val();
            if (foto) {
                $("#frmCreateEmpleado").submit();
            } else {
                showToast("No hay foto seleccionada para el empleado", "Advertencia", "warning");
            }
        }
    });

    $("#zoomIn").click(function () {
        $image.cropper("zoom", 0.1);
    });

    $("#zoomOut").click(function () {
        $image.cropper("zoom", -0.1);
    });

    $("#rotateLeft").click(function () {
        $image.cropper("rotate", 90);
    });

    $("#rotateRight").click(function () {
        $image.cropper("rotate", -90);
    });

    $("#setDrag").click(function () {
        $image.cropper("setDragMode", "crop");
    });
});

function showToast(msg, title, type) {
    //Type : success, info, warning, error

    var shortCutFunction = type;
    var showDuration = 200;
    var hideDuration = 200;
    var timeOut = 3000;
    var extendedTimeOut = 1000;
    var showEasing = 'swing';
    var hideEasing = 'linear';
    var showMethod = 'fadeIn';
    var hideMethod = 'fadeOut';
    //var toastIndex = toastCount++;
    toastr.options = {
        closeButton: true,
        debug: false,
        progressBar: false,
        positionClass: 'toast-bottom-right',
        onclick: null
    };


    toastr.options.showDuration = showDuration;
    toastr.options.hideDuration = hideDuration;
    toastr.options.timeOut = timeOut;
    toastr.options.extendedTimeOut = extendedTimeOut;
    toastr.options.showEasing = showEasing;
    toastr.options.hideEasing = hideEasing;
    toastr.options.showMethod = showMethod;
    toastr.options.hideMethod = hideMethod;




    var $toast = toastr[shortCutFunction](msg, title); // Wire up an event handler to a button in the toast, if it exists

    if ($toast.find('#okBtn').length) {
        $toast.delegate('#okBtn', 'click', function () {
            //alert('you clicked me. i was toast #' + toastIndex + '. goodbye!');
            $toast.remove();
        });
    }
    if ($toast.find('#surpriseBtn').length) {
        $toast.delegate('#surpriseBtn', 'click', function () {
            //alert('Surprise! you clicked me. i was toast #' + toastIndex + '. You could perform an action here.');
        });
    }

}


function agregarImgDatosEmpleado(logo) {
    $("#frmCreateEmpleado #Foto").val(logo);
}

function updateLogo(logo) {
    var url = baseURL + '/updateLogoAgencia';
    var token = $('input[name="__RequestVerificationToken"]').val();
    var IdAgencia = $("#idagencia").val();

    $.ajax({
        url: url,
        type: 'POST',
        dataType: 'json',
        data: {
            'IdAgencia': IdAgencia,
            'logo': logo,
            __RequestVerificationToken: token
        },
        success: function (data) {

            if (data == true) {
                $("#logoAgenciaMain").attr("src", logo);
            }

        }
    });
}