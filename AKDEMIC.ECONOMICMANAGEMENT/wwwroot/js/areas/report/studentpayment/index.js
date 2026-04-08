var index = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/reportes/pagos-estudiantes/get`.proto().parseURL(),
                type: "GET",
                data: function (data) {
                    data.search = $("#search").val();
                    data.startDate = $("#startDate").val();
                    data.endDate = $("#endDate").val();
                    data.type = $("#type_select").val();
                }
            },
            columns: [
                {
                    title: "Código",
                    data: "user"
                },
                {
                    title: "Nombre completo",
                    data: "name"
                },
                {
                    title: "Escuela profesional",
                    data: "career"
                },
                {
                    title: "Tipo",
                    data: "type",
                    orderable: false
                },
                {
                    title: "Descripcion",
                    data: "concept"
                },
                {
                    title: "Monto Total",
                    data: "totalAmount",
                    className: "text-right",
                    render: function (data) {
                        return "S/. " + data.toFixed(2);
                    }
                },
                {
                    title: "Recibo",
                    data: "invoice"
                },
                {
                    title: "Fecha",
                    className: "text-right",
                    data: "date"
                }
            ],
            dom: 'Bfrtip',
            buttons: [
                {
                    text: 'Excel',
                    action: function () {
                        var button = $(this)[0].node;
                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                        $.fileDownload(`/reportes/pagos-estudiantes/reporte-excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    search: $("#search").val(),
                                    startDate: $("#startDate").val(),
                                    endDate: $("#endDate").val(),
                                    type: $("#type_select").val(),
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {
                        })
                            .fail(function () {
                                toastr.error("Error al descargar el archivo", "Error");
                            })
                            .always(function () {
                                $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                            });
                    }
                },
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
            $("#btn-show").on("click", function () {
                datatable.reload();
            });
        }
    };

    var select = {
        type: {
            init: function () {
                $("#type_select").select2({
                    minimumResultsForSearch: 10
                }).on("change", function () {
                    datatable.reload();
                });
            }
        },
        init: function () {
            select.type.init();
        }
    };

    return {
        init: function () {
            select.init();
            datatable.init();
            datetime.init();
            events.init();
        }
    };
}();

$(function () {
    index.init();
});