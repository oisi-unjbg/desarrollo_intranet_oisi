var enrolledStudents = function () {

    var datatable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/admin/reporte_matriculados/getEnrolledByTerm`.proto().parseURL(),
            data: function (data) {
                delete data.columns;
                data.termId = $("#select_terms").val();
            },
            orderable: false,
            pageLength: 20,
            columns: [
                {
                    data: "career",
                    orderable: false,
                    title: "Escuela Profesional"
                },
                {
                    data: null,
                    orderable : false,
                    title: "01",
                    render: function (row) {
                        return row.academicYears[0].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "02",
                    render: function (row) {
                        return row.academicYears[1].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "03",
                    render: function (row) {
                        return row.academicYears[2].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "04",
                    render: function (row) {
                        return row.academicYears[3].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "05",
                    render: function (row) {
                        return row.academicYears[4].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "06",
                    render: function (row) {
                        return row.academicYears[5].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "07",
                    render: function (row) {
                        return row.academicYears[6].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "08",
                    render: function (row) {
                        return row.academicYears[7].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "09",
                    render: function (row) {
                        return row.academicYears[8].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "10",
                    render: function (row) {
                        return row.academicYears[9].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "11",
                    render: function (row) {
                        return row.academicYears[10].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "12",
                    render: function (row) {
                        return row.academicYears[11].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "13",
                    render: function (row) {
                        return row.academicYears[12].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "14",
                    render: function (row) {
                        return row.academicYears[13].quantity;
                    }
                },
                {
                    data: null,
                    orderable: false,
                    title: "15",
                    render: function (row) {
                        return row.academicYears[14].quantity;
                    }
                },
                {
                    data: "total",
                    orderable: false,
                    title: "Total"
                }
            ]
        }),
        reloadTable: function () {
            if (datatable.object === null) {
                datatable.object = $("#datatable_report").DataTable(datatable.options);
            } else {
                datatable.object.ajax.reload();
            }
        }
    };

    var select2 = {
        terms: {
            load: function () {
                $.ajax({
                    url: "/periodos/get",
                    type: "get"
                })
                    .done(function (data) {
                        $("#select_terms").select2({
                            data: data.items
                        }).val(data.selected).trigger('change');
                    });
            },
            events: {
                onChange: function () {
                    $("#select_terms").on('change', function () {
                        datatable.reloadTable();
                    });
                },
                init: function () {
                    this.onChange();
                    $("#exportAsPdf").on('click', function () {
                        var url = "/admin/reporte_matriculados/getEnrolledByTermPDF?termId=" + $("#select_terms").val();
                        
                        window.open((url).proto().parseURL(), "_blank");
                    });

                    $("#exportAsExcel").on('click', function () {
                        var url = "/admin/reporte_matriculados/getEnrolledByTermEXCEl?termId=" + $("#select_terms").val();

                        window.open((url).proto().parseURL(), "_blank");
                    });
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            this.terms.init();
        }
    };

    return {
        init: function () {
            select2.init();
        }
    };
}();

$(function () {
    enrolledStudents.init();
});