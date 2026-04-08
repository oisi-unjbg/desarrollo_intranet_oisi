var InitApp = function () {

    var select = {
        admissionExams: {
            init: function () {
                $.ajax({
                    url: "/procesos-activos/examenes/get".proto().parseURL()
                }).done(function (data) {
                    $("#exam-select").empty();

                    $("#exam-select").select2({
                        placeholder: "Seleccione un examen",
                        data: data.items,
                    });
                });
            }
        },
    };

    var events = {
        validate: function () {
            var document = $("#search").val();

            if (document === "") {
                $("#info-portlet").addClass("m--hide");

                swal("Debe ingresar un documento", "Debe ingresar un documento de postulante primero.", "warning");
                return;
            }

            mApp.blockPage();

            $.ajax({
                type: "GET",
                url: `/admision/control-asistencia/buscar/${document}`.proto().parseURL(),
                data: {
                    examId: $("#exam-select").val(),
                }
            }).done(function (data) {
                $("#info-portlet").removeClass("m--hide");
                $("#document").val(data.document);
                $("#fullname").val(data.name);
                $("#application-term").val(data.applicationTerm);
                $("#admission-type").val(data.admissionType);
                $("#picture").attr('src', data.picture);

                var buttonHtml = ``;
                if (true) {
                    buttonHtml = `<a href='/admision/control-asistencia/imprimir/${document}?examId=${$("#exam-select").val()}' target='_blank' class='btn ml-1 btn-primary btn-sm m-btn--icon btn-answers'><i class='la la-print'></i>Imprimir control</a>`;
                }
                $('#info-options').html(buttonHtml);

            }).fail(function () {
                $("#info-portlet").addClass("m--hide");
                swal("Postulante no encontrado", "No se encontró un postulante con el documento indicado", "error");
            }).always(function () {
                mApp.unblockPage();
            });
        },
        init: function () {
            $("#btn-search").on("click", function () {
                events.validate();
            });

            $("#btn-print").on("click", function () {
                var $btn = $(this);
                var document = $("#document").val();

                $btn.addLoader();
                $.fileDownload(`/admision/control-asistencia/imprimir/${document}`.proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        examId: $("#exam-select").val(),
                    },
                    successCallback: function (url) {
                        $btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });
            });
        }
    }

    return {
        init: function () {
            select.admissionExams.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
});