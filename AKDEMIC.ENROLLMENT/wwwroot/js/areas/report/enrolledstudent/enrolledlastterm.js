var index = function () {
    var datatable = {
        object : null,
        options: {
            ajax: {
                url: "/reporte/matricula-alumnos/ultimo-periodo-get".proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    delete data.columns;
                    data.facultyId = $("#faculty_select").val();
                    data.careerId = $("#career_select").val();
                    data.searchValue = $("#search").val();
                }
            },
            columns: [
                {
                    data: "code",
                    title: "Cod. Estudiante"
                },
                {
                    data: "name",
                    title: "Estudiante"
                },
                {
                    data: "career",
                    title: "Carrera"
                },
                {
                    data: "faculty",
                    title: "Facultad"
                },
                {
                    data: "academicYear",
                    title: "Ciclo"
                },
                {
                    data: "type",
                    title: "Tipo"
                }
            ],
        },
        reload: function () {
            this.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);
        }
    }

    var select = {
        faculty: {
            load: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    select.career.init();
                });
            },
            onChange: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        datatable.reload();

                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una facultad",
                            disabled: true
                        });
                    } else {
                        datatable.reload();
                        select.career.load($("#faculty_select").val());
                    }
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        career: {
            load: function (facultyId) {
                $.ajax({
                    url: `/facultades/${facultyId}/carreras/get`.proto().parseURL()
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
            onChange: function () {
                $("#career_select").on("change", function () {
                    datatable.reload();
                });
            },
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });
                this.onChange();
            }
        },
        init: function () {
            this.faculty.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            select.init();
        }
    }
}();

$(() => {
    index.init();
});