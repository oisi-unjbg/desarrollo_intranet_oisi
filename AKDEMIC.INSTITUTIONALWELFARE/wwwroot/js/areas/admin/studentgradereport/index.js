var StudentGradeReport = function () {
    var careers = null;
    var courses = null;

    var init = function () {
        google.charts.load("current", { "packages": ["bar"] });
        google.charts.load("current", { packages: ["corechart", "bar"] });

        //google.charts.setOnLoadCallback(drawChart);

        //function drawChart() {
        //    var data = google.visualization.arrayToDataTable([
        //        ['Período', '[0-5]', '[5-10]', '[10-15]', '[15-20]'],
        //        ['2014', 1000, 400, 200, 200],
        //        ['2015', 1170, 460, 250, 200],
        //        ['2016', 660, 1120, 300, 200],
        //        ['2017', 1030, 540, 350, 200]
        //    ]);

        //    var options = {
        //        chart: {
        //            title: 'Distribución de Alumnos por Promedio Ponderado',
        //            subtitle: 'Clasificados por Rango de Nota y Período Académico',
        //        }
        //    };

        //    var chart = new google.charts.Bar(document.getElementById('columnchart_material_2'));

        //    chart.draw(data, google.charts.Bar.convertOptions(options));
        //}
    }

    var chart = {
        init1: function () {
            var cid = $("#career-filter-1").val();
            var pid = $("#program-filter-1").val();
            $("#btnLoad").show();
            $("#btnLoad").addLoader();
            $.ajax({
                url: ("/admin/reporte-notas/carrera?cid=" + cid + "&pid=" + pid).proto().parseURL()
            }).done(function (result) {
                $("#btnLoad").removeLoader();
                $("#load").hide();
                $("#chart-filter-1").show();
                var dataGroup = [
                    ["Período", "[0-5]", "[5-10]", "[10-15]", "[15-20]"]
                ];

                result.forEach(function (e, index) {
                    dataGroup.push(e);
                });

                var data = google.visualization.arrayToDataTable(dataGroup);

                //var options = {
                //    chart: {
                //        title: "Distribución de Alumnos por Promedio Ponderado",
                //        subtitle: "Clasificados por Rango de Nota y Período Académico",
                //    }
                //};

                var options = {
                    title: "Distribución de Alumnos por Promedio Ponderado",
                    subtitle: "Clasificados por Rango de Nota y Período Académico",
                    //width: 700,
                    height: 450
                    //bar: { groupWidth: "95%" },
                    //legend: { position: "none" }
                };

                //var chart = new google.charts.Bar(document.getElementById("columnchart_material_1"));
                var chart = new google.visualization.ColumnChart(document.getElementById("columnchart_material_1"));

                //google.visualization.events.addListener(chart, 'ready', function () {
                //    var imgUri = chart.getImageURI();
                //    // do something with the image URI, like:
                //
                //    document.getElementById('png').outerHTML = '<a href="' + imgUri + '" class="btn btn-primary btn-sm m-btn" download>Descargar PNG</a>';
                //});


                chart.draw(data, google.charts.Bar.convertOptions(options));
                //chart.draw(data, options);

                console.log(chart);
                //console.log(chart.getImageURI());

                $("#png").html('<a href="' + chart.getImageURI() + '" class="btn btn-primary btn-sm m-btn" download>Descargar PNG</a>');

            });
        },
        init2: function () {
            var cid = $("#career-filter-2").val();
            var ccid = $("#course-filter-2").val();

            $("#btnLoad-2").show();
            $("#btnLoad-2").addLoader();
            $.ajax({
                url: ("/admin/reporte-notas/curso?cid=" + cid + "&ccid=" + ccid).proto().parseURL(),
                type: "GET",
                dataType: "JSON"
            }).done(function (result) {
                $("#btnLoad-2").removeLoader();
                $("#load-2").hide();
                $("#columnchart_material_2").show();
                mApp.unblockPage();
                var dataGroup = [
                    ["Período", "[0-5[", "[5-10[", "[10-15[", "[15-20]"]
                ];

                result.forEach(function (e, index) {
                    dataGroup.push(e);
                });

                var data = google.visualization.arrayToDataTable(dataGroup);

                var options = {
                    chart: {
                        title: "Distribución de Alumnos por Promedio Final de Curso",
                        subtitle: "Clasificados por Rango de Nota y Período Académico",
                    }
                };

                var chart = new google.charts.Bar(document.getElementById("columnchart_material_2"));

                chart.draw(data, google.charts.Bar.convertOptions(options));
            });
        }
    }

    var select2 = {
        init: function () {
            $("#btnLoad").hide();
            $("#chart-filter-1").hide();

            $("#btnLoad-2").hide();
            $("#columnchart_material_2").hide();

            $("#faculty-filter-1").on("change", function () {
                select2.careers.filter1($(this).val());
            });

            $("#career-filter-1").on("change", function () {
                //chart.init1();
                select2.academicPrograms.filter1($(this).val());
            });

            $("#program-filter-1").on("change", function () {
                chart.init1();
            });



            $("#faculty-filter-2").on("change", function () {
                select2.careers.filter2($(this).val());
            });

            $("#career-filter-2").on("change", function () {
                select2.courses.filter2($(this).val());
            });

            $("#course-filter-2").on("change", function () {
                chart.init2();
            });


            $.ajax({
                url: ("/facultades/get").proto().parseURL()
            }).done(function (result) {
                $(".select2-faculties").select2({
                    data: result.items
                }).trigger("change");
            });
        },
        careers: {
            filter1: function (facultyId) {
                $.ajax({
                    url: ("/carreras/get?fid=" + facultyId).proto().parseURL()
                }).done(function (result) {
                    $("#career-filter-1").empty();
                    $("#career-filter-1").select2({
                        data: result.items,
                        placeholder: "Carrera"
                    }).trigger("change");
                });
            },
            filter2: function (facultyId) {
                $.ajax({
                    url: ("/carreras/get?fid=" + facultyId).proto().parseURL()
                }).done(function (result) {
                    $("#career-filter-2").empty();
                    $("#career-filter-2").select2({
                        data: result.items,
                        placeholder: "Carrera"
                    }).trigger("change");
                });
            }
        },
        courses: {
            filter2: function (careerId) {
                $.ajax({
                    url: ("/carreras/" + careerId + "/cursos/get").proto().parseURL()
                }).done(function (result) {
                    $("#course-filter-2").empty();
                    $("#course-filter-2").select2({
                        data: result.items,
                        placeholder: "Curso"
                    });
                    if (result.items.length > 0) {
                        chart.init2();
                    }
                });
            }
        },
        academicPrograms: {
            filter1: function (careerId) {
                $.ajax({
                    url: ("/carreras/" + careerId + "/programas/get").proto().parseURL()
                }).done(function (result) {
                    $("#program-filter-1").empty();
                    $("#program-filter-1").select2({
                        data: result.items,
                        placeholder: "Programa"
                    });
                    if (result.items.length > 0) {
                        chart.init1();
                    }

                });
            }
        },
    }

    return {
        init: function () {
            init();
            select2.init();
        }
    };
}();

$(function () {
    StudentGradeReport.init();
});