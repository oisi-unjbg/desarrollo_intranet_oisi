var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/matricula/alumnos/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;

                    data.search = $("#search").val();
                    data.term = $("#select_term").val();
                    data.faculty = $("#faculty_select").val();
                    data.career = $("#career_select").val();
                    data.type = $("#type_select").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "academicProgram",
                        title: "Programa"
                    },
                    {
                        data: "academicYear",
                        title: "Ciclo"
                    },
                    {
                        data: "credits",
                        title: "Créditos",
                        orderable: false
                    },
                    {
                        data: "type",
                        title: "Estado",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Detalle",
                        orderable: false,
                        width: "170",
                        render: function (row) {
                            var data = $("#select_term").select2("data")[0];
                            var active = data.active;

                            var html = "";

                            if (active) {
                                var edit = `/admin/matricula/alumno/editar/${row.id}`.proto().parseURL();
                                html = html + `<a href="${edit}" class="btn btn-primary btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a> `;
                            }

                            var report = `/admin/matricula/reporte/${row.id}/${$("#select_term").val()}`.proto().parseURL();
                            html = html + `<a href="${report}" class="btn btn-brand btn-sm m-btn m-btn--icon report"><span><i class="la la-file-text-o"></i><span> Ficha </span></span></a>`;

                            return html;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });

                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#select_term").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#select_term").val(data.selected);
                        $("#select_term").trigger("change.select2");
                    }

                    //StudentTable.loadTable($("#select_term").val());

                    datatable.students.init();

                    $("#select_term").on("change", function (e) {
                        datatable.students.reload();
                    });
                });
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: "/facultades/get".proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    select.career.events();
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
                        //console.log(facultyId);
                        select.career.load($("#faculty_select").val());
                    }

                    datatable.students.reload();
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });
            },
            load: function (faculty) {

                $("#career_select").empty();

                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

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
                    datatable.students.reload();
                });
            }
        },
        type: {
            init: function () {
                $.ajax({
                    url: "/alumno/tipos/v2/get".proto().parseURL()
                }).done(function (data) {
                    $("#type_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    $("#type_select").on("change", function () {
                        datatable.students.reload();
                    });
                });
            }
        },
        init: function () {
            select.faculty.init();
            select.career.init();
            select.type.init();

            select.term.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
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

var Search = function () {
    var select = {
        search: {
            init: function () {
                $("#search").select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    ajax: {
                        delay: 1000,
                        url: "/admin/matricula/buscar".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });

                $("#btn-search").on("click", function () {
                    var id = $("#search").val();
                    if (id == "") {
                        swal("Seleccione un estudiante", "Debe buscar y seleccionar un estudiante primero", "warning");
                        return false;
                    }
                    window.location.href = `/admin/matricula/alumno/editar/${id}`.proto().parseURL();
                });
            }
        }
    };

    return {
        init: function () {
            select.search.init();
        }
    };
}();


$(function () {
    //InitApp.init();

    Search.init();
});