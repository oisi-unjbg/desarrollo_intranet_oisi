var initApp = function () {
    var templateId = $("#TemplateId").val();

    var datatable = {
        careers: {
            object: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: true,
                bInfo: false,
                searching: false,
                ajax: {
                    url: "/admin/evaluacion-desempenio/get-departamentos",
                    type: "GET",
                    dataSrc: "",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            if (row.id === _app.constants.guid.empty) {
                                tpm += `<a href='/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/departamento-academico' class='btn btn-primary btn-sm m-btn m-btn--icon'><span><i class='la la-bar-chart'></i><span>Ver Resultados</span></span></a>`;

                            } else {
                                tpm += `<a href='/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/departamento-academico/${row.id}' class='btn btn-primary btn-sm m-btn m-btn--icon'><span><i class='la la-bar-chart'></i><span>Ver Resultados</span></span></a>`;
                            }

                            if (IsAdmin) {
                                tpm += `<a href='/admin/evaluacion-desempenio/${templateId}/reporte-comentarios/${row.id}' class='ml-1 btn btn-primary btn-sm m-btn m-btn--icon'><span><i class='la la-file-excel-o'></i><span>Comentarios</span></span></a>`;
                            }

                            tpm += `<span class="ml-1 dropdown">`;
                            tpm += `<a href="#" class="btn btn-primary btn-sm m-btn m-btn--icon" data-toggle="dropdown" aria-expanded="true"><span><i class='la la-download'></i><span>Exportar</span></span></a>`;
                            tpm += `<div class="dropdown-menu dropdown-menu-right">`;
                            if (EnabledCriterions) {
                                tpm += `<a data-id='${row.id}' class="dropdown-item btn-report-criterions" href="#"><i class="la la-print"></i> Reporte Criterios</a>`;
                            }
                            tpm += `<a href='/admin/evaluacion-desempenio/exportar-constancia-consosolidado-pdf/${templateId}?academicDepartmentId=${row.id}' class="dropdown-item" href="#"><i class="la la-print"></i>Constancia</a>`;
                            tpm += `</div></span>`;
                            return tpm;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Exportar Comentarios',
                        action: function (e, dt, node, config) {
                            var url = `/admin/evaluacion-desempenio/${templateId}/reporte-comentarios`;
                            window.open(url, "_blank");
                        }
                    },
                    {
                        text: 'Exportar Consolidado',
                        action: function (e, dt, node, config) {
                            var url = `/admin/evaluacion-desempenio/resultados-docentes-detallado-alumnos-excel?performanceEvaluationId=${templateId}`;
                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            events: {
                onPrintPdf: function () {
                    datatable.careers.object.on("click", ".btn-report-criterions", function () {

                        mApp.block("#careers-datatable", {
                            message: 'Generando reporte...'
                        });

                        var academicDepartmentId = $(this).data("id");

                        $.ajax({
                            url: `/admin/evaluacion-desempenio/obtener-docentes-grafico-criterios?academicDepartmentId=${academicDepartmentId}&evaluationId=${templateId}`,
                            type: "GET"
                        })
                            .done(function (e) {

                                var url = `/admin/evaluacion-desempenio/exportar-resultado-docente-criterios-pdf`;

                                var teachers = [];

                                for (var i = 0; i < e.length; i++) {

                                    var higchartTeacher = Highcharts.chart('chart_container', {
                                        title: {
                                            text: ' '
                                        },
                                        chart: {
                                            type: 'column'
                                        },
                                        xAxis: {
                                            type: 'category'
                                        },
                                        yAxis: {
                                            min: 0,
                                            title: {
                                                text: ' '
                                            }
                                        },
                                        legend: {
                                            enabled: false
                                        },
                                        credits: {
                                            text: '',
                                            href: ''
                                        },
                                        series: [{
                                            name: " ",
                                            colorByPoint: true,
                                            dataLabels: [{
                                                enabled: true,
                                                inside: true,
                                                style: {
                                                    fontSize: '20px',
                                                    textOutline: 0
                                                }
                                            }],
                                            data:
                                                e[i].chartDataJson
                                        }],
                                        exporting: {
                                            sourceWidth: 1000,
                                            sourceHeight: 350,
                                        }
                                    });

                                    e[i].graphSVG = higchartTeacher.getSVGForExport();
                                }

                                var json = JSON.stringify(e);

                                $.fileDownload(url, {
                                    httpMethod: 'POST',
                                    dataType: "json", // data type of response
                                    contentType: "application/json",
                                    data: {
                                        json: json
                                    },
                                    successCallback: function () {
                                        mApp.unblock("#careers-datatable");
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    },
                                    failCallback: function (responseHtml, url) {
                                        mApp.unblock("#careers-datatable");
                                        var response = "Error al descargar el archivo.";
                                        if (responseHtml.includes("No se encontraron docentes")) {
                                            response = "No se encontraron docentes.";
                                        }
                                        toastr.error(response, "Error");
                                    }
                                });
                            })
                    })
                },
                init: function () {
                    this.onPrintPdf();
                }
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.options.order = [["1", "asc"]];
                this.object = $("#careers-datatable").DataTable(this.options);
                this.events.init();
            }
        },
        templates: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/evaluacion-desempenio/${templateId}/get-plantillas-asociadas`,
                    type: "GET"
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "role",
                        title: "Dirigido a"
                    },
                    {
                        data: "max",
                        title: "Rango de calificación"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var template = "";
                            template += `<button data-id='${row.id}' class='btn btn-preview btn-primary btn-sm m-btn m-btn--icon'><span><i class='la la-eye'></i><span>Ver</span></span></button>`;
                            return template;
                        }
                    }
                ]
            },
            events: {
                onPreview: function () {
                    $("#templates-datatable").on("click", ".btn-preview", function () {
                        var id = $(this).data("id");

                        mApp.block("#container_preview", {
                            message: "Cargando datos..."
                        });

                        $("#modal_template_preview").modal("show");

                        $.ajax({
                            url: `/admin/evaluacion-desempenio/previsualizar/${id}`,
                            type: "GET"
                        })
                            .done(function (e) {
                                $("#container_preview").html(e);
                            })

                    });
                },
                init: function () {
                    this.onPreview();
                }
            },
            init: function () {
                datatable.templates.object = $("#templates-datatable").DataTable(datatable.templates.options);
                datatable.templates.events.init();
            }
        },
        init: function () {
            this.careers.init();
            this.templates.init();
        }
    };

    var events = {
        onPublishResults: function () {
            $("#publish_results").on("click", function () {
                var $btn = $(this);

                var url = `/admin/evaluacion-desempenio/generar-resultados-escalafon/${templateId}`;

                $btn.addLoader();
                mApp.block(".m-content", {
                    message: "Guardando datos..."
                });


                $.ajax({
                    url: url,
                    type: "GET"
                })
                    .done(function (e) {
                        swal({
                            type: "success",
                            title: "Completado",
                            text: e,
                            confirmButtonText: "Excelente",
                            allowOutsideClick: false
                        }).then((result) => {
                            window.location.reload();
                        })
                    })
                    .fail(function (e) {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Entendido",
                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText,
                        });
                    })
                    .always(function () {
                        $btn.removeLoader();
                        mApp.unblock(".m-content");
                    })
            })
        },
        init: function () {
            $("#search").doneTyping(function () {
                datatable.careers.reload();
            });

            events.onPublishResults();
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    };
}();

$(() => {
    initApp.init();
});