var InitApp = function () {
    var events = {
        init: function () {
            $("#btn-show").on("click", function () {

                var startDate = $("#startDate").val();
                var endDate = $("#endDate").val();
                var type = $("#type-select").val();

                if (startDate == null || startDate == "" || endDate == null || endDate == "") {
                    swal({
                        title: "Campos incompletos",
                        text: "Debe completar ambas fechas para generar el reporte",
                        type: "error",
                        confirmButtonText: "Entendido"
                    });

                    return false;
                }

                $("#btn-show").addLoader();

                $.fileDownload(`/reportes/recibo-ingresos/reporte-excel`.proto().parseURL(),
                    {
                        httpMethod: 'GET',
                        data: {
                            startDate: startDate,
                            endDate: endDate,
                            type: type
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
                        $("#btn-show").removeLoader();
                    });
            });

            $("#btn-classifier").on("click", function () {

                var startDate = $("#startDate").val();
                var endDate = $("#endDate").val();
                var type = $("#type-select").val();
                var isRange = $("#isRangeCheckbox").prop('checked');

                if (startDate == null || startDate == "" || endDate == null || endDate == "") {
                    swal({
                        title: "Campos incompletos",
                        text: "Debe completar ambas fechas para generar el reporte",
                        type: "error",
                        confirmButtonText: "Entendido"
                    });

                    return false;
                }

                $("#dropdownMenuButton").addLoader();

                $.fileDownload(`/reportes/recibo-ingresos/reporte-clasificadores`.proto().parseURL(),
                    {
                        httpMethod: 'GET',
                        data: {
                            startDate: startDate,
                            endDate: endDate,
                            type: type,
                            isRange: isRange,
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
                        $("#dropdownMenuButton").removeLoader();
                    });
            });

            $("#btn-classifier-pdf").on("click", function () {

                var startDate = $("#startDate").val();
                var endDate = $("#endDate").val();
                var type = $("#type-select").val();
                var isRange = $("#isRangeCheckbox").prop('checked');

                if (startDate == null || startDate == "" || endDate == null || endDate == "") {
                    swal({
                        title: "Campos incompletos",
                        text: "Debe completar ambas fechas para generar el reporte",
                        type: "error",
                        confirmButtonText: "Entendido"
                    });

                    return false;
                }

                $("#dropdownMenuButton").addLoader();

                $.fileDownload(`/reportes/recibo-ingresos/reporte-clasificadores-pdf`.proto().parseURL(),
                    {
                        httpMethod: 'GET',
                        data: {
                            startDate: startDate,
                            endDate: endDate,
                            type: type,
                            isRange: isRange,
                        },
                        successCallback: function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }
                    }
                )
                    .done(function () {

                    })
                    .fail(function () {
                        toastr.error("Error al descargar el archivo", "Error");
                    })
                    .always(function () {
                        $("#dropdownMenuButton").removeLoader();
                    });
            });


            $("#btn-classifier-pdf-public").on("click", function () {

                var startDate = $("#startDate").val();
                var endDate = $("#endDate").val();
                var type = $("#type-select").val();
                var isRange = $("#isRangeCheckbox").prop('checked');

                if (startDate == null || startDate == "" || endDate == null || endDate == "") {
                    swal({
                        title: "Campos incompletos",
                        text: "Debe completar ambas fechas para generar el reporte",
                        type: "error",
                        confirmButtonText: "Entendido"
                    });

                    return false;
                }

                $("#dropdownMenuButton").addLoader();

                $.fileDownload(`/reportes/recibo-ingresos/reporte-clasificadores-pdf`.proto().parseURL(),
                    {
                        httpMethod: 'GET',
                        data: {
                            startDate: startDate,
                            endDate: endDate,
                            type: type,
                            isRange: isRange,
                            isPublicSector: true
                        }
                    }
                )
                    .done(function (e) {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    })
                    .fail(function (error) {
                        if (error != null && error != "")
                            toastr.error(error, "Error");
                        else
                            toastr.error("Error al descargar el archivo", "Error");
                    })
                    .always(function () {
                        $("#dropdownMenuButton").removeLoader();
                    });
            });

            $("#type-select").select2({
                minimumResultsForSearch: -1
            })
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
            events.init();
            datetime.init();
        }
    };
}();

$(function () {
    InitApp.init();
});