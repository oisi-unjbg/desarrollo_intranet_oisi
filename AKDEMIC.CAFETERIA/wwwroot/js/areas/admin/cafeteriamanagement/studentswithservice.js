var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/gestion-cafeteria/estudiantes-con-servicio/listar`.proto().parseURL(),
                data: function (data) {
                    data.searchValue = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Carrera",
                        data: "careerName"
                    },
                    {
                        title: "Estado",
                        data: null,
                        render: function (data) {
                            var template = "";
                            //Edit
                            if (data.status == 1) {
                                template = `<span class="m-badge m-badge--success m-badge--wide">${data.statusText}</span>`;
                            }
                            else if (data.status == 2) {
                                template = `<span class="m-badge m-badge--danger m-badge--wide">${data.statusText}</span>`;
                            }


                            return template;
                        }
                    },
                    {
                        title: "DNI",
                        data: "document"
                    },
                    {
                        title: "Observación",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            if (data.existReservation) {
                                template += data.reservationTypeText;
                            } else if (data.existObservation) {

                                template += data.observationTypeText;
                            }
                            return template;
                        }


                    },

                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            if (data.status == 1) {

                                template += `<button id="btnDisable" type="button" `;
                                template += "class='btn btn-danger ";
                                template += "m-btn btn-sm m-btn--icon btn-disable' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Deshabilitar</span></span></button>";

                            } else if (data.status == 2) {

                                template += `<button id="btnEnable" type="button" `;
                                template += "class='btn btn-primary ";
                                template += "m-btn btn-sm m-btn--icon btn-enable' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Habilitar</span></span></button>";
                            }
                            
                            return template;
                        }
                    }

                ]
            }),
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            }
        },
        init: function () {
            datatable.students.init();
            this.events();
        },
        events: function () {


            $("#data-table").on('click', '.btn-enable', function () {
                var id = $(this).data("id");
                $(".btn-enable").addLoader();
                $.ajax({
                    url: (`/admin/gestion-cafeteria/cambiar-estado-estudiante/${id}/post`).proto().parseURL(),
                    type: "POST",
                }).done(function () {
                    $(".modal").modal("hide");
                    $(".m-alert").addClass("m--hide");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    datatable.students.reload();
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    $(".btn-enable").removeLoader();
                }).always(function () {

                });
            });

            $("#data-table").on('click', '.btn-disable', function () {
                var id = $(this).data("id");
                $(".btn-disable").addLoader();
                $.ajax({
                    url: (`/admin/gestion-cafeteria/cambiar-estado-estudiante/${id}/post`).proto().parseURL(),
                    type: "POST",
                }).done(function () {
                    $(".modal").modal("hide");
                    $(".m-alert").addClass("m--hide");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    datatable.students.reload();
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    $(".btn-disable").removeLoader();
                }).always(function () {

                });
            });
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            });
        }
    };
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