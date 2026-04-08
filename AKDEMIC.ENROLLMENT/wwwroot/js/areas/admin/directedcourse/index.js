var InitApp = function () {

    var datatable = {
        requests: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/cursos-dirigidos/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;

                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "term",
                        title: "Periodo Académico",
                    },
                    {
                        data: "code",
                        title: "Código",
                    },                   
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "course",
                        title: "Curso",
                    },
                    {
                        data: "teacher",
                        title: "Docente"
                    },
                    {
                        data: "date",
                        title: "F. Solicitud"
                    },
                    {
                        data: "status",
                        title: "Estado",
                        render: function (data) {
                            var status = {
                                0: { "title": "Pendiente", "class": " m-badge--metal" },
                                1: { "title": "Aprobado", "class": " m-badge--success" },
                                2: { "title": "Desaprobado", "class": " m-badge--danger" },
                                3: { "title": "Retirado", "class": " m-badge--warning" }
                            };
                            console.log(data);
                            return '<span class="m-badge ' + status[data].class + ' m-badge--wide">' + status[data].title + "</span>";
                        }
                    },
                    {
                        data: null,
                        title: "Nota",
                        orderable: false,
                        render: function (data) {
                            if (data.status !== 0) {
                                return data.grade;
                            }
                            return `<button data-object="${data.proto().encode()}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-grade"><span><i class="la la-edit"></i><span> Calificar</span></span></a>`;
                        }
                    }
                ],
                rowGrop: {
                    dataSrc: ['course']
                },
                columnDefs: [
                    {
                        visible: false,
                        targets: [0]
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                this.object
                    .on("click", ".btn-grade", function () {
                        var object = $(this).data("object");

                        object = object.proto().decode();

                        modal.load(object);
                    });
            },
            reload: function () {
                datatable.requests.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.requests.reload();
            });
        }
    };

    var modal = {
        load: function (data) {
            $("#course-name").html(data.course);
            $("#Id").val(data.id);

            $("#request-directedcourse-modal").modal("toggle");
        }
    };

    var form = {
        directedcourse: {
            object: null,
            clear: function () {
                this.object.resetForm();
            },
            init: function () {
                this.object = $("#directedcourse-form").validate({
                    submitHandler: function (form, e) {
                        e.preventDefault();

                        mApp.block("#directedcourse-form");

                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: $(form).serialize()
                        })
                            .done(function () {
                                $(".modal").modal("hide");
                                $(".m-alert").addClass("m--hide");
                                $("#directedcourse-form").trigger("reset");
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.requests.reload();
                            })
                            .fail(function (error) {
                                if (error.responseText !== null && error.responseText !== "") $("#directedcourse_msg_txt").html(error.responseText);
                                else $("#directedcourse_msg_txt").html(_app.constants.ajax.message.error);

                                $("#directedcourse-modal-form-alert").removeClass("m--hide").show();
                            })
                            .always(function () {
                                mApp.unblock("#directedcourse-form");

                            });
                    }
                });
            }
        }
    };

    return {
        init: function () {
            datatable.requests.init();
            search.init();
            form.directedcourse.init();
        }
    };
}();

$(function () {
    InitApp.init();
});