var InitApp = function () {
    var datatable = {
        classifiers: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: "/reportes/centros-costo/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                        data.search = $("#search").val();
                        data.showAll = $("#show-all-checkbox").prop("checked");
                    }
                },
                columns: [
                    {
                        title: "Código",
                        data: "account"
                    },
                    {
                        title: "Centro de costo",
                        data: "name"
                    },
                    {
                        title: "Monto total",
                        data: "totalAmount",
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
                    url: "/reportes/centros-costo/get/total".proto().parseURL(),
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
                datatable.classifiers.reload();
                events.totalAmount.calculate();
            });
        }
    };

    return {
        init: function () {
            datatable.classifiers.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});