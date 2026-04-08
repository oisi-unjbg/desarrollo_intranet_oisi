var initChart = function () {
    var Bar_Chart = new Morris.Bar({
        element: 'm_morris_3',
        data: [],
        xkey: "admissionType",
        ykeys: ["vacants"],
        labels: ['Vacantes']
    });

    var loadChart = function () {
        var idApplicationTerm = $("#select_applicationterm").val();
        var idCareer = $("#select_career").val();
        $.ajax({
            url: ("/admision/vacantes/getvacants/" + idApplicationTerm + "/" + idCareer).proto().parseURL(),
            type: 'POST',
            success: function (vacants) {
                if (vacants.length > 0) {
                    $("#m_morris_3").css("display", "block");
                    $("#message").css("display", "none");
                    Bar_Chart.setData(vacants);
                } else {
                   // toastr.info("No existen registros para mostrar");
                    $("#m_morris_3").css("display","none");
                    $("#message").css("display", "table-cell");
                    Bar_Chart.setData([]);
                }
            }
        });
    }

    var loadTermsAndCareersSelect = function () {
        return $.ajax({
            url: ("/admision/vacantes/getapplicationtermsandcareers").proto().parseURL()
        }).done(function (data) {
            $("#select_applicationterm").select2({
                data: data.applicationterms,
            }).on("change", function (e) {
                loadChart();
            });
            $("#select_career").select2({
                data: data.careers,
            }).on("change", function (e) {
                loadChart();
            });

            if (data.terms.length) {
                if ($("#ApplicationTermIdDefault").val() !== _app.constants.guid.empty && $("#ApplicationTermIdDefault").val() !== "") {
                    $("#select_applicationterm").val($("#ApplicationTermIdDefault").val());
                    $("#select_applicationterm").trigger("change");
                }
            }
            if (data.careers.length) {
                if ($("#CareerIdDefault").val() !== _app.constants.guid.empty && $("#CareerIdDefault").val() !== "") {
                    $("#select_career").val($("#CareerIdDefault").val());
                    $("#select_career").trigger("change");
                }
            }
        });
    }

    return {
        init: function () {
            $("#m_morris_3").css("display", "none");
            loadTermsAndCareersSelect();
        }
    };
}();

jQuery(document).ready(function () {
    initChart.init();
});