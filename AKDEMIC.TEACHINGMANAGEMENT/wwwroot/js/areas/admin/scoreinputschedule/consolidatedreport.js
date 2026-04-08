var report = function () {

    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/cronograma-de-ingreso-de-notas/get-reporte-consolidado",
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#select2-terms").val();
                        data.careerId = $("#select2-careers").val();
                        data.search = $("#search").val();
                        data.curriculumId = $("#curriculum").val();
                        data.status = $("#status").val();
                    }
                },
                pageLength: 10,
                columns: [
                    {
                        data: "courseCode",
                        title: "Código",
                        orderable: false
                    },
                    {
                        data: "courseName",
                        title: "Curso",
                        orderable: false
                    },
                    {
                        data: "section",
                        title: "Sección",
                        orderable: false
                    },
                    {
                        data: "evaluations",
                        title: "Cant. Evaluaciones",
                        orderable: false
                    },
                    {
                        data: null,
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            if (row.hasEvaluations) {
                                if (row.complete) {
                                    tpm += `<span class="m-badge m-badge--success m-badge--wide">Cumplió</span>`;
                                } else {
                                    tpm += `<span class="m-badge m-badge--danger m-badge--wide">Pendiente</span>`;
                                }
                            } else {
                                tpm += `<span class="m-badge m-badge--warning m-badge--wide">Sin Evaluaciones</span>`;

                            }
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                datatable.report.object = $("#ajax_data").DataTable(this.options);
            }
        },
        init: function () {
            this.report.init();
        }
    };

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get",
                    type : "GET"
                })
                    .done(function (e) {
                        $("#select2-terms").select2({
                            placeholder: "Seleccionar periodo",
                            data: e.items
                        });

                        $("#select2-terms").val(e.selected).trigger("change");

                        $("#select2-terms").on("change", function () {
                            datatable.report.reload();
                        });
                    })
            },
            init: function () {
                this.load();
            }
        },
        career: {
            load: function () {
                $.ajax({
                    url: "/solo-carreras/v2/get",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#select2-careers").select2({
                            placeholder: "Seleccionar periodo",
                            data: e.items
                        });

                        $("#select2-careers").on("change", function () {
                            var careerId = $(this).val();
                            select.curriculum.load(careerId);
                            datatable.report.reload();                           
                        });
                    });
            },
            init: function () {
                this.load();
            }
        },
        curriculum: {
            load: function (careerId) {
                $.ajax({
                    url: `/planes2?careerId=${careerId}`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#curriculum").empty();

                        $("#curriculum").select2({
                            disabled: false,
                            data: e,
                            placeholder: "Selecciona plan"
                        });

                        $("#curriculum").val(null).trigger("change");
                    });
            },
            events: {
                onChange: function () {
                    $("#curriculum").on("change", function () {
                        datatable.report.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $("#curriculum").select2({
                    disabled: true,
                    placeholder: "Selecciona plan"
                });
                this.events.init();
            }
        },
        status: {
            load: function (careerId) {
                $("#status").select2({
                    placeholder: "Selecciona estado",
                    minimumResultsForSearch: -1
                });

                $("#status").on("change", function () {
                    datatable.report.reload();
                });
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.term.init();
            this.career.init();
            this.curriculum.init();
            this.status.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            });
        },
        onPrintPDF: function () {
            $("#btn_consolidatd_report_pdf").on("click", function () {
                var termId = $("#select2-terms").val();
                var careerId = $("#select2-careers").val();
                var curriculumId = $("#curriculum").val();
                var status = $("#status").val();
                var url = `/admin/cronograma-de-ingreso-de-notas/get-reporte-consolidado-pdf?termId=${termId}&careerId=${careerId}&curriculumId=${curriculumId}&status=${status}`;
                window.open(url, "_blank");
            });
        },
        onPrintEXCEL: function () {
            $("#btn_consolidatd_report_excel").on("click", function () {
                var termId = $("#select2-terms").val();
                var careerId = $("#select2-careers").val();
                var curriculumId = $("#curriculum").val();
                var status = $("#status").val();
                var url = `/admin/cronograma-de-ingreso-de-notas/get-reporte-consolidado-excel?termId=${termId}&careerId=${careerId}&curriculumId=${curriculumId}&status=${status}`;
                window.open(url, "_blank");
            });
        },
        init: function () {
            this.onSearch();
            this.onPrintPDF();
            this.onPrintEXCEL();
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    report.init();
});
