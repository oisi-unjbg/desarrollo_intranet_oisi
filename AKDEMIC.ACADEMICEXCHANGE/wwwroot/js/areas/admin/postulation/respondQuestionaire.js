var InitApp = function () {
    var questionnaireByUserId = $("#QuestionnaireByUserId").val();
    var FormSurvey = {
        load: function () {
            mApp.block("#questions");
            $.ajax({
                url: `/admin/postulantes/respuestas/${questionnaireByUserId}/get`.proto().parseURL()
            }).done(function (data) {
                $("#questions").html(data);
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#questions");
                $('.btn-send, .btn-cancel').show();

                //VALIDAR FORMULARIO AQUI 
                $('.form-text-input').each(function () {
                    $(this).rules("add",
                        {
                            required: true
                        })
                });
                $('.form-checkbox-input').each(function () {
                    $(this).rules("add",
                        {
                            required: true
                        })
                });
                $('.form-radio-input').each(function () {
                    $(this).rules("add",
                        {
                            required: true
                        })
                });
                ///
            });
        },
        init: function () {
            FormSurvey.load();
        }
    };


    var events = {
        Accept: function () {
            $("#accept").click(function () {
                var data = {
                    questionnaireByUserId: questionnaireByUserId
                };

                $("#accept").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                $.ajax({
                    url: "/admin/postulantes/aceptar-postulante",
                    data: data,
                    type : "POST"
                })
                    .done(function (data) {
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Solicitud respondida correctamente.",
                            confirmButtonText: "Aceptar"
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                window.location.reload();
                            }
                        });
                    })
                    .fail(function (e) {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Aceptar",
                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                        });
                    })
                    .always(function () {
                        $("#accept").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);

                    });
            });
        },
        Rejected: function () {
            $("#reject").click(function () {
                var data = {
                    questionnaireByUserId: questionnaireByUserId
                };

                $("#reject").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                $.ajax({
                    url: "/admin/postulantes/rechazar-postulante",
                    data: data,
                    type :"POST"
                })
                    .done(function (data) {
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Solicitud respondida correctamente.",
                            confirmButtonText: "Aceptar"
                        }).then(function (isConfirm) {
                            if (isConfirm.value) {
                                window.location.reload();
                            }
                        });
                    })
                    .fail(function (e) {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Aceptar",
                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                        });
                    })
                    .always(function () {
                        $("#reject").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    });
            });
        },
        init: function () {
            this.Accept();
            this.Rejected();
        }
    };

    return {
        init: function () {
            FormSurvey.init();
            events.init();
        }
    };
}();
$(function () {
    InitApp.init();
});