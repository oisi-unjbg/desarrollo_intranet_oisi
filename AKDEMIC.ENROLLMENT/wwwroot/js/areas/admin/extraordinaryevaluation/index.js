var InitApp = function () {

    var datatable = {
        requests: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/evaluacion-extraordinaria/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;

                    data.search = "";
                    data.term = $("#term_select").val();
                    data.faculty = $("#faculty_select").val();
                    data.career = $("#career_select").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "code",
                        title: "Código",
                        width: "150px"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: null,
                        title: "Estado",
                        className: "text-center",
                        render: function (row) {
                            if (row.approved) {
                                return `<span class="m-badge m-badge--success m-badge--wide"> Aprobado </span>`;
                            }
                            return `<span class="m-badge m-badge--danger m-badge--wide"> Desaprobado </span>`;
                        }
                    },
                    {
                        data: "date",
                        title: "F. Solicitud"
                    }
                ]
            }),

            init: function () {
                datatable.requests.object = $("#students_table").DataTable(datatable.requests.options);
            },
            reload: function () {
                datatable.requests.object.ajax.reload();
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term_select").val(data.selected);
                        $("#term_select").trigger("change.select2");
                    }

                    datatable.requests.init();

                    $("#term_select").on("change", function (e) {
                        datatable.requests.reload();
                    });
                });
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    select.faculty.events();
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una facultad",
                            disabled: true
                        });
                    } else {
                        select.career.load($("#faculty_select").val());
                    }

                    datatable.requests.reload();
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });
                select.career.events();
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    datatable.requests.reload();
                });
            }
        },
        init: function () {
            select.term.init();
            select.faculty.init();
            select.career.init();
        }
    };

    return {
        init: function () {
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});