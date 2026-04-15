
var STORAGE_CURRENT_PROJECT_KEY = "current_project";
var STORAGE_CURRENT_TYPE_KEY = "current_type";
var STORAGE_PROJECTS = "global_projets";
var STORAGE_TYPES = "global_types";
var STORAGE_CURRENT_USER_AVATAR = "current-user-avatar";
var STORAGE_CURRENT_USER_NAME = "current-user-name";
var STORAGE_CURRENT_USER_ROLE = "current-user-role";
var proyectos=[];
var tipos = [];



function GetRoot() {
    return $("#homelink").attr("href").replace("", "");
}

function GetProjects() {
    var url = $("#homelink").attr("href") + "/Projects/"
    
    var token = $('input[name="__RequestVerificationToken"]').val();
    var data = {
        __RequestVerificationToken: token,
    };
    return AjaxPostR(url, data, function (data, textStatus, errorThrown, context) {
        if (textStatus == "success") {
            return data;
        } else {
            return [];
        }
       
    });
}


function GetTypes() {
    var url = $("#homelink").attr("href") + "/Types/"
    var token = $('input[name="__RequestVerificationToken"]').val();
    var data = {
        __RequestVerificationToken: token,
    };
    return AjaxPostR(url, data, function (data, textStatus, errorThrown, context) {
        if (textStatus == "success") {
            return data;
        } else {
            return [];
        }
        sessionStorage.setItem(STORAGE_TYPES, JSON.stringify(tipos));
    });
}


function SetLoteCookie(IdProyecto, IdSitioLaboral, IdTipoLote) {
    var valor = IdProyecto + "|" + IdSitioLaboral + "|" + IdTipoLote;
    Cookies.set('tipoLoteCookie', valor);
}

function SetProyectoCookie(IdProyecto) {
    Cookies.set('pikaProyecto', IdProyecto);
}

function SetConfigUI() {
    $('#GlobalProjectId').empty();
    var idp = GetGlobalSelectedProjectId();


    $.each(proyectos, function (key, data) {
        var item = "<option></option>";
        if (data.key == idp) {
            item = "<option selected></option>";
        } 
        $('#GlobalProjectId')
            .append($(item)
                .attr("value", data.Key)
                .text(data.Value));
    }
    );


    if (idp == "") {
        if (proyectos.length > 0) {
            idp = proyectos[0].Key;
        }
    }  

    if (idp != "") {
        GetTipoSloteById(idp);
    }

}

function SetUserConfig() {
    SetLoteCookie("", "", "");
    SetProyectoCookie("");

    var p = JSON.parse( localStorage.getItem(STORAGE_CURRENT_PROJECT_KEY));
    var t = JSON.parse(localStorage.getItem(STORAGE_CURRENT_TYPE_KEY));
   

    var pfound = false;

    if (p != null) {
        $.each(proyectos, function (ey, data) {
            if (data.Key == p.Key) {
                pfound = true;
                return false;
            }
        });
    }

    
    

    if (pfound == false) p = null;

    if (p == null && proyectos.length > 0) {
        p = proyectos[0];
        t=null;
        $.each(tipos, function (key, data) {
            
            if (data.Key.split('|')[1] == p.Key) {
                t = data;
                return false;
            }     
        });

        localStorage.setItem(STORAGE_CURRENT_PROJECT_KEY, JSON.stringify(p));
        localStorage.setItem(STORAGE_CURRENT_TYPE_KEY, JSON.stringify(t));
    };

    if (p != null) {
        SetProyectoCookie(p.key);
        if (t != null) {
            SetLoteCookie(p.Key, "", t.Key.split('|')[0]);
            SetProyectoCookie(p.Key);
        } else {
            SetLoteCookie(p.Key, "", "");
            SetProyectoCookie(p.Key);
        }
    }
    
    SetProjectTitle();
    SetConfigUI();
    //SetUserInfo();
}


function SetUserInfo() {
    
    if (localStorage.getItem(STORAGE_CURRENT_USER_NAME) != null) {
        if (localStorage.getItem(STORAGE_CURRENT_USER_AVATAR) != "") {
            document.getElementById('side-avatar')
                .setAttribute(
                    'src', localStorage.getItem(STORAGE_CURRENT_USER_AVATAR)
                );
        }
        $("#side-label-name").text(localStorage.getItem(STORAGE_CURRENT_USER_NAME));
        $("#side-label-role").text(localStorage.getItem(STORAGE_CURRENT_USER_ROLE));

    } else {


        var url = $("#homelink").attr("href") + "/GetuserInfo/"
        var token = $('input[name="__RequestVerificationToken"]').val();
        var data = {
            __RequestVerificationToken: token,
        };
        AjaxPostR(url, data, function (data, textStatus, errorThrown, context) {
            if (textStatus == "success") {

                if (data.Avatar != "") {
                    document.getElementById('side-avatar')
                        .setAttribute(
                            'src', data.Avatar
                        );
                }

                $("#side-label-name").text(data.Name);
                $("#side-label-role").text(data.Role);
                localStorage.setItem(STORAGE_CURRENT_USER_AVATAR, data.Avatar);
                localStorage.setItem(STORAGE_CURRENT_USER_NAME, data.Name);
                localStorage.setItem(STORAGE_CURRENT_USER_ROLE, data.Role);


            } else {

            }
        });
    }

   

}

