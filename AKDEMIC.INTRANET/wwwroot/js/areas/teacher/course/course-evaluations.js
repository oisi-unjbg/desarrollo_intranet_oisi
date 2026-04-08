var index = function () {

    const CourseId = $("#CourseId").val();
    const TermId = $("#TermId").val();

    var datatable = {
        evaluations: {
            object: null,
            options: {
                ajax: {
                    url: `/profesor/cursos/${CourseId}/periodo/${TermId}/get-evaluaciones-datatable`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        data: "group.id",
                        title: "Evaluación",
                        orderable: false
                    },
                    {
                        data: "name",
                        title: "Evaluación",
                        orderable: false
                    },
                    {
                        data: "week",
                        title: "Semana",
                        orderable: false
                    },
                    {
                        data: "percentage",
                        title: "Peso",
                        orderable: false
                    },

                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            if (CanEdit) {
                                tpm += `<button title="Editar" data-object='${row.proto().encode()}' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit-evaluation'><span><i class='la la-edit'></i><span>Editar</span></span></button> `;
                                tpm += `<button title="Eliminar" data-id='${row.id}' class='btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only btn-delete-evaluation'><i class='la la-trash'></i></button>`;
                            } else {
                                tpm += "-";
                            }
                            return tpm;
                        }
                    }
                ],
                rowGroup: {
                    dataSrc: "group.name"
                },
                columnDefs: [
                    {
                        visible: false,
                        targets: 0
                    }
                ],
            },
            events: {
                onEdit: function () {
                    $("#evaluations_datatable").on("click", ".btn-edit-evaluation", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.evaluations.show.edit(data);
                    });
                },
                onDelete: function () {
                    $("#evaluations_datatable").on("click", ".btn-delete-evaluation", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Seguro desea continuar?",
                            text: "El examen será eliminado de forma permanente",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, confirmar",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `/profesor/cursos/evaluaciones/eliminar`,
                                        data: {
                                            id: id
                                        },
                                        type: "POST"
                                    })
                                        .done(function () {
                                            swal({
                                                type: "success",
                                                title: "Hecho!",
                                                confirmButtonText: "Aceptar",
                                                text: 'Examen eliminado con éxito.'
                                            });
                                            datatable.evaluations.reload();
                                        })
                                        .fail(function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Aceptar",
                                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                            });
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
                datatable.evaluations.object.ajax.reload();
            },
            init: function () {
                datatable.evaluations.object = $("#evaluations_datatable").DataTable(datatable.evaluations.options);
                datatable.evaluations.events.init();
            }
        },
        init: function () {
            datatable.evaluations.init();
        }
    }

    var modal = {
        evaluations: {
            object: $("#evaluation-modal"),
            form: $("#evaluation-form").validate({
                submitHandler: function (formElement, e) {

                    var $btn = modal.evaluations.object.find("button[type='submit']");
                    $btn.addLoader();
                    var formData = new FormData(formElement);

                    e.preventDefault();

                    $.ajax({
                        url: $(formElement).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {
                            datatable.evaluations.reload();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            modal.evaluations.object.modal("hide");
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
                            $btn.removeLoader();
                        })
                }
            }),
            events: {
                onHidden: function () {
                    modal.evaluations.object.on('hidden.bs.modal', function (e) {
                        modal.evaluations.form.resetForm();
                        modal.evaluations.object.find("[name='CourseUnitId']").val(null).trigger("change");
                        modal.evaluations.object.find("[name='Week_Value']").val(null);
                        modal.evaluations.object.find("[name='EvaluationTypeId']").val(null).trigger("change");

                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            show: {
                add: function () {
                    $("#evaluation-form").attr("action", '/profesor/cursos/evaluaciones/crear');
                    modal.evaluations.object.find(".modal-title").text('Nueva Evaluación');

                    modal.evaluations.object.find("[name='CourseId']").val(CourseId);
                    modal.evaluations.object.find("[name='TermId']").val(TermId);
                    modal.evaluations.object.modal("show");
                },
                edit: function (data) {
                    $("#evaluation-form").attr("action", '/profesor/cursos/evaluaciones/editar');
                    modal.evaluations.object.find(".modal-title").text('Editar Evaluación');

                    modal.evaluations.object.find("[name='CourseId']").val(CourseId);
                    modal.evaluations.object.find("[name='TermId']").val(TermId);
                    modal.evaluations.object.find("[name='Id']").val(data.id);

                    modal.evaluations.object.find("[name='Name']").val(data.name);
                    modal.evaluations.object.find("[name='Percentage']").val(data.percentageNumber);
                    modal.evaluations.object.find("[name='Week_Value']").val(data.weekNumber).trigger("change");
                    modal.evaluations.object.find("[name='CourseUnitId']").val(data.courseUnitId).trigger("change");
                    modal.evaluations.object.find("[name='EvaluationTypeId']").val(data.evaluationTypeId).trigger("change");
                    modal.evaluations.object.find("[name='Description']").val(data.description);

                    modal.evaluations.object.modal("show");
                }
            },
            init: function () {
                modal.evaluations.events.init();
            }
        },
        init: function () {
            modal.evaluations.init();
        }
    }

    var events = {
        addEvaluation: function () {
            $("#btn_add_evaluation").on("click", function () {
                modal.evaluations.show.add();
            })
        },
        init: function () {
            this.addEvaluation();
        }
    }

    var select = {
        courseUnit: {
            load: function () {
                $.ajax({
                    url: `/unidades/curso/${CourseId}/periodo/${TermId}/get`,
                    type: "GET"
                })
                    .done(function (e) {
                        modal.evaluations.object.find("[name='CourseUnitId']").select2({
                            data: e.items,
                            placeholder: "Seleccionar unidad"
                        }).trigger("change");
                    })
            },
            events: {
                onChange: function () {
                    modal.evaluations.object.find("[name='CourseUnitId']").on("change", function () {
                        var id = $(this).val();
                        select.week.load(id);
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
                this.load();
            }

        },
        week: {
            load: function (courseUnitId) {
                modal.evaluations.object.find("[name='Week']").empty();

                if (courseUnitId != null && courseUnitId != '') {

                    var currentWeekValue = modal.evaluations.object.find("[name='Week_Value']").val();

                    $.ajax({
                        url: `/unidades/${courseUnitId}/semanas/get`,
                        type: "GET"
                    })
                        .done(function (e) {
                            modal.evaluations.object.find("[name='Week']").select2({
                                data: e.items,
                                placeholder: "Seleccionar semana"
                            }).trigger("change");

                            if (currentWeekValue) {
                                modal.evaluations.object.find("[name='Week']").val(currentWeekValue).trigger("change");
                            }

                        })
                }
            },
            init: function () {

            }
        },
        evaluationType: {
            load: function () {
                $.ajax({
                    url: `/get-tipos-evaluaciones`,
                    type: "GET"
                })
                    .done(function (e) {
                        modal.evaluations.object.find("[name='EvaluationTypeId']").select2({
                            data: e,
                            placeholder: "Seleccionar tipo evaluación",
                            allowClear: true
                        });

                        modal.evaluations.object.find("[name='EvaluationTypeId']").val(null).trigger("change");
                    })
            },
            init: function () {
                this.load();
            }

        },
        init: function () {
            select.courseUnit.init();
            select.week.init();
            select.evaluationType.init();
        }
    }

    return {
        init: function () {
            events.init();
            datatable.init();
            modal.init();
            select.init();
        }
    }
}();

$(() => {
    index.init();
})