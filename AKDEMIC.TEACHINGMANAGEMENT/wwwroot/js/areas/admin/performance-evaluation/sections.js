var sections = function () {
    var academicDepartmentId = $("#AcademicDepartmentId").val();
    var evaluationId = $("#EvaluationId").val();

    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/evaluacion-desempenio/get-secciones",
                    type: "GET",
                    data: function (data) {
                        data.evaluationId = evaluationId;
                        data.academicDepartmentId = academicDepartmentId;
                        //data.curriculumId = $("#curriculum_select").val();
                        data.searchvalue = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Curso",
                        orderable: false
                    },
                    {
                        data: "code",
                        orderable: false,
                        title: "Sección"
                    },
                    {
                        title: "Encuestas Pendientes",
                        data: "remaining",
                        orderable: false
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#sections-datatable").DataTable(this.options);
            }
        },
        init: function () {
            this.report.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };

    //var select = {
    //    curriculum: {
    //        load: function () {
    //            $.ajax({
    //                url: `/planes-estudio/v2/programas-academicos/get?careerId=${careerId}`,
    //                type: "GET"
    //            })
    //                .done(function (e) {
    //                    e.unshift({ id: "", text: "Todos" });
    //                    $("#curriculum_select").select2({
    //                        placeholder: "Seleccionar plan de estudio",
    //                        allowClear :true,
    //                        data: e
    //                    });
    //                });
    //        },
    //        events: {
    //            onChange: function () {
    //                $("#curriculum_select").on("change", function () {
    //                    datatable.report.reload();
    //                });
    //            },
    //            init: function () {
    //                this.onChange();
    //            }
    //        },
    //        init: function () {
    //            this.load();
    //            this.events.init();
    //        }
    //    },
    //    init: function () {
    //        this.curriculum.init();
    //    }
    //};

    return {
        init: function () {
            //select.init();
            datatable.init();
            events.init();
        }
    };
}();

$(() => {
    sections.init();
});