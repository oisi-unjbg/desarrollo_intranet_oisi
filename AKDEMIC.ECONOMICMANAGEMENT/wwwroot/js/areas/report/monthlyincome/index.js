var InitApp = function () {
    var datatable = {
        classifiers: {
            object: null,
            options: {
                scrollX: true,
                serverSide: true,
                filter: false,
                responsive: false,
                ajax: {
                    url: "/reportes/ingresos-mensuales/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.year = $("#years").val();
                    },
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Cod.",
                        data: "account"
                    },
                    {
                        title: "Centro",
                        data: "name"
                    },
                    {
                        title: "Enero",
                        width: 80,
                        className: "text-right",
                        data: "january",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Febrero",
                        width: 80,
                        className: "text-right",
                        data: "february",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Marzo",
                        width: 80,
                        className: "text-right",
                        data: "march",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Abril",
                        width: 80,
                        className: "text-right",
                        data: "april",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Mayo",
                        width: 80,
                        className: "text-right",
                        data: "may",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Junio",
                        width: 80,
                        className: "text-right",
                        data: "june",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Julio",
                        width: 80,
                        className: "text-right",
                        data: "july",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Agosto",
                        width: 80,
                        className: "text-right",
                        data: "august",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Setiembre",
                        width: 80,
                        className: "text-right",
                        data: "september",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Octubre",
                        width: 80,
                        className: "text-right",
                        data: "october",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Noviembre",
                        width: 80,
                        className: "text-right",
                        data: "november",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Diciembre",
                        width: 80,
                        className: "text-right",
                        data: "december",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Total",
                        width: 80,
                        className: "text-right",
                        data: "totalAmount",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel',
                    {
                        extend: 'pdfHtml5',
                        orientation: 'landscape'
                    }
                ],
                language: {
                    "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                    "lengthMenu": "",
                    "infoEmpty": "",
                    "zeroRecords": "No existen registros",
                    "info": "",
                    "infoFiltered": "_MAX_ / _TOTAL_",
                    "paginate": {
                        "next": ">>",
                        "previous": "<<"
                    }
                },
                footerCallback: function (row, data, start, end, display) {
                    var api = this.api();
                    // Remove the formatting to get integer data for summation
                    var intVal = function (i) {
                        return typeof i === 'string' ?
                            i.replace(/[\$,]/g, '') * 1 :
                            typeof i === 'number' ?
                            i : 0;
                    };

                    // enero
                    total = api
                        .column(2)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(2).footer()).html("S/. " + total.toFixed(2));


                    // ingresos
                    total = api
                        .column(3)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(3).footer()).html("S/. " + total.toFixed(2));


                    // ingresos
                    total = api
                        .column(4)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(4).footer()).html("S/. " + total.toFixed(2));


                    // ingresos
                    total = api
                        .column(5)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(5).footer()).html("S/. " + total.toFixed(2));


                    // ingresos
                    total = api
                        .column(6)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(6).footer()).html("S/. " + total.toFixed(2));

                    // ingresos
                    total = api
                        .column(7)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(7).footer()).html("S/. " + total.toFixed(2));

                    // ingresos
                    total = api
                        .column(8)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(8).footer()).html("S/. " + total.toFixed(2));

                    // ingresos
                    total = api
                        .column(9)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(9).footer()).html("S/. " + total.toFixed(2));

                    // ingresos
                    total = api
                        .column(10)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(10).footer()).html("S/. " + total.toFixed(2));

                    // ingresos
                    total = api
                        .column(11)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(11).footer()).html("S/. " + total.toFixed(2));

                    // ingresos
                    total = api
                        .column(12)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(12).footer()).html("S/. " + total.toFixed(2));

                    // ingresos
                    total = api
                        .column(13)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(13).footer()).html("S/. " + total.toFixed(2));

                    // ingresos
                    total = api
                        .column(14)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(14).footer()).html("S/. " + total.toFixed(2));
                }

            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                if (this.object == null) {
                    this.init();
                } else 
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        init: function () {
            this.years.init();
        },
        years: {
            init: function () {
                $.ajax({
                    url: "/years-2010/get".proto().parseURL()
                }).done(function (data) {
                    $("#years").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    $("#years").on("change", function (e) {
                        datatable.classifiers.reload();
                    });

                    $("#years").trigger("change");
                });
            }
        }
    };

    return {
        init: function () {
            select.init();
            //datatable.classifiers.init();
        }
    };
}();

$(function () {
    InitApp.init();
});