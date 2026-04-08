var TutoringStudent = function () {

    var studentsDatatable = null;
    var url = new URL(window.location);
    var careerId = url.searchParams.get("careerId");
    var tutorId = url.searchParams.get("tutorId");

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: `${location.pathname}/get?careerId=${careerId}&tutorId=${tutorId}`.proto().parseURL(),
        },
        columns: [
            {
                title: "Foto",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.picture)
                        tmp += `<img src="${"/imagenes/" + row.picture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Nombre", data: "name" },
            { title: "DNI", data: "dni" },
            { title: "Usuario", data: "userName" },
            //{ title: "Sede", data: "campus" },
            { title: "Carrera", data: "career" },
            //{ title: "Período de Ingreso", data: "admissionTerm" },
            { title: "Horario de Sesión", data: "session" },
            //{ title: "Aula", data: "location" },
            { title: "Tutor", data: "tutor" },
            { title: "Referido el", data: "datetime" }
        ]
    };

    var datatable = {
        init: function () {
            if (studentsDatatable === null) {
                studentsDatatable = $(".students-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                studentsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(function () {
    TutoringStudent.init();
});