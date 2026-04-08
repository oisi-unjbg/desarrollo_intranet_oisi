var InitApp = function () {

    var datatable = {
        rectifications: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/rectificaciones/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;

                    data.search = $("#search").val();
                    data.term = $("#select_term").val();
                    data.faculty = $("#faculty_select").val();
                    data.career = $("#career_select").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        data: "code",
                        title: "Código"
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
                        title: "Observaciones",
                        orderable: false,
                        render: function (data) {
                            return `<button class="btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only btn-observations" data-obs="${data.proto().encode()}" title="Observaciones"><i class="la la-eye"></i></button>`;
                        }
                    },                   
                    {
                        title: "Descargar",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            if (!data.hasFile) {
                                return "---";
                            }
                            var url = `/admin/matricula/observaciones/${data.id}/descargar`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon" download><span><i class="la la-download"></i><span> Descargar </span></span></a>`;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                this.object.on("click", ".btn-observations", function () {

                    var object = $(this).data("obs");
                    object = object.proto().decode();

                    var info = object.observations;
                    $("#rectification-observations").html(info);
                    $("#observations-modal").modal("toggle");
                });
            },
            reload: function () {
                this.object.ajax.reload();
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

                    datatable.rectifications.init();

                    $("#select_term").on("change", function (e) {
                        datatable.rectifications.reload();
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

                    datatable.rectifications.reload();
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
                    datatable.rectifications.reload();
                });
            }
        },
        init: function () {
            select.faculty.init();
            select.career.init();

            select.term.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.rectifications.reload();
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