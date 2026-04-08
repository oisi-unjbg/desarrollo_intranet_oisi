var InitApp = function () {
    var events = {
        init: function () {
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

                if ($("#classifier-select").val().length == 0) {
                    swal({
                        title: "Campos incompletos",
                        text: "Debe seleccionar por lo menos un clasificador",
                        type: "error",
                        confirmButtonText: "Entendido"
                    });

                    return false;
                }

                $("#dropdownMenuButton").addLoader();

                $.fileDownload(`/reportes/recibo-clasificadores/reporte-clasificadores`.proto().parseURL(),
                    {
                        httpMethod: 'POST',
                        data: {
                            startDate: startDate,
                            endDate: endDate,
                            type: type,
                            isRange: isRange,
                            classifiers: $("#classifier-select").val()
                        },
                        traditional: true,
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

                if ($("#classifier-select").val().length == 0) {
                    swal({
                        title: "Campos incompletos",
                        text: "Debe seleccionar por lo menos un clasificador",
                        type: "error",
                        confirmButtonText: "Entendido"
                    });

                    return false;
                }

                $("#dropdownMenuButton").addLoader();

                $.fileDownload(`/reportes/recibo-clasificadores/reporte-clasificadores-pdf`.proto().parseURL(),
                    {
                        httpMethod: 'POST',
                        data: {
                            startDate: startDate,
                            endDate: endDate,
                            type: type,
                            isRange: isRange,
                            classifiers: $("#classifier-select").val()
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

    var select = {
        init: function () {
            select.classifiers.init();
        },
        classifiers: {
            init: function () {

                $.ajax({
                    url: "/clasificadores/get".proto().parseURL()
                }).done(function (data) {

                    $("#classifier-select").select2({
                        data: data.items,
                        placeholder: "Seleccionar clasificadores",
                        minimumResultsForSearch: 10
                    });
                });
            }
        },
    };

    return {
        init: function () {
            events.init();
            datetime.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});