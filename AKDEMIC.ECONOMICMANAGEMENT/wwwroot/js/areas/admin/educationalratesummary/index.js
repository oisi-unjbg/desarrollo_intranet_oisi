var EducationaRateSummary = function() {

    var select2 = {
        init: function() {
            this.years.init();
        },
        years: {
            init: function() {
                $.ajax({
                    url: "/admin/reporte-tasas-educacionales/periodos-anuales/get".proto().parseURL()
                }).done(function(result) {
                    $(".select2-years").select2({
                        data: result.items
                    }).on("change", function() {
                        select2.months.init($(this).val());
                    }).trigger("change");
                });
            }
        },
        months: {
            init: function(year) {
                $.ajax({
                    url: `/admin/reporte-tasas-educacionales/periodos-anuales/${year}/meses/get`.proto().parseURL()
                }).done(function(result) {
                    $(".select2-months").empty();
                    $(".select2-months").select2({
                        data: result.items
                    }).val(result.selected).trigger("change");
                });
            }
        }
    }

    var events = {
        init: function() {
            $(".btn-download").on("click",
                function() {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(
                            `/admin/reporte-tasas-educacionales/get?year=${$(".select2-years").val()}&month=${
                            $(".select2-months").val()}`.proto().parseURL())
                        .always(function() {
                            $btn.removeLoader();
                        }).done(function() {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function() {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
                    return false;
                });
        }
    };
    
    return {
        init: function() {
            events.init();
            select2.init();
        }
    }
}();

$(function() {
    EducationaRateSummary.init();
});