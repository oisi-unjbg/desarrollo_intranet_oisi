var InitApp = function () {

    var totalAmount = 0;
    var availableAmount = 0;

    var datatable = {
        budget: {
            object: null,
            options: {
                responsive: true,
                processing: true,
                serverSide: true,
                filter: false,
                lengthChange: false,
                paging: false,
                pageLength: 50,
                ordering: false,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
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
                ajax: {
                    url: "/reportes/libro-diario/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.dependencyId = $("#dependency").val();
                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                    }
                },
                data: [],
                columns: [
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "SIAF",
                        data: "siaf"
                    },
                    {
                        title: "Recibo",
                        data: "invoice"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Orden",
                        data: "order"
                    },
                    {
                        title: "Concepto",
                        data: "concept"
                    },
                    {
                        title: "Mes",
                        data: "month"
                    },
                    {
                        title: "Provisión",
                        data: "provision",
                        textAlign: "right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Debe",
                        data: "income",
                        textAlign: "right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Haber",
                        data: "expense",
                        textAlign: "right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Saldo",
                        data: null,
                        textAlign: "right",
                        render: function (data) {

                            totalAmount = totalAmount + data.income - data.expense;
                            
                            return "S/. " + totalAmount.toFixed(2);
                        }
                    },
                    {
                        title: "Disponible",
                        data: null,
                        textAlign: "right",
                        render: function (data) {

                            availableAmount = availableAmount + data.income - data.expense - data.provision;
                            console.log(availableAmount);

                            return "S/. " + availableAmount.toFixed(2);
                        }
                    }
                ],
                rowCallback: function (row, data, index) {
                    //console.log(data);

                    if (data.income > 0) {
                        $('td', row).css('color', 'Green');
                    }
                    else if (data.expense > 0) {
                        $('td', row).css('color', 'Red');
                    }
                },
                dom: 'Bfrtip',
                buttons: [
                    'excel', {
                        text: 'PDF',
                        action: function () {
                            var dependencyId = $("#dependency").val();
                            var startDate = $("#startDate").val();
                            var endDate = $("#endDate").val();
                            window.open(`/reportes/libro-diario/get/pdf?dependencyId=${dependencyId}&startDate=${startDate}&endDate=${endDate}`.proto().parseURL(), "_blank");
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            load: function () {
                totalAmount = 0;
                availableAmount = 0;

                if (this.object === null) {
                    this.init();
                } else {
                    this.object.ajax.reload();
                }
            }
        }
    };

    var select = {
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/get".proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });

                    $("#dependency").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                        //allowClear:true 
                    });
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            //$("#date").datepicker();

            var t;
            t = mUtil.isRTL() ? { leftArrow: '<i class="la la-angle-right"></i>', rightArrow: '<i class="la la-angle-left"></i>' }
                : { leftArrow: '<i class="la la-angle-left"></i>', rightArrow: '<i class="la la-angle-right"></i>' };

            $("#m_datepicker_5").datepicker({ rtl: mUtil.isRTL(), todayHighlight: !0, templates: t });
        }
    };

    var event = {
        init: function () {
            $("#search").on("click", function () {

                if ($("#startDate").val() == "" || $("#endDate").val() == "") {
                    toastr.error("Debe ingresar un rango de fechas válido", _app.constants.toastr.title.error);
                    return false;
                }

                datatable.budget.load();
            });
        }
    };

    return {
        init: function () {
            //datatable.budget.init();
            event.init();
            select.dependencies.init();
            datepicker.init();
        }
    };
}();

$(function () {
    InitApp.init();
});