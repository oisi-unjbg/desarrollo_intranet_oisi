var index = function () {

    var TeacherId = $("#TeacherId").val();
    var TermId = $("#TermId").val();

    var CurrentNonTeachingLoadId = null;

    var datatable = {
        nonTeachingLoad: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/carga-no-lectiva/get-carga-docente`,
                    type: "GET",
                    data: function (data) {
                        data.termId = TermId;
                        data.userId = TeacherId;
                    }
                },
                columns: [
                    {
                        data: "name",
                        title : "Descripción"
                    },
                    {
                        data: "teachingLoadType",
                        title : "Tipo de C.N.L"
                    },
                    {
                        data : "hours",
                        title :"Horas"
                    },
                    {
                        data: "startDate",
                        title :"Fec. Inicio"
                    },
                    {
                        data: "endDate",
                        title : "Fec. Fin"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data) {
                            var tmp = "";
                            tmp += `<button title="Detalles" data-id="${data.id}" class="btn btn-primary m-btn m-btn--icon btn-sm btn-detailed m-btn--icon-only"><i class="la la-eye"></i></button> `;
                            tmp += `<button title="Actividades" data-id="${data.id}" class="btn-activities btn btn-secondary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-list-alt"></i></button> `;
                            tmp += `<button title="Entregables" data-id="${data.id}" class="btn-deliverables btn btn-secondary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-bars"></i></button> `;
                            return tmp;
                        }
                    }
                ]
            },
            events: {
                onDetailed: function () {
                    $("#nonteachingload_datatable").on("click", ".btn-detailed", function () {
                        var id = $(this).data("id");
                        modal.detailed.show(id);
                    })
                },
                onActivities: function () {
                    $("#nonteachingload_datatable").on("click", ".btn-activities", function () {
                        var id = $(this).data("id");
                        CurrentNonTeachingLoadId = id;
                        modal.activity.object.modal("show");
                        datatable.activities.reload();
                    })
                },
                onDeliverables: function () {
                    $("#nonteachingload_datatable").on("click", ".btn-deliverables", function () {
                        var id = $(this).data("id");
                        CurrentNonTeachingLoadId = id;
                        modal.deliverable.object.modal("show");
                        modal.deliverable.show();
                    })
                },
                init: function () {
                    this.onDetailed();
                    this.onActivities();
                    this.onDeliverables();
                }
            },
            init: function () {
                datatable.nonTeachingLoad.object = $("#nonteachingload_datatable").DataTable(datatable.nonTeachingLoad.options);
                datatable.nonTeachingLoad.events.init();
            }
        },
        activities: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/carga-no-lectiva/get-actividades`,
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
        init: function () {
            datatable.nonTeachingLoad.init();
        }
    }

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
            object: $("#modal_deliverables"),
            onAccept: function () {
                modal.deliverable.object.on("click", ".btn-approved-deliverable", function () {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El entregable será validado",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: `/admin/carga-no-lectiva/validar-entregable`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        modal.deliverable.show();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Entregable aprobado",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: e.responseText
                                        });
                                    }
                                });
                            });
                        }
                    })
                })
            },
            onReject: function () {
                modal.deliverable.object.on("click", ".btn-reject-deliverable", function () {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El entregable será rechazado",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: `/admin/carga-no-lectiva/rechazar-entregable`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        modal.deliverable.show();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Entregable rechazado",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: e.responseText
                                        });
                                    }
                                });
                            });
                        }
                    })
                })
            },
            show: function () {
                $("#modal_deliverables_content").html("");
                mApp.block("#modal_deliverables_content", {
                    message: "Cargando datos..."
                });

                modal.deliverable.object.modal("show");
                $.ajax({
                    url: `/admin/carga-no-lectiva/get-entregables?nonTeachingLoadId=${CurrentNonTeachingLoadId}`,
                    type: "GET",
                    dataType: "HTML"
                })
                    .done(function (e) {
                        $("#modal_deliverables_content").html(e);
                        mApp.unblock("#modal_deliverables_content");
                    });
            },
            init: function () {
                this.onAccept();
                this.onReject();
            }
        },
        init: function () {
            modal.deliverable.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            modal.init();
        }
    }
}();

$(() => {
    index.init();
});