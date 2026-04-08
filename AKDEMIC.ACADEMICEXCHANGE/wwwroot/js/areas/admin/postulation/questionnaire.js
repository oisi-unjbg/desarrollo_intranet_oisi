var questionnaire = function () {

    var events = {
        loadQuestionnaire: function () {
            mApp.block("#questionnaire_section", {
                message: "Cargando Respuestas..."
            });

            $.ajax({
                url: `/admin/postulaciones/respuestas/${$("#postulationId").val()}/get`.proto().parseURL()
            }).done(function (data) {
                $("#questionnaire_section").html(data);
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#questionnaire_section");
            });
        },
        init: function () {
            this.loadQuestionnaire();
        }
    };

    return {
        init: function () {
            events.init();
        }
    };
}();

$(function () {
    questionnaire.init();
});