var TutoringConstancy = function () {

    var select2 = {
        init: function () {
            this.terms.init();
            this.tutors.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items,
                        placeholder: "Período",
                        minimumResultsForSearch: -1
                    });
                    if (result.selected) {
                        $("#term_filter").val(result.selected).trigger("change");
                    }
                    $("#term_filter").trigger("change");
                });
            }
        },
        tutors: {
            init: function () {
                $.ajax({
                    url: "/api/tutores/propios/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-tutors").select2({
                        data: result.items,
                        placeholder: "Tutor"
                    });
                });
            }
        }
    };

    var events = {
        init: function () {
            $("#btnDownload").on("click",
                function () {
                    let id = $("#Edit_Id").val();
                    var btn = $(this);
                    btn.addLoader();
                    $.fileDownload(`/tutorado/constancias/constancia?termId=${$("#term_filter").val()}&tutorId=${$("#tutor_filter").val()}`.proto().parseURL())
                    .always(function () {
                        btn.removeLoader();
                    })
                        .done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function (e) {
                            toastr.error("No cumple los requisitos mínimos para generar la constancia.", _app.constants.toastr.title.error);
                            if (e != null) $("#alert-text").html("No cumple los requisitos mínimos para generar la constancia.");
                            else $("#alert-text").html(_app.constants.toastr.message.error.task);
                            $("#m-form_alert").removeClass("m--hide").show();
                        });
                });
        }
    }

    return {
        init: function () {
            events.init();
            select2.init();
        }
    }
}();

$(function () {
    TutoringConstancy.init();
});