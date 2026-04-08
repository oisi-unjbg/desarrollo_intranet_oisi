var initChart = function () {
    var Bar_Chart = new Morris.Bar({
        element: 'm_morris_3',
        data: [],
        xkey: "admissionType",
        ykeys: ["postulants"],
        labels: ['Postulantes']
    });
    
    var datatable;
    var options = { 
        data: {
            source: {
                read: {
                    method: "POST",
                    url: ("/admision/estadistico-postulantes/getpostulantsdetail/" + $("#select_term").val() + "/" + $("#select_career").val()).proto().parseURL(),
                }
            }
        },
        columns: [
            {
                field: "fullName",
                title: "Nombre",
                width: 200,
                template: "{{paternalSurname}} {{maternalSurname}}, {{name}}"
            },
            {
                field: "dni",
                title: "DNI",
                width: 100
            },
            {
                field: "career",
                title: "Escuela Profesional",
                width: 100
            },
            {
                field: "admissionType",
                title: "Tipo de Admision",
                width: 100
            }]
    }

    var loadChart = function () {
        var idTerm = $("#select_term").val();
        var idCareer = $("#select_career").val(); 
        $.ajax({
            url: ("/admision/estadistico-postulantes/getpostulants/"+idTerm+"/"+idCareer).proto().parseURL(),
            type: 'POST',
            success: function (postulants) {
                if (postulants.length > 0) { 
                    Bar_Chart.setData(postulants);
                } else { 
                    toastr.info("No existen registros para mostrar");
                    Bar_Chart.setData([]);
                }
            },
            error: function() {
                toastr.error("No se pudieron obtener los registros", _app.constants.toastr.title.error);
            }
        });
    }

    var loadOnChange = function () {
        loadChart();
        options.data.source.read.url = ("/admision/estadistico-postulantes/getpostulantsdetail/" + $("#select_term").val() + "/" + $("#select_career").val()).proto().parseURL();
        if (datatable !== null) datatable.destroy();
        datatable = $(".m-datatable").mDatatable(options);
    }

    var loadFiltersSelect = function () {
        return $.ajax({
            url: ("/admision/estadistico-postulantes/getfilters").proto().parseURL()
        }).done(function (data) { 

            $("#select_term").select2({
                data: data.terms 
            }).on("change", function (e) { 
                loadOnChange(); 
             });
            $("#select_career").select2({
                data: data.careers
            }).on("change", function (e) { 
                loadOnChange();
                }); 
            if (data.terms.length) {
                if ($("#TermIdDefault").val() !== _app.constants.guid.empty && $("#TermIdDefault").val() !== "") {
                    $("#select_term").val($("#TermIdDefault").val());
                    $("#select_term").trigger("change");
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
            loadFiltersSelect(); 
            datatable = $(".m-datatable").mDatatable(options);
        }
    };
}();

jQuery(document).ready(function () {
    initChart.init();
});