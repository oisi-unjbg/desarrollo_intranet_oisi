var InitApp = function () {
    var datatable = {
        group: {
            object: null,
            options: {
                ajax: {
                    url: `/cajero/grupos-conceptos/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre",
                    },
                    {
                        data: "count",
                        title: "Nro. conceptos",
                    },
                    {
                        data: "total",
                        title: "Total",
                    },
                    {
                        data: null,
                        title: "Opciones",
                        width: "250px",
                        orderable: false,
                        render: function (data) {
                            return `<button data-id="${data.id}" data-name="${data.name}" class="btn btn-info btn-sm m-btn m-btn--icon edit"><span><i class="la la-edit"></i><span> Editar </span></span></button>`
                                + ` <button data-id="${data.id}" data-name="${data.name}" class="btn btn-brand btn-sm m-btn m-btn--icon concepts"><span><i class="la la-eye"></i><span> Conceptos </span></span></button>`
                                + ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.object
                    .on("click", ".delete", function () {
                        var id = $(this).data("id");
                        form.delete.confirmation(id);
                    })
                    .on("click", ".edit", function () {
                        var id = $(this).data("id");
                        var name = $(this).data("name");

                        $("#edit-id").val(id);
                        $("#edit-name").val(name);

                        $("#edit-modal").modal("show");
                    })
                    .on("click", ".concepts", function () {
                        var id = $(this).data("id");
                        var name = $(this).data("name");
                        $("#group-name").text(`- ${name}`)
                        $("#group-id").val(id);
                        datatable.concepts.reload();
                        $("#detail-modal").modal("show");
                    });
            }
        },
        concepts: {
            object: null,
            options: {
                ajax: {
                    url: `/cajero/grupos-conceptos/detalle/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.id = $("#group-id").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre",
                    },
                    {
                        data: "amount",
                        title: "Monto",
                    },
                    {
                        data: null,
                        title: "Opciones",
                        width: "50px",
                        orderable: false,
                        render: function (data) {
                            return `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete-concept" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#detail-table").DataTable(this.options);

                    this.object
                        .on("click", ".delete-concept", function () {
                            var groupId = $("#group-id").val();
                            var conceptId = $(this).data("id");
                            form.detail.delete(groupId, conceptId);
                        });
                }
                else {
                    this.object.clear().draw();
                    this.object.ajax.reload();
                }
            },
        },
        init: function () {
            datatable.group.init();
        }
    };

    var form = {
        group: {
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

                            form.group.create.clear();

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.group.reload();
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

                            form.group.edit.clear();
                            datatable.group.reload();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#edit-alert-text").html(error.responseText);
                            else $("#edit-alert-text").html(_app.constants.ajax.message.error);

                            $("#edit-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#edit-modal .modal-content");
                        });
                    }
                }),
                clear: function () {
                    this.object.resetForm();
                }
            },
            delete: {
                confirmation: function (id) {
                    swal({
                        title: "¿Está seguro?",
                        text: "Se eliminará la agrupación seleccionada",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: "/cajero/grupos-conceptos/eliminar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.group.reload();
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
        },
        detail: {
            create: function (groupId, conceptId) {
                mApp.block("#detail-modal .modal-content");
                $.ajax({
                    url: `/cajero/grupos-conceptos/detalle/agregar`.proto().parseURL(),
                    type: "POST",
                    data: {
                        GroupId: groupId,
                        ConceptId: conceptId
                    }
                }).done(function () {
                    $(".m-alert").addClass("m--hide");
                    $("#concept-select").val(null).trigger('change');

                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    datatable.concepts.reload();
                    datatable.group.reload();
                }).fail(function (error) {
                    if (error.responseText !== null && error.responseText !== "") $("#detail-alert-text").html(error.responseText);
                    else $("#detail-alert-text").html(_app.constants.ajax.message.error);

                    $("#detail-alert").removeClass("m--hide").show();
                }).always(function () {
                    mApp.unblock("#detail-modal .modal-content");
                });
            },
            delete: function (groupId, conceptId) {
                mApp.block("#detail-modal .modal-content");
                $.ajax({
                    url: `/cajero/grupos-conceptos/detalle/eliminar`.proto().parseURL(),
                    type: "POST",
                    data: {
                        GroupId: groupId,
                        ConceptId: conceptId
                    }
                }).done(function () {
                    $(".m-alert").addClass("m--hide");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    datatable.concepts.reload();
                    datatable.group.reload();
                }).fail(function (error) {
                    if (error.responseText !== null && error.responseText !== "") $("#detail-alert-text").html(error.responseText);
                    else $("#detail-alert-text").html(_app.constants.ajax.message.error);

                    $("#detail-alert").removeClass("m--hide").show();
                }).always(function () {
                    mApp.unblock("#detail-modal .modal-content");
                });
            }
        },        
        init: function () {
        }
    };

    var select = {
        concept: {
            init: function () {
                $("#concept-select").select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    dropdownParent: $("#detail-modal"),
                    ajax: {
                        delay: 1000,
                        url: "/conceptos/plan/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data) {
                            return {
                                results:
                                    $.map(data.items, function (item) {
                                        return {
                                            text: item.text,
                                            id: item.id
                                        }
                                    })
                            }
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });
            }
        },
        init: function () {
            this.concept.init();
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.group.reload();
            });

            $('#create-modal').on('hidden.bs.modal', function () {
                form.create.clear();
            });

            $("#btn-add-concept").click(function () {
                var groupId = $("#group-id").val();
                var conceptId = $("#concept-select").val();
                form.detail.create(groupId, conceptId);               
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
            form.init();
        }
    };
}();

$(function () {
    InitApp.init();
});