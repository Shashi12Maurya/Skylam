function prevententertosubmit() {
    $(document).ready(function () {
        $(window).keydown(function (event) {
            if (event.keyCode == 13) {
                event.preventDefault();
                return false;
            }
        });
    });
}

function myjsalternaterecordcolor() {
    var count = 1;
    $("#list .table tbody tr").each(function () {
        var $item = $("td:first", this);
        var $prev = $(this).prev().find('td:first');
        if ($prev.length && $prev.text().trim() != $item.text().trim()) {
            count = count + 1;
        }
        if (count % 2 == 0) {
            $(this).addClass('odd');
        }
        else {
            $(this).addClass('even');
        }
    });
}

$.extend({
    alert: function (message, title) {
        $("<div></div>").dialog({
            buttons: { "Ok": function () { $(this).dialog("close"); } },
            close: function (event, ui) { $(this).remove(); },
            resizable: false,
            title: title,
            modal: true
        }).text(message);
    }
});


function readCookie(name) {
    var nameEQ = escape(name) + "=";
    var ca = document.cookie.split(';');
    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0) === ' ') c = c.substring(1, c.length);
        if (c.indexOf(nameEQ) === 0) return unescape(c.substring(nameEQ.length, c.length));
    }
    return null;
}
window.setInterval(function () {
    if (readCookie('loggedout') == 1) {
        console.log("Logout found , remove this tab.");
        //window.location.assign('loggedout.html')
        window.location.assign('../../Login/LogOut')
        //Or whatever else you want!
    }
}, 1000)