var student = function () {

    var evaluationId = $("#EvaluationId").val();
    var facultyId = $("#FacultyId").val();
    var totalProgrammed = 0;
    var totalEvaluated = 0;
    var datatable = {
        object: null,
        options: {
            bPaginate: false,
            bLengthChange: false,
            bFilter: false,
            bInfo: false,
            ajax: {
                url: `/admin/evaluacion-desempenio/cumplimiento-estudiantes-get`.proto().parseURL(),
                method: 'GET',
                dataSrc: "",
                data: function (data) {
                    data.evaluationId = evaluationId;
                    data.facultyId = facultyId;
                },
                complete: function (e) {
                    var result = JSON.parse(e.responseText);
                    $.each(result, function (i, v) {
                        totalProgrammed += v.programmed;
                        totalEvaluated += v.evaluated;
                    });

                    $("#totalProgrammed").text(totalProgrammed);
                    $("#totalEvaluated").text(totalEvaluated);

                    var total = 0.00;
                    if (totalProgrammed !== 0) {
                        total = (totalEvaluated / totalProgrammed) * 100;
                    }
                    $("#completed").text(`${total.toFixed(2)}%`);
                    mApp.unblock("#div_info");
                    $("#div_info").removeClass("d-none");
                }
            },
            columns: [
                {
                    data: "code",
                    title: "Cod",
                    orderable : false
                },
                {
                    data: "career",
                    title: "Escuela",
                    orderable: false
                },
                {
                    data: "programmed",
                    title: "Programado",
                    orderable: false
                },
                {
                    data: "evaluated",
                    title: "Evaluado",
                    orderable: false
                },
                {
                    data: null,
                    orderable: false,
                    title: "% Estado",
                    render: function (row) {
                        var template = "";
                        if (row.isCompleted) {
                            template += `<span class="m--font-primary">Completado</span>`;
                        } else {
                            template += `<span class="m--font-danger">Incompleto</span> ${row.status}%`;
                        }
                        return template;
                    }
                }
            ],
            dom: 'Bfrtip',
            buttons: [
                {
                    text: 'Excel',
                    action: function (e, dt, node, config) {
                        var url = `/admin/evaluacion-desempenio/cumplimiento-estudiantes-excel?evaluationId=${evaluationId}`;
                        window.open(url, "_blank");
                    }
                }
            ]
        },
        realod: function () {
            this.object.ajax.reload();
        },
        init: function () {
            this.object = $("#student-datatable").DataTable(this.options);
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    };
}();

$(() => {
    student.init();
});