var index = function () {

    var datatable = {
        section: {
            object: null,
            options: {
                ajax: {
                    url: '/profesor/actas/get-datatable',
                    data: function (data) {
                        data.termId = $("#select_term").val();
                    }
                },
                columns: [
                    {
                        data: 'courseCode',
                        title: 'Código',
                        orderable: false
                    },
                    {
                        data: 'courseName',
                        title: 'Curso',
                        orderable: false
                    },
                    {
                        data: 'code',
                        title: 'Sección',
                        orderable: false
                    },
                    {
                        data: null,
                        title: 'Estado',
                        orderable: false,
                        render: function (row) {
                            var tpm = '';

                            if (row.evaluationReport) {
                                switch (row.evaluationReport.status) {
                                    case 1:
                                        return `<span class="m-badge m-badge--primary m-badge--wide">Generado</span>`;
                                    case 2:
                                        return `<span class="m-badge m-badge--warning m-badge--wide">Recibido</span>`;
                                    case 3:
                                        return `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                                    case 4:
                                        return `<span class="m-badge m-badge--primary m-badge--wide">Firmado</span>`;
                                    default:
                                        return `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;

                                }
                            }
                            else {
                                return `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                            }
                        }
                    },
                    {
                        data: null,
                        title: 'Opciones',
                        render: function (row) {
                            var tpm = "";

                            if (row.evaluationReport?.filePath) {

                                tpm += `<button type='button' title='Previsualizar' data-url="/file/${row.evaluationReport.filePath}" class="btn-preview btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-eye"></i></button> `;

                                if (row.evaluationReport.status == 1) {
                                    tpm += `<a href="/profesor/actas/firmar/${row.evaluationReport?.id}" class="btn btn-metal btn-sm m-btn m-btn m-btn--icon"><span><i class="la la-edit"></i><span>Firmar</span></span></a>`;
                                }
                            } else {
                                tpm += `<button type='button' data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn m-btn--icon btn-generate-evaluation-report"><span><i class="la la-edit"></i><span>Generar</span></span></a>`;
                            }

                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onGenerateEvaluationReport: function () {
                    $("#sections_datatable").on("click", ".btn-generate-evaluation-report", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Seguro desea continuar?",
                            text: "El acta será generada y no podrá ser modificada.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, continuar",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `/profesor/actas/validacion-generar-acta`,
                                        data: {
                                            sectionId: id
                                        },
                                        type: "POST"
                                    })
                                        .done(function () {
                                            events.generateEvaluationReport(id);
                                        })
                                        .fail(function (e) {

                                            var html = "<ul>";
                                            $.each(e.responseJSON, function (i, v) {
                                                html += `<li>${v}</li>`;
                                            })

                                            html += "</ul>";

                                            html += "<p class='font-weight-bold'>¿Seguro desea continuar?</p>";

                                            swal({
                                                title: "Se encontraron observaciones",
                                                html: html,
                                                type: "warning",
                                                showCancelButton: true,
                                                confirmButtonText: "Sí, continuar",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                cancelButtonText: "Cancelar",
                                                showLoaderOnConfirm: true,
                                                allowOutsideClick: () => !swal.isLoading(),
                                                preConfirm: () => {
                                                    return new Promise((resolve) => {
                                                        events.generateEvaluationReport(id);
                                                    });
                                                }
                                            });
                                        });
                                });
                            }
                        });
                    })
                },
                onPreviewPdf: function () {
                    $("#sections_datatable").on("click", ".btn-preview", function () {
                        var url = $(this).data("url");

                        var options = {
                            height: "600px",
                            pdfOpenParams: { view: 'FitV'}
                        };

                        PDFObject.embed(url, "#evaluation-report-pdf-viewer", options);
                        $("#modal_evaluation_report").modal("show");
                    })

                },
                init: function () {
                    this.onGenerateEvaluationReport();
                    this.onPreviewPdf();
                }

            },
            reload: function () {
                if (datatable.section.object == null) {
                    datatable.section.object = $("#sections_datatable").DataTable(datatable.section.options);
                } else {
                    datatable.section.object.ajax.reload();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            datatable.section.init();
        }
    }

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: `/periodos/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#select_term").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo"
                        });

                        $("#select_term").val(e.selected).trigger("change");
                    })
            },
            events: {
                onChange: function () {
                    $("#select_term").on("change", function () {
                        datatable.section.reload();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                select.term.events.init();
                select.term.load();
            }
        },
        init: function () {
            select.term.init();
        }
    }

    var events = {
        generateEvaluationReport: function (id) {
            $.ajax({
                url: `/profesor/actas/generar-acta`,
                data: {
                    sectionId: id
                },
                type: "POST"
            })
                .done(function (e) {
                    window.open(`/file/${e}`);
                    datatable.section.reload();
                    swal({
                        type: "success",
                        title: "Hecho!",
                        confirmButtonText: "Aceptar",
                        text: 'Acta generado con éxito.'
                    });
                })
                .fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        confirmButtonText: "Aceptar",
                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                    });
                });
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
        }
    }

}();

$(() => {
    index.init();
});