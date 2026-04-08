var InitApp = function () {
    var datatable = {
        accounts: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/plan-contable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search").val();
                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                        data.showAll = $("#show-all-checkbox").prop("checked");
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Plan contable",
                        data: "name"
                    },
                    {
                        title: "Monto total",
                        data: "totalAmount",
                        className: "text-right",
                        render: function (data, type) {
                            if (type == 'display' || type == 'filter') {
                                return "S/. " + data.toFixed(2);
                            }
                            return data;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ],

                footerCallback: function (row, data, start, end, display) {
                    var api = this.api();
                    // Remove the formatting to get integer data for summation
                    var intVal = function (i) {
                        return typeof i === 'string' ?
                            i.replace(/[\$,]/g, '') * 1 :
                            typeof i === 'number' ?
                                i : 0;
                    };

                    // monto total
                    total = api
                        .column(2)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);
                    $(api.column(2).footer()).html("S/. " + total.toFixed(2));
                }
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
        init: function () {
            $("#btn-show").on("click", function () {
                datatable.accounts.reload();
            });
        }
    };

    var datetime = {
        init: function () {
            var t;
            t = mUtil.isRTL() ? { leftArrow: '<i class="la la-angle-right"></i>', rightArrow: '<i class="la la-angle-left"></i>' }
                : { leftArrow: '<i class="la la-angle-left"></i>', rightArrow: '<i class="la la-angle-right"></i>' };
            $("#m_datepicker_5").datepicker({ rtl: mUtil.isRTL(), todayHighlight: !0, templates: t });
        }
    };

    return {
        init: function () {
            datatable.accounts.init();
            events.init();
            datetime.init();
        }
    };
}();

$(function () {
    InitApp.init();
});