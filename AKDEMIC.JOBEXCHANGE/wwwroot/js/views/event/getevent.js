var InitApp = function () {
    var currentPage = window.location.href;
    var form = {
        guestInscription: {
            init: function () {
                $("#guest_inscription").validate({
                    submitHandler: function (formElement, e) {
                        $("#btnRegisterAsGuest").addLoader();
                        e.preventDefault();
                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: $(formElement).serialize()
                        }).done(function (result) {
                            $("#inscription_modal").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#btnRegisterAsGuest").removeLoader();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnRegisterAsGuest").removeLoader();
                        }).always(function () {
                            $("#btnRegisterAsGuest").removeLoader();
                        });
                    }
                });
            }
        },
        userInscription: {
            init: function () {
                $("#user_inscription").validate({
                    submitHandler: function (formElement, e) {
                        $("#btnRegisterAsUser").addLoader();
                        e.preventDefault();
                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: $(formElement).serialize()
                        }).done(function (result) {
                            $("#inscription_modal").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#btnRegisterAsUser").removeLoader();
                            window.location.href = currentPage;
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnRegisterAsUser").removeLoader();
                        }).always(function () {
                            $("#btnRegisterAsUser").removeLoader();
                        });
                    }
                });
            }
        },
        init: function () {
            this.userInscription.init();
            this.guestInscription.init();
        }
    };
    var modal = {
        inscription: {
            show: function () {
                $("#inscription_modal").modal("toggle");
            },
            clear: function () {
                if ($("#guest_inscription").length) {
                    $("#guest_inscription").validate().resetForm();
                }
                if ($("#user_inscription").length) {
                    $("#user_inscription").validate().resetForm();
                }
                $("#select_documentTypes").val(0).trigger("change");
                $("#btnRegisterToEvent").removeLoader();
            },
            events: function () {
                $("#btnInscription").on('click', function () {
                    modal.inscription.show();
                });

                $("#inscription_modal").on("hidden.bs.modal", function () {
                    modal.inscription.clear();
                });

                $("#inscription-form input[name='PhoneNumber']").keypress(function (event) {
                    if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                        event.preventDefault();
                    }
                }).on('paste', function (event) {
                    event.preventDefault();
                });
            },
            init: function () {
                this.events();
            }
        },
        init: function () {
            this.inscription.init();
        }
    };

    var select2 = {
        init: function () {
            this.documentTypes.init();
        },
        documentTypes: {
            init: function () {
                $("#select_documentTypes").select2();
            }
        },
    };

    var facebookBtn = {
        init: function () {
            $("#btnShareFacebook").on("click", function () {
                FB.ui({
                    display: 'popup',
                    method: 'share',
                    href: 'https://www.youtube.com/watch?v=2M-2BFS6Jxc',
                }, function (response) { });
            });
        }
    }

    return {
        init: function () {
            form.init();
            select2.init();
            modal.init();
/*            facebookBtn.init();*/
        }
    }
}();

$(function () {
    InitApp.init();
});