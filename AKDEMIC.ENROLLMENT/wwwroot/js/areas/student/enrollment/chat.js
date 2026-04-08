"use strict";
var connection = new signalR.HubConnectionBuilder().withUrl("/Hubs/Akdemic").build();
connection
    .start()
    .then(function () { });

hideChat(1);

$('#prime').click(function () {
    toggleFab();
});

$("#fab_send").on("click", function () {
    var message = $("#chatSend").val();
    if (message != "") {
        $.ajax({
            type: "POST",
            url: `/chat/send`.proto().parseURL(),
            data: { message: message },
            success: function (data) {
                //send message through HUB
                connection.invoke("SendMessageToSupport", message)
                    .then(function () {
                        var div = MessageOut(message);
                        $("#chat_converse").append(div);
                        $('#chatSend').val("");
                    });

                if (data) {
                    setTimeout(() => {
                        var mess = "En unos momentos estaremos respondiendo a tu consulta.";
                        var div2 = MessageIn(mess);
                        $("#chat_converse").append(div2);
                    }, 2000);
                }

                ScrollToLastMessage();
                event.preventDefault();
            },
        });
    }
});
function OpenImage(image) {
    var newTab = window.open();
    newTab.document.body.innerHTML = `<img src="${image}">`;
};
function MessageIn(message) {
    var finalmessage = "";

    if (message.includes("data:image/")) {
        finalmessage = `<a onclick="OpenImage('${message}'); "><img style="max-width:100px" src="${message}"/><a/>`;
        message = finalmessage;
    }

    var tmp = `<div class="chat_msg_item chat_msg_item_admin">
                        <div class="chat_avatar">
                            <img src="/images/demo/user.png" />
                        </div>${message}</div>`;
    return tmp;
};
function MessageOut(message) {
    var finalmessage = "";

    if (message.includes("data:image/")) {
        finalmessage = `<a onclick="OpenImage('${message}'); "><img style="max-width:100px" src="${message}"/><a/>`;
        message = finalmessage;
    }

    var tmp = `<div class="chat_msg_item chat_msg_item_user progress-bar">${message}</div>`;
    return tmp;
};

connection.on("ReceiveMessageSupport", function (user, message) {
    var div = MessageIn(message);
    $("#chat_converse").append(div);
    ScrollToLastMessage();
});
//$('#chatSend').on('keyup', function (e) {
//    if (e.keyCode == 13) {
//        if ($(this).val() != "" && $(this).val() != "\n") {
//            $("#fab_send").click();
//            $('#chatSend').val("");
//        }
//    }
//});
$('#chatSend').pastableTextarea().on({
    'keyup': function (e) {
        if (e.keyCode == 13 && $(this).val() != "" && $(this).val() != "\n") {
            $("#fab_send").click();
            $('#chatSend').val("");
        }
    },
    'pasteImage': function (ev, data) {
        $(".m-messenger__form-input").val(data.dataURL);
        $("#chatSend").val(data.dataURL);
        $("#fab_send").click();
        $('#chatSend').val("");
    }
});
function ScrollToLastMessage() {
    var height = 0;
    $('#chat_converse > .chat_msg_item').each(function (i, value) {
        height += parseInt($(this).offset().top);
    });

    height += '';

    $('#chat_converse').animate({ scrollTop: height });
}

function toggleFab() {
    $("#chat_converse").html("");
    $.ajax({
        type: "GET",
        url: `/chat/get`.proto().parseURL(),
        success: function (data) {
            $.each(data, function (index, item) {
                if (!item.isSend) {
                    var div = MessageIn(item.message);
                    $("#chat_converse").append(div);
                } else {
                    var div = MessageOut(item.message);
                    $("#chat_converse").append(div);
                }
            });
            ScrollToLastMessage();
        },
        error: function () {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
        },
        complete: function () {
            mApp.unblock("#chat_converse");
        }
    });
    $('.prime').toggleClass('la-comments');
    $('.prime').toggleClass('la-times');
    $('.prime').toggleClass('is-active');
    $('.prime').toggleClass('is-visible');
    $('#prime').toggleClass('is-float');
    $('.chat').toggleClass('is-visible');
    $('.fab').toggleClass('is-visible');

}

function hideChat(hide) {
    $('#chat_converse').css('display', 'block');
    $('#chat_body').css('display', 'none');
    $('.chat_login').css('display', 'none');
}