var InitApp = function () {
    var form = {
        object: $("#form").validate({
            rules: {
                UserName: {
                    required: true
                },
                Password: {
                    required: true,
                },
                ConfirmPassword: {
                    equalTo: "#Password",
                }
            },
            messages: {
                UserName: {
                    required: "Este campo es obligatorio.",
                },
                Password: {
                    required: "Este campo es obligatorio.",
                },
                ConfirmPassword: {
                    required: "Este campo es obligatorio.",
                    equalTo : "Las contraseñas deben ser iguales."
                }
            },
            submitHandler: function (form, e) {
                e.preventDefault();
                $.ajax({
                    url: $(form).attr("action"),
                    type: "POST",
                    data: $(form).serialize()
                }).done(function () {
                    location.href = `/Account/ResetPasswordConfirmation`;
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            }
        }),
    }
}();

