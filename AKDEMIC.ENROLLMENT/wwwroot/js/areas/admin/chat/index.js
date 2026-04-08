
var AddChat = (function () {

    const modal = "#modal-add";
    const form = "#form-add-chat";
    var formValidate;

    var Modal = {
        init: function () {
            $("#UserId").select2({
                allowClear: true,
                placeholder: "Buscar..",
                dropdownParent: $(modal),
                ajax: {
                    type: 'GET',
                    url: ("/admin/chat/alumnos/get").proto().parseURL(),
                    data: function (params) {
                        return {
                            searchValue: params.term
                        };
                    }
                }
            });

            $(modal).on("hidden.bs.modal", function () {
                $("#UserId").val(null).trigger();
            });
        },
        submit: function (formElements) {
            var formData = new FormData($(formElements)[0]);
            $(`${modal} select`).attr("disabled", true);
            $(".btn-add").addLoader();
            $.ajax({
                url: $(formElements).attr("action"),
                type: "POST",
                data: formData,
                contentType: false,
                processData: false
            }).always(function () {
                $(`${modal} select`).attr("disabled", false);
                $(".btn-add").removeLoader();
            }).done(function () {
                $(modal).modal("toggle");
            }).fail(function (e) {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            });
        }
    };

    var validate = {
        init: function () {
            formValidate = $(form).validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    Modal.submit(formElement);
                }
            });
        }
    }

    ///var connection;

    var signalR = {

        start: function () {
        }
    };

    return {
        init: function () {
            //"use strict";
            //var connection = new signalR.HubConnectionBuilder().withUrl("/Hubs/Akdemic").build();

            Modal.init();
            validate.init();
            signalR.start();
        }
    }
}());

