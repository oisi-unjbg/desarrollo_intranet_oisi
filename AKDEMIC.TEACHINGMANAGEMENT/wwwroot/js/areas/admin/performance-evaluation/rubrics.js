var rubrics = function () {

    var EvaluationId = $("#PerformanceEvaluationId").val();

    var datatable = {
        rubrics: {
            object: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: false,
                bInfo: false,
                ajax: {
                    url: `/admin/evaluacion-desempenio/escala-valorativa/${EvaluationId}/get`.proto().parseURL(),
                    method: 'GET',
                    dataSrc: "",
                },
                columns: [
                    {
                        data: "description",
                        title: "Nombre",
                        orderable : false
                    },
                    {
                        data: "min",
                        title: "Mínimo",
                        orderable: false
                    },
                    {
                        data: "max",
                        title: "Máximo",
                        orderable: false
                    },
                    {
                        data: "teacherRaitingDescription",
                        title: "Descripción",
                        orderable: false
                    },
                    {
                        title: "Opciones",
                        orderable: false,
                        data : null,
                        render: function (row) {
                            var template = "";
                            template += "<button title='Editar' data-object='" + row.proto().encode()+ "' class='btn btn-primary btn-sm m-btn--icon btn-edit'><i class='la la-edit '></i></button> ";
                            template += "<button title='Eliminar' data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button> ";
                            return template;
                        }
                    }
                ]
            },
            events: {
                onDelete: function () {
                    $("#rubrics-datatable").on("click", ".btn-delete", function () {
                        var dataId = $(this).data("id");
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
                                        url: `/admin/evaluacion-desempenio/escala-valorativa/${EvaluationId}/eliminar`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            rubricId: dataId
                                        },
                                        success: function (e) {
                                            datatable.rubrics.object.ajax.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Registro eliminado satisfactoriamente",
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
                    });
                },
                onEdit: function () {
                    $("#rubrics-datatable").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.rubric.edit.show(data);
                    })
                },
                onAdd: function () {
                    $("#btn_add_rubric").on("click", function () {
                        modal.rubric.add.show();
                    })
                },
                init: function () {
                    this.onDelete();
                    this.onAdd();
                    this.onEdit();
                }
            },
            init: function () {
                datatable.rubrics.object = $("#rubrics-datatable").DataTable(datatable.rubrics.options);
                datatable.rubrics.events.init();
            }
        },
        init: function () {
            datatable.rubrics.init();
        }
    }

    var modal = {
        rubric: {
            object: $("#add_modal"),
            form: {
                object: $("#rubric_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var $btn = modal.rubric.object.find("button[type='submit']");
                        $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                        var formData = new FormData(formElement);
                        formData.append("PerformanceEvaluationId", EvaluationId);
                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.rubrics.object.ajax.reload();
                                modal.rubric.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Hecho",
                                    text: "Tarea completada con éxito.",
                                    confirmButtonText: "Aceptar"
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    $("#rubric_form").attr("action", `/admin/evaluacion-desempenio/escala-valorativa/${EvaluationId}/agregar`);
                    modal.rubric.object.find(".modal-title").text("Agregar Escala");
                    modal.rubric.object.modal("show");
                }
            },
            edit: {
                show: function (data) {
                    $("#rubric_form").attr("action", `/admin/evaluacion-desempenio/escala-valorativa/${EvaluationId}/editar`);
                    modal.rubric.object.find(".modal-title").text("Editar Escala");
                    modal.rubric.object.find("[name='Id']").val(data.id);
                    modal.rubric.object.find("[name='Min']").val(data.min);
                    modal.rubric.object.find("[name='Max']").val(data.max);
                    modal.rubric.object.find("[name='Description']").val(data.description);
                    modal.rubric.object.find("[name='TeacherRaitingDescription']").val(data.teacherRaitingDescription);
                    modal.rubric.object.modal("show");
                }
            },
            events: {
                onHidden: function () {
                    modal.rubric.object.on('hidden.bs.modal', function (e) {
                        modal.rubric.form.object.resetForm();
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            modal.rubric.init();
        }
    }

    var events = {
        onChangeConfiguration: function () {
            $("#rubric_percentage").on("change", function () {
                var value = $(this).is(":checked");

                mApp.block("#main_content", {
                    message : "Actualizando configuración..."
                });

                $("#main_content").find(":input").attr("disabled", true);

                $.ajax({
                    url: `/admin/evaluacion-desempenio/escala-valorativa/cambiar-valoracion`,
                    data: {
                        evaluationId: EvaluationId,
                        percentageRaitingScale: value
                    },
                    type : "POST"
                })
                    .done(function () {
                        window.location.reload();
                    })
                    .fail(function (e) {
                        mApp.unblock("#main_content");
                        $("#main_content").find(":input").attr("disabled", false);
                        $("#rubric_percentage").prop('checked', !value);
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Entendido",
                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                        });
                    })
            });
        },
        init: function () {
            this.onChangeConfiguration();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            modal.init();
        }
    }
}();

$(() => {
    rubrics.init();
});
