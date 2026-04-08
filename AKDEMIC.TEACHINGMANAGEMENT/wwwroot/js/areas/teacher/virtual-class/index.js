var InitApp = function () {

    var datatable = {
        vcs: {
            object: null,
            options: {
                ajax: {
                    url: `/docente/clases-virtuales/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {

                        data.termId = $("#termId").val();
                        data.startQ = $("#start").val();
                        data.endQ = $("#end").val();
                        data.courseId = $("#select_course").val();
                        data.sectionId = $("#select_section").val();

                        for (var i = 0; i < data.columns.length; i++) {
                            delete data.columns[i].search;
                            delete data.columns[i].orderable;
                            delete data.columns[i].searchable;
                        }
                    }
                },
                pageLength: 10,
                ordering: false,
                columns: [
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "section",
                        title: "Grupo"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "start",
                        title: "Inicio"
                    },
                    {
                        data: "end",
                        title: "Fin"
                    },
                    {
                        data: null,
                        title: "Asistencia",
                        render: function (data) {
                            return `<a href="/docente/clases-virtuales/videoconferencias/asistencia/${data.id}" target="_blank" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only"><i class="la la-download"></i></a>`;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function (e, dt, node, config) {
                            var termId = $("#termId").val();
                            var startQ = $("#start").val();
                            var endQ = $("#end").val();
                            var courseId = $("#select_course").val();
                            var sectionId = $("#select_section").val();

                            window.location.href = `/docente/clases-virtuales/get-excel?termId=${termId}&startQ=${startQ}&endQ=${endQ}&courseId=${courseId}&sectionId=${sectionId}`;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.vcs.object == null) {
                    datatable.vcs.object = $("#data-table").DataTable(datatable.vcs.options);
                } else {
                    datatable.vcs.object.ajax.reload();
                }
            }
        }
    };

    var events = function () {
        $("#termId").select2();

        $("#start").datepicker();
        $("#end").datepicker();

        $.ajax({
            url: `/docente/clases-virtuales/periodos`.proto().parseURL()
        }).then(function (data) {

            $("#termId").select2({
                data: data.items
            });

            var termid = $("#termId").val();
            select2.course.load(termid);

            $("#termId").on("change", function (e) {
                var id = $(this).val();
                select2.course.load(id);
            });

            $("#start").on("change", function (e) {
                datatable.vcs.reload();
            });

            $("#end").on("change", function (e) {
                datatable.vcs.reload();
            });
        });
    };

    var select2 = {
        course: {
            load: function (termId) {
                $.ajax({
                    url: `/cursos-de-docente/get?termId=${termId}`,
                    type : "GET"
                })
                    .done(function (e) {
                        e.unshift({ id: '0', text: "Todos" });
                        $("#select_course").empty();
                        $("#select_course").select2({
                            data: e,
                            placeholder: "Seleccionar curso"
                        }).trigger("change");
                    })
            },
            init: function () {
                $("#select_course").on("change", function () {
                    var courseId = $(this).val();
                    select2.section.load(courseId);
                })
            }
        },
        section: {
            load: function (courseId) {

                $("#select_section").empty();

                if (courseId == "" || courseId == null || courseId == "0") {
                    $("#select_section").select2({
                        disabled: true
                    }).trigger("change");
                } else {
                    $.ajax({
                        url: `/secciones-por-curso/${courseId}/periodo/${$("#termId").val()}`,
                        type: "GET"
                    })
                        .done(function (e) {
                            $("#select_section").select2({
                                data: e,
                                disabled: false
                            }).trigger("change");
                        })
                }
            },
            init: function () {
                $("#select_section").on("change", function () {
                    var courseId = $(this).val();
                    datatable.vcs.reload();
                })
            }
        },
        init: function () {
            select2.course.init();
            select2.section.init();
        }
    }

    return {
        init: function () {
            events();
            select2.init();
        },
        reload: function () {
            datatable.vcs.reload();
        }
    }
}();

$(function () {
    InitApp.init();
});