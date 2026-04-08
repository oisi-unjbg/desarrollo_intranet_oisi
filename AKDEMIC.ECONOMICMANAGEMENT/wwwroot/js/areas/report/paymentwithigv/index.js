var InitApp = function () {
    var events = {
        init: function () {
            $("#btn-show").on("click", function () {

                var startDate = $("#startDate").val();
                var endDate = $("#endDate").val();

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

                $.fileDownload(`/reportes/recibos-afectos-igv/reporte-excel`.proto().parseURL(),
                    {
                        httpMethod: 'GET',
                        data: {
                            startDate: startDate,
                            endDate: endDate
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