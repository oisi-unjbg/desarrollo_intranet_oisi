var InitApp = function () {
    var datatable = {
        tutoringCoordinator: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/coordinadores/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.careerId = $("#career-filter").val();
                        data.search = $("#search").val().toUpperCase();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Foto",
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            var tmp = "";
                            if (row.user.picture)
                                tmp += `<img src="${"/imagenes/" + row.user.picture}" width="50px" />`;
                            else
                                tmp += `<img src="/images/demo/user.png" width="50px" />`;
                            return tmp;
                        }
                    },
                    {
                        title: "Nombre",
                        data: "user.fullName"
                    },
                    {
                        title: "DNI",
                        data: "user.dni"
                    },
                    {
                        title: "Escuela",
                        data: "career.name"
                    },
                    {
                        title: "Usuario",
                        data: "user.userName"
                    },
                    {
                        title: "Tiempo",
                        data: "user.teachers[0].teacherDedication.name"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            var tmp = "";
                            //Editar
                            tmp += `<button type='button' data-id="${row.userId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                            tmp += `<span><i class="la la-edit"></i><span>Editar</span></span></button> `;

                            //Eliminar
                            tmp += `<button type='button' data-id="${row.userId}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                            tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                            return tmp;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Lista de Coordinadores de Tutoria',
                        exportOptions: {
                            columns: [1, 2, 3, 4, 5]
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Lista de Coordinadores de Tutoria',
                        exportOptions: {
                            columns: [1, 2, 3, 4, 5]
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-edit', function () {
                    var id = $(this).data("id");
                    modal.edit.show(id);
                });

                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    modal.delete(id);
                });
            }
        },
        init: function () {
            this.tutoringCoordinator.init();
        }
    };

    var modal = {
        create: {
            object: $("#create-existing-form").validate({
                submitHandler: function (form, e) {
                    $("#btnCreateCoorExisting").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.tutoringCoordinator.reload();
                        modal.create.clear();
                        $("#btnCreateCoorExisting").removeLoader();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnCreateCoorExisting").removeLoader();
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            clear: function () {
                modal.create.object.resetForm();
                $("#Add_CareerId").val(0).trigger("change");
                $("#Add_TeacherId").text('');
                $("#btnCreateCoorExisting").removeLoader();
            },
            events: function () {
                $("#addTutoringCoordinator").on("hidden.bs.modal", function () {
                    modal.create.clear();
                });
            }
        },
        edit: {
            object: $("#edit-existing-form").validate({
                submitHandler: function (form, e) {
                    $("#btnEditCoorExisting").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.tutoringCoordinator.reload();
                        modal.edit.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnEditCoorExisting").removeLoader();
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/admin/coordinadores/${id}/get2`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    var formElements = $("#edit-existing-form").get(0).elements;
                    formElements["Edit_CareerHiddenId"].value = result.careerId;
                    $("#Edit_CareerId").val(result.careerId).trigger("change");
                    $('#Edit_CareerId').prop('disabled', 'disabled');
                    $("#Edit_Type").val(result.type).trigger("change");
                    $(`#Edit_TeacherId`).append(`<option value = "${result.userId}" selected="selected">${result.name} </option>`);
                    $("#editTutoringCoordinator").modal("show");
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                }).always(function () {

                });
            },
            show: function (id) {
                $("#btnEditCoorExisting").removeLoader();
                modal.edit.load(id);
                $("#editTutoringCoordinator").modal("toggle");
            },
            clear: function () {
                modal.edit.object.resetForm();
            },
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El coordinador de tutorias será eliminado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/coordinadores/eliminar-coordinador/post").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El coordinador de tutorias ha sido eliminado con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.tutoringCoordinator.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El coordinador de tutorias presenta información relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        init: function () {
            this.create.events();
        }

    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.tutoringCoordinator.reload();
            });
        }
    };

    var select2 = {
        init: function () {
            this.careers.init();
            this.typeTime.init();
            this.teachers.init();

        },
        teachers: {
            init: function () {
                $(`#create-existing-form .select2-teachers`).select2({
                    ajax: {
                        data: function (params) {
                            var data = {
                                search: params.term || params.q || "",
                                query: params.q || params.term || "",
                                type: params._type,
                                page: params.page || 1
                            };
                            return data;
                        },
                        delay: 300,
                        type: "GET",
                        url: `/api/profesores/carga-academica/select2/get`.proto().parseURL(),
                        cache: true
                    },
                    placeholder: "Profesor",
                    dropdownParent: $(`#addTutoringCoordinator`),
                    processResults: function (data, params) {
                        var result = {
                            results: data.items
                        };
                        return result;
                    }
                });

                $(`#edit-existing-form .select2-teachers`).select2({
                    ajax: {
                        data: function (params) {
                            var data = {
                                search: params.term || params.q || "",
                                query: params.q || params.term || "",
                                type: params._type,
                                page: params.page || 1
                            };
                            return data;
                        },
                        delay: 300,
                        type: "GET",
                        url: `/api/profesores/carga-academica/select2/get`.proto().parseURL(),
                        cache: true
                    },
                    placeholder: "Profesor",
                    dropdownParent: $(`#editTutoringCoordinator`),
                    processResults: function (data, params) {
                        var result = {
                            results: data.items
                        };
                        return result;
                    }
                });
            }
        },
        careers: {
            init: function () {
                this.events();
                this.load();
            },
            load: function () {
                $.ajax({
                    url: "/api/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $("#career-filter").select2({
                        data: result.items
                    });

                    $("#Add_CareerId").select2({
                        data: result.items,
                        placeholder: "Escuelas",
                        dropdownParent: $("#addTutoringCoordinator .modal-body")
                    });

                    $("#Edit_CareerId").select2({
                        data: result.items,
                        placeholder: "Escuelas",
                        dropdownParent: $("#editTutoringCoordinator .modal-body")
                    });

                });
            },
            events: function () {
                $("#career-filter").on("change", function () {
                    datatable.tutoringCoordinator.reload();
                });
            }
        },
        typeTime: {
            init: function () {
                $.ajax({
                    url: "/admin/coordinadores/tipo-tiempo/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-type").select2({
                        placeholder: "Tiempo Completo/Parcial",
                        data: result.items
                    });
                });
            }
        },
    };

    return {
        init: function () {
            modal.init();
            search.init();
            datatable.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
});