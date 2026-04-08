var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                //serverSide: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                ajax: {
                    url: "/reporte/alumnos-equivalencia/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.termId = $("#term_select").val();
                        data.facultyId = $("#faculty_select").val();
                        data.careerId = $("#career_select").val();
                        data.search = $("#search").val();
                    }
                },
                order: [[1, "asc"]],
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre completo",
                        data: "name"
                    },
                    {
                        title: "Carrera",
                        data: "career"
                    },
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Ciclo",
                        data: "academicYear"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var report = `/reporte/alumnos-equivalencia/reporte-pdf/${$("#term_select").val()}/${row.id}`.proto().parseURL();
                            return `<a href="${report}" class="btn btn-brand btn-sm m-btn m-btn--icon report" target="_blank"><span><i class="la la-file-text-o"></i><span> Reporte </span></span></a>`;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [{
                    text: 'Generar PDF',
                    action: function () {
                        $.fileDownload(`/reporte/alumnos-equivalencia/reporte/pdf`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    termId: $("#term_select").val(),
                                    facultyId: $("#faculty_select").val(),
                                    careerId: $("#career_select").val()
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {
                            console.log("entro");
                        })
                            .fail(function () { alert('Falló la descarga del archivo!'); })

                            .always(function () {
                                console.log("always");
                            });
                    }
                }]
            },
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);
            },
            load: function () {
                datatable.students.object.ajax.reload();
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
                            placeholder: "Seleccione una facultad",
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
                    datatable.students.load();

                });
            }
        },
        init: function () {
            select.term.init();
            select.faculty.init();
            select.career.init();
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
            //datatable.students.init();
            select.init();
            events.init();
        }
    };
}();

jQuery(document).ready(function () {
    //TermSelect.init();

    InitApp.init();
});