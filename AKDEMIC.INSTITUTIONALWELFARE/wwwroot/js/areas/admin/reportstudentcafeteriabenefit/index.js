var InitApp = function () {

    var datatable = {
        studentreport: {
            object: null,
            options: {
                serverSide: true,
                ajax: {
                    url: "/admin/reporte-historico-comedor/estudiantes".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#select-term").val();
                        data.sisfohClasification = $("#sisfo-clasification").val();
                        data.careerId = $("#careers").val();
                        data.categorizationLevelId = $("#categorizationLevels").val();
                    }
                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Estudiante",
                        data: "user"
                    },
                    {
                        title: "Código",
                        data: "userName"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Categorización",
                        data: "categorizationName"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "careerName"
                    },
                    {
                        title: "Clasificación SISFOH",
                        data: "sisfohClasification"
                    },
                    {
                        title: "Puntaje final",
                        data: "finalScore"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        MediaRecorder: false,
                        render: function (row) {
                            var template = "";
                            template += `<button data-id='${row.studentId}' class="btn btn-primary btn-sm m-btn btn-download-pdf-detail"><i class=\"la la-download\"></i></button> `;

                            return template;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            events: function () {
                $("#data-table").on("click", ".btn-download", function (e) {
                    e.preventDefault();
                    var $btn = $(this);
                    var id = $btn.data('id');
                    window.open(`/admin/reporte-ficha-socioeconomica/general/reporte/descarga-documento-sisfoh/${id}`.proto().parseURL(), '_blank');

                });

                $("#data-table").on("click", ".btn-download-pdf-detail", function () {
                    var btn = $(this);
                    btn.addLoader();
                    var studentId = $(this).data("id");
                    var termId = $("#select-term").val();
                    $.fileDownload(`/admin/reporte-ficha-socioeconomica/descargar-pdf-detalle/${SurveyId}/${studentId}/${termId}`.proto().parseURL())
                        .done(function () {
                            btn.removeLoader();
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        })
                        .fail(function (e) {
                            btn.removeLoader();
                            var response = decodeHTMLEntities(e);
                            toastr.error(response, "Error");
                        });
                })
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.studentreport.init();
        }
    };

    var select = {
        init: function () {
            this.term.init();
            this.sisfoh_clasfication.init();
            this.careers.init();
            this.categorizationLevels.init();
        },
        term: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/periodos/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#select-term").select2({
                        data: result.items
                    });

                    if (result.selected != null) {
                        $("#select-term").val(result.selected).trigger('change');
                    }
                });
            },
            events: function () {
                $("#select-term").on("change", function () {
                    datatable.studentreport.reload();
                    reportStudents.init();
                    reportSection.init();
                });
            }
        },
        sisfoh_clasfication: {
            init: function () {
                $("#sisfo-clasification").select2({
                    minimumResultsForSearch: -1
                });
                $("#sisfo-clasification").on('change', function () {
                    datatable.studentreport.reload();
                    reportStudents.init();
                    reportSection.init();
                });
            }
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#careers").select2({
                        data: result.items
                    });
                });
            },
            events: function () {
                $("#careers").on("change", function () {
                    datatable.studentreport.reload();
                    reportStudents.init();
                    reportSection.init();
                });
            }
        },
        categorizationLevels: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/categorizaciones/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#categorizationLevels").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#categorizationLevels").on("change", function () {
                    datatable.studentreport.reload();
                    reportStudents.init();
                    reportSection.init();
                });
            }
        }
    };

    var reportStudents = {
        init: function () {
            $.ajax({
                type: 'GET',
                url: `/admin/reporte-ficha-socioeconomica/obtener-reporte-alumno`.proto().parseURL(),
                data: {
                    id: SurveyId,
                    termId: $("#select-term").val(),
                    sisfohClasification: $("#sisfo-clasification").val(),
                    categorizationLevelId: $("#categorizationLevels").val(),
                    careerId: $("#careers").val()
                },
                beforeSend: function () {
                    mApp.block("#report_students", { type: "loader", message: "Cargando..." });
                },
                success: function (data) {
                    var sum = 0;
                    var categoriesData = [];
                    var finalData = [];
                    if (data != undefined && data != null) {
                        for (var i = 0; i < data.length; i++) {
                            categoriesData.push(data[i].name);
                            finalData.push(data[i].counter);
                            //sum += data[i].bachelorCount;
                        }
                    }
                    Highcharts.chart('report_students', {
                        title: {
                            text: "Cantidad de alumnos por categorización"
                        },

                        subtitle: {
                            text: `${data.length > 0 ? "" : "(No se encontraron datos)"}`
                        },

                        xAxis: {
                            categories: categoriesData
                        },
                        yAxis: {
                            title: {
                                text: ''
                            },

                        },
                        credits: {
                            text: '',
                            href: ''
                        },
                        series: [{
                            type: 'column',
                            colorByPoint: true,
                            data: finalData,
                            showInLegend: false
                        }],
                        exporting: {
                            enabled: false
                        },
                    });


                },
                //error: function () {
                //    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                //},
                complete: function () {
                    //$("#btnSend").removeLoader();
                    mApp.unblock("#report_students", { type: "loader", message: "Cargando..." });
                }
            });
        }
    };

    return {
        init: function () {
            select.init();
            datatable.init();
        }
    };
}();

$(function () {
    InitApp.init();
});