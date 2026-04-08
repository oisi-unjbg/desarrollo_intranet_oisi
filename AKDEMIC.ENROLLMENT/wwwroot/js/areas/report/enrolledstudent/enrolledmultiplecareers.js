var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                bInfo: true,
                serverSide: false,
                //columnDefs: [
                //    { "orderable": false, "targets": [] }
                //],
                ajax: {
                    url: "/reporte/matricula-alumnos/matriculados-dos-escuelas/alumnos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.term = $("#term_select").val();
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                        data.year = $("#year_select").val();
                        //data.type = $("#type_select").val();
                        data.cycle = $("#cycle_select").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Documento",
                        width: "50px"
                    },
                    {
                        title: "Estudiante",
                        data: "name"
                    },
                    {
                        title: "Matriculas",
                        data: "careers"
                    },
                    //{
                    //    title: "Escuelas matriculadas",
                    //    data: "description"
                    //},                 
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            return `<button data-document="${data.code}" class="btn btn-info btn-sm m-btn m-btn--icon btn-careers"><span><i class="la la-list"></i><span>Ver escuelas</span></span></button>`;

                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            $.fileDownload(`/reporte/matricula-alumnos/matriculados-dos-escuelas/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        term: $("#term_select").val(),
                                        faculty: $("#faculty_select").val(),
                                        career: $("#career_select").val(),
                                        year: $("#year_select").val(),
                                        cycle: $("#cycle_select").val()
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                });
                        }
                    }
                ]
            },
            init: function () {
                datatable.students.object = $("#students_table").DataTable(datatable.students.options);

                datatable.students.object.on("click", ".btn-careers", function () {
                    var document = $(this).data("document");
                    datatable.careers.load(document);
                });
            },
            load: function () {
                datatable.students.object.ajax.reload();
            }
        },
        careers: {
            object: null,
            options: {
                serverSide: false,
                paging: false,
                ordering: false,
                ajax: {
                    //url: `/reporte/matricula-alumnos/matriculados-dos-escuelas/${document}/carreras`.proto().parseURL(),
                    type: "GET",
                    dataSrc: "",
                    data: function (data) {
                        data.term = $("#term_select").val();
                    }
                },
                orderable: [],
                columns: [
                    {
                        title: "#",
                        data: "number"
                    },
                    {
                        title: "Alumno",
                        data: "code"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Cred.",
                        data: "credits"
                    }
                ]
            },
            load: function (document) {
                $("#careers-modal").modal("toggle");
                var url = `/reporte/matricula-alumnos/matriculados-dos-escuelas/${document}/carreras`.proto().parseURL();

                var newoptions = datatable.careers.options;
                newoptions.ajax.url = url;
                if (datatable.careers.object != null) {
                    datatable.careers.object.destroy();
                }
                datatable.careers.object = $("#careers-table").DataTable(newoptions);
            }
        },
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

                    datatable.students.init();

                    $("#term_select").on("change", function (e) {
                        datatable.students.load();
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

                    select.career.events();
                    select.faculty.events();

                    //table.load(null, null);
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        datatable.students.load();

                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una Escuela",
                            disabled: true
                        });
                    } else {
                        console.log(facultyId);
                        datatable.students.load();
                        select.career.load($("#faculty_select").val());
                    }
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una Escuela"
                });
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una Escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    datatable.students.load();
                });
            }
        },
        type: {
            init: function () {
                $.ajax({
                    url: ("/alumno/tipos/v2/get").proto().parseURL()
                }).done(function (data) {
                    $("#type_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    select.type.events();
                });
            },
            events: function () {
                $("#type_select").on("change", function () {
                    datatable.students.load();
                });
            }
        },
        cycle: {
            init: function () {
                $("#cycle_select").select2({
                    minimumResultsForSearch: 10
                }).on("change", function () {
                    datatable.students.load();
                });
            }
        },
        init: function () {
            select.term.init();
            select.faculty.init();
            select.career.init();
            select.type.init();
            select.cycle.init();
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.load();
            });
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

jQuery(document).ready(function () {
    InitApp.init();
});