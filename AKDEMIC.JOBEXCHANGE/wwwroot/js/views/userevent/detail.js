var InitApp = function () {
    var currentPage = window.location.href;
    var form = {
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
        }
    };
   

    return {
        init: function () {
            form.init();
        }
    }
}();

$(function () {
    InitApp.init();
});