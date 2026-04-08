var InitApp = function () {
    var login = {
        modal: {
            object: $("#modal_login"),
            events: {
                onShow: function () {
                    $("#enroll").click(function () {
                        login.modal.object.modal("show");
                    });
                },
                AsGuest: function () {
                    $("#btnAsGuest").click(function () {
                        location.href = `/publicaciones/responder/${$("#Id").val()}`;

                    });
                },
                login: function () {
                    $("#form_login").validate({
                        rules: {
                            UserName: {
                                required: true
                            },
                            Password: {
                                required: true
                            }
                        },
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            $("#form_login").find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                            var formData = new FormData(form);
                            $.ajax({
                                url: $("#form_login").attr("action"),
                                data: formData,
                                type: "POST",
                                contentType: false,
                                processData: false
                            })
                                .done(function (data) {
                                    location.href = `/postulante/formulario/${$("#Id").val()}`;
                                })
                                .fail(function (data) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        text: data.responseText
                                    });
                                }).
                                always(function () {
                                    $("#form_login").find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                                });
                        }
                    });
                },
                init: function () {
                    this.onShow();
                    this.AsGuest();
                    this.login();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.modal.init();
        }
    };
    return {
        init: function () {
            login.init();
        }
    };
}();

$(function () {
    InitApp.init();
});