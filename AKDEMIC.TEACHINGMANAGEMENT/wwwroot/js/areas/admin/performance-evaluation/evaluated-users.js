const Datatable = function () {
    const id = "#users-datatable";
    const templateId = $("#templateId").val();
    const academicDepartmentId = $("#academicDepartmentId").val();
    const toRoleId = $("#toRoleId").val();

    let datatable;

    const optionsToAll = {
        bPaginate: false,
        bLengthChange: false,
        bFilter: false,
        bInfo: false,
        ajax: {
            url: `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/${academicDepartmentId}/get`.proto().parseURL(),
            method: 'GET',
            dataSrc: "users",
            data: function (data) {
                delete data.columns;
                data.vigesimalScale = $("#vigesimalScale").is(":checked");
            }
        },
        columns: [
            {
                data: "userId",
                visible: false
            },
            {
                data: "userCode",
                orderable: false
            },
            {
                data: "userFullName",
                orderable: false
            },
            {
                data: "studentsEvaluation.total",
                orderable: false
            },
            {
                data: "studentsEvaluation.answered",
                orderable: false
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalStudentFinalGrade}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalStudentFinalGrade}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalDeanFinalGrade}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalDeanFinalGrade}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalAcademicDepartmentDirectorFinalGrade}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalAcademicDepartmentDirectorFinalGrade}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalCareerDirectorFinalGrade}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalCareerDirectorFinalGrade}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalResearchCoordinatorFinalGrade}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalResearchCoordinatorFinalGrade}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalSocialResponsabilityCoordinatorFinalGrade}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalSocialResponsabilityCoordinatorFinalGrade}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalTutoringCoordinatorFinalGrade}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalTutoringCoordinatorFinalGrade}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalFinalGradeAuthorities}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalFinalGradeAuthorities}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalFinalGrade}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalFinalGrade}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                className: "text-center",
                orderable: false,
                render: function (row) {
                    var id = row.userId;
                    return `<a href="/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/detalle/${id}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-eye"></i></a>`;
                }
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'PDF',
                action: function (e, dt, node, config) {
                    var url = `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/escuela/${academicDepartmentId}/get-pdf?vigesimalScale=${$("#vigesimalScale").is(":checked")}`
                    window.open(url, "_blank");
                }
            },
            {
                text: 'EXCEL',
                action: function (e, dt, node, config) {
                    var url = `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/escuela/${academicDepartmentId}/get-excel?vigesimalScale=${$("#vigesimalScale").is(":checked")}`
                    window.open(url, "_blank");
                }
            }
        ]
    };

    const optionsToOnlyStudents = {
        bPaginate: false,
        bLengthChange: false,
        bFilter: false,
        bInfo: false,
        ajax: {
            url: `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/${academicDepartmentId}/get`.proto().parseURL(),
            method: 'GET',
            dataSrc: "users",
            data: function (data) {
                delete data.columns;
                data.vigesimalScale = $("#vigesimalScale").is(":checked");
            }
        },
        columns: [
            {
                data: "userId",
                visible : false
            },
            {
                data: "userCode",
                orderable : false
            },
            {
                data: "userFullName",
                orderable: false
            },
            {
                data: "studentsEvaluation.total",
                orderable: false
            },
            {
                data: "studentsEvaluation.answered",
                orderable: false
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalStudentFinalGrade}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalStudentFinalGrade}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                orderable: false,
                render: function (row) {
                    var vigesimalScale = $("#vigesimalScale").is(":checked");
                    var tpm = "";

                    tpm += `<span class="input_result_vigesimal m--font-boldest2 ${vigesimalScale ? "" : "d-none"}">${row.vigesimalFinalGrade}</span>`;
                    tpm += `<span class="input_result_total m--font-boldest2 ${vigesimalScale ? "d-none" : ""}">${row.totalFinalGrade}</span>`;
                    return tpm;
                }
            },
            {
                data: null,
                orderable: false,
                className: "text-center",
                render: function (row) {
                    var id = row.userId;
                    return `<a href="/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/detalle/${id}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-eye"></i></a>`;
                }
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'PDF',
                action: function (e, dt, node, config) {
                    var url = `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/escuela/${academicDepartmentId}/get-pdf?vigesimalScale=${$("#vigesimalScale").is(":checked")}`
                    window.open(url, "_blank");
                }
            },
            {
                text: 'EXCEL',
                action: function (e, dt, node, config) {
                    var url = `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/escuela/${academicDepartmentId}/get-excel?vigesimalScale=${$("#vigesimalScale").is(":checked")}`
                    window.open(url, "_blank");
                }
            }
        ]
    };

    var loadDatatable = function () {
        if (TargetIsAll) {
            datatable = $(id).DataTable(optionsToAll);
        } else {
            datatable = $(id).DataTable(optionsToOnlyStudents);
        }
    };

    var reloadDatatable = function () {
        datatable.ajax.reload();
    }

    var events = {
        goToRanking: function () {
            $("#go_to_ranking").click(function () {
                var top = $("#max_top").val();
                var url = "";

                if (top === null || top === "") {
                    toastr.info("Es necesario ingresar un valor máximo.", "Información");
                    return;
                }

                if (academicDepartmentId == _app.constants.guid.empty) {
                    url = `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/clasificacion/departamento-academico/clasificacion/${top}`;
                }
                else {
                    url = `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/clasificacion/departamento-academico/clasificacion/${top}?academicDepartmentId=${academicDepartmentId}`;
                }

                window.location.href = url;
            });
        },
        onChangeScale: function () {
            $("#vigesimalScale").on("change", function () {
                if ($(this).is(":checked")) {
                    $(".input_result_vigesimal").removeClass("d-none");
                    $(".input_result_total").addClass("d-none");
                } else {
                    $(".input_result_vigesimal").addClass("d-none");
                    $(".input_result_total").removeClass("d-none");
                }
            });
        },
        init: function () {
            this.goToRanking();
            this.onChangeScale();
        }
    };

    return {
        init: function () {
            loadDatatable();
            events.init();
        },
        reload: function () {
            datatable.ajax.reload();
        }
    };
}();

$(function () {
    Datatable.init();
});