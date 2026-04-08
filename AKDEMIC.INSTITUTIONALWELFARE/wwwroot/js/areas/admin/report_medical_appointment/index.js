var index = function () {

    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: `/reporte/citas-medicas/get`,
                    type: "GET",
                    data: function (data) {
                        data.startDate = $("#start_date").val();
                        data.endDate = $("#end_date").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "userName",
                        title :"Código"
                    },
                    {
                        data: "fullName",
                        title : "Nombre Completo"
                    },
                    {
                        title: "Rango Horas",
                        data: null,
                        render: function (row) {
                            var template = "";
                            template = `${row.start} - ${row.end}`;

                            return template;
                        }
                    },
                    {
                        title: "Doctor",
                        data : "doctor"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (row) {
                            var template = "";
                            template = `<a target='_blank' href="/reporte/citas-medicas/constancia?&id=${row.id}" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon">
															<span>
																<i class="la la-file-pdf-o"></i>
																<span>Constancia</span>
															</span>
														</a>`;
                            return template;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Reporte de Atenciones',
                        exportOptions: {
                            columns: [0, 1, 2, 3]
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Reporte de Atenciones',
                        exportOptions: {
                            columns: [0, 1, 2, 3]
                        }
                    }
                ]
            },
            reload: function () {
                datatable.report.object.ajax.reload();
            },
            init: function () {
                datatable.report.object = $("#datatable").DataTable(datatable.report.options);
            }
        },
        init: function () {
            datatable.report.init();
        }
    }

    var datepicker = {
        load: function () {
            $(".input-datepicker").datepicker();
            $(".input-datepicker").on("change", function () {
                datatable.report.reload();
            });
        },
        init: function () {
            this.load();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            })
        },
        init: function () {
            events.onSearch();
        }
    }

    return {
        init: function () {
            datepicker.init();
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});