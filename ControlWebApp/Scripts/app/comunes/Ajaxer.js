function uuidv4() {
    return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
        var r = Math.random() * 16 | 0, v = c == 'x' ? r : (r & 0x3 | 0x8);
        return v.toString(16);
    });
}


function CheckACL(Perm, Id) {

    if (!Id) {
        Id = "acl";
    }

    var s = $("#" + Id).val();

    if (s.indexOf(Perm) >= 0) {
        return true;
    }

    return false;
}

//Convierte una fecha tipo MS a JS
function ToJavaScriptDate(value) {
    var pattern = /Date\(([^)]+)\)/;
    var results = pattern.exec(value);
    var dt = new Date(parseFloat(results[1]));
    return dt;
}


function AjaxGet(url, data, always, done, fail) {

    //if (url.indexOf("?") > 0) {
    //    url = url + "&ts=" + uuidv4();
    //} else {
    //    url = url + "?ts=" + uuidv4();
    //}

    $.ajax({
        cache: false,  
        method: "GET",
        url: url,
        data: data
    })
        .done(function (data, textStatus, jqXHR) {
            if ((done != undefined) && (done != null)) {
                done(data, textStatus, jqXHR);
            }
        })
        .fail(function (jqXHR, textStatus, errorThrown) {
            if ((fail != undefined) && (fail != null)) {
                fail(jqXHR, textStatus, errorThrown);
            }
        })
        .always(function (data, textStatus, errorThrown) {
            if ((always != undefined) && (always != null)) {
                always(data, textStatus, errorThrown);
            }
        });
}

function AjaxPost(url, data, always, done, fail) {
    //if (url.indexOf("?") > 0) {
    //    url = url + "&ts=" + uuidv4();
    //} else {
    //    url = url + "?ts=" + uuidv4();
    //}


    $.ajax({
        cache: false,  
        method: "POST",
        url: url,
        data: data
    })
        .done(function (data, textStatus, jqXHR) {
            if ((done != undefined) && (done != null))  {
                done(data, textStatus, jqXHR);
            }
        })
        .fail(function (jqXHR, textStatus, errorThrown) {
            if ((fail != undefined) && (fail != null)) {
                fail(jqXHR, textStatus, errorThrown);
            }
        })
        .always(function (data, textStatus, errorThrown) {
            if ((always != undefined) && (always != null)) {
                always(data, textStatus, errorThrown);
            }
        });
}


function AjaxPostSync(url, data, always, done, fail) {

    //if (url.indexOf("?") > 0) {
    //    url = url + "&ts=" + uuidv4();
    //} else {
    //    url = url + "?ts=" + uuidv4();
    //}

    $.ajax({
        cache: false,  
        method: "POST",
        url: url,
        data: data,
        async: false
    })
        .done(function (data, textStatus, jqXHR) {
            if ((done != undefined) && (done != null))  {
                done(data, textStatus, jqXHR);
            }
        })
        .fail(function (jqXHR, textStatus, errorThrown) {
            if ((fail != undefined) && (fail != null)) {
                fail(jqXHR, textStatus, errorThrown);
            }
        })
        .always(function (data, textStatus, errorThrown) {
            if ((always != undefined) && (always != null)) {
                always(data, textStatus, errorThrown);
            }
        });
}

function AjaxPostR(url, data, always, done, fail) {

    //if (url.indexOf("?") > 0) {
    //    url = url + "&ts=" + uuidv4();
    //} else {
    //    url = url + "?ts=" + uuidv4();
    //}

    return $.ajax({
        cache: false,  
        method: "POST",
        url: url,
        data: data
    })
        .done(function (data, textStatus, jqXHR) {
            if ((done != undefined) && (done != null)) {
                done(data, textStatus, jqXHR);
            }
        })
        .fail(function (jqXHR, textStatus, errorThrown) {
            if ((fail != undefined) && (fail != null)) {
                fail(jqXHR, textStatus, errorThrown);
            }
        })
        .always(function (data, textStatus, errorThrown) {
            if ((always != undefined) && (always != null)) {
                always(data, textStatus, errorThrown);
            }
        });
}