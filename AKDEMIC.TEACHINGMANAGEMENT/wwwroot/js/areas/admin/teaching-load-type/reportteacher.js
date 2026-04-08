var report = function () {

    var CurrentNonTeachingLoadId = null;

    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/tipos-de-carga/reporte-docente-get",
                    type: "GET",
                    data: function (data) {
                        data.teachingLoadTypeId = $("#loadType").val();
                        data.searchValue = $("#search").val();
                        data.termId = $("#term_select").val();
                        data.academicDepartmentId = $("#academic_department_select").val();
                    }
                },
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
                        data: "teachingLoadType",
                        title: "Tipo de Carga"
                    },
                    {
                        data: "hours",
                        title: "Horas"
                    },
                    {
                        data: "endDate",
                        title: "Fec. Fin"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            var tmp = "";
                            tmp += `<button title="Detalles" data-id="${data.id}" class="btn btn-primary m-btn m-btn--icon btn-sm btn-detailed m-btn--icon-only"><i class="la la-eye"></i></button> `;
                            tmp += `<button title="Actividades" data-id="${data.id}" class="btn-activities btn btn-secondary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-list-alt"></i></button> `;
                            tmp += `<button title="Entregables" data-id="${data.id}" class="btn-deliverables btn btn-secondary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-bars"></i></button> `;

                            return tmp;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: "Exportar PDF",
                        action: function () {
                            var teachingLoadTypeId = $("#loadType").val();
                            var termId = $("#term_select").val();
                            var academicDepartmentId = $("#academic_department_select").val();
                            var url = `/admin/tipos-de-carga/report-docente-pdf?termId=${termId}&teachingLoadTypeId=${teachingLoadTypeId}&academicDepartmentId=${academicDepartmentId}`.proto().parseURL();
                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            events: {
                onDetailed: function () {
                    $("#report_datatable").on("click", ".btn-detailed", function () {
                        var id = $(this).data("id");
                        modal.detailed.show(id);
                    })
                },
                onActivities: function () {
                    $("#report_datatable").on("click", ".btn-activities", function () {
                        var id = $(this).data("id");
                        CurrentNonTeachingLoadId = id;
                        modal.activity.object.modal("show");
                        datatable.activities.reload();
                    })
                },
                onDeliverables: function () {
                    $("#report_datatable").on("click", ".btn-deliverables", function () {
                        var id = $(this).data("id");
                        CurrentNonTeachingLoadId = id;
                        modal.deliverable.object.modal("show");
                        datatable.deliverable.reload();
                    })
                },
                init: function () {
                    this.onDetailed();
                    this.onActivities();
                    this.onDeliverables();
                }
            },
            reload: function () {
                datatable.report.object.ajax.reload();
            },
            init: function () {
                datatable.report.events.init();
                datatable.report.object = $("#report_datatable").DataTable(datatable.report.options);
            }
        },
        activities: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/tipos-de-carga/carga-academica/actividades/datatable`,
                    type: "GET",
                    data: function (data) {
                        data.nonTeachingLoadId = CurrentNonTeachingLoadId;
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Descripción",
                        orderable: false
                    },
                    {
                        data: null,
                        width: "120",
                        className: "text-center",
                        title: "¿Completado?",
                        orderable: false,
                        render: function (row) {
                            var tpm = `<label class="m-checkbox m-checkbox--bold m-checkbox--state-primary"><input class="input-completed" data-id='${row.id}' type="checkbox" ${row.completed ? "checked" : ""} > &nbsp;<span></span></label>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.activities.object == null) {
                    datatable.activities.object = $("#datatable_teacher_activities").DataTable(datatable.activities.options);
                } else {
                    datatable.activities.object.ajax.reload();
                }
            },
        },
        deliverable: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/tipos-de-carga/carga-academica/entregables/datatable`,
                    type: "GET",
                    data: function (data) {
                        data.nonTeachingLoadId = CurrentNonTeachingLoadId;
                    }
                },
                columns: [
                    {
                        data: "name",
                        orderable: false,
                        title: "Nombre"
                    },
                    {
                        data: "status",
                        orderable: false,
                        title: "Estado",
                        render: function (row) {
                            var tpm = "";
                            if (row == "2") {
                                tpm = `<span class="m-badge m-badge--primary m-primary--wide">Aprobado</span>`;
                            } else if (row == "3") {
                                tpm = `<span class="m-badge m-badge--danger m-badge--wide">Rechazado</span>`;
                            } else {
                                tpm = `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                            }

                            return tpm;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a title="Descargar" target="_blank" href="/documentos/${row.fileUrl}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a> `;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                if (datatable.deliverable.object == null) {
                    datatable.deliverable.object = $("#datatable_teacher_deliverables").DataTable(datatable.deliverable.options);
                } else {
                    datatable.deliverable.object.ajax.reload();
                }

            },
        },
        init: function () {
            datatable.report.init();
        }
    };

    var modal = {
        detailed: {
            object: $("#modal_detailed"),
            show: function (id) {
                $("#modal_detailed_content").html("");
                mApp.block("#modal_detailed_content", {
                    message: "Cargando datos..."
                });

                modal.detailed.object.modal("show");
                $.ajax({
                    url: `/admin/tipos-de-carga/reporte-docente-detalle-get?id=${id}`,
                    type: "GET",
                    dataType: "HTML"
                })
                    .done(function (e) {
                        $("#modal_detailed_content").html(e);
                        mApp.unblock("#modal_detailed_content");
                    });
            }
        },
        activity: {
            object: $("#modal_activities"),
        },
        deliverable: {
            object: $("#modal_deliverables")
        }
    }

    var select = {
        loadType: {
            load: function () {
                $.ajax({
                    url: "/tipos-de-carga"
                })
                    .done(function (e) {
                        $("#loadType").select2({
                            placeholder: "Seleccionar tipo de carga",
                            data : e.items
                        })
                    })
            },
            onChange: function () {
                $("#loadType").on("change", function () {
                    datatable.report.reload();
                })
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get"
                })
                    .done(function (e) {
                        $("#term_select").select2({
                            placeholder: "Seleccionar tipo de carga",
                            data: e.items
                        })

                        $("#term_select").val(e.selected).trigger("change");
                        select.term.onChange();
                    })
            },
            onChange: function () {
                $("#term_select").on("change", function () {
                    datatable.report.reload();
                })
            },
            init: function () {
                this.load();
            }
        },
        academicDepartment: {
            load: function () {
                $.ajax({
                    url: "/get-departamentos-academicos/v2"
                })
                    .done(function (e) {
                        $("#academic_department_select").select2({
                            placeholder: "Seleccionar departamentos académicos",
                            data: e
                        });

                        select.academicDepartment.onChange();
                    })
            },
            onChange: function () {
                $("#academic_department_select").on("change", function () {
                    datatable.report.reload();
                })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.loadType.init();
            select.term.init();
            select.academicDepartment.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            })
        },
        init: function () {
            this.onSearch();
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