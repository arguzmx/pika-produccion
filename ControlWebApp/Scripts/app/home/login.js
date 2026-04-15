var cookiesCleared = false;
var STORAGE_CURRENT_USER_AVATAR = "current-user-avatar";
var STORAGE_CURRENT_USER_NAME = "current-user-name";
var STORAGE_CURRENT_USER_ROLE = "current-user-role";
var STORAGE_PROJECTS = "global_projets";
var STORAGE_TYPES = "global_types";

function clearListCookies() {

    
    var cookies = document.cookie.split(";");
    for (var i = 0; i < cookies.length; i++) {
        var spcook = cookies[i].split("=");
        deleteCookie(spcook[0]);
    }
    function deleteCookie(cookiename) {
        var d = new Date();
        d.setDate(d.getDate() - 1);
        var expires = ";expires=" + d;
        var name = cookiename;
        //alert(name);
        var value = "";
        document.cookie = name + "=" + value + expires + "; path=/acc/html";
    }


    sessionStorage.removeItem(STORAGE_PROJECTS);
    sessionStorage.removeItem(STORAGE_TYPES);
    localStorage.removeItem(STORAGE_CURRENT_USER_AVATAR);
    localStorage.removeItem(STORAGE_CURRENT_USER_NAME);
    localStorage.removeItem(STORAGE_CURRENT_USER_ROLE);
}



clearListCookies();