function SetProjectTitle() {
    var title = "";
    var p = JSON.parse(localStorage.getItem(STORAGE_CURRENT_PROJECT_KEY));
    var t = JSON.parse(localStorage.getItem(STORAGE_CURRENT_TYPE_KEY));
  
    if (p != null) {
        $.each(proyectos, function (key, data) {
            if (data.Key == p.Key) {
                title = title + data.Value;
                return false;
            }
        });
    }
    if (t != null) {
        $.each(tipos, function (key, data) {
            if (data.Key.split('|')[1] == t.Key.split('|')[1]) {
                title = title + '&nbsp;&nbsp;<i class="text-white icon icon-location-pin"></i>&nbsp;&nbsp;' + data.Value;
                return false;
            }
        });
    }

    $("#proyecttitle").html(title);
}


$(document).ready(function () {

    
    if (sessionStorage.getItem(STORAGE_PROJECTS) == null ||
        sessionStorage.getItem(STORAGE_TYPES) == null 
        ) {


        $.when(GetProjects(), GetTypes()).done(function (plist, tlist) {
            proyectos = [];
            if (plist[1] == "success") {
                proyectos = plist[0]; 
            }

            tipos = [];
            if (tlist[1] == "success") {
                tipos = tlist[0];
            }

            
            sessionStorage.setItem(STORAGE_PROJECTS, JSON.stringify(proyectos));
            sessionStorage.setItem(STORAGE_TYPES, JSON.stringify(tipos));

            SetUserConfig()
        } );

    } else {
        proyectos = JSON.parse(sessionStorage.getItem(STORAGE_PROJECTS));
        tipos = JSON.parse(sessionStorage.getItem(STORAGE_TYPES));

       
        SetUserConfig();
    }

    $("#topnavbar").on('click', "#linkproyecto", function (event) {
        event.preventDefault();

        var url = GetRoot().replace("Common", "proyectos/proyectos/Config?IdProyecto=" + GetGlobalSelectedProjectId());

        window.location.href = url;

        return false;
    });

    $(".sidebar").on('click', "#BtnGotoProfile", function (event) {
        event.preventDefault();
        var url = GetRoot().replace("Common", "profile/index");
        window.location.href = url;
        return false;
    });


    SetUserInfo();
});

function UpdateProjectCookies() {
    var idp = $("#GlobalProjectId").val();
    var idl = $("#GlobalLoteId").val().split('|')[0];


    console.log(idp);
    console.log(idl);


    SetLoteCookie(idp.Key, "", idl.Key);
    SetProyectoCookie(idp.Key);

    p = null;
    t = null;


    $.each(proyectos, function (key, data) {

        if (data.Key == idp) {
            p = data;
            return false;
        }
    });

    if (p != null) {
        $.each(tipos, function (key, data) {

            if (data.Key.split('|')[0] == idl) {
                t = data;
                return false;
            }
        });
    }


    localStorage.setItem(STORAGE_CURRENT_PROJECT_KEY, JSON.stringify(p));
    localStorage.setItem(STORAGE_CURRENT_TYPE_KEY, JSON.stringify(t));

    //SetProjectTitle();
    //toastr.success("La configuración ha sido actualizada");

    window.location.reload(false); 

}

function GetGlobalSelectedProjectName() {
    var id = GetGlobalSelectedProjectId();
    var name = "";

    if (proyectos.length > 0) {
       
        $.each(proyectos, function (key, data) {
            if (data.Key == id) {
                name = data.Value;
                return false;
            }
        });
 
    };

    return name;
}

function GetGlobalSelectedProjectId() {
    var c = Cookies.get('pikaProyecto');

    if (c != null && c != undefined) {
        return c;
    } else {
        return "";
    }
}


function GetGlobalSelecteddTipoLoteId() {
    var c = Cookies.get('tipoLoteCookie');

    if (c.indexOf('|') > 0) {
        return c.split('|')[2];
    } else {
        return "";
    }
}


function GetTipoSloteById(id) {

    
    var idt = GetGlobalSelecteddTipoLoteId();
   
    $('#GlobalLoteId').empty();
    $.each(tipos, function (key, data) {
        if (data.Key.split("|")[1] == id) {
            var item = "<option></option>";

            if (data.Key.split("|")[0] == idt) {
                item = "<option selected></option>";
            }
            $('#GlobalLoteId')
                .append($(item)
                    .attr("value", data.Key)
                    .text(data.Value));
        }
    }
    );
}

function GetTipoLote(item) {
    var id = $(item).val();
    GetTipoSloteById(id);
}





