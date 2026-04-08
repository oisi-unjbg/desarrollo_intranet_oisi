var index = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/reportes/pagos-banco/get`.proto().parseURL(),
                type: "GET",
                data: function (data) {
                    data.search = $("#search").val();
                    data.startDate = $("#startDate").val();
                    data.endDate = $("#endDate").val();
                    data.formatId = $("#format-select").val();
                }
            },
            columns: [
                {
                    title: "Código",
                    data: "code"
                },
                {
                    title: "Descripcion",
                    data: "concept"
                },
                {
                    title: "Cuenta",
                    data: "account"
                },
                {
                    title: "Usuario",
                    data: "user"
                },
                {
                    title: "Fecha",
                    className: "text-right",
                    data: "date"
                },
                {
                    title: "Hora",
                    className: "text-right",
                    data: "time"
                },
                {
                    title: "Monto Total",
                    orderable: false,
                    data: "totalAmount",
                    className: "text-right",
                    render: function (data) {
                        return "S/. " + data.toFixed(2);
                    }
                }
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);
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

    var events = {
        init: function () {
            $("#btn_pdf").on("click", function () {
                var date = $("#startDate").val();
                var endDate = $("#endDate").val();
                var search = $("#search").val();

                var format = $("#format-select").val();
                if (format === "" || format === null || format === undefined) {
                    toastr.error("Es necesario seleccionar un formato.", "Error");
                    return;
                }

                if (date === "" || date === null || date === undefined) {
                    toastr.error("Es necesario seleccionar una fecha.", "Error");
                    return;
                }
                var url = "/reportes/pagos-banco/reporte-general?formatId=" + format + "&startDate=" + date + "&endDate=" + endDate + "&search=" + search;
                window.open(url, "_blank");
            });

            $("#btn-summary").on("click", function () {
                var date = $("#startDate").val();
                var endDate = $("#endDate").val();
                var search = $("#search").val();

                var format = $("#format-select").val();
                if (format === "" || format === null || format === undefined) {
                    toastr.error("Es necesario seleccionar un formato.", "Error");
                    return;
                }

                if (date === "" || date === null || date === undefined) {
                    toastr.error("Es necesario seleccionar una fecha.", "Error");
                    return;
                }

                var url = "/reportes/pagos-banco/consolidado?formatId=" + format + "&startDate=" + date + "&endDate=" + endDate + "&search=" + search;
                window.location.href = url;
            });

            $("#btn-show").on("click", function () {
                datatable.reload();
            });
        }
    };

    var select = {
        format: {
            init: function () {
                $.ajax({
                    url: "/reportes/pagos-banco/obtener-formatos-carga".proto().parseURL()
                }).done(function (data) {
                    $("#format-select").select2({
                        data: data,
                        minimumResultsForSearch: 10
                    });

                    datatable.init();
                });
            }
        }
    };

    return {
        init: function () {
            select.format.init();
            datetime.init();
            events.init();
        }
    };
}();

$(function () {
    index.init();
});