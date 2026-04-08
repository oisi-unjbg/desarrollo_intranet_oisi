var index = function () {

    var datatable = {
        object: null,
        options: {
            serverSide: false,
            ajax: {
                url: `/ingresos-banco/get`.proto().parseURL(),
                type: "GET",
                data: function (data) {
                    data.search = $("#search").val();
                    data.startDate = $("#startDate").val();
                    data.endDate = $("#endDate").val();
                    data.formatId = $("#format-select").val();
                },
                dataSrc: ''
            },
            columns: [
                {
                    title: "Fecha",
                    data: null,
                    render: function (data, type) {
                        if (type == 'display' || type == 'filter') {
                            return data.date;
                        }

                        return data.datestring;
                    }
                },
                {
                    title: "Código",
                    data: "code"
                },
                {
                    title: "Concepto",
                    data: "concept"
                },
                {
                    title: "Transacciones",
                    className: "text-right",
                    data: "transactions",
                    render: function (data) {
                        if (data == 0) {
                            return "";
                        }
                        return data;
                    }
                },
                {
                    title: "Monto",
                    data: "total",
                    className: "text-right",
                    render: function (data, type) {
                        if (type == 'display' || type == 'filter') {
                            return "S/. " + data.toFixed(2);
                        }

                        return data;
                    }
                },               
                {
                    title: "Opciones",
                    orderable: false,
                    data: null,
                    render: function (data) {
                        var url = `/ingresos-banco/comprobante?formatId=${data.formatId}&id=${data.id}&date=${data.datestring}`.proto().parseURL();

                        if (data.hasInvoice) {
                            return `<a target="_blank" href=${url} class="btn btn-info btn-sm m-btn m-btn--icon btn-invoice"> <span><i class="la la-file-pdf-o"></i><span> Reimprimir recibo </span></span> </a>`
                        }

                        return `<a target="_blank" href=${url} class="btn btn-success btn-sm m-btn m-btn--icon btn-invoice"> <span><i class="la la-file-pdf-o"></i><span> Generar recibo </span></span> </a>`;
                    }
                }
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);

            $("#data-table").on("click", ".btn-invoice", function () {
                $(this).removeClass("btn-success");
                $(this).addClass("btn-info");
                $(this).html(`<span><i class="la la-file-pdf-o"></i><span> Reimprimir recibo </span></span>`);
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

    var events = {
        init: function () {
            $("#btn-show").on("click", function () {
                datatable.reload();
            });
        }
    };

    var select = {
        format: {
            init: function () {
                $.ajax({
                    url: "/ingresos-banco/obtener-formatos".proto().parseURL()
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