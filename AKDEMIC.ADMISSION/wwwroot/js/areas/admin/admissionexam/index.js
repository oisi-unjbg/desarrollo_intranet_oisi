var InitApp = function () {

    var datatable = {
        exams: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/examen-admision/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#select_term").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: null,
                        title: "Es principal",
                        render: function (data) {
                            var status = {
                                "true": { "title": "Si", "class": " m-badge--success" },
                                "false": { "title": "No", "class": " m-badge--metal" },
                            };
                            return '<span class="m-badge ' + status[data.isPrincipal.toString()].class + ' m-badge--wide">' + status[data.isPrincipal.toString()].title + "</span>";
                        }
                    },
                    {
                        data: "weight",
                        title: "Peso"
                    },
                    {
                        data: "date",
                        title: "Fecha",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "280px",
                        render: function (data) {
                            var template = "";
                            var editUrl = `/admin/examen-admision/editar/${data.id}`.proto().parseURL();
                            var classroomUrl = `/admin/examen-admision/asignacion/${data.id}`.proto().parseURL();
                            //var gradeUrl = `/admin/examen-admision/notas/${data.id}`.proto().parseURL();
                            var gradeUrl = `/admin/examen-admision/asistencia/${data.id}`.proto().parseURL();

                            template += `<div class="dropdown ml-1">
                               <a href="#" class="btn m-btn m-btn--hover-accent m-btn--icon m-btn--icon-only m-btn--pill btn-info" data-toggle="dropdown"><i class="la la-ellipsis-h"></i></a><div class="dropdown-menu dropdown-menu-right">
                               <a title='Editar' class="dropdown-item"  href="${editUrl}"><i class="la la-edit"></i>Editar</a>
                               <a title='Aulas' class="dropdown-item "  href="${classroomUrl}"><i class="la la-edit"></i>Aulas</a>`;
                               //<a title='Notas' class="dropdown-item btn-manage"  href="${gradeUrl}"><i class="la la-gear"></i>Notas</a>`;
                            if (data.isPrincipal) {
                                template += `<a title='Asistencia Encargados' class="dropdown-item btn-manage"  href="${gradeUrl}"><i class="la la-list"></i>Asistencia Encargados</a>`;
                            }
                            template += `</div>
                                <button class="btn btn-danger m-btn btn-sm m-btn--icon btn-delete" data-id='${data.id}'><i class=\"la la-trash\"></i></button>`;
                            return template;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table").on("click", ".btn-edit", function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.edit.load(object);
                });

                $("#data-table").on("click", ".btn-detail", function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.detail.load(object);
                });

                $("#data-table").on("click", ".btn-delete", function (e) {
                    var id = $(this).data("id");
                    form.delete(id, `/admin/examen-admision/eliminar/post`.proto().parseURL());
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        applicationterm: {
            init: function () {
                $.ajax({
                    url: ("/periodos-admision/get").proto().parseURL()
                }).done(function (data) {
                    $(".aplicationterm-select2").select2({
                        placeholder: "Procesos de admisión",
                        data: data.items
                    });



                    $("#select_term").select2({
                        placeholder: "Procesos de admisión",
                        data: data.items,
                        minimumResultsForSearch: -1
                    });

                    if (data.selected) {
                        $("#select_term").val(data.selected).trigger("change");
                    }

                    datatable.exams.init();

                    $("#select_term").on("change", function () {
                        datatable.exams.reload();
                    });
                });
            },
        },
        channels: {
            init: function () {
                $.ajax({
                    url: "/canales/get".proto().parseURL()
                }).done(function (data) {
                    $(".channel-select2").select2({
                        placeholder: "Seleccione un canal",
                        data: data.items,
                        minimumResultsForSearch: -1
                    });                   
                });
            },
        }
    };

    var datepicker = {
        init: function () {
            $("#Date").datepicker({
                startDate: "0d"
            });
        }
    };

    var form = {
        init: function () {
            $("#admission-exam-modal-create-form").validate({
                submitHandler: function (e) {
                    mApp.block(".modal-content");
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function (data) {
                            toastr.success(_app.constants.toastr.message.success.edit, _app.constants.toastr.title.success);
                            window.location.href = "/admin/examen-admision/editar".proto().parseURL() + "/" + data.id;
                        })
                        .fail(function (e) {
                            toastr.error(e.responseText, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock(".modal-content");
                        });
                }
            });
        },
        delete: function (data, url) {
            //onclick ="admissionExam.ajax.swal.load.delete(this, event, '${"/admin/examen-admision/eliminar/post".proto().parseURL()}', '${data.proto().encode()}')"
            swal({
                preConfirm: function () {
                    return new Promise(function (resolve, reject) {
                        $.ajax({
                            data: {
                                id: data
                            },
                            type: "POST",
                            url: url
                        })
                            .always(function () {
                                swal.close();
                            })
                            .done(function () {
                                toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                datatable.exams.reload();
                            })
                            .fail(function () {
                                toastr.error("No se pudo eliminar el registro puesto que tiene  información relacionada", _app.constants.toastr.title.error);
                            });
                    });
                },
                title: _app.constants.swal.title.delete,
                type: "warning",
                showCancelButton: true,
                showLoaderOnConfirm: true
            });
        },
    };

    return {
        init: function () {
            //datatable.exams.init();
            select.applicationterm.init();
            select.channels.init();
            datepicker.init();
            form.init();

            $("#search").doneTyping(function () {
                datatable.exams.reload();
            });
        }
    };
}();

$(function () {
    InitApp.init();
});