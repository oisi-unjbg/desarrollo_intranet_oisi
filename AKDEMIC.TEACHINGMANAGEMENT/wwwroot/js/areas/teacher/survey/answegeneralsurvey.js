var InitApp = function () {
    var SurveyUserId = $("#SurveyUserId").val();
    var formId = "#survey-form";
    var FormSurvey = {
        create: {
            object: $("#survey-form").validate({
                submitHandler: function (form, e) {
                    e.preventDefault();
                    mApp.blockPage();
                    var data = $(form).serialize();
                    $(`${formId} input`).attr("disabled", true);
                    $(".btn-send").addLoader();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: data
                    }).always(function () {
                        mApp.unblockPage();
                        $(".btn-send").removeLoader();
                    }).done(function () {
                        $("#survey-form button").hide();
                        toastr.success("Encuesta enviada satisfactoriamente", _app.constants.toastr.title.success);
                    }).fail(function (e) {
                        $(`${formId} input`).attr("disabled", false);
                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                    });
                }
            })
        },
        load: function () {
            mApp.block("#questions");
            $.ajax({
                url: `/teacher/encuestas/generales/${SurveyUserId}/preguntas`.proto().parseURL()
            }).done(function (data) {
                $("#questions").html(data);
                $("#btnSend").prop('disabled', false);
                $("#btnCancel").prop('disabled', false);
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#questions");
            });
        },
        init: function () {
            FormSurvey.load();
            FormSurvey.events();
        },
        events: function () {
            $("#btnCancel").on('click', function (e) {
                location.href = `/alumno/informes/encuestas`.proto().parseURL();
            });
        }
    };
    return {
        init: function () {
            $("#btnSend").prop('disabled', true);
            $("#btnCancel").prop('disabled', true);
            FormSurvey.init();
        }
    }
}();
$(function () {
    InitApp.init();
});