
$(document).ready(function () {
    
    EventosConfigItems();

});



function EventosConfigItems() {
    $("#mainrow").on('click', "#btnchangeprops", function (event) {
        event.preventDefault();
        UpdateProps();
    });

   
}


function UpdateProps() {
    var props = [];
    $.each($(".input"), (i, item) => {
        props.push({ "Key": $(item).attr("id"), "Value": $(item).val() });
    })

   

    var data = {
        __RequestVerificationToken: token,
        properties: props
    }

    var url = baseurl + "/UpdateProps";

    AjaxPost(url, data,
        function (data, textStatus, errorThrown) {
            if (textStatus == "success") {

                $(".input").removeClass("bg-purple-light");
                $(".lblerr").hide();

                console.log(data);
                if (data.length == 0) {
                    toastr.success("La configuración ha sido actualizada");
                } else {
                    var err = "";
                    $.each(data, (i, item) => {
                        $("#" + item.Key).addClass("bg-purple-light");
                        $("#err-" + item.Key).text(item.Value);
                        $("#err-" + item.Key).show();
                    });
                    toastr.warning("La configuración ha sido parcialmente actualizada");
                }
           
            } else {
                toastr.error("Error:" + errorThrown);
            }
        }
    );

}