var InitApp = function () {
    var SurveyUserId = $("#questions").data("id");
    console.log(SurveyUserId);
    var Survey = {       
        load: function () {
            mApp.block("#questions");
            $.ajax({
                url: `/alumno/informes/encuestas/${SurveyUserId}/preguntas`.proto().parseURL()
            }).done(function (data) {
                $("#questions").html(data);
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#questions");
            });
        },
        init: function () {
            Survey.load();
        }
    };
    return {
        init: function () {
            Survey.init();
        }
    }
}();
$(function () {
    InitApp.init();
});