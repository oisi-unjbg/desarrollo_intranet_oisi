var InitApp = (function () {
    var ModalAddChat = {
        object: $("#modal_add"),
        formObject: $("#form_new_user"),
        onShow: function () {
            ModalAddChat.object.on('shown.bs.modal', function (e) {
                $("#users-select").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/admin/chat/users/get`).proto().parseURL()
                    },
                    minimumInputLength: -1,
                    placeholder: "Seleccione Usuario",
                    dropdownParent: ModalAddChat.object,
                });
            });
        },
        validate: function () {
            ModalAddChat.formObject.validate({
                rules: {
                    UserId: {
                        required: true,
                    },
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    $.ajax({
                        url: "/admin/chat/getUser/" + $("#users-select").val(),
                        type: "get",
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            Functions.UserHasBeen(data);
                            ModalAddChat.object.modal("hide");
                        })
                        .fail(function (e) {

                        })
                        .always(function () {
                        });
                }
            });
        },
    };
    var Functions = {
        UserHasBeen: function (users) {
            var exists = false;
            $('#users-list').find('.card-message').each(function () {
                if ($(this).data("id") == users.id) {
                    exists = true;
                    if (!$(this).find('.content > .connection-state').hasClass('dot') && users.isConnected)
                        $(this).find('.content > .connection-state').addClass('dot');
                    else
                        $(this).find('.content > .connection-state').removeClass('dot');
                }
            });
            if (!exists) {
                var html = `<div class="col-12 card-message" data-id="${users.id}">
                                    <div class="photo">
                                        <img src="${users.userImg}" draggable="false" />
                                    </div>
                                    <div class="content">`
                if (users.isConnected) {//si esta conectado
                    html += `<span class="dot connection-state"></span>`;
                } else {
                    html += `<span class="connection-state"></span>`;
                }
                html += `<p><strong class="chat-user">${users.user}</strong></p>`;
                if (users.count > 0) {//si tiene mensajes sin leer
                    html += `<span class="number"> ${users.count}</span>`;
                }
                html += `</div>
                                </div>`;
                $('#users-list').prepend(html);

                $(".card-message").click(function () {
                    Functions.OnCardClick(this);
                });
            }
        },
        OnCardClick: function (_this) {
            $(".card-message").attr("class", "col-12 card-message");
            $(_this).attr("class", "col-12 card-message active");
            var id = $(_this).data("id");
            $("#chat-header").text($(_this).find('.content .chat-user').text());
            $("#messagesList").html('');
            $(_this).find('.content > .number').remove();
            $('.m-messenger__form-input').removeAttr('disabled');
            $('#sendButton').removeClass('isDisabled');
            mApp.block("#messagesList", {
                message: "Cargando Mensajes..."
            });
            $.ajax({
                type: "GET",
                url: `/admin/chat/get/${id}`.proto().parseURL(),
                success: function (data) {
                    $.each(data, function (index, item) {
                        if (!item.isSend) {
                            var div = Functions.MessageIn(item.message);
                            $("#messagesList").append(div);
                        } else {
                            var div = Functions.MessageOut(item.message);
                            $("#messagesList").append(div);
                        }
                    });
                    Functions.ScrollToLastMessage();
                },
                error: function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                },
                complete: function () {
                    mApp.unblock("#messagesList");
                }
            });
        },
        ScrollToLastMessage: function () {
            var height = 0;
            $('#messagesList > .m-messenger__wrapper').each(function (i, value) {
                height += parseInt($(this).height());
            });

            height += '';

            $('#messagesList').animate({ scrollTop: height });
        },
        MessageOut: function (message) {
            var div = '<div class="m-messenger__wrapper">' +
                '<div class="m-messenger__message m-messenger__message--out">' +
                '<div class="m-messenger__message-body">' +
                '<div class="m-messenger__message-arrow"></div>' +
                '<div class="m-messenger__message-content">' +
                '<div class="m-messenger__message-text">' +
                message +
                '</div>' +
                '</div>' +
                '</div>' +
                '</div>' +
                '</div>';
            return div;
        },
        MessageIn: function (message) {
            var div = '<div class="m-messenger__wrapper">' +
                '<div class="m-messenger__message m-messenger__message--in">' +
                '<div class="m-messenger__message-body">' +
                '<div class="m-messenger__message-arrow"></div>' +
                '<div class="m-messenger__message-content">' +
                '<div class="m-messenger__message-username">' +
                '</div>' +
                '<div class="m-messenger__message-text">' +
                message +
                '</div>' +
                '</div>' +
                '</div>' +
                '</div>' +
                '</div>';
            return div;
        },
        MessaOutWithError: function (message) {
            var div = '<div class="m-messenger__wrapper">' +
                '<div class="m-messenger__message m-messenger__message--out">' +
                '<div class="m-messenger__message-body">' +
                '<div class="m-messenger__message-arrow"></div>' +
                '<div class="m-messenger__message-content">' +
                '<span class="m-messenger__message-error">!</span>' +
                '<div class="m-messenger__message-text">' +
                message +
                '</div>' +
                '</div>' +
                '</div>' +
                '</div>' +
                '</div>';
            return div;
        },
        SendMessageIfNotDisabled: function () {
            if (!$(this).hasClass('isDisabled')) {
                if ($('.m-messenger__form-input').val() != "") {
                    var id = $('.card-message.active').data("id");

                    var message = $('.m-messenger__form-input').val();
                    $('.m-messenger__form-input').val('');
                    //send message ajax
                    $.ajax({
                        type: "POST",
                        url: `/admin/chat/send`.proto().parseURL(),
                        data: { RecivingId: id, message: message },
                        success: function () {
                            //send message through HUB
                            connection.invoke("SendMessage", id, message)
                                .then(function () {
                                    var div = Functions.MessageOut(message);
                                    $("#messagesList").append(div);
                                })
                                .catch(function (err) {
                                    var div = Functions.MessaOutWithError(message);
                                    $("#messagesList").append(div);
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                    return console.log(err.toString());
                                });
                            Functions.ScrollToLastMessage();
                            event.preventDefault();
                        },
                        error: function (err) {
                            console.log(err);
                            var div = Functions.MessaOutWithError(message);
                            $("#messagesList").append(div);
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
                }
                //  
            }
        }
    };
    return {
        init: function () {
            "use strict";
            var connection = new signalR.HubConnectionBuilder().withUrl("/Hubs/Akdemic").build();
            document.getElementById("sendButton").disabled = true;
            document.getElementById("sendButton").addEventListener("click", function (event) {
                Functions.SendMessageIfNotDisabled();
            });
            $('.m-messenger__form-input').on('keyup', function (e) {
                if (e.keyCode == 13) {
                    Functions.SendMessageIfNotDisabled();
                }
            });
            $(".card-message").click(function () {
                Functions.OnCardClick(this);
            });

            connection.on("ReceiveMessage", function (user, message) {
                var exist = false;
                if (!$('#users-list').find('.card-message').length) {
                    $.ajax({
                        url: "/admin/chat/getUser/" + user,
                        type: "get",
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            Functions.UserHasBeen(data);
                            ModalAddChat.object.modal("hide");
                        })
                        .fail(function (e) {

                        })
                        .always(function () {
                        });
                } else {
                    $('#users-list').find('.card-message').each(function () {
                        if ($(this).data("id") == user) {
                            exist = true;
                            if ($(this).hasClass('active')) {
                                var div = Functions.MessageIn(message);
                                $("#messagesList").append(div);
                                Functions.ScrollToLastMessage();
                            } else {
                                var count = ($(this).find('.content > .number').text() == "") ? 1 : parseInt($(this).find('.content > .number').text()) + 1;
                                var number = '<span class="number">' + count + '</span>';
                                if (count == 1) {
                                    $(this).find('.content').append(number);
                                } else {
                                    $(this).find('.content > .number').text(count);
                                }
                            }
                        }
                    });
                }
            });
            connection.on("UserHasBeenDisconnected", function (id) {
                $('#users-list').find('.card-message').each(function () {
                    if ($(this).data("id") == id) {
                        if ($(this).find('.content > .connection-state').hasClass('dot'))
                            $(this).find('.content > .connection-state').removeClass('dot');
                    }
                });
            });
            connection.on("UserHasBeenConnected", function (users) {
                Functions.UserHasBeen(users);
            });
            connection.start().then(function () {
                document.getElementById("sendButton").disabled = false;
            })
                .catch(function (err) {
                    return console.error(err.toString());
                });
            function initButton() {
                ModalAddChat.onShow();
                ModalAddChat.validate();
                $("#new-message").on("click", function () {
                    ModalAddChat.object.modal("show");
                });
            };
            function LoadUsers() {
                $("#messagesList").html('');
                document.getElementById("sendButton").disabled = true;
                $('#sendButton').addClass('isDisabled');
                $('.m-messenger__form-input').attr('disabled',true);
                $("#chat-header").text("");

                mApp.block("#users-list", {
                    message: "Cargando Usuarios..."
                });
                $('#users-list').html("");
                $.ajax({
                    type: "GET",
                    url: `/admin/chat/getConnectedUsers`.proto().parseURL(),
                    data: { search: $("#search").val() },
                })
                    .done(function (data) {
                        $('#ActualUserID').val(data.actualUserId);
                        $.each(data.connectedUsers, function (index, item) {
                            var listUsers = [];
                            //usuarios existentes
                            $('#users-list').find('.card-message').each(function () {
                                listUsers.push($(this).data("id"));
                            });

                            if (item != null || !listUsers.filter(x => x == item.id)) {
                                var cardItem = `<div class="col-12 card-message" data-id="${item.id}">
                                    <div class="photo">
                                        <img src="${item.userImg}" draggable="false" />
                                    </div>
                                    <div class="content">`
                                if (item.isConnected) {//si esta conectado
                                    cardItem += `<span class="dot connection-state"></span>`;
                                } else {
                                    cardItem += `<span class="connection-state"></span>`;
                                }
                                cardItem += `<p><strong class="chat-user">${item.user}</strong></p>`;
                                if (item.count > 0) {//si tiene mensajes sin leer
                                    cardItem += `<span class="number"> ${item.count}</span>`;
                                }
                                cardItem += `</div>
                                </div>`;
                                $('#users-list').append(cardItem);
                            }
                        });
                        $(".card-message").click(function () {
                            Functions.OnCardClick(this);
                        });

                    })
                    .fail(function (e) {

                    })
                    .always(function () {
                        mApp.unblock("#users-list");
                    });

            };

            $(document).ready(function () {
                LoadUsers();
                initButton();
                $("#search").doneTyping(function () {
                    LoadUsers();
                });
            });
        }
    }
}());

$(function () {
    InitApp.init();
});