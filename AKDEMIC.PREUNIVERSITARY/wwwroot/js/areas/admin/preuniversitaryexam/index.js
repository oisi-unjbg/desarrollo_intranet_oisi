var index = function () {

    var datatable = {
        exam: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/gestion-examanes/get-datatable",
                    data: function (data) {
                        data.termId = $("#term_select").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código",
                    },
                    {
                        data: "name",
                        title: "Nombre",
                    },
                    {
                        data: "preuniversitaryTerm",
                        title: "Periodo",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data) {
                            var tpm = "";
                            tpm += `<button title="Editar" data-object="${data.proto().encode()}" type="button" class="btn-edit btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></button> `;
                            tpm += `<a href="/admin/gestion-examanes/${data.id}/asignacion" title="Aulas" class="btn-edit btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-users"></i></a> `;
                            tpm += `<button title="Eliminar" data-id="${data.id}" type="button" class="btn-delete btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#exam_datatable").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.exam.edit.show(data);
                    })
                },
                onDelete: function () {
                    $("#exam_datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Está seguro?",
                            text: "El registro será eliminado",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        url: "/admin/gestion-examanes/eliminar".proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (e) {
                                            datatable.exam.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Registro eliminado con éxito.",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    })
                },
                init: function () {
                    this.onEdit();
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.exam.object.ajax.reload();
            },
            init: function () {
                datatable.exam.object = $("#exam_datatable").DataTable(datatable.exam.options);
                datatable.exam.events.init();
            }
        },
        init: function () {
            datatable.exam.init();
        }
    };

    var modal = {
        exam: {
            object: $("#exam_modal"),
            form: {
                object: $("#exam_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        modal.exam.object.find(":input").attr("disabled", true);

                        var message = $("#exam_form").data("message");

                        $.ajax({
                            url: $("#exam_form").attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false,
                        })
                            .done(function (e) {
                                modal.exam.object.modal("hide");
                                datatable.exam.reload();
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: message,
                                    confirmButtonText: "Excelente"
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                modal.exam.object.find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    $("#add_exam").on("click", function () {
                        modal.exam.object.find(".modal-title").text("Agregar Examen");
                        $("#exam_form").attr("action", "/admin/gestion-examanes/agregar");
                        $("#exam_form").attr("data-message", "Registro agregado con éxito");
                        modal.exam.object.modal("show");
                    })
                },
                init: function () {
                    this.show();
                }
            },
            edit: {
                show: function (data) {
                    modal.exam.object.find(".modal-title").text("Editar Examen");
                    $("#exam_form").attr("action", "/admin/gestion-examanes/editar");
                    $("#exam_form").attr("data-message", "Registro actualizado con éxito");

                    modal.exam.object.find("[name='Id']").val(data.id);
                    modal.exam.object.find("[name='Code']").val(data.code);
                    modal.exam.object.find("[name='Name']").val(data.name);
                    modal.exam.object.find("[name='MinimumScore']").val(data.minimumScore);
                    modal.exam.object.find("[name='Weight']").val(data.weight);
                    modal.exam.object.find("[name='DateEvaluation']").val(data.dateEvaluation);
                    modal.exam.object.find("[name='PreuniversitaryTermId']").val(data.preuniversitaryTermId).trigger("change");

                    modal.exam.object.modal("show");
                }
            },
            events: {
                onHidden: function () {
                    modal.exam.object.on('hidden.bs.modal', function (e) {
                        modal.exam.form.object.resetForm();
                        modal.exam.object.find("[name='PreuniversitaryTermId']").val(null).trigger("change");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.exam.add.init();
                modal.exam.events.init();
            }
        },
        init: function () {
            modal.exam.init();
        }
    };

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos-preuniversitarios/get",
                    type: "GET"
                })
                    .done(function (e) {
                        $(".preuniversitary_term").select2({
                            placeholder: "Seleccionar periodo",
                            data: e.items,
                            allowClear : true
                        }).on("change", function () {
                            datatable.exam.reload();
                        })
                    })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.term.init();
        }
    }

    var datepicker = {
        init: function () {
            $("#exam_form").find("[name='DateEvaluation']").datepicker();
        }
    }

    return {
        init: function () {
            datatable.init();
            modal.init();
            select.init();
            datepicker.init();
        }
    }
}();

$(() => {
    index.init();
});