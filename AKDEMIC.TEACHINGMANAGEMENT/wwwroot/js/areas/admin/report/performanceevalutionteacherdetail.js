var report = function () {

    var TeacherId = $("#TeacherId").val();
    var TermId = $("#TermId").val();
    var EvaluationId = $("#PerformanceEvaluationId").val();

    var select = {
        course: {
            load: function () {
                $.ajax({
                    url: `/cursos-de-docente/get?teacherId=${TeacherId}&termId=${TermId}`
                })
                    .done(function (e) {
                        $("#course_select2").select2({
                            data: e,
                            placeholder: "Seleccionar curso"
                        }).trigger("change");
                    });
            },
            events: {
                onChange: function () {
                    $("#course_select2").on("change", function () {
                        var id = $(this).val();
                        select.sections.load(id);
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        sections: {
            load: function (courseId) {
                $.ajax({
                    url: `/secciones-por-curso/${courseId}/docente/${TeacherId}?termId=${TermId}`
                })
                    .done(function (e) {
                        $("#section_select2").empty();
                        $("#section_select2").select2({
                            data: e,
                            placeholder: "Seleccionar sección"
                        }).trigger("change");
                    });
            },
            events: {
                onChange: function () {
                    $("#section_select2").on("change", function () {
                        var id = $(this).val();

                        mApp.block("#detailed_by_section", {
                            message: "Cargando detalles..."
                        });

                        $.ajax({
                            url: `/admin/reportes/satisfaccion-docente/${TeacherId}/evaluacion/${EvaluationId}/detalle/${id}`,
                            type: "GET",
                            dataType : "HTMl"
                        })
                            .done(function (e) {
                                $("#detailed_by_section").html(e);
                            });
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            select.course.init();
            select.sections.init();
        }
    };

    var events = {
        onPdf: function () {
            $("#export_pdf").on("click", function () {
                var sectionId = $("#section_select2").val();
                var url = `/admin/reportes/satisfaccion-docente/${TeacherId}/evaluacion/${EvaluationId}/detalle/${sectionId}/pdf`;
                window.open(url, "_blank");
            })

            $("#export_excel").on("click", function () {
                var sectionId = $("#section_select2").val();
                var url = `/admin/reportes/satisfaccion-docente/${TeacherId}/evaluacion/${EvaluationId}/detalle/${sectionId}/excel`;
                window.open(url, "_blank");
            })
        },
        init: function () {
            this.onPdf();
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    };

}();

$(() => {
    report.init();
});