var Tutor = function () {

    var tutorsDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: false,
        order: [1, 'asc'],
        ajax: {
            url: "/tutorado/tutores/get".proto().parseURL(),
            dataSrc: ""
        },
        columns: [
            {
                title: "Foto",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.teacher.user.picture)
                        tmp += `<img src="${"/imagenes/" + row.teacher.user.picture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Nombre", data: "teacher.user.fullName" },
            { title: "DNI", data: "teacher.user.dni" },
            { title: "Escuela Profesional", data: "teacher.career.name" },
            { title: "Usuario", data: "teacher.user.userName" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.teacherId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (tutorsDatatable === null) {
                tutorsDatatable = $(".tutors-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                tutorsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            tutorsDatatable.on("click", ".btn-detail", function () {
                var id = $(this).data("id");
                location.href = `/tutorado/tutores/${id}/detalle`.proto().parseURL();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(function () {
    Tutor.init();
});