var report_bachelor = function () {
    var selects = {
        academic_programs: function () {
            $("#careers").on('change', function () {
                var career = $(this).val();
                $.ajax({
                    type: 'GET',
                    url: `${location.href}/programas-academicos/${career}`
                }).done(function (data) {
                    $("#programs").empty();
                    $("#programs").removeAttr("disabled");
                    $("#programs").select2({
                        placeholder: "Todas",
                        multiple: true,
                        data: data
                    });
                });
            });
        },
        faculties: function () {
            $.ajax({
                type: 'GET',
                url: `${location.href}/facultades/get`
            }).done(function (data) {
                $("#faculties").select2({
                    data: data.items
                });
                $("#faculties").removeAttr("disabled");

                $("#faculties").trigger('change');
            });
        },
        careers: function () {
            $("#faculties").on('change', function () {
                var faculty = $("#faculties").val();
                $.ajax({
                    type: 'GET',
                    url: `${location.href}/carreras/${faculty}`

                }).done(function (data) {
                    //$('.disabledCheckboxes').prop("disabled", true);
                    $("#careers").empty();
                    $("#careers").select2({
                        data: data,
                        placeholder: "Todas",
                    });
                    $("#careers").removeAttr("disabled");

                    $("#careers").trigger('change');
                });
            });
        }
    };

    var loadChartReportBachelor = function () {
        google.charts.load('current', {
            packages: ['corechart', 'bar']
        });
        google.charts.setOnLoadCallback(LoadData);

        function PopulationChartReportBachelor(data1) {
            var dataArray = [
                ['Career', 'N° Bachilleres', { role: 'style' }]
            ];
            $.each(data1, function (i, item) {
                dataArray.push([item.career, item.bachelorCount, '']);
            });
            var data = google.visualization.arrayToDataTable(dataArray);
            var options = {
                title: "Número de bachilleres por Escuela Profesional",
                height: 400,
                width: 1200,
                colors: ['#243EE7'],
                titleFontSize: 20,
                is3D: true
            };
            var chart = new google.visualization.ColumnChart(document.getElementById('chart_div_report_bachelor'));
            chart.draw(data, options);
        }

        function PopulationChartReportProgramBachelor(data1) {
            var dataArray = [
                ['Program', 'N° Bachilleres', { role: 'style' }]
            ];
            $.each(data1, function (i, item) {
                dataArray.push([item.program, item.bachelorCount, '']);
            });
            var data = google.visualization.arrayToDataTable(dataArray);
            var options = {
                title: "Número de bachilleres por programa académico",
                height: 400,
                width: 1200,
                colors: ['#243EE7'],
                titleFontSize: 20,
                is3D: true
            };
            var chart = new google.visualization.ColumnChart(document.getElementById('chart_div_report_bachelor'));
            chart.draw(data, options);
        }

        function LoadData() {

            var formData = new FormData();
            if ($("#programs").val().length > 0 && $("#programs").val() !== undefined) {
                var arrayPrograms = $("#programs").val();
                for (var i = 0; i < arrayPrograms.length; i++) {
                    formData.append(`LstPrograms[${i}]`, arrayPrograms[i]);
                }
                $.ajax({
                    type: 'POST',
                    url: `${location.href}/reporte-cantidad-bachilleres`,
                    processData: false,
                    contentType: false,
                    data: formData,
                    success: function (data) {
                        if (data.length !== undefined || data !== null) {

                            if (data.length > 0) {
                                PopulationChartReportProgramBachelor(data);
                            } else {
                                document.getElementById('chart_div_report_bachelor').innerHTML = "No hay datos para mostrar";
                            }

                        }
                        else {
                            document.getElementById('chart_div_report_bachelor').innerHTML = "No hay datos para mostrar";
                        }
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $("#btnSend").removeLoader();
                    }
                });

            } else {
                var careerData = $("#careers").val();
                $.ajax({
                    type: 'GET',
                    url: `${location.href}/reporte-cantidad-bachilleres/carrera/${careerData}`,
                    success: function (data) {
                        if (data.length !== undefined || data !== null) {
                            if (data.length > 0) {
                                PopulationChartReportBachelor(data);
                            } else {
                                document.getElementById('chart_div_report_bachelor').innerHTML = "No hay datos para mostrar";
                            }
                        }
                        else {
                            document.getElementById('chart_div_report_bachelor').innerHTML = "No hay datos para mostrar";
                        }
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $("#btnSend").removeLoader();
                    }
                });
            }

        }


    };
    var initializer = function () {
        $("#btnSend").on('click', function (e) {
            e.preventDefault();
            $("#btnSend").addLoader();
            loadChartReportBachelor();
        });

        $("#faculties").select2();
        $("#careers").select2();
        $("#programs").select2();


        selects.faculties();
        selects.careers();
        selects.academic_programs();
    };

    return {
        load: function () {
            initializer();
        }
    };
}();
$(function () {
    report_bachelor.load();
});