InitApp = function () {

    var datatable = {
        research: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/investigaciones-revistas/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.term = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Año Referencia",
                        data: "year"
                    },
                    {
                        title: "Investigaciones Publicadas",
                        data: "published"
                    },
                    {
                        title: "Investigaciones Totales",
                        data: "total"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            return `<div class="table-options-section">
                                <button data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-pencil-square"></i> Editar</button> 
                                <button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only btn-delete" title=""><i class="la la-trash"></i></button> 
                            </div>`;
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

                $("#data-table").on("click", ".btn-delete", function (e) {
                    var id = $(this).data("id");
                    form.delete.confirmation(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            },
            adjust: function () {
                this.object.columns.adjust();
            }
        }
    }

    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");

                            form.create.clear();

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.research.reload();
                        })
                        .fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "")
                                $("#create-alert-text").html(error.responseText);
                            else $("#create-alert-text").html(_app.constants.ajax.message.error);

                            $("#create-alert").removeClass("m--hide").show();
                        })
                        .always(function () {
                            $(".btn-submit").removeLoader();
                        });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
                //$("#cUser").val(null).trigger("change");
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        form.edit.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.research.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "")
                            $("#edit-alert-text").html(error.responseText);
                        else $("#edit-alert-text").html(_app.constants.ajax.message.error);

                        $("#edit-alert").removeClass("m--hide").show();
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            load: function (object) {
                $("#eId").val(object.id);
                $("#eYear").val(object.year);
                $("#ePublished").val(object.published);
                $("#eTotal").val(object.total);

                $("#edit-modal").modal("toggle");
            },
            clear: function () {
                form.edit.object.resetForm();
                //$("#eUser").val(null).trigger("change");
            }
        },
        delete: {
            confirmation: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará el registro seleccionado",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/investigaciones-revistas/eliminar".proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.research.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        }
    }

    return {
        init: function () {
            datatable.research.init();

            $("#cYear").datepicker({
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });
            $("#eYear").datepicker({
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });
        }
    }
}();

$(function () {
    InitApp.init();
})