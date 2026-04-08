var InitApp = function () {

    var highCharts = {
        schoolType: {
            draw: function (labels, datasets) {
                Highcharts.chart('school-type-chart-get', {
                    title: {
                        text: 'Cantidad de Ingresantes por Colegio'
                    },
                    chart: {
                        type: 'column'
                    },
                    xAxis: {
                        categories: labels,
                        crosshair: true
                    },
                    yAxis: {
                        min: 0,
                        allowDecimals: false,
                        title: {
                            text: ''
                        }
                    },
                    tooltip: {
                        shared: true,
                        valueDecimals: 0
                    },
                    plotOptions: {
                        column: {
                            pointPadding: 0.2,
                            borderWidth: 0
                        }
                    },
                    series: datasets,
                    dataLabels: [{
                        enabled: true,
                        inside: true,
                        style: {
                            fontSize: '16px'
                        }
                    }],
                    exporting: {
                        enabled: true,
                        buttons: {
                            contextButton: {
                                menuItems: ["downloadPDF", "downloadXLS"]

                            }
                        }
                    },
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
                    },
                    credits: {
                        text: '',
                        href: ''
                    },

                });
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-colegio`.proto().parseURL(),
                    data: {
                        termId: $("#term-select-1").val(),
                        facultyId: $("#faculty-select-1").val(),
                    }
                })
                    .done(function (data) {
                        highCharts.schoolType.draw(data.labels, data.datasets);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },
        career: {
            draw: function (labels, datasets) {
                Highcharts.chart('career-chart', {
                    title: {
                        text: 'Cantidad de Ingresantes por Escuela Profesional'
                    },
                    chart: {
                        type: 'column'
                    },
                    xAxis: {
                        categories: labels,
                        crosshair: true
                    },
                    yAxis: {
                        min: 0,
                        allowDecimals: false,
                        title: {
                            text: ''
                        }
                    },
                    tooltip: {
                        shared: true,
                        valueDecimals: 0
                    },
                    plotOptions: {
                        column: {
                            pointPadding: 0.2,
                            borderWidth: 0
                        }
                    },
                    series: datasets,
                    dataLabels: [{
                        enabled: true,
                        inside: true,
                        style: {
                            fontSize: '16px'
                        }
                    }],
                    exporting: {
                        enabled: true,
                        buttons: {
                            contextButton: {
                                menuItems: ["downloadPDF", "downloadXLS"]

                            }
                        }
                    },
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
                    },
                    credits: {
                        text: '',
                        href: ''
                    },

                });
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-escuela-profesional`.proto().parseURL(),
                    data: {
                        termId: $("#term-select-2").val(),
                        facultyId: $("#faculty-select-2").val(),
                    }
                })
                    .done(function (data) {
                        highCharts.career.draw(data.labels, data.datasets);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },
        province: {
            draw: function (labels, datasets) {
                Highcharts.chart('province-chart', {
                    title: {
                        text: 'Cantidad de Ingresantes por Provincia'
                    },
                    chart: {
                        type: 'column'
                    },
                    xAxis: {
                        categories: labels,
                        crosshair: true
                    },
                    yAxis: {
                        min: 0,
                        allowDecimals: false,
                        title: {
                            text: ''
                        }
                    },
                    tooltip: {
                        shared: true,
                        valueDecimals: 0
                    },
                    plotOptions: {
                        column: {
                            pointPadding: 0.2,
                            borderWidth: 0
                        },
                        series: {
                            cursor: 'pointer',
                            point: {
                                events: {
                                    click: function () {
                                        //alert('Category: ' + this.category + ', value: ' + this.y);
                                        //console.log(this);
                                        var index = this.index;
                                        highCharts.district.load(index);
                                    }
                                }
                            }
                        }
                    },
                    series: datasets,
                    dataLabels: [{
                        enabled: true,
                        inside: true,
                        style: {
                            fontSize: '16px'
                        }
                    }],
                    exporting: {
                        enabled: true,
                        buttons: {
                            contextButton: {
                                menuItems: ["downloadPDF", "downloadXLS"]

                            }
                        }
                    },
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
                    },
                    credits: {
                        text: '',
                        href: ''
                    },

                });
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-provincia`.proto().parseURL(),
                    data: {
                        termId: $("#term-select-3").val(),
                        facultyId: $("#faculty-select-3").val(),
                        careerId: $("#career-select-3").val(),
                        departmentId: $("#department-select-3").val(),
                    }
                })
                    .done(function (data) {
                        highCharts.province.draw(data.labels, data.datasets);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },
        district: {
            object: null,
            draw: function (labels, datasets) {
                this.object = Highcharts.chart('district-chart', {
                    title: {
                        text: 'Cantidad de Ingresantes por Distrito'
                    },
                    chart: {
                        type: 'column'
                    },
                    xAxis: {
                        categories: labels,
                        crosshair: true
                    },
                    yAxis: {
                        min: 0,
                        allowDecimals: false,
                        title: {
                            text: ''
                        }
                    },
                    tooltip: {
                        shared: true,
                        valueDecimals: 0
                    },
                    plotOptions: {
                        column: {
                            pointPadding: 0.2,
                            borderWidth: 0
                        }
                    },
                    series: datasets,
                    dataLabels: [{
                        enabled: true,
                        inside: true,
                        style: {
                            fontSize: '16px'
                        }
                    }],
                    exporting: {
                        enabled: true,
                        buttons: {
                            contextButton: {
                                menuItems: ["downloadPDF", "downloadXLS"]

                            }
                        }
                    },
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
                    },
                    credits: {
                        text: '',
                        href: ''
                    },

                });
            },
            load: function (index) {
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-distrito`.proto().parseURL(),
                    data: {
                        termId: $("#term-select-3").val(),
                        facultyId: $("#faculty-select-3").val(),
                        careerId: $("#career-select-3").val(),
                        departmentId: $("#department-select-3").val(),
                        index: index
                    }
                })
                    .done(function (data) {
                        highCharts.district.draw(data.labels, data.datasets);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            },
            destroy: function () {
                if (this.object != null) {
                    this.object.destroy();
                    this.object = null;
                }

                $("#district-chart").html("<h4 class='text-center'>Seleccione una Provincia</h4>");
            }
        },
        channel: {
            draw: function (labels, datasets) {
                Highcharts.chart('channel-chart', {
                    title: {
                        text: 'Cantidad de Ingresantes por Canal'
                    },
                    chart: {
                        type: 'column'
                    },
                    xAxis: {
                        categories: labels,
                        crosshair: true
                    },
                    yAxis: {
                        min: 0,
                        allowDecimals: false,
                        title: {
                            text: ''
                        }
                    },
                    tooltip: {
                        shared: true,
                        valueDecimals: 0
                    },
                    plotOptions: {
                        column: {
                            pointPadding: 0.2,
                            borderWidth: 0
                        }
                    },
                    series: datasets,
                    dataLabels: [{
                        enabled: true,
                        inside: true,
                        style: {
                            fontSize: '16px'
                        }
                    }],
                    exporting: {
                        enabled: true,
                        buttons: {
                            contextButton: {
                                menuItems: ["downloadPDF", "downloadXLS"]

                            }
                        }
                    },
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
                    },
                    credits: {
                        text: '',
                        href: ''
                    },

                });
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-canales`.proto().parseURL(),
                    data: {
                        termId: $("#term-select-4").val(),
                        facultyId: $("#faculty-select-4").val(),
                        careerId: $("#career-select-4").val(),
                    }
                })
                    .done(function (data) {
                        highCharts.channel.draw(data.labels, data.datasets);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },
        sex: {
            draw: function (labels, datasets) {
                Highcharts.chart('sex-chart', {
                    title: {
                        text: 'Cantidad de Ingresantes por Sexo'
                    },
                    chart: {
                        type: 'column'
                    },
                    xAxis: {
                        categories: labels,
                        crosshair: true
                    },
                    yAxis: {
                        min: 0,
                        allowDecimals: false,
                        title: {
                            text: ''
                        }
                    },
                    tooltip: {
                        shared: true,
                        valueDecimals: 0
                    },
                    plotOptions: {
                        column: {
                            pointPadding: 0.2,
                            borderWidth: 0
                        }
                    },
                    series: datasets,
                    dataLabels: [{
                        enabled: true,
                        inside: true,
                        style: {
                            fontSize: '16px'
                        }
                    }],
                    exporting: {
                        enabled: true,
                        buttons: {
                            contextButton: {
                                menuItems: ["downloadPDF", "downloadXLS"]

                            }
                        }
                    },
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
                    },
                    credits: {
                        text: '',
                        href: ''
                    },

                });
            },
            load: function () {
                $.ajax({
                    type: "GET",
                    url: `/reporte/ingresantes/ingresantes-por-sexo`.proto().parseURL(),
                    data: {
                        termId: $("#term-select-5").val(),
                        facultyId: $("#faculty-select-5").val(),
                        careerId: $("#career-select-5").val(),
                    }
                })
                    .done(function (data) {
                        highCharts.sex.draw(data.labels, data.datasets);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        },
    };

    var select2 = {
        terms: {
            init: function () {
                $.ajax({
                    url: `/periodos-preuniversitarios/get`.proto().parseURL()
                }).done(function (data) {
                    $(".select2-terms").select2({
                        data: data.items,
                        placeholder: "Seleccione un Periodo"
                    });

                    if (data.selected !== null) {
                        $("#term-select-1").val(data.selected);
                        $("#term-select-1").trigger("change.select2");

                        $("#term-select-2").val(data.selected);
                        $("#term-select-2").trigger("change.select2");

                        $("#term-select-3").val(data.selected);
                        $("#term-select-3").trigger("change.select2");

                        $("#term-select-4").val(data.selected);
                        $("#term-select-4").trigger("change.select2");

                        $("#term-select-5").val(data.selected);
                        $("#term-select-5").trigger("change.select2");
                    }

                    $("#term-select-1").on("change", function () {
                        highCharts.schoolType.load();
                    });
                    $('#term-select-1').trigger("change");

                    $("#term-select-2").on("change", function () {
                        highCharts.career.load();
                    });
                    $('#term-select-2').trigger("change");
                    
                    $("#term-select-3").on("change", function () {
                        highCharts.district.destroy();
                        highCharts.province.load();
                    });
                    $('#term-select-3').trigger("change");

                    $("#term-select-4").on("change", function () {
                        highCharts.channel.load();
                    });
                    $('#term-select-4').trigger("change");

                    $("#term-select-5").on("change", function () {
                        highCharts.sex.load();
                    });
                    $('#term-select-5').trigger("change");

                });
            }
        },
        faculties: {
            init: function () {
                $.ajax({
                    url: `/facultades/get`.proto().parseURL()
                }).done(function (result) {
                    result.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(".select2-faculties").select2({
                        data: result.items,
                        placeholder: "Seleccione una Facultad"
                    });

                    $("#faculty-select-1").on("change", function () {
                        highCharts.schoolType.load();
                    });

                    $("#faculty-select-2").on("change", function () {
                        highCharts.career.load();
                    });

                    $("#faculty-select-3").on("change", function () {
                        highCharts.district.destroy();
                        highCharts.province.load();

                        var facultyId = $("#faculty-select-3").val();

                        if (facultyId === _app.constants.guid.empty) {
                            $("#career-select-3").empty();
                            $("#career-select-3").select2({
                                placeholder: "Seleccione una Escuela",
                                disabled: true
                            });
                        } else {
                            select2.careers.load(facultyId, "#career-select-3");
                        }
                    });

                    $("#faculty-select-4").on("change", function () {
                        highCharts.channel.load();
                        var facultyId = $("#faculty-select-4").val();

                        if (facultyId === _app.constants.guid.empty) {
                            $("#career-select-4").empty();
                            $("#career-select-4").select2({
                                placeholder: "Seleccione una Escuela",
                                disabled: true
                            });
                        } else {
                            select2.careers.load(facultyId, "#career-select-4");
                        }
                    });

                    $("#faculty-select-5").on("change", function () {
                        highCharts.sex.load();

                        var facultyId = $("#faculty-select-5").val();

                        if (facultyId === _app.constants.guid.empty) {
                            $("#career-select-5").empty();
                            $("#career-select-5").select2({
                                placeholder: "Seleccione una Escuela",
                                disabled: true
                            });
                        } else {
                            select2.careers.load(facultyId, "#career-select-5");
                        }
                    });
                });
            }
        },
        careers: {
            init: function () {
                $(".select2-careers").select2({
                    placeholder: "Seleccione una Escuela",
                    disabled: true
                });

                $("#career-select-3").on("change", function () {
                    highCharts.district.destroy();
                    highCharts.province.load();
                });

                $("#career-select-4").on("change", function () {
                    highCharts.channel.load();
                });

                $("#career-select-5").on("change", function () {
                    highCharts.sex.load();
                });
            },
            load: function (facultyId, element) {
                $.ajax({
                    url: `/facultades/${facultyId}/carreras/get`.proto().parseURL()
                })
                    .done(function (result) {
                        result.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                        $(element).empty();

                        $(element).select2({
                            data: result.items,
                            minimumResultsForSearch: 10,
                            placeholder: "Seleccione una Escuela",
                            disabled: false
                        });
                    });
            }
        },
        departments: {
            init: function () {
                $.ajax({
                    url: `/departamentos/get`.proto().parseURL()
                }).done(function (data) {
                    $(".select2-departments").select2({
                        data: data.items,
                        placeholder: "Seleccione un Departamento"
                    });

                    $("#department-select-3").on("change", function () {
                        highCharts.district.destroy();
                        highCharts.province.load();
                    });
                });
            }
        },
        init: function () {
            this.departments.init();
            this.terms.init();
            this.faculties.init();
            this.careers.init();
        }
    };

    return {
        init: function () {
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
});