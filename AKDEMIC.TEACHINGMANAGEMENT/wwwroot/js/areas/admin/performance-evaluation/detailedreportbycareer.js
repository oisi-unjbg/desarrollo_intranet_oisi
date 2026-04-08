var report = function () {

    var EvaluationId = $("#EvaluationId").val();

    var chart = {
        load: function (academicDepartmentId) {
            mApp.block("#container_result", {
                message: "Cargando gráficos..."
            });

            $.ajax({
                url: `/admin/evaluacion-desempenio/${EvaluationId}/reporte-detallado/get-chart?academicDepartmentId=${academicDepartmentId}`,
                type: "GET",
                dataType : "HTMl"
            })
                .done(function (e) {
                    $("#container_export").removeClass("invisible");
                    $("#container_result").html(e);
                })
                .fail(function (e) {

                })
                .always(function () {
                    mApp.unblock("#container_result");
                });
        }
    };

    var events = {
        exportExcel: function () {
            $("#export_excel_btn").click(function () {
                window.open(`/admin/evaluacion-desempenio/${EvaluationId}/reporte-detallado/get-excel?academicDepartmentId=${$("#select_academic_department").val()}`, "_blank");
            });
        },
        init: function () {
            this.exportExcel();
        }
    }

    var select = {
        academicDepartment: {
            load: function () {
                $("#select_academic_department").select2({
                    ajax: {
                        delay: 1000,
                        url: "/get-departamentos-academicos"
                    },
                    placeholder: "Seleccione departamento académico"
                });
            },
            onChange: function () {
                $("#select_academic_department").on("change", function () {
                    chart.load($(this).val());
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        init: function () {
            this.academicDepartment.init();
        }
    };

    
    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

$(() => {
    report.init();
});