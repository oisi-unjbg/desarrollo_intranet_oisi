var InitApp = function () {
    var report = {
        init: function () {
            this.events();
        },
        downloadConstancy: function (id) {
            $("#btnDownloadConstancy").addLoader();
            $.fileDownload(`/encuesta-laboral-egresados/${id}/imprimir-pdf`.proto().parseURL(), {
                httpMethod: "GET",
            }).done(function () {
                $("#btnDownloadConstancy").removeLoader();
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            }).fail(function (e) {
                $("#btnDownloadConstancy").removeLoader();
                var responseText = e;
                if (responseText != "undefined") {
                    toastr.error(responseText, _app.constants.toastr.title.error);
                } else {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                }
            });
        },
        events: function () {
            $("#btnDownloadConstancy").on("click", function () {
                var studentGraduatedSurveyId = $(this).data("id");
                report.downloadConstancy(studentGraduatedSurveyId);
            })
        }
    };


    return {
        init: function () {
            report.init();
        }
    };

}();

$(function () {
    InitApp.init();
})