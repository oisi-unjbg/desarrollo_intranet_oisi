var InitApp = function () {
    var form = {
        object: $("#form").validate({
            rules: {
                Password: {
                    required: true,
                    minlength: 6,
                    maxlength: 100,

                },
                ConfirmPassword: {
                    equalTo: "#Password",
                    minlength: 6,
                    maxlength: 100
                }
            },
            submitHandler: function (form, e) {
                e.preventDefault();
                $.ajax({
                    url: $(form).attr("action"),
                    type: "POST",
                    data: $(form).serialize()
                }).done(function () {
                    location.href = `/Account/ResetPasswordConfirmation`.proto().parseURL();
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                })
            }
        }),
    }
}();

