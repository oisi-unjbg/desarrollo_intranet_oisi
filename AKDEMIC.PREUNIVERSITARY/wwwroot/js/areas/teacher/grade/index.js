var PreuniversitaryGrade = function () {

    var gradeDatatable = null;

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                gradeDatatable.ajax.reload();
            });
        }
    };
    var options = { 
        ajax: {
            url: "/profesor/notas/obtener-cursos-grupos".proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { title: "Código del Curso", data: "courseCode", orderable: false },
            { title: "Curso", data: "courseName", orderable: false },
            { title: "Grupo", data: "groupCode", orderable: false },           
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.done) {
                        tmp += `<span class="m-badge  m-badge--success m-badge--wide">Calificado</span>`;                        
                    } else {
                        tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-grade">`;
                        tmp += `<span><i class="la la-edit"></i><span>Calificar</span></span></button> `;
                    }
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (gradeDatatable === null) {
                gradeDatatable = $(".group-course-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                gradeDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            gradeDatatable.on("click", ".btn-grade", function () {
                let id = $(this).data("id");
                window.location.href = `/profesor/notas/calificar/${id}`.proto().parseURL();
            });            
        }
    };
    return {
        init: function () {
            inputs.init();
            datatable.init();
        }
    };
}();

$(function () {
    PreuniversitaryGrade.init();
});