const Datatable = function () {
    const id = "#users-datatable";
    const templateId = $("#templateId").val();
    const academicDepartmentId = $("#academicDepartmentId").val();
    var top = $("#topNumber").val();

    const toRoleId = $("#toRoleId").val();

    let datatable;

    const optionsToAll = {
        bPaginate: false,
        bLengthChange: false,
        bFilter: false,
        bInfo: false,
        ajax: {
            url: `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/${academicDepartmentId}/clasificacion/get`.proto().parseURL(),
            method: 'GET',
            dataSrc: "users",
            data: function (data) {
                data.top = $("#topNumber").val();
                delete data.columns;
            }
        },
        columns: [
            {
                data: "userId",
                visible: false
            },
            {
                data: "number",
                orderable: false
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
                data: "vigesimalStudentFinalGrade",
                orderable: false,
                render: function (row) {
                    return `<span class="m--font-boldest2">${row}</span>`;
                }
            },
            {
                data: "vigesimalFinalGradeAuthorities",
                orderable: false,
                render: function (row) {
                    return `<span class="m--font-boldest2">${row}</span>`;
                }
            },
            {
                data: "vigesimalFinalGrade",
                orderable: false,
                render: function (row) {
                    return `<span class="m--font-boldest2">${row}</span>`;
                }
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'PDF',
                action: function (e, dt, node, config) {
                    var url = `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/${academicDepartmentId}/clasificacion/get-pdf?top=${top}`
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
            url: `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/${academicDepartmentId}/clasificacion/get`.proto().parseURL(),
            method: 'GET',
            dataSrc: "users",
            data: function (data) {
                data.top = $("#topNumber").val();
                delete data.columns;
            }
        },
        columns: [
            {
                data: "userId",
                visible: false
            },
            {
                data: "number",
                orderable: false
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
                data: "vigesimalStudentFinalGrade",
                orderable: false,
                render: function (row) {
                    return `<span class="m--font-boldest2">${row}</span>`;
                }
            },
            {
                data: "vigesimalFinalGrade",
                orderable: false,
                render: function (row) {
                    return `<span class="m--font-boldest2">${row}</span>`;
                }
            },
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: 'PDF',
                action: function (e, dt, node, config) {
                    var url = `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/${academicDepartmentId}/clasificacion/get-pdf?top=${top}`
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

    return {
        init: function () {
            loadDatatable();
        },
    };
}();

$(function () {
    Datatable.init();
});