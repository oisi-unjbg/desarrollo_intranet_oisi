var reportApprovedCourses = function () {
    var datatable = null;

    var options = getSimpleDataTableConfiguration({
        url: `/admin/reporte_aprobados_desaprobados_cursos/get`.proto().parseURL(),
        data: function (data) {
            data.cid = $("#select_courses").val();
            data.pid = $("#select_terms").val();
            data.name = $("#search").val();
        },
        pageLength: 10,
        orderable: [],
        columns: [
            {
                data: 'name',
                title: 'Nombres Completos',
            },
            {
                data: 'code',
                title: 'Código',
            },
            {
                data: 'career',
                title: 'Carrera',
            },
            {
                data: 'academicProgram',
                title: 'Progm. Academico',
            },
            {
                data: 'intents',
                title: 'Veces',
            },
            {
                data: 'grade',
                title: 'Nota',
            },
            {
                data: 'approbed',
                title: 'Estado',
                render: function (row) {
                    if (row === true) {
                        return `<span class="m-badge  m-badge--success m-badge--wide">Aprobado</span>`;
                    } else {
                        return `<span class="m-badge  m-badge--danger m-badge--wide">Desaprobado</span>`;
                    }

                }
            }
        ]
    });

    var search = function () {
        $("#search").doneTyping(function () {
            loadDatatable();
        });
    };

    var initCoursesSelect = function () {
        $("#select_courses").select2({
            placeholder: "Cursos"
        });

        $("#select_courses").on("change", function (e) {
            loadChartApprobedDisapprobedCourse();
            loadDatatable();
        });
    };

    var loadCoursesSelect = function () {
        var cid = $("#select_terms").val();
        $.ajax({
            url: `/admin/reporte_aprobados_desaprobados_cursos/getCourses/${cid}`.proto().parseURL()
        }).done(function (data) {
            $("#select_courses").empty();
            $("#select_courses").select2({
                data: data,
                placeholder: "Cursos"
            }).trigger('change');
        });
    };

    var loadTermsSelect = function () {
        $("#select_terms").select2({
            placeholder: "Periodo Académico"
        });

        $("#select_terms").on("change", function (e) {
            loadCoursesSelect();
        });

        $.ajax({
            url: `/periodos/get`.proto().parseURL()
        }).done(function (data) {
            $("#select_terms").select2({
                data: data.items
            }).val(data.selected).trigger('change');
        });


    };

    var loadDatatable = function () {
        if (datatable === null) {
            datatable = $("#datatable_index").DataTable(options);
        } else {
            datatable.ajax.reload();
        }
    };

    var initializer = function () {
        search();
        initCoursesSelect();
        loadTermsSelect();
    };

    function LoadData() {
        var pid = $("#select_terms").val();
        var cid = $("#select_courses").val();

        $.ajax({
            type: "GET",
            url: `/admin/reporte_aprobados_desaprobados_cursos/chart/${cid}/${pid}`.proto().parseURL(),
            error: function (xhr, status, error) {
                toastr.error(err.message);
            },
            success: function (data) {
                if (data.length > 0) {
                    PopulationChartApprobedDisapprobedCourse(data);
                }
                else {
                    document.getElementById('chart_div_report_approbed_disapprobed_courses').innerHTML = "";
                }
            }
        });
    }

    function PopulationChartApprobedDisapprobedCourse(data) {
        var dataArray = [
            ['', '']
        ];
        $.each(data, function (i, item) {
            dataArray.push([item.approbedname, item.approbeds]);
            dataArray.push([item.disapprobedname, item.disapprobeds]);
        });
        data = google.visualization.arrayToDataTable(dataArray);
        var options = {
            title: "Aprobados vs desaprobados",
            height: 400,
            width: 700,
            colors: ['#D32F2F', '#43A047'],
            titleFontSize: 20,
            is3D: true
        };
        var chart = new google.visualization.PieChart(document.getElementById('chart_div_report_approbed_disapprobed_courses'));
        chart.draw(data, options);
    }

    var loadChartApprobedDisapprobedCourse = function () {
        google.charts.load('current', {
            packages: ['corechart']
        });
        google.charts.setOnLoadCallback(LoadData);
    };


    return {
        load: function () {
            initializer();
        }
    };
}();

$(function () {
    reportApprovedCourses.load();
});