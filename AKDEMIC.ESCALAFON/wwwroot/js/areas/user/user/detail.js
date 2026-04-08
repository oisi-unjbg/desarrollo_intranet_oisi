var InitApp = function () {

    var form = {
        edit: function () {
            $("#btnSave").addLoader();
            $.ajax({
                url: "/user/usuarios/editar",
                type: "POST",
                data: {
                    email: $("#Email").val(),
                    phoneNumber: $("#PhoneNumber").val(),
                    phoneNumber2: $("#PhoneNumber2").val(),
                    address: $("#Address").val(),
                },
            }).done(function () {
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            }).fail(function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
                $("#btnSave").removeLoader();
            }).always(function () {
                $("#btnSave").removeLoader();
            });
        },
        events: function () {
            $("#btnSave").on("click", function () {
                form.edit();
            });
        },
        init: function () {
            this.events();
        }
    };

    var events = {
        init: function () {
            $("#PhoneNumber").keypress(function (event) {
                if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                    event.preventDefault();
                }
            }).on('paste', function (event) {
                event.preventDefault();
            });
            $("#PhoneNumber2").keypress(function (event) {
                if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                    event.preventDefault();
                }
            }).on('paste', function (event) {
                event.preventDefault();
            });

        }
    };

    return {
        init: function () {
            form.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
});
