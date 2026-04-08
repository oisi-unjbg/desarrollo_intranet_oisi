var InitApp = function () {
    var datatable = {
        concept: {
            object: null,
            order: [[0, 'DESC']],
            options: {
                pageLength: 50,
                ajax: {
                    url: "/reportes/conceptos-ingresos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Monto total",
                        data: "amount",
                        orderable: false,
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var events = {
        totalAmount: {
            calculate: function () {
                $.ajax({
                    url: "/reportes/conceptos-ingresos/get/total".proto().parseURL(),
                    type: "GET",
                    //dataType: "JSON",
                    data: {
                        startDate: $("#startDate").val(),
                        endDate: $("#endDate").val(),
                        search: $("#search").val()
                    }
                })
                    .done(function (data) {
                        $("#totalAmount").val(data);
                    })
                    .fail(function (error) {
                        toastr.error("Error al procesar los datos.", "Error!");
                    })
                    .always(function () {

                    });
            }
        },
        init: function () {
            events.totalAmount.calculate();

            $("#btn-show").on("click", function () {
                datatable.concept.reload();
                events.totalAmount.calculate();
            });
        }
    };

    return {
        init: function () {
            datatable.concept.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});