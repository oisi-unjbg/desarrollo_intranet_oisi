var InitApp = function () {

    var datatable = {
        turns: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/turnos-matricula/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "faculty",
                        title: "Facultad"
                    },

                    {
                        data: "startDatetime",
                        orderable: false,
                        title: "Horario 1er turno"
                    },
                    {
                        data: "endDatetime",
                        orderable: false,
                        title: "Horario último turno"
                    },

                    {
                        data: "wasExecuted",
                        title: "Generado",
                        render: function (data) {
                            if (data) {
                                return `<span class="m-badge m-badge--success m-badge--wide"> Generado </span>`;
                            }
                            return `<span class="m-badge m-badge--danger m-badge--wide"> Pendiente </span>`;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "260px",
                        render: function (data) {
                            var template = "";

                            template += `<button class="btn btn-info m-btn btn-sm m-btn--icon btn-edit" data-object='${data.proto().encode()}'><span><i class="la la-edit"></i><span>Editar</span></span></button> `;

                            if (!data.wasExecuted) template += `<button class="btn btn-brand m-btn btn-sm m-btn--icon btn-generate" data-object='${data.proto().encode()}'><span><i class="la la-gear"></i><span>Generar</span></span></button> `;
                            else template += `<button class="btn btn-brand m-btn btn-sm m-btn--icon btn-generate" data-object='${data.proto().encode()}'><span><i class="la la-gear"></i><span>Rehacer</span></span></button> `;

                            if (data.wasExecuted) template += `<button data-id='${data.careerId}' class='btn btn-success btn-sm m-btn btn-sm m-btn--icon m-btn--icon-only btn-students'><i class="la la-users"></i></button> `;

                            //template += `<button data-id='${data.id}' class='btn btn-danger btn-sm m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete'><i class="la la-trash"></i></button>`;
                            return template;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#ajax_data").DataTable(this.options);

                this.object.on("click", ".btn-edit", function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.edit.load(object);
                });

                this.object.on("click", ".btn-delete", function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });

                this.object.on("click", ".btn-generate", function () {
                    var obj = $(this).data("object");
                    obj = obj.proto().decode();

                    var careerId = obj.careerId;
                    var career = `${obj.career}`;

                    swal({
                        title: "Generación de Turnos por Escuela",
                        text: `Se generarán los turnos de matrícula para estudiantes de la Escuela de ${career}. Los turnos podrá ser generados nuevamente hasta que acabe el periodo de matrícula.`,
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Generar",
                        confirmButtonClass: "btn btn-brand m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: (data) => {
                            return new Promise(() => {
                                $.ajax({
                                    url: "/admin/turnos-matricula/turno-carrera/generar-carrera".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        careerId: careerId
                                    },
                                    success: function (data) {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Se generaron los turnos con éxito.",
                                            confirmButtonText: "Entendido"
                                        });

                                        datatable.turns.reload();
                                    },
                                    error: function (error) {
                                        var message = "Ocurrió un problema al procesar la información";
                                        if (error.responseText !== null && error.responseText !== "") message = error.responseText;

                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: message
                                        });
                                    }
                                });
                            });
                        }
                    });
                });

                this.object.on("click", ".btn-students", function (e) {
                    var careerId = $(this).data("id");
                    $("#careerId").val(careerId);

                    datatable.students.load();
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        students: {
            object: null,
            options: {
                filter:true,
                serverSide: false,
                ajax: {
                    url: "/admin/turnos-matricula/estudiantes/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.careerId = $("#careerId").val();
                    },
                    dataSrc: ""
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Nombre completo"
                    },
                    {
                        data: "academicyear",
                        title: "Ciclo",
                        width: "100px",
                    },
                    {
                        data: null,
                        title: "Orden Mérito",
                        width: "100px", 
                        render: function (data) {
                            return data.merit > 0 ? data.merit : "-";
                        }
                    },
                    {
                        data: null,
                        title: "Turno",
                        //width: 100,
                        render: function (data) {
                            return data.turn != null ? data.turn : "---";
                        }
                    },
                    {
                        data: null,
                        title: "Tipo",
                        width: "100px",
                        render: function (data) {
                            return data.isOnline ?
                                `<span class="m-badge m-badge--info m-badge--wide"> Online </span>`
                                : `<span class="m-badge m-badge--brand m-badge--wide"> Presencial </span>`;
                        }
                    }

                ],
                pageLength: 15
            },
            load: function () {
                if (datatable.students.object !== undefined && datatable.students.object != null) datatable.students.object.ajax.reload();
                else datatable.students.object = $("#students-table").DataTable(datatable.students.options);
                //this.adjust();
                $("#students-modal").modal("show");
            },
            search: function (term) {
                datatable.students.object.search(term).draw();
            }
        }
    };
    
    var datetimepicker = {
        init: function () {
            $(".datetimepicker-input").datetimepicker({
                format: "dd/mm/yyyy HH:ii P",
                showMeridian: true,
                //locale: "es",
                locale: moment.locale()
            }).on("dp.change", function (e) {
                //console.log("cambio");
                $(this).valid();
            });
        }
    };
    
    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    mApp.block("#create-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.turns.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-alert-text").html(error.responseText);
                        else $("#create-alert-text").html(_app.constants.ajax.message.error);

                        $("#create-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                this.object.resetForm();
                $("#cFacultyId").val(null).trigger("change");
                $("#Add_CareerId").val(null).trigger("change");
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.turns.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-alert-text").html(error.responseText);
                        else $("#edit-alert-text").html(_app.constants.ajax.message.error);

                        $("#edit-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#edit-modal").modal("toggle");

                $("#Edit_Id").val(object.id);

                $("#Edit_CareerId").val(object.careerId).trigger("change");
                $("#Edit_StartDateTime").val(object.startDatetime);
                $("#Edit_EndDateTime").val(object.endDatetime);

                $("#edit-modal").one("hidden.bs.modal", function (e) {
                        form.edit.clear();
                    });
            },
            clear: function () {
                this.object.resetForm();
                $("#Fields_TermId").val(null).trigger("change");
                $("#Edit_CareerId").val(null).trigger("change");
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "El turno de matrícula de la carrera seleccionado será eliminado.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/turnos-matricula/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.terms.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        },
        //init: function () {
        //    this.create.init();
        //    this.edit.init();
        //}
    };

    var select = {
        careers: {
            init: function () {
                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    $("#Add_CareerId").select2({
                        data: data.items,
                        dropdownParent: $("#create-modal")
                    });

                    $("#Edit_CareerId").select2({
                        data: data.items,
                        dropdownParent: $("#edit-modal")
                    });
                });
            }
        }
    };

    var events = {
        init: function () {
            $(".btn-generate-all").click(function () {
                swal({
                    title: "Generación de Turnos",
                    text: `Se generarán los turnos de matrícula para todas las carreras asignadas en la tabla.`,
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Generar",
                    confirmButtonClass: "btn btn-brand m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: (data) => {
                        return new Promise(() => {
                            $.ajax({
                                url: "/admin/turnos-matricula/turno-carrera/generar".proto().parseURL(),
                                type: "POST",
                                success: function (data) {
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "Se generaron los turnos con éxito.",
                                        confirmButtonText: "Entendido"
                                    });

                                    datatable.turns.reload();
                                },
                                error: function () {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un problema al procesar la información"
                                    });
                                }
                            });
                        });
                    }
                });
            });

            $('#students-modal').on('hidden.bs.modal', function () {
                $('#search-student').val('');
                datatable.students.search('');
            });
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.turns.reload();
            });

            $('#search-student').on('keyup', function () {
                datatable.students.search(this.value);
            });
        }

    };

    return {
        init: function () {
            datatable.turns.init();
            //form.init();
            select.careers.init();
            datetimepicker.init();
            events.init();
            search.init();
        }
    };
}();

$(function () {
    $(".shift-id").val($("#EnrollmentShiftId").val());
    InitApp.init();
});