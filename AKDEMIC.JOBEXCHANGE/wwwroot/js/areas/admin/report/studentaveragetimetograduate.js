var InitApp = function () {
    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/reportes/repote-promedio-semestres-plan/datatable".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.careerId = $("#careers").val();
                        data.termId = $("#graduationTerms").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Escuela Profesional",
                        data: "careerName"
                    },
                    {
                        title: "Periodo de Graduación",
                        data: "graduationTermName"
                    },
                    {
                        title: "Plan Curricular",
                        data: "curriculumCode"
                    },
                    {
                        title: "Ciclos del Plan",
                        data: "curriculumAcademicYears"
                    },
                    {
                        title: "Promedio de Periodos",
                        data: "studentTerms"
                    }
                ],
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#data-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }
            }
        }
    };
    var select2 = {
        init: function () {
            this.careers.init();
            this.terms.init();
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: `/carreras/get`
                }).done(function (result) {
                    $("#careers").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#careers").on("change", function () {
                    datatable.report.reload();
                });
            }
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: `/periodos/actual/get`
                }).done(function (result) {
                    $("#graduationTerms").select2({
                        data: result.items
                    });

                    if (result.selected != null) {
                        $("#graduationTerms").val(result.selected).trigger("change", [true]);
                    }
                });
            },
            events: function () {
                $("#graduationTerms").on("change", function (e, state) {
                    //Si estado es True , estamos haciendo el cambio por código , estamos inicializando
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    //Si estado es falso , cambio por UI
                    datatable.report.reload();
                });
            }
        }
    };


    return {
        init: function () {
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
});