var InitApp = (function () {
    var formatDate = function (d) {
        var _month = "";
        var day = "";
        var hour = "";
        var minute = "";
        try {
            _month = d.slice(5, 7);
            day = d.slice(8, 10);
            hour = d.slice(11, 13);
            minute = d.slice(14, 16);
            second = d.slice(17, 19);
        } catch (e) {
            return "Hace un momento";
        }

        if (hour < 5) {
            hour = parseInt(hour) + 24;
            day = day - 1;
        }

        var month = "";

        switch (_month) {
            case "01": month = "Enero"; break;
            case "02": month = "Febrero"; break;
            case "03": month = "Marzo"; break;
            case "04": month = "Abril"; break;
            case "05": month = "Mayo"; break;
            case "06": month = "Junio"; break;
            case "07": month = "Julio"; break;
            case "08": month = "Agosto"; break;
            case "09": month = "Setiembre"; break;
            case "10": month = "Octubre"; break;
            case "11": month = "Noviembre"; break;
            case "12": month = "Diciembre"; break;
        }

        return `${day} de ${month} ${hour - 5}:${minute}`;
    };
    var ModalAddChat = {
        object: $("#modal-add"),
        formObject: $("#form-add-chat"),
        onShow: function () {
            ModalAddChat.object.on('shown.bs.modal', function (e) {
                $("#UserId").select2({
                    allowClear: true,
                    placeholder: "Buscar..",
                    dropdownParent: ModalAddChat.object,
                    ajax: {
                        type: 'GET',
                        url: ("/admin/chat/alumnos/get").proto().parseURL(),
                        data: function (params) {
                            return {
                                searchValue: params.term
                            };
                        }
                    }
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
                        url: "/admin/chat/getUser/" + $("#UserId").val(),
                        type: "get",
                        contentType: false,
                        processData: false
                    }).done(function (data) {
                        Functions.UserHasBeen(data, '');
                        ModalAddChat.object.modal("hide");
                    }).fail(function (e) {

                    }).always(function () {
                    });
                }
            });
        },
    };
    var Functions = {
        UserHasBeen: function (users, msg) {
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
                var html = `<div class="card-message" data-id="${users.id}">`
                if (users.isConnected) html += `<div style="float: right;"><span class="m-badge m-badge--success"></span></div>`;
                else html += `<div style="float: right;"><span class="m-badge m-badge--danger"></span></div>`;
                html += `<div class="chat-user">${users.dni}: ${users.user}</div>`;
                html += `<div class="chat-dni" style="display:none;">${users.dni}</div>`;
                html += `<div>${msg}</div>`;
                html += `</div>`;

                $('#users-list').prepend(html);
            }
        },
        OnCardClick: function (_this) {
            $(".card-message:not(.pending)").attr("class", "card-message");
            $(_this).attr("class", "card-message active");

            var id = $(_this).data("id");

            $("#go-to-view").attr("href", `/matricula/${id}`.proto().parseURL())

            $("#chat-header").text($(_this).find('.chat-user').text() + " - " + $(_this).find('.chat-dni').text());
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
                            var div = Functions.MessageIn(item.message, item.messageDate);
                            $("#messagesList").append(div);
                        } else {
                            var div = Functions.MessageOut(item.message, item.messageDate);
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
        MessageOut: function (message, date) {
            if (message === null)
                return "";
            function template(children, _date) {
                var tmp = `<div class="m-messenger__wrapper">
                    <div class="m-messenger__message m-messenger__message--out">
                        <div class="m-messenger__message-body">
                            <div class="m-messenger__message-arrow"></div>
                                <div class="m-messenger__message-content">
                                <div class="m-messenger__message-text">
                               ${children}
                                </div>
                            </div>
                            <text class="m-messenger__message-date">${formatDate(_date)}</text>
                        </div>
                    </div>
                </div>`;
                return tmp;
            }
            var finalmessage = "";
            if (message.includes("data:image/")) {
                finalmessage = `<img src="${message}">`;
                div = template(finalmessage, date);
            } else {
                div = template(message, date);
            }

            return div;
        },
        MessageIn: function (message, date) {
            if (message === null)
                return "";
            function template(children, _date) {
                var tmp = `<div class="m-messenger__wrapper">
                        <div class="m-messenger__message m-messenger__message--in">
                            <div class="m-messenger__message-body">
                                <div class="m-messenger__message-arrow"></div>
                                <div class="m-messenger__message-content">
                                    <div class="m-messenger__message-username"></div>
                                    <div class="m-messenger__message-text">
                                        ${children}
                                    </div>
                                </div>
                                <text class="m-messenger__message-date">${formatDate(_date)}</text>
                            </div>
                        </div>
                    </div>
                `;
                return tmp;
            }
            var finalmessage = "";
            var div = "";
            if (message.includes("data:image/")) {
                finalmessage = `<a onclick="InitApp.OpenImage('${message}'); "><img style="max-width:100px;cursor:pointer;" src="${message}"/><a/>`;
                div = template(finalmessage, date);
            } else {
                div = template(message, date);
            }

            return div;
        },
        MessaOutWithError: function (message) {
            function template(children) {
                var tmp = `<div class="m-messenger__wrapper">
                    <div class="m-messenger__message m-messenger__message--out">
                        <div class="m-messenger__message-body">
                            <div class="m-messenger__message-arrow"></div>
                            <div class="m-messenger__message-content">
                                <span class="m-messenger__message-error">!</span>
                                <div class="m-messenger__message-text">
                                ${children}
                                </div>
                            </div>
                        </div>
                    </div>
                </div>`;
                return tmp;
            }
            var finalmessage = "";
            var div = "";
            if (message.includes("data:image/")) {
                finalmessage = `<a onclick="InitApp.OpenImage('${message}'); "><img style="max-width:100px;cursor:pointer;" src="${message}"/><a/>`;
                div = template(finalmessage);
            } else {
                div = template(message);
            }

            return div;
        },
        SendMessageIfNotDisabled: function () {
            if (!$(this).hasClass('isDisabled')) {
                if ($('.m-messenger__form-input').val() != "") {
                    var id = $('.card-message.active').data("id");

                    var message = $('.m-messenger__form-input').val();

                    $('.card-message.active').find(".chat-msg").html(`Tú: ${message}`);
                    $('.card-message.active').prependTo("#users-list");

                    $('.m-messenger__form-input').val('');
                    //send message ajax
                    $.ajax({
                        type: "POST",
                        url: `/admin/chat/send`.proto().parseURL(),
                        data: { RecivingId: id, message: message },
                        success: function () {
                            //send message through HUB
                            connection.invoke("SendMessage", id, message).then(function () {
                                var div = Functions.MessageOut(message, new Date());
                                $("#messagesList").append(div);
                            }).catch(function (err) {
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
            $('.m-messenger__form-input').pastableTextarea().on({
                'keyup': function (e) {
                    if (e.keyCode == 13) {
                        Functions.SendMessageIfNotDisabled();
                    }
                },
                'pasteImage': function (ev, data) {
                    $(".m-messenger__form-input").val(data.dataURL);
                    Functions.SendMessageIfNotDisabled();
                }
            });

            $("#users-list").on("click", ".card-message", function () {
                Functions.OnCardClick(this);
            });

            $("#dataTable tbody").on("click", "tr", function (event) {
                console.log($(this).text());
            });

            connection.on("ReceiveMessage", function (user, message) {
                var exist = false;

                if (!$('#users-list').find('.card-message').length) {
                    $.ajax({
                        url: "/admin/chat/getUser/" + user,
                        type: "get",
                        contentType: false,
                        processData: false
                    }).done(function (data) {
                        Functions.UserHasBeen(data, `<i class='la la-share'></i> ${message}`);
                        ModalAddChat.object.modal("hide");
                    }).fail(function (e) {

                    }).always(function () {
                    });
                } else {
                    $('#users-list').find('.card-message').each(function () {
                        if ($(this).data("id") == user) {
                            exist = true;
                            $(this).find(".chat-msg").html(`<i class='la la-share'></i> ${message}`);
                            $(this).prependTo("#users-list");
                            if ($(this).hasClass('active')) {
                                var div = Functions.MessageIn(message, new Date());
                                $("#messagesList").append(div);
                                Functions.ScrollToLastMessage();
                            } else {
                                $(this).addClass("pending");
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
                    if (!exist) {
                        $.ajax({
                            url: "/admin/chat/getUser/" + user,
                            type: "get",
                            contentType: false,
                            processData: false
                        }).done(function (data) {
                            Functions.UserHasBeen(data, `<i class='la la-share'></i> ${message}`);
                            ModalAddChat.object.modal("hide");
                        }).fail(function (e) {

                        }).always(function () {
                        });
                    }
                }
            });
            //connection.on("UserHasBeenDisconnected", function (id) {
            //    $('#users-list').find('.card-message').each(function () {
            //        if ($(this).data("id") == id) {
            //            if ($(this).find('.content > .connection-state').hasClass('dot'))
            //                $(this).find('.content > .connection-state').removeClass('dot');
            //        }
            //    });
            //});
            connection.on("UserHasBeenConnected", function (users) {
                var item = $("#users-list").find("[data-id='" + users.id + "']");
                if (item.length === 1) {
                    $(item).find("span").attr("class", "m-badge m-badge--success");
                }
            });
            connection.on("UserHasBeenDisconnected", function (userId) {
                var item = $("#users-list").find("[data-id='" + userId + "']");
                if (item.length === 1) {
                    $(item).find("span").attr("class", "m-badge m-badge--danger");
                }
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
                $('.m-messenger__form-input').attr('disabled', true);
                $("#chat-header").text("Seleccione un chat");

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
                                var cardItem = `<div class="card-message${item.admin == true ? '' : " pending"}" data-id="${item.id}">`
                                if (item.isConnected) cardItem += `<div style="float: right;"><span class="m-badge m-badge--success"></span></div>`;
                                else cardItem += `<div style="float: right;"><span class="m-badge m-badge--danger"></span></div>`;
                                cardItem += `<div class="chat-user">${item.user}</div>`;
                                cardItem += `<div class="chat-dni" style="display:none;">${item.dni}</div>`;
                                cardItem += `<div class="chat-msg">`;
                                if (item.admin) {
                                    cardItem += `Tú: `;
                                }
                                else {
                                    cardItem += `<i class='la la-share'></i> `;
                                }
                                if (!item.lastMsg.includes("data:image/")) {
                                    cardItem += `${item.lastMsg}`;
                                }
                                else {
                                    cardItem += `${item.lastMsg.substring(0, item.lastMsg.indexOf("data:image"))}<i class="la la-photo"></i>`;
                                }
                                cardItem += `</div>`;
                                cardItem += `</div>`;

                                $('#users-list').append(cardItem);
                            }
                        });

                        //$(".card-message").click(function () {
                        //    Functions.OnCardClick(this);
                        //});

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
        },
        OpenImage: function (image) {
            var newTab = window.open();
            newTab.document.body.innerHTML = `<img src="${image}">`;
        },
    }
}());

$(function () {
    InitApp.init();
    //AddChat.init();
});