var auhtoritiescompliance = function () {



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
                url: `/admin/evaluacion-desempenio/cumplimiento-autoridades-get`.proto().parseURL(),
                method: 'GET',
                dataSrc: "",
                data: function (data) {
                    data.evaluationId = evaluationId;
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
                    data: "position",
                    title: "Cargo",
                    orderable : false
                },
                {
                    data: "fullName",
                    orderable : false,
                    title: "Apellidos y Nombres",
                },
                {
                    data: "programmed",
                    title: "Programado",
                    orderable: false

                },
                {
                    data: "evaluated",
                    orderable : false,
                    title: "Evaluado"
                },
                {
                    data: null,
                    title: "Estado",
                    orderable: false,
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
            rowGroup: {
                dataSrc: "faculty"
            },
            dom: 'Bfrtip',
            buttons: [
                {
                    text: 'Excel',
                    action: function (e, dt, node, config) {
                        var url = `/admin/evaluacion-desempenio/cumplimiento-autoridades-excel?evaluationId=${evaluationId}`;
                        window.open(url, "_blank");
                    }
                }
            ]
        },
        init: function () {
            mApp.block("#div_info", {
                message : "Cargando información"
            });

            this.object = $("#authority-datatable").DataTable(this.options);
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    };
}();

$(() => {
    auhtoritiescompliance.init();
});