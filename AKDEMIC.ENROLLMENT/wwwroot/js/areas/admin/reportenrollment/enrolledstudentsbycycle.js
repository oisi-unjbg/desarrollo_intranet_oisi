var enrolledStudents = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                type: "GET",
                dataType: "JSON",
                url: `/admin/reporte_matriculados/getEnrolledByCycle`.proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.termId = $("#term_select").val();
                    data.facultyId = $("#faculty_select").val();
                }
            },
            pageLength: 100,
            columns: [
                {
                    data: "faculty",
                    orderable: false,
                    title: "Facultad"
                },
                {
                    data: "career",
                    orderable: false,
                    title: "Escuela Profesional"
                },
                //{
                //    data: "academicProgram",
                //    orderable: false,
                //    title: "Programa Académico"
                //},
                {
                    data: null,
                    orderable: false,
                    title: "SS",
                    render: function (row) {
                        return "";
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-01",
                    render: function (row) {
                        return row.academicYears[0].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-02",
                    render: function (row) {
                        return row.academicYears[1].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-03",
                    render: function (row) {
                        return row.academicYears[2].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-04",
                    render: function (row) {
                        return row.academicYears[3].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-05",
                    render: function (row) {
                        return row.academicYears[4].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-06",
                    render: function (row) {
                        return row.academicYears[5].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-07",
                    render: function (row) {
                        return row.academicYears[6].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-08",
                    render: function (row) {
                        return row.academicYears[7].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-09",
                    render: function (row) {
                        return row.academicYears[8].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-10",
                    render: function (row) {
                        return row.academicYears[9].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-11",
                    render: function (row) {
                        return row.academicYears[10].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-12",
                    render: function (row) {
                        return row.academicYears[11].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-13",
                    render: function (row) {
                        return row.academicYears[12].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-14",
                    render: function (row) {
                        return row.academicYears[13].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "S-15",
                    render: function (row) {
                        return row.academicYears[14].quantity;
                    }
                },
                {
                    data: "total",
                    orderable: false,
                    title: "T.Est"
                }
            ],
            rowGroup: {
                // Group by office
                dataSrc: ['faculty']
            },
            columnDefs: [
                {
                    visible: false,
                    targets: [0, 2]
                }
            ],
        },
        reloadTable: function () {
            if (datatable.object === null) {
                datatable.object = $("#datatable_report").DataTable(datatable.options);
            } else {
                datatable.object.ajax.reload();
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

                    datatable.reloadTable();

                    $("#term_select").on("change", function (e) {
                        datatable.reloadTable();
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
                    datatable.reloadTable();
                });
            }
        },
        init: function () {
            select.term.init();
            select.faculty.init();
        }
    };

    return {
        init: function () {
            select.init();
            //datatable.reloadTable();
            $(".report").on('click', function () {
                //var url = "/admin/reporte_matriculados/getEnrolledByCyclePDF";
                //window.open((url).proto().parseURL(), "_blank");

                $(".report").addLoader();

                $.fileDownload(`/admin/reporte_matriculados/getEnrolledByCyclePDF`.proto().parseURL(),
                    {
                        httpMethod: 'GET',
                        data: {
                            termId: $("#term_select").val(),
                            facultyId: $("#faculty_select").val()
                        }
                    }
                ).done(function () {
                    console.log("entro");
                })
                    .fail(function () { alert('File download failed!'); })

                    .always(function () {
                        $(".report").removeLoader();
                    });
            });
        }
    };
}();

$(function () {
    enrolledStudents.init();
});