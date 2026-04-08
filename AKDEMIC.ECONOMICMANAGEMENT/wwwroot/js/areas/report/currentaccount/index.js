var InitApp = function () {
    var datatable = {
        accounts: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/cuentas-corrientes/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search").val();
                        data.startDate = $("#startDate").val();
                        data.endDate = $("#endDate").val();
                        data.type = $("#type-select").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    //{
                    //    title: "Código",
                    //    data: "code"
                    //},
                    {
                        title: "Cuenta Corriente",
                        data: "name"
                    },
                    {
                        title: "Monto total",
                        data: "totalAmount",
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
                    'excel'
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

            $("#type-select").select2({
                minimumResultsForSearch: -1
            });
        }
    };
}();

$(function () {
    InitApp.init();
});