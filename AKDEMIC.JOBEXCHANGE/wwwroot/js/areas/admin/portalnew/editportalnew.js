var InitApp = function () {
    var datePickers = {
        init: function () {
            $("#PublishDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });
        }
    };

    var formNews = {
        events: function () {
            $("#edit-form").validate({
                submitHandler: function (form, e) {
                    e.preventDefault();
                    $("#btnSave").addLoader();
                    let formData = new FormData(form);
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: formData,
                        processData: false,
                        contentType: false
                    }).always(function () {
                        $("#btnSave").removeLoader();
                    }).done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#btnSave").removeLoader();
                        window.location.href = "/admin/noticias";
                    }).fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                    });
                }
            });
        },
        init: function () {
            this.events();
        }
    };

    return {
        init: function () {
            datePickers.init();
            formNews.init();
        }
    }
}();

$(function () {
    InitApp.init();
});
