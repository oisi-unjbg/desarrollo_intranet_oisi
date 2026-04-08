var InitApp = function () {

    var datatable = {
        requests: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: "/reporte/cruces-horario/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;

                        data.search = $("#search").val();
                        data.termId = $("#termId").val();
                        data.careerId = $('#careerId').val();
                        data.facultyId = $('#facultyId').val();
                        data.courseId = $('#courseId').val();
                    }
                },
                columns: [
                    {
                        data: "studentcode",
                        title: "Código",
                        orderable: false
                    },
                    {
                        data: "studentname",
                        title: "Estudiante",
                        orderable: false
                    },
                    {
                        data: "studentphone",
                        title: "Teléfono",
                        orderable: false
                    },
                    {
                        data: "studentemail",
                        title: "Correo",
                        orderable: false
                    },
                    {
                        data: "careercode",
                        title: "Cod. Escuela",
                        orderable: false
                    },
                    {
                        data: "careername",
                        title: "Escuela Profesional",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            return `<button data-id="${data.studentid}" class="btn btn-info btn-sm m-btn m-btn--icon btn-courses" title="Historial de Autoridad"><span><i class="la la-list"></i><span>Ver cruces</span></span></button>`;
                        }
                    },
                ],
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                this.object.on("click",
                    ".btn-courses",
                    function () {
                        var id = $(this).data("id");
                        coursesdatatable.load(id);
                    });
            },
            reload: function () {
                datatable.requests.object.ajax.reload();
            }
        }
    };

    var coursesdatatable = {
        load: function (id) {
            $("#courses_modal").modal("toggle");
            var url = `/reporte/cruces-horario/cursos?id=${id}`.proto().parseURL();

            url += `&termId=${$("#termId").val()}`;

            var newoptions = coursesdatatable.options;
            newoptions.ajax.url = url;
            if (coursesdatatable.object != null) {
                coursesdatatable.object.destroy();
            }
            coursesdatatable.object = $("#courses_table").DataTable(newoptions);
        },
        object: null,
        options: {
            serverSide: false,
            filter: false,
            lengthChange: false,
            paging: false,
            ajax: {
                url: `/reporte/cruces-horario/cursos?id={id}`.proto().parseURL(),
                type: "GET"
            },
            columns: [
                {
                    data: 'code',
                    title: 'Cod.',
                },
                {
                    data: "course",
                    title: "Curso",
                    orderable: true
                },
                {
                    data: 'section',
                    title: 'Grupo',
                },
                {
                    data: "intersection",
                    title: "Cruce"
                },
            ]
        },
    };

    var select = {
        terms: {
            init: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                })
                    .done(function (data) {
                        $("#termId").select2({
                            placeholder: "Seleccione un periodo",
                            data: data.items
                        });

                        $("#termId").val(data.selected).trigger("change");

                        datatable.requests.init();
                    });
            },
            events: function () {
                $("#termId").change(function () {
                    datatable.requests.reload();
                });
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: `/facultades/get`.proto().parseURL()
                })
                    .done(function (data) {
                        data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                        $("#facultyId").select2({
                            placeholder: "Seleccione una facultad",
                            data: data.items
                        });

                        select.faculty.events();
                    });
            },
            events() {
                $("#facultyId").change(function () {
                    datatable.requests.reload();

                    var id = $(this).val();
                    select.career.load(id);
                });
            }
        },
        career: {
            init: function () {
                $("#careerId").select2({
                    placeholder: "Seleccione una escuela",
                    disabled: true
                });

                this.onChange();
            },
            load: function (facultyId) {
                $("#careerId").empty();
                $("#courseId").empty();

                $.ajax({
                    url: `/facultades/${facultyId}/carreras/get`.proto().parseURL()
                })
                    .done(function (data) {
                        data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                        $("#careerId").select2({
                            placeholder: "Seleccione una escuela",
                            data: data.items,
                            disabled: false
                        });
                    });
            },
            onChange: function () {
                $("#careerId").on("change", function () {
                    datatable.requests.reload();

                    var id = $(this).val();
                    select.course.load(id);                    
                });
            }
        },
        course: {
            init: function() {
                $("#courseId").select2({
                    placeholder: "Seleccione un Curso",
                });

                $("#courseId").change(function () {
                    datatable.requests.reload();
                })
            },
            load: function(id) {
                $('#courseId').empty().select2();
                $.ajax({
                    url: `/carreras/${id}/cursos/get`.proto().parseURL()
                })
                    .done(function (data) {
                        data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });

                        $("#courseId").select2({
                            placeholder: "Seleccione un Curso",
                            data: data.items
                        });
                    });
            }
        },
        init: function () {
            this.terms.init();
            this.faculty.init();
            this.career.init();
            this.course.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.requests.reload();
            });
        }
    };

    return {
        init: function () {
            select.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});