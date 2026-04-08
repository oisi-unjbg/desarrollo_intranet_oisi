var Reports = function () {

    const lang = function () {
        Highcharts.setOptions({
            lang: {
                contextButtonTitle: "Opciones",
                viewFullscreen: "Ver en pantalla completa",
                printChart: "Imprimir",
                downloadPNG: "Descargar PNG",
                downloadJPEG: "Descargar JPEG",
                downloadPDF: "Descargar PDF",
                downloadSVG: "Descargar SVG",
                downloadCSV: "Descargar CSV",
                downloadXLS: "Descargar XLS",
                openInCloud: "Abrir editor online"
            }
        });
    };

    const credits = {
        text: '', //'Fuente: AKDEMIC',
        href: ''
    };

    const buttons = {
        contextButton: {
            menuItems: ["viewFullscreen", "printChart", "separator", "downloadPNG", "downloadJPEG", "downloadPDF", "downloadSVG", "separator", "downloadCSV", "downloadXLS"]
        }
    };

    const report1 = function () {

        if ($("#report-1").length === 0) return;

        mApp.block("#report-1-header", { type: "loader", message: "Cargando..." });

        let termId = $("#report1-termId").val();

        $("#report-1-header .highcharts-data-table").html("");

        $.ajax({
            url: (`/admin/reportes/aulavirtual/videconferencias-integradas-por-escuela/${termId}`).proto().parseURL(),
            type: "GET",
            data: {
                start: $("#report1-start").val(),
                end: $("#report1-end").val()
            },
            success: function (result) {
                Highcharts.chart('report-1', {
                    chart: {
                        events: {
                            exportData: function () {
                                var total = $("body").find(".highcharts-data-table");
                                var current = $(".m-portlet").find(".highcharts-data-table");
                                var currentLength = current.length;
                                for (currentLength; currentLength < total.length; currentLength++) {
                                    $(total[currentLength]).remove();
                                }
                            }
                        }
                    },
                    title: {
                        text: 'Número de videoconferencias integradas por escuela'
                    },
                    subtitle: {
                        text: ''
                    },
                    credits: credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Escuelas Profesionales'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de videconferencias'
                        }
                    },
                    series: [{
                        type: 'column',
                        name: 'Número de videoconferencias',
                        colorByPoint: true,
                        data: result.data,
                        showInLegend: true
                    }],
                    exporting: {
                        showTable: false,
                        buttons: buttons
                    },
                });
            },
            error: function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            },
            complete: function () {
                mApp.unblock("#report-1-header", { type: "loader", message: "Cargando..." });
            }
        });
    };

    const report2 = function () {

        if ($("#report-2").length === 0) {
            return {
                init: function () {
                    return;
                },
                reload: function () {
                    return;
                }
            };
        }

        var datatable = {
            report: {
                object: null,
                options: {
                    ajax: {
                        url: `/admin/reportes/aulavirtual/videconferencias-integradas-por-docente`,
                        type: "GET",
                        data: function (data) {
                            data.endQ = $("#report2-end").val();
                            data.startQ = $("#report2-start").val();
                            data.termId = $("#report2-termId").val();
                            data.teacher = $("#report2-teacher").val();
                            data.academicDepartmentId = $("#report2-academicDepartmentId").val();

                            for (var i = 0; i < data.columns.length; i++) {
                                delete data.columns[i].search;
                                delete data.columns[i].orderable;
                                delete data.columns[i].searchable;
                            }
                        }
                    },
                    pageLength: 10,
                    dom: 'Bfrtip',
                    buttons: [
                        //{
                        //    text: "Excel consolidado",
                        //    extend: 'excel',
                        //    title: 'Número de videoconferencias integradas por docente',
                        //    messageTop: "\n"
                        //},
                        {
                            text: "Excel detallado",
                            action: function (e, dt, node, config) {
                                var endQ = $("#report2-end").val();
                                var startQ = $("#report2-start").val();
                                var termId = $("#report2-termId").val();
                                var teacher = $("#report2-teacher").val();
                                var academicDepartmentId = $("#report2-academicDepartmentId").val();

                                window.location = `/admin/reportes/aulavirtual/videconferencias-integradas-por-docente/detallado?termId=${termId}&teacher=${teacher}&startQ=${startQ}&endQ=${endQ}&academicDepartmentId=${academicDepartmentId}`;
                            }
                        }
                    ],
                    ordering: false,
                    columns: [
                        {
                            data: "username",
                            title: "Usuario"
                        },
                        {
                            data: "teacher",
                            title: "Docente"
                        },
                        {
                            data: "login",
                            title: "Último Acceso"
                        },
                        {
                            data: "count",
                            title: "Clases virtuales"
                        },
                        {
                            data: "duration",
                            title: "Duración"
                        },
                        {
                            data: null,
                            title: "Detalle",
                            render: function (data) {
                                if (data.count != 0)
                                    return `<button data-id="${data.teacherId}" data-teacher="${data.teacher}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only btn-detail"><i class="la la-bars"></i></button>`;
                                else
                                    return `<button class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only" disabled><i class="la la-bars"></i></button>`;
                            }
                        }
                    ]
                },
                events: function () {
                    this.object.on("click", ".btn-detail", function () {
                        var id = $(this).data("id");
                        var teacher = $(this).data("teacher");
                        datatable2.init(id);
                        $("#modal-vcs h5").text(`Videoconferencias de ${teacher}`);
                        $("#modal-vcs").modal("show");
                    });
                },
                reload: function () {
                    this.object.ajax.reload();
                    this.events();
                },
                init: function () {
                    if (this.object !== null) {
                        this.object.destroy();
                        this.object = null;
                    }
                    this.object = $("#report-2").DataTable(this.options);
                    this.events();
                }
            },
            init: function () {
                this.report.init();
            }
        };

        var datatable2 = {
            report: {
                object: null,
                options: {
                    ajax: {
                        type: "GET",
                        data: function (data) {

                            data.termId = $("#report2-termId").val();
                            data.startQ = $("#report2-start").val();
                            data.endQ = $("#report2-end").val();

                            for (var i = 0; i < data.columns.length; i++) {
                                delete data.columns[i].search;
                                delete data.columns[i].orderable;
                                delete data.columns[i].searchable;
                            }
                        }
                    },
                    pageLength: 10,
                    ordering: false,
                    columns: [
                        {
                            data: "course",
                            title: "Curso"
                        },
                        {
                            data: "section",
                            title: "Grupo"
                        },
                        {
                            data: "name",
                            title: "Nombre"
                        },
                        {
                            data: "start",
                            title: "Inicio"
                        },
                        {
                            data: "end",
                            title: "Fin"
                        },
                        {
                            data: null,
                            title: "Asistencia",
                            render: function (data) {
                                if (data.integration != 0 && data.integration != 3) {
                                    return `<a href="/admin/reportes/aulavirtual/videoconferencias/asistencia/${data.id}" target="_blank" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only"><i class="la la-download"></i></a>`;
                                }
                                else {
                                    return '';
                                }
                            }
                        }
                    ]
                },
                reload: function () {
                    this.object.ajax.reload();
                },
                init: function (teacherId) {
                    if (this.object !== null) {
                        this.object.destroy();
                        this.object = null;
                    }
                    this.options.ajax.url = `/admin/reportes/aulavirtual/videoconferencias-por-docente/${teacherId}/get`.proto().parseURL();
                    this.object = $("#report-2-detail").DataTable(this.options);
                }
            },
            init: function (teacherId) {
                this.report.init(teacherId);
            }
        };

        return {
            init: function () {
                datatable.init();
            },
            reload: function () {
                datatable.report.reload();
            }
        };

    }();

    const report3 = function () {

        if ($("#report-3").length === 0) return;

        mApp.block("#report-3-header", { type: "loader", message: "Cargando..." });

        $("#report-3-header .highcharts-data-table").html("");

        $.ajax({
            url: (`/admin/reportes/aulavirtual/videoceonferencias-realizadas-por-facultad`).proto().parseURL(),
            type: "GET",
            data: {
                termId: $("#report3-termId").val(),
                start: $("#report3-start").val(),
                end: $("#report3-end").val()
            },
            success: function (result) {
                Highcharts.chart('report-3', {
                    chart: {
                        events: {
                            exportData: function () {
                                var total = $("body").find(".highcharts-data-table");
                                var current = $(".m-portlet").find(".highcharts-data-table");
                                var currentLength = current.length;
                                for (currentLength; currentLength < total.length; currentLength++) {
                                    $(total[currentLength]).remove();
                                }
                            }
                        }
                    },
                    title: {
                        text: 'Número de videoconferencias realizadas por facultad'
                    },
                    subtitle: {
                        text: ''
                    },
                    credits: credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Facultades'
                        }
                    },
                    yAxis: {
                        min: 0,
                        //max: 100,
                        title: {
                            text: 'Porcentaje de videconferencias realizadas'
                        },
                        labels: {
                            format: '{value}'
                        }
                    },
                    tooltip: {
                        shared: true,
                        useHTML: true,
                        headerFormat: '<small>{point.key}</small><table>',
                        pointFormat: '<tr><td style="color: {series.color}">Número: </td>' +
                            '<td style="text-align: right"><b>{point.y}</b></td></tr>',
                        footerFormat: '</table>',
                        valueDecimals: 0
                    },
                    series: [{
                        type: 'column',
                        name: 'Número de videoconferencias',
                        colorByPoint: true,
                        data: result.data,
                        showInLegend: true
                    }],
                    exporting: {
                        showTable: false,
                        buttons: buttons
                    },
                });
            },
            error: function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            },
            complete: function () {
                mApp.unblock("#report-3-header", { type: "loader", message: "Cargando..." });
            }
        });
    };

    const report4 = function () {

        if ($("#report-4").length === 0) return;

        mApp.block("#report-4-header", { type: "loader", message: "Cargando..." });

        let termId = $("#report4-termId").val();

        $("#report-4-header .highcharts-data-table").html("");

        $.ajax({
            url: (`/admin/reportes/aulavirtual/videconferencias-no-integradas-por-escuela/${termId}`).proto().parseURL(),
            type: "GET",
            data: {
                start: $("#report4-start").val(),
                end: $("#report4-end").val()
            },
            success: function (result) {
                Highcharts.chart('report-4', {
                    chart: {
                        events: {
                            exportData: function () {
                                var total = $("body").find(".highcharts-data-table");
                                var current = $(".m-portlet").find(".highcharts-data-table");
                                var currentLength = current.length;
                                for (currentLength; currentLength < total.length; currentLength++) {
                                    $(total[currentLength]).remove();
                                }
                            }
                        }
                    },
                    title: {
                        text: 'Número de videoconferencias no integradas por escuela'
                    },
                    subtitle: {
                        text: ''
                    },
                    credits: credits,
                    xAxis: {
                        categories: result.categories,
                        title: {
                            text: 'Escuelas Profesionales'
                        }
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Número de videconferencias'
                        }
                    },
                    series: [{
                        type: 'column',
                        name: 'Número de videoconferencias',
                        colorByPoint: true,
                        data: result.data,
                        showInLegend: true
                    }],
                    exporting: {
                        showTable: false,
                        buttons: buttons
                    },
                });
            },
            error: function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            },
            complete: function () {
                mApp.unblock("#report-4-header", { type: "loader", message: "Cargando..." });
            }
        });
    };

    const report5 = function () {

        if ($("#report-5").length === 0) {
            return {
                init: function () {
                    return;
                },
                reload: function () {
                    return;
                }
            };
        }

        var datatable = {
            report: {
                object: null,
                options: {
                    ajax: {
                        url: `/admin/reportes/aulavirtual/videconferencias-integradas-por-seccion`,
                        type: "GET",
                        data: function (data) {
                            data.termId = $("#report5-termId").val();
                            data.startQ = $("#report5-start").val();
                            data.endQ = $("#report5-end").val();
                            data.teacher = $("#report5-teacher").val();
                            data.careerId = $("#report5-careerId").val();
                            data.curriculumId = $("#report5-curriculumId").val();

                            for (var i = 0; i < data.columns.length; i++) {
                                delete data.columns[i].search;
                                delete data.columns[i].orderable;
                                delete data.columns[i].searchable;
                            }
                        }
                    },
                    pageLength: 10,
                    dom: 'Bfrtip',
                    buttons: [
                        {
                            text: "Excel",
                            action: function (e, dt, node, config) {
                                var termId = $("#report5-termId").val();
                                var startQ = $("#report5-start").val();
                                var endQ = $("#report5-end").val();
                                var teacher = $("#report5-teacher").val();
                                var careerId = $("#report5-careerId").val();
                                var curriculumId = $("#report5-curriculumId").val();

                                window.location = `/admin/reportes/aulavirtual/videconferencias-integradas-por-seccion/descarga?termId=${termId}&teacher=${teacher}&startQ=${startQ}&endQ=${endQ}&careerId=${careerId}&curriculumId=${curriculumId}`;
                            }
                        }
                    ],
                    ordering: false,
                    columns: [
                        {
                            data: "course",
                            title: "Curso"
                        },
                        {
                            data: "section",
                            title: "Sección"
                        },
                        {
                            data: "teachers",
                            title: "Docentes"
                        },
                        {
                            data: "count",
                            title: "Clases virtuales"
                        },
                        {
                            data: "duration",
                            title: "Duración"
                        },
                        {
                            data: null,
                            title: "Detalle",
                            render: function (data) {
                                if (data.count != 0)
                                    return `<button data-id="${data.sectionId}" data-section="${data.course} - ${data.section}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only btn-detail"><i class="la la-bars"></i></button>`;
                                else
                                    return `<button class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only" disabled><i class="la la-bars"></i></button>`;
                            }
                        }
                    ]
                },
                events: function () {
                    this.object.on("click", ".btn-detail", function () {
                        var id = $(this).data("id");
                        var section = $(this).data("section");
                        datatable2.init(id);
                        $("#modal-vcs-2 h5").text(`Videoconferencias de ${section}`);
                        $("#modal-vcs-2").modal("show");
                    });
                },
                reload: function () {
                    this.object.ajax.reload();
                    this.events();
                },
                init: function () {
                    if (this.object !== null) {
                        this.object.destroy();
                        this.object = null;
                    }
                    this.object = $("#report-5").DataTable(this.options);
                    this.events();
                }
            },
            init: function () {
                this.report.init();
            }
        };

        var datatable2 = {
            report: {
                object: null,
                options: {
                    ajax: {
                        type: "GET",
                        data: function (data) {

                            data.termId = $("#report5-termId").val();
                            data.startQ = $("#report5-start").val();
                            data.endQ = $("#report5-end").val();

                            for (var i = 0; i < data.columns.length; i++) {
                                delete data.columns[i].search;
                                delete data.columns[i].orderable;
                                delete data.columns[i].searchable;
                            }
                        }
                    },
                    pageLength: 10,
                    ordering: false,
                    columns: [
                        {
                            data: "course",
                            title: "Curso"
                        },
                        {
                            data: "section",
                            title: "Grupo"
                        },
                        {
                            data: "name",
                            title: "Nombre"
                        },
                        {
                            data: "start",
                            title: "Inicio"
                        },
                        {
                            data: "end",
                            title: "Fin"
                        },
                        {
                            data: null,
                            title: "Asistencia",
                            render: function (data) {
                                if (data.integration != 0 && data.integration != 3) {
                                    return `<a href="/admin/reportes/aulavirtual/videoconferencias/asistencia/${data.id}" target="_blank" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only"><i class="la la-download"></i></a>`;
                                }
                                else {
                                    return '';
                                }
                            }
                        }
                    ]
                },
                reload: function () {
                    this.object.ajax.reload();
                },
                init: function (sectionId) {
                    if (this.object !== null) {
                        this.object.destroy();
                        this.object = null;
                    }
                    this.options.ajax.url = `/admin/reportes/aulavirtual/videoconferencias-por-seccion/${sectionId}/get`.proto().parseURL();
                    this.object = $("#report-5-detail").DataTable(this.options);
                }
            },
            init: function (sectionId) {
                this.report.init(sectionId);
            }
        };

        return {
            init: function () {
                datatable.init();
            },
            reload: function () {
                datatable.report.reload();
            }
        };

    }();

    const events = function () {

        $("#report1-termId").select2();
        $("#report2-termId").select2();
        $("#report3-termId").select2();
        $("#report4-termId").select2();
        $("#report5-termId").select2();

        $("#report1-start").datepicker();
        $("#report1-end").datepicker();
        $("#report2-start").datepicker();
        $("#report2-end").datepicker();
        $("#report3-start").datepicker();
        $("#report3-end").datepicker();
        $("#report4-start").datepicker();
        $("#report4-end").datepicker();
        $("#report5-start").datepicker();
        $("#report5-end").datepicker();

        $("#report-4-header").on("click", ".btn-report", function () {
            let end = $("#report4-end").val();
            let start = $("#report4-start").val();
            let termId = $("#report4-termId").val();
            window.location = `/admin/reportes/aulavirtual/videconferencias-no-integradas-por-escuela/excel/${termId}?start=${start}&end=${end}`;
        });

        $.ajax({
            url: `/admin/reportes/aulavirtual/periodos`.proto().parseURL()
        }).then(function (data) {

            $("#report1-termId").select2({
                data: data.items
            });

            $("#report1-termId").on("change", function (e) {
                report1();
            });

            $("#report1-start").on("change", function (e) {
                report1();
            });

            $("#report1-end").on("change", function (e) {
                report1();
            });

            $("#report2-termId").select2({
                data: data.items
            });

            $("#report2-termId").on("change", function (e) {
                report2.reload();
            });

            $("#report2-start").on("change", function (e) {
                report2.reload();
            });

            $("#report2-end").on("change", function (e) {
                report2.reload();
            });

            $("#report3-termId").select2({
                data: data.items
            });

            $("#report3-termId").on("change", function (e) {
                report3();
            });

            $("#report3-start").on("change", function (e) {
                report3();
            });

            $("#report3-end").on("change", function (e) {
                report3();
            });

            $("#report4-termId").select2({
                data: data.items
            });

            $("#report4-termId").on("change", function (e) {
                report4();
            });

            $("#report4-start").on("change", function (e) {
                report4();
            });

            $("#report4-end").on("change", function (e) {
                report4();
            });

            $("#report5-termId").select2({
                data: data.items
            });

            $("#report5-termId").on("change", function (e) {
                report5.reload();
            });

            $("#report5-start").on("change", function (e) {
                report5.reload();
            });

            $("#report5-end").on("change", function (e) {
                report5.reload();
            });
        });

        if ($("#report-2").length !== 0) {
            $.ajax({
                url: `/admin/reportes/aulavirtual/departamentos-academicos`.proto().parseURL()
            }).then(function (data) {

                $("#report2-academicDepartmentId").select2({
                    data: data.items,
                    allowClear: true
                });

                $("#report2-academicDepartmentId").on("change", function (e) {
                    report2.reload();
                });
            });
        }

        if ($("#report-5").length !== 0) {

            $("#report5-curriculumId").select2();

            $("#report5-curriculumId").on("change", function (e) {
                report5.reload();
            });

            $.ajax({
                url: `/admin/reportes/aulavirtual/escuelas`.proto().parseURL()
            }).then(function (data) {

                $("#report5-careerId").select2({
                    data: data.items,
                    allowClear: true
                });

                $("#report5-careerId").on("change", function (e) {
                    report5.reload();

                    $.ajax({
                        url: `/admin/reportes/aulavirtual/plan-de-estudios/${$("#report5-careerId").val()}`.proto().parseURL()
                    }).then(function (data) {

                        $("#report5-curriculumId").select2({
                            data: data.items,
                            allowClear: true
                        });

                        $("#report5-curriculumId").on("change", function (e) {
                            report5.reload();
                        });
                    });
                });
            });
        }

        let input2 = $("#report2-teacher")[0];
        let input5 = $("#report5-teacher")[0];

        function handleInput2() {
            report2.reload();
        }

        function handleInput5() {
            report5.reload();
        }

        if (input2 !== undefined) {
            input2.oninput = handleInput2;
        }

        if (input5 !== undefined) {
            input5.oninput = handleInput5;
        }
    };

    const charts = function () {
        report1();
        report2.init();
        report3();
        report4();
        report5.init();
    };

    return {
        init: function () {
            lang();
            events();
            charts();
        }
    };
}();

$(function () {
    Reports.init();
});