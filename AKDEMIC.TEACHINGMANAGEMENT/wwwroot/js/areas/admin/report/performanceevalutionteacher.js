var report = function () {

    var datatable = {
        performanceEvaluation: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/reportes/satisfaccion-docente/profesores-get",
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#term_select").val();
                        data.academicDepartmentId = $("#academic_department_select").val();
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "username",
                        title: "Usuario"
                    },
                    {
                        data: "name",
                        title: "Docente"
                    },
                    {
                        data: "academicDepartment",
                        title: "Departamento Académico"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tmp = "";
                            tmp += `<button data-id='${row.id}' class='btn-detail btn btn-primary btn-sm m-btn m-btn--icon' title="Detalles"><span><i class="la la-eye"></i><span>Detalles</span></span></button>`;
                            return tmp;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'PDF',
                        action: function (e, dt, node, config) {
                            var performanceEvaluation = $("#performance_evaluation_select").val();

                            if (performanceEvaluation === "" || performanceEvaluation === null) {
                                toastr.info("Es necesario seleccionar una encuesta.", "Información");
                                return;
                            }

                            var academicDepartment = $("#academic_department_select").val();

                            var url = `/admin/reportes/satisfaccion-docente/${performanceEvaluation}/consolidado-docente-seccion-pdf`;

                            if (academicDepartment !== "" && academicDepartment !== null && academicDepartment !== _app.constants.guid.empty) {
                                url += `/departamento/${academicDepartment}`;
                            }

                            window.open(url, "_blank");
                        }
                    },
                    {
                        text: 'EXCEL',
                        action: function (e, dt, node, config) {
                            var performanceEvaluation = $("#performance_evaluation_select").val();

                            if (performanceEvaluation === "" || performanceEvaluation === null) {
                                toastr.info("Es necesario seleccionar una encuesta.", "Información");
                                return;
                            }

                            var academicDepartment = $("#academic_department_select").val();

                            var url = `/admin/reportes/satisfaccion-docente/${performanceEvaluation}/consolidado-docente-seccion-excel`;

                            if (academicDepartment !== "" && academicDepartment !== null && academicDepartment !== _app.constants.guid.empty) {
                                url += `/departamento/${academicDepartment}`;
                            }

                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            events: {
                onDetail: function () {
                    $("#data-table").on("click", ".btn-detail",function () {
                        var id = $(this).data("id");
                        var termId = $("#term_select").val();
                        var performanceEvaluation = $("#performance_evaluation_select").val();

                        if (performanceEvaluation === "" || performanceEvaluation === null) {
                            toastr.info("Es necesario seleccionar una encuesta.", "Información");
                            return;
                        }

                        var url = `/admin/reportes/satisfaccion-docente/${id}/periodo/${termId}/encuesta/${performanceEvaluation}/detalle`;
                        window.location.href = url;
                    });
                },
                init: function () {
                    this.onDetail();
                }
            },
            reload: function () {
                if (this.object === null) {
                    this.object = $("#data-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }
            },
            init: function () {
                datatable.performanceEvaluation.events.init();
            }
        },
        init: function () {
            datatable.performanceEvaluation.init();
        }
    };

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get"
                })
                    .done(function (e) {
                        $("#term_select").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo"
                        });

                        $("#term_select").val(e.selected).trigger("change");
                    });
            },
            events: {
                onChange: function () {
                    $("#term_select").on("change", function () {
                        var id = $(this).val();
                        datatable.performanceEvaluation.reload();
                        select.performanceEvaluation.load(id);
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
                this.load();
            }
        },
        academicDepartment: {
            load: function () {
                $.ajax({
                    url: "/get-departamentos-academicos/v2"
                })
                    .done(function (e) {
                        e.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                        $("#academic_department_select").select2({
                            data: e,
                            placeholder: "Seleccionar periodo"
                        });
                    });
            },
            events: {
                onChange: function () {
                    $("#academic_department_select").on("change", function () {
                        datatable.performanceEvaluation.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        performanceEvaluation: {
            load: function (termId) {
                $.ajax({
                    url: `/get-encuestas-docente?termId=${termId}`
                })
                    .done(function (e) {
                        $("#performance_evaluation_select").select2({
                            data: e,
                            placeholder: "Seleccionar encuestas"
                        });
                    });
            },
            events: {
                onChange: function () {

                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            select.performanceEvaluation.init();
            select.term.init();
            select.academicDepartment.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.performanceEvaluation.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };



    return {
        init: function () {
            select.init();
            datatable.init();
            events.init();
        }
    };
}();

$(() => {
    report.init();
});