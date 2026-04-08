var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                serverSide: false,
                //bPaginate: true,
                //bLengthChange: false,
                //bFilter: false,
                //bInfo: true,
                ajax: {
                    url: `/admin/asistencia-historico/estudiantes/listar/datatable`.proto().parseURL(),
                    method: 'GET',
                    dataSrc: "",
                    data: function (data) {
                        delete data.columns;
/*                        data.searchValue = $("#search").val();*/
                    },

                },
                pageLength: 20,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Nombre Completo",
                        data: "userFullName"
                    },
                    {
                        title: "Carrera",
                        data: "careerName"
                    },
                    {
                        title: "Nro faltas",
                        data: "absentCount"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            template += `<button id="btnView" type="button" `;
                            template += "class='btn btn-primary ";
                            template += "m-btn btn-sm m-btn--icon btn-view' ";
                            template += " data-id='" + data.cafeteriaStudentManagmentId + "'>";
                            template += "<span><i class='fa fa-eye'></i><span>Detalle</span></span></button>";

                            return template;
                        }
                    }
                ]
            },
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);
                datatable.students.events();
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            },
            
            events: function () {
                $("#data-table").on('click', '.btn-view', function () {
                    var studentId = $(this).data("id");

                    window.location.href = `/admin/asistencia-historico/estudiantes/listar/detalle/${studentId}`.proto().parseURL();

                });
            }
        },
        init: function () {
            datatable.students.init();
        }
    };



    //var search = {
    //    init: function () {
    //        $("#search").doneTyping(function () {
    //            datatable.search($("#search").val()).draw();
    //        });
    //    }
    //};

    return {
        init: function () {
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})