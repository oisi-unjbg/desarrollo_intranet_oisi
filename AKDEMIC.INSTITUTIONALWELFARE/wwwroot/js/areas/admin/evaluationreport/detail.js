var InitApp = function () {
    var evaluationReportId = $("#EvaluationReportId").val();
    var datatable = {
        studentsreport: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/generacion-actas/acta/${evaluationReportId}/datatable`.proto().parseURL(),
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Estudiante",
                        data: "student"
                    },
                    {
                        title: "Nota",
                        data: "finalGrade"
                    }                    
                ]
            }),
            reload: function () {
                datatable.studentsreport.object.ajax.reload();
            },
            init: function () {
                datatable.studentsreport.object = $("#data-table").DataTable(datatable.studentsreport.options);
            }
        },
        init: function(){
            this.studentsreport.init();
        }
    };
    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
})