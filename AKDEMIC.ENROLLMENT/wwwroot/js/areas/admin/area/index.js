var InitApp = function () {

    var datatable = {
        areas: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/areas/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "isSpecialty",
                        title: "De especialidad",
                        render: function (data) {
                            if (data) {
                                return "Si";
                            }

                            return "No";
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template +=
                                `<button class='btn btn-info m-btn btn-sm m-btn--icon btn-edit' data-id='${data.id}' data-object="${data.proto().encode()}"><span><i class='la la-edit'></i><span>Editar</span></span></button> `;
                            template +=
                                "<button class='btn btn-danger m-btn btn-sm m-btn--icon btn-delete' data-id='" + data.id + "'><span><i class='la la-trash'></i><span>Eliminar</span></span></button>";
                            return template;
                        }
                    }

                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Listado de Áreas',
                        exportOptions: {
                            columns: [0, 1]
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        title: 'Listado de Áreas',
                        exportOptions: {
                            columns: [0, 1]
                        }
                    }


                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#search").doneTyping(function () {
                    datatable.areas.reload();
                });

                $("#data-table").on("click", ".btn-edit", function () {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.edit.load(object);
                });

                $("#data-table").on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function (e) {
                    mApp.block("#add_area_modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.areas.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);

                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#add_area_modal .modal-content");
                    });
                }
            }),
            clear: function () {
                this.object.resetForm();
                $(".specialty-checkbox").prop("checked", false);
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit_area_modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.areas.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit_form_msg_txt").html(error.responseText);
                        else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);

                        $("#edit_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit_area_modal .modal-content");
                    });
                }
            }),
            load: function (object) {

                var formElements = $("#edit-form")[0].elements;
                formElements["Id"].value = object.id;
                formElements["Fields_Name"].value = object.name;
                $(".specialty-checkbox").prop("checked", object.isSpecialty);

                $("#edit_area_modal").modal("show");
                $("#edit_area_modal").one("hidden.bs.modal", function (e) {
                    form.edit.clear();
                });
            },
            clear: function () {
                this.object.resetForm();
                $(".specialty-checkbox").prop("checked", false);
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "La área será eliminada",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise(() => {
                            $.ajax({
                                url: ("/admin/areas/eliminar/post").proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.areas.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "La área ha sido eliminada con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "La área tiene información relacionada"
                                    });
                                }
                            });
                        });
                    }
                });
            }
        }
    };

    return {
        init: function () {
            datatable.areas.init();
        },
        datatable: {
            reload: function () {
                datatable.areas.reload();
            }
        }
    };
}();


$(function () {
    InitApp.init();
});