var index = function () {

    var datatable = {
        interest_link: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/enlaces-interes/get`,
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "text",
                        title: "Texto",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Icono",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<i class="fa ${row.icon}"></i>`;
                            return tpm;
                        }
                    },
                    {
                        data: "url",
                        title: "Enlace",
                        orderable: false,
                        render: function (row) {
                            var tpm = row;
                            return tpm;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button type="button" data-code="${row.proto().encode()}" class="btn btn-primary btn-edit m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></button> `;
                            tpm += `<button type="button" data-id="${row.id}" class="btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only btn-delete"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#data-table").on("click", ".btn-edit", function () {
                        var data = $(this).data("code").proto().decode();
                        modal.interest_link.edit.show(data);
                    })
                },
                onDelete: function () {
                    $("#data-table").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "El registro será eliminado permanentemente",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: "/admin/enlaces-interes/eliminar",
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            datatable.interest_link.object.ajax.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "El registro ha sido eliminado con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: "Al parecer el registro tiene información relacionada"
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    })
                },
                init: function ()
                {
                    this.onDelete();
                    this.onEdit();
                }
            },
            reload: function () {
                datatable.interest_link.object.ajax.reload();
            },
            init: function () {
                datatable.interest_link.object = $("#data-table").DataTable(datatable.interest_link.options);
                datatable.interest_link.events.init();
            }
        },
        init: function () {
            datatable.interest_link.init();
        }
    }

    var modal = {
        interest_link: {
            object: $("#modal_interest_link"),
            add: {
                show: function () {
                    $("#interest_link_form").attr("action", "/admin/enlaces-interes/agregar");
                    $("#interest_link_form").find(".modal-title").text("Agregar enlace de interés");
                    modal.interest_link.object.modal("show");
                }
            },
            edit: {
                show: function (data) {
                    modal.interest_link.object.find("[name='Url']").val(data.url);
                    modal.interest_link.object.find("[name='Text']").val(data.text);
                    modal.interest_link.object.find("[name='Id']").val(data.id);
                    modal.interest_link.object.find("[name='Icon']").val(data.icon).trigger("change");
                    $("#interest_link_form").attr("action", "/admin/enlaces-interes/editar");
                    $("#interest_link_form").find(".modal-title").text("Editar enlace de interés");
                    modal.interest_link.object.modal("show");
                }
            },
            events: {
                onHidden: function () {
                    modal.interest_link.object.on('hidden.bs.modal', function (e) {
                        form.interest_link.object.resetForm();
                        modal.interest_link.object.find("[name='Icon']").val(null).trigger("change");
                    });
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.interest_link.events.init();
            }
        },
        init: function () {
            modal.interest_link.init();
        }
    }

    var events = {
        onAddInterestLink: function () {
            $("#add_interestlink").on("click", function () {
                modal.interest_link.add.show();
            })
        },
        onSearch: function () {
            $("#search").donetyping(function () {
                datatable.interest_link.reload();
            })
        },
        onFormatSelectText: function (icon) {
            return $('<span><i class="fas ' + $(icon.element).data('icon') + '"></i> ' + icon.text + '</span>');
        },
        init: function () {
            this.onAddInterestLink();
            this.onSearch();
        }
    }

    var select = {
        init: function () {
            $(".select2-input").select2({
                width: "100%",
                templateSelection: events.onFormatSelectText,
                templateResult: events.onFormatSelectText,
                allowHtml: true
            });
        }
    }

    var form = {
        interest_link: {
            object: $("#interest_link_form").validate({
                submitHandler: function (e) {
                    mApp.block("#modal_interest_link .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function () {
                            modal.interest_link.object.modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.interest_link.reload();
                        })
                        .fail(function (error) {
                            toastr.error(error.responseText, "Error!");
                        })
                        .always(function () {
                            mApp.unblock("#modal_interest_link .modal-content");
                        });
                }
            })
        }
    }


    return {
        init: function () {
            modal.init();
            datatable.init();
            events.init();
            select.init();
        }
    }
}();

$(() => {
    index.init();
});