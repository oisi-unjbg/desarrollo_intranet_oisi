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
                    url: "/reporte/alumnos-sin-pago/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.termId = $("#term_select").val();
                        data.facultyId = $("#faculty_select").val();
                        data.careerId = $("#career_select").val();
                        data.academicProgramId = $("#program_select").val();
                    }
                },
                order: [[6, "asc"]],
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
                        title: "Nro. Documento",
                        data: "document"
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
                        title: "F. Ingreso",
                        orderable: false,
                        data: "date"
                    },
                    {
                        title: "Deuda",
                        data: "debt",
                        render: function (data) {
                            return `S/ ${data}`;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            return `<button data-id="${data.userId}" class="btn btn-success btn-sm m-btn m-btn--icon btn-history" title="Conceptos"><span><i class="la la-history"></i><span>Detalle</span></span></button>`;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [{
                    text: 'Pdf',
                    action: function () {
                        $.fileDownload(`/reporte/alumnos-sin-pago/reporte/pdf`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    termId: $("#term_select").val(),
                                    facultyId: $("#faculty_select").val(),
                                    careerId: $("#career_select").val(),
                                    academicProgramId: $("#program_select").val()
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {
                            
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

                datatable.students.object.on("click",
                    ".btn-history",
                    function () {
                        var id = $(this).data("id");
                        history.load(id);
                    });
            },
            load: function () {
                datatable.students.object.ajax.reload();
            }
        }
    };

    var history = {
        load: function (id) {
            $("#history_modal").modal("toggle");
            var url = `/reporte/alumnos-sin-pago/detalle?userId=${id}`.proto().parseURL();
            var newoptions = history.options;
            newoptions.ajax.url = url;
            if (history.object != null) {
                history.object.destroy();
            }
            history.object = $("#history_table").DataTable(newoptions);
        },
        object: null,
        options: {
            serverSide: false,
            filter: false,
            lengthChange: false,
            //pageLength: 50,
            paging: false,
            ajax: {
                url: `/reporte/alumnos-sin-pago/detalle?userId={id}`.proto().parseURL(),
                type: "GET"
            },
            columns: [
                {
                    data: "code",
                    title: "Código"
                },
                {
                    data: "description",
                    title: "Descripción"
                },
                {
                    data: 'amount',
                    title: 'Monto',
                    render: function (data) {
                        return `S/ ${data}`;
                    }
                },
            ]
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

                    select.program.events();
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

                    var careerId = $("#career_select").val();

                    if (careerId === _app.constants.guid.empty) {
                        $("#program_select").empty();
                        $("#program_select").select2({
                            placeholder: "Seleccione una escuela",
                            disabled: true
                        });

                        datatable.students.load();                      
                    } else {
                        datatable.students.load();
                        select.program.load(careerId);
                    }
                });
            }
        },
        program: {
            init: function () {
                $("#program_select").select2({
                    placeholder: "Seleccione una facultad"
                });
            },
            load: function (career) {
                $.ajax({
                    url: `/carrera/${career}/programas-academicos/get`.proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#program_select").empty();

                    $("#program_select").select2({
                        placeholder: "Seleccione un programa",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#program_select").on("change", function () {
                    datatable.students.load();
                });
            }
        },
        init: function () {
            select.term.init();
            select.faculty.init();
            select.career.init();
            select.program.init();
        }
    };

    return {
        init: function () {
            //datatable.students.init();
            select.init();
        }
    };
}();

jQuery(document).ready(function () {
    //TermSelect.init();

    InitApp.init();
});