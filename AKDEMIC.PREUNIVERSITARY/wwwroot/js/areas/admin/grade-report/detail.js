var PreuniversitaryGradeDetailReport = function () {
    var id = $("#Id").val();
    var gradeDetailDatatable = null;
    

    var options = {
        responsive: true,
        processing: true,
        serverSide: false,
        bPaginate: false,
        ajax: {
            url: `/admin/reporte-de-notas/obtener-notas/${id}`.proto().parseURL(),
            dataSrc: ""
        },
        columns: [
            { title: "Grupo", data: "groupCode", orderable: false },
            { title: "Código del Curso", data: "courseCode", orderable: false },
            { title: "Curso", data: "courseName", orderable: false },
            { title: "Nota final", data: "grade", orderable: false }           

        ]
    };

    var datatable = {
        init: function () {
            if (gradeDetailDatatable === null) {
                gradeDetailDatatable = $(".grade-detail-datatable").DataTable(options);
            }
            else {
                gradeDetailDatatable.ajax.reload();
            }            
        }
    };  

    return {
        init: function () {
            datatable.init();            
        }
    };
}();

$(function () {
    PreuniversitaryGradeDetailReport.init();
});