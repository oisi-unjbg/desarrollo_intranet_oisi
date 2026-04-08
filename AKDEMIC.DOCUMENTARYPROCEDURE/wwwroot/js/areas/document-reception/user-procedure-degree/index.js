 

var StudentDegrees = function () {
    var datatable = null;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/mesa-partes/grados-titulos/alumnos-en-proceso`.proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: 'user',
                title: 'Estudiante',
                width: 120
            },
            {
                field: 'degree', 
                textAlign: "center",
                title: 'Grado o Título',
                width: 200
            },
            {
                field: "status",
                title: "Estado",
                textAlign: "center",
                width: 100,
                template: function (row) {
                    var status = {
                        0: { text:"Creado", class: "m-badge--info" },
                        1: { text: "Observado", class: "m-badge--success" },
                        2: { text: "Finalizado", class: "m-badge--metal" }
                    };
                    return "<span class=\"m-badge " + status[row.status].class + " m-badge--wide\">" + status[row.status].text + "</span>";
                }
            },
            {
                field: 'options',
                title: 'Opciones',
                sortable: false,
                filterable: false,
                width: 100,
                template: function (row) {
                    var tmp = "";
                    tmp += `<a data-id="${row.id}" href="/mesa-partes/grados-titulos/alumno-grado/${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon" ><span><i class="la la-eye"></i><span> Ver </span></span></a> `;
                    return tmp;
                }
            }
        ]
    };
     
    var eventsDatatable = function () {
        datatable.on('click', '.btn-info', function (e) {
            e.preventDefault();
            var id = $(this).data('id');
            $("#DegreeId").val(id);
            console.log(id);
            $('#add_student_modal').modal('show');
        });
    };

    var loadDatatable = function () {
        if (datatable !== null) {
            datatable.destroy();
            datatable = null;
        }
        datatable = $("#userdegreeprocedure-m-datatable").mDatatable(options);
        eventsDatatable();
    };

    return {
        init: function () { 
            loadDatatable(); 
        }
    }
}();

$(function () { 
    StudentDegrees.init();

  
});


