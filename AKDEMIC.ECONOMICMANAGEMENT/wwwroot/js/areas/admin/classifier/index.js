var InitApp = function () {

    var loadClassifiers = function () {
        //var pid = $("#select_create_classifier").val();
        $.ajax({
            url: `/admin/clasificadores/lista/get`.proto().parseURL()
        }).done(function (data) {
            $("#select_create_classifier").empty();
            $("#select_create_classifier").select2({
                data: data.items,
                placeholder: "Clasificadores"
            }).trigger("change");

        });
    };

    var datatable = {
        classifiers: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/clasificadores/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Descripción",
                        orderable: false,
                        data: "description"
                    },
                    {
                        title: "F. Creación",
                        data: "date"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (row) {
                            var tmp = "";

                            tmp += `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit"><span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                            tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-concepts"><span><i class="la la-eye"></i><span>Conceptos</span></span></button> `;
                            tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;

                            return tmp;
                        }
                    }
                ]
            },
            init: function () {
                datatable.classifiers.object = $("#datatable").DataTable(datatable.classifiers.options);

                $("#datatable")
                    .on("click", ".btn-edit", function () {
                        var id = $(this).data("id");
                        form.edit.load(id);
                    })
                    .on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        form.delete.confirmation(id);
                    })
                    .on("click", ".btn-concepts", function () {
                        var id = $(this).data("id");
                        $("#CurrentClassifierId").val(id);
                        datatable.concepts.reload();
                        $("#modal_concepts").modal("show");
                    });


            },
            reload: function () {
                datatable.classifiers.object.ajax.reload();
            }
        },
        concepts: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/clasificadores/get-conceptos".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.classifierId = $("#CurrentClassifierId").val(),
                        data.search = $("#search_concept").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title : "Cod."
                    },
                    {
                        data: "description",
                        title: "Descripción"
                    },
                    {
                        data: "amount",
                        title : "Monto"
                    }
                ]
            },
            reload: function () {
                datatable.concepts.object.ajax.reload();
            },
            init: function () {
                datatable.concepts.object = $("#datatable_concepts").DataTable(datatable.concepts.options);
            }
        }
    };

    var form = {
        loadClassifier: {
            init: function () {
                $("#uploadClassifierForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#uploadClassifierForm");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            datatable.classifiers.reload();

                            $("#upload_modal_classifier").modal("hide");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#uploadClassifierForm");
                        });

                        return false;
                    }
                });
            }
        },
        create: {
            object: $("#add-form").validate({
                submitHandler: function (e) {
                    mApp.block("#add_modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.classifiers.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);

                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#add_modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit_modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.classifiers.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#editAlertText").html(error.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);

                        $("#editAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit_modal .modal-content");
                    });
                }
            }),
            load: function (id) {

                mApp.block("#edit_modal .modal-content");



                $.ajax({
                    url: `/admin/clasificadores/editar/${id}`.proto().parseURL(),
                    type: "GET"
                }).done(function (data) {

                    console.log(data.paternId);
                    $("#edit_modal").modal("toggle");
                    $("#eId").val(data.id);
                    $("#eName").val(data.name);
                    $("#eCode").val(data.code);
                    $("#eDescription").text(data.description);

                    $.ajax({
                        url: `/admin/clasificadores/lista/${data.id}/get`.proto().parseURL()
                    }).done(function (classiffiers) {
                        $("#select_edit_classifier").empty();
                        $("#select_edit_classifier").select2({
                            data: classiffiers.items,
                            placeholder: "Clasificadores"
                        });

                        $("#select_edit_classifier").val(data.paternId);
                        $("#select_edit_classifier").trigger("change");
                    });
                }).fail(function (e) {
                    if (e.responseText !== null && e.responseText !== "")
                        toastr.error(e.responseText, "Error");
                    else
                        toastr.error(_app.constants.toastr.message.error.task, "Error");
                }).always(function () {
                    mApp.unblock("#edit_modal .modal-content");
                });
            },
            clear: function () {
                form.edit.object.resetForm();
            }
        },
        delete: {
            confirmation: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará el clasificador seleccionado",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/clasificadores/eliminar".proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.classifiers.reload();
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
        init: function () {
            this.loadClassifier.init();
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.classifiers.reload();
            });

            $("#search_concept").doneTyping(function () {
                datatable.concepts.reload();
            });

            $("#btn-add").on('click', function () {
                loadClassifiers();
            });
        }
    };

    return {
        init: function () {
            //loadClassifiers();
            datatable.classifiers.init();
            datatable.concepts.init();
            events.init();
            form.init();
        }
    };
}();

$(function () {
    InitApp.init();
});