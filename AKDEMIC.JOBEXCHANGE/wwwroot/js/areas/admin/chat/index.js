var InitApp = (function () {
    var ModalAddChat = {
        object: $("#modal_add"),
        formObject: $("#form_new_user"),
        onShow: function () {
            $("#rol-select").on('change', function () {
                var rolename = $(this).val();
                $("#users-select").select2({

                    allowClear: true,
                    placeholder: "Buscar..",
                    ajax: {
                        type: 'GET',
                        url: ("/admin/chat/users/get").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term,
                                rolename: rolename.trim()
                            };
                        },
                        processResults: function (data) {
                            return {
                                results: data.results
                            };
                            //return {
                            //    results: $.map(result, function (item) {
                            //        return {
                            //            text: item.text,
                            //            id: item.id
                            //        }
                            //    })
                            //};
                        },
                        escapeMarkup: function (markup) {
                            return markup;
                        },
                        minimumInputLength: 1
                    },                    
                    dropdownParent: ModalAddChat.object,
                });
            });
            ModalAddChat.object.on('shown.bs.modal', function (e) {
                $("#users-select").select2({

                    allowClear: true,
                    placeholder: "Buscar..",
                    ajax: {
                        type: 'GET',
                        url: ("/admin/chat/users/get").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term,
                                rolename: $("#rol-select").val().trim()
                            };
                        },
                        processResults: function (data) {
                            return {
                                results: data.results
                            };
                            //return {
                            //    results: $.map(result, function (item) {
                            //        return {
                            //            text: item.text,
                            //            id: item.id
                            //        }
                            //    })
                            //};
                        },
                        escapeMarkup: function (markup) {
                            return markup;
                        },
                        minimumInputLength: 1
                    },
                    dropdownParent: ModalAddChat.object,
                });

                //$("#rol-select").select2();

                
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
                    $(this).find('.m-badge').removeClass('m-badge--danger');
                    $(this).find('.m-badge').addClass('m-badge--success');

                }
            });
            if (!exists) {
                var html = `<div class="card-message" data-id="${users.id}">`

                if (users.isConnected) html += `<div style="float: right;"><span class="m-badge m-badge--success"></span></div>`;
                else html += `<div style="float: right;"><span class="m-badge m-badge--danger"></span></div>`;

                html += `<div class="chat-user">${users.user}</div>`;
                html += `<div>Envíale un mensaje</div>`;
                //if (users.count > 0) {//si tiene mensajes sin leer
                //    html += `<span class="number"> ${users.count}</span>`;
                //}
                html += `</div>`;

                $('#users-list').prepend(html);

                //$(".card-message").click(function () {
                //    Functions.OnCardClick(this);
                //});
            }
        },
        OnCardClick: function (_this) {
            $(".card-message").attr("class", "card-message");

            $(_this).attr("class", "card-message active");

            var id = $(_this).data("id");
            var email = $(_this).data("email");
            var userfullname = $(_this).find('.chat-user').text();
            $("#form_send_email input[name='email']").val(email); 
            $("#form_send_email input[name='receptorId']").val(id);    
            $("#btn-send-email").css("display", "block");
            $("#user-fullname").text(userfullname);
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

    var sendEmail = {
        init: function () {
            this.events();
            this.modal.init();
        },
        modal: {
            init: function () {
                this.events();
            },
            send: function () {
                $("#btnSendEmail").addLoader();
                let receptorId = $("#form_send_email input[name='receptorId']").val();
                let subject = $("#form_send_email input[name='subject']").val();
                let message = $("#form_send_email textarea[name='message']").val();  
                $.ajax({
                    url: '/admin/chat/enviar-correo',
                    type: "POST",
                    data: {
                        receptorId: receptorId,
                        subject: subject,
                        message: message
                    }
                }).done(function () {
                    $(`div[data-id="${receptorId}"]`).trigger('click');
                    sendEmail.modal.close();
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    $("#btnSendEmail").removeLoader();
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    $("#btnSendEmail").removeLoader();
                }).always(function () {
                    $("#btnSendEmail").removeLoader();
                });
            },
            clear: function () {
                $("#form_send_email input[name='subject']").val('');
                $("#form_send_email textarea[name='message']").val('');
            },
            show: function () {
                $("#modal_send_email").modal("show");
            },
            close: function () {
                sendEmail.modal.clear();
                $("#modal_send_email").modal("hide");
            },
            events: function () {
                $("#btnSendEmail").on("click", function () {
                    sendEmail.modal.send();
                });

                $("#modal_send_email").on("hidden.bs.modal", function () {
                    sendEmail.modal.clear();
                });
            }
        },
        events: function () {
            $("#btn-send-email").on("click", function () {
                sendEmail.modal.show();
            });
        }
    }

    return {
        init: function () {
            "use strict";
            var connection = new signalR.HubConnectionBuilder().withUrl("/hubs/akdemic").build();
            document.getElementById("sendButton").disabled = true;
            document.getElementById("sendButton").addEventListener("click", function (event) {
                Functions.SendMessageIfNotDisabled();
            });
            $('.m-messenger__form-input').on('keyup', function (e) {
                if (e.keyCode == 13) {
                    Functions.SendMessageIfNotDisabled();
                }
            });

            $("#users-list").on("click", ".card-message", function () {
                Functions.OnCardClick(this);
            });

            $("#dataTable tbody").on("click", "tr", function (event) {
                console.log($(this).text());
            });

            sendEmail.init();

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
                        $(this).find('.m-badge').removeClass('m-badge--success');
                        $(this).find('.m-badge').addClass('m-badge--danger');
                    }
                });

                //$('#users-list').find('.card-message').each(function () {
                //    if ($(this).data("id") == id) {
               
                //    }
                //});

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
                $('.m-messenger__form-input').attr('disabled', true);

                $("#user-fullname").text("Seleccione un chat");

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
                                var cardItem = `<div class="card-message" data-id="${item.id}" data-email="${item.email}">`

                                if (item.isConnected) cardItem += `<div style="float: right;"><span class="m-badge m-badge--success"></span></div>`;
                                else cardItem += `<div style="float: right;"><span class="m-badge m-badge--danger"></span></div>`;

                                cardItem += `<div class="chat-user">${item.user}</div>`;
                                cardItem += `<div>Envíale un mensaje</div>`;
                                //if (item.count > 0) {//si tiene mensajes sin leer
                                //    cardItem += `<span class="number"> ${item.count}</span>`;
                                //}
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
        }
    }
}());

$(function () {
    InitApp.init();
});