var index = function () {
    const CourseId = $("#CourseId").val();
    const TermId = $("#TermId").val();

    var modal = {
        courseUnit: {
            object: $("#courseunit-modal"),
            form: {
                object: $("#courseunit-form").validate({
                    submitHandler: function (formElement, e) {

                        var $btn = modal.courseUnit.object.find("button[type='submit']");
                        $btn.addLoader();
                        var formData = new FormData(formElement);

                        e.preventDefault();

                        $.ajax({
                            url: '/profesor/cursos/unidades/editar',
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                events.loadCourseUnits();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                modal.courseUnit.object.modal("hide");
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

                })
            },
            events: {
                onChangeEquivalentUnits: function () {
                    modal.courseUnit.object.find("[name='EquivalentUnits']").on("change", function () {
                        if ($(this).is(":checked")) {
                            modal.courseUnit.object.find("[name='AcademicProgressPercentage']").val(0);
                            modal.courseUnit.object.find("[name='AcademicProgressPercentage']").attr("disabled", true);
                        } else {
                            modal.courseUnit.object.find("[name='AcademicProgressPercentage']").val(0);
                            modal.courseUnit.object.find("[name='AcademicProgressPercentage']").attr("disabled", false);
                        }
                    })
                },
                onEdit: function () {
                    $("#course_units_container").on("click", ".btn-edit-unit", function () {
                        const id = $(this).data("id");

                        modal.courseUnit.object.modal("show");

                        mApp.block("#courseunit-form", {
                            message: "Cargando información..."
                        })

                        $.ajax({
                            url: `/profesor/cursos/unidades/get/${id}`,
                            type: "GET"
                        })
                            .done(function (e) {
                                modal.courseUnit.object.find("[name='Id']").val(e.id);
                                modal.courseUnit.object.find("[name='CourseSylabusId']").val(e.sylabusId);
                                modal.courseUnit.object.find("[name='Name']").val(e.name);
                                modal.courseUnit.object.find("[name='WeekNumberStart']").val(e.weekNumberStart).trigger("change");
                                modal.courseUnit.object.find("[name='WeekNumberEnd']").val(e.weekNumberEnd).trigger("change");

                                if (e.equivalentUnits) {
                                    modal.courseUnit.object.find("[name='EquivalentUnits']").prop("checked", true).trigger("change");
                                    modal.courseUnit.object.find("[name='AcademicProgressPercentage']").attr("disabled", true);
                                } else {
                                    modal.courseUnit.object.find("[name='EquivalentUnits']").prop("checked", false).trigger("change");
                                    modal.courseUnit.object.find("[name='AcademicProgressPercentage']").attr("disabled", false);
                                }

                                modal.courseUnit.object.find("[name='AcademicProgressPercentage']").val(e.academicProgressPercentage);

                            })
                            .fail(function (e) {
                                toastr.success('No se encontró la unidad.', _app.constants.toastr.error.success);
                                modal.courseUnit.object.modal("hide");
                            })
                            .always(function () {
                                mApp.unblock("#courseunit-form");
                            })
                    })

                },
                init: function () {
                    this.onChangeEquivalentUnits();
                    this.onEdit();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        activity: {
            object: $("#unit-activity-modal"),
            form: {
                object: $("#activity-form").validate({
                    submitHandler: function (formElement, e) {

                        var $btn = modal.activity.object.find("button[type='submit']");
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
                                events.loadCourseUnits();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                modal.activity.object.modal("hide");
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

                })
            },
            events: {
                getWeeksByUnit: function (courseUnitId) {
                    console.log(courseUnitId)
                    modal.activity.object.find("[name='Week']").empty();

                    modal.activity.object.find("[name='Week']").attr("disabled", true);

                    $.ajax({
                        type: "GET",
                        url: `/unidades/${courseUnitId}/semanas/get`
                    })
                        .done(function (e) {
                            modal.activity.object.find("[name='Week']").select2({
                                data: e.items,
                                dropdownParent: modal.activity.object
                            })

                            if (modal.activity.object.find("[name='Activity_Week_Value']").val()) {
                                modal.activity.object.find("[name='Week']").val(modal.activity.object.find("[name='Activity_Week_Value']").val()).trigger("change");
                            }

                            modal.activity.object.find("[name='Week']").attr("disabled", false);
                        })
                },
                getActivity: function (activityId) {

                    mApp.block("#activity-form", {
                        message: "Cargando datos..."
                    });

                    $.ajax({
                        type: "GET",
                        url: `/profesor/cursos/unidades/actividades/get/${activityId}`
                    })
                        .done(function (data) {
                            modal.activity.object.find("[name='Id']").val(data.id);
                            modal.activity.object.find("[name='CourseUnitId']").val(data.unitId);
                            modal.activity.object.find("[name='Name']").val(data.name);
                            modal.activity.object.find("[name='Order']").val(data.order);
                            modal.activity.object.find("[name='Activity_Week_Value']").val(data.week);
                            modal.activity.events.getWeeksByUnit(data.unitId);
                            mApp.unblock("#activity-form");
                        })
 
                },
                onHidden: function () {
                    modal.activity.object.on('hidden.bs.modal', function (e) {
                        modal.activity.form.object.resetForm();
                        modal.activity.object.find("[name='Activity_Week_Value']").val(null);
                        modal.activity.object.find("[name='Week']").val(null).trigger("change");
                    })
                },
                onAdd: function () {
                    $("#course_units_container").on("click", ".btn-add-activity", function () {
                        var courseUnitId = $(this).data("id");

                        modal.activity.object.find(".modal-title").text("Agregar Actividad");
                        $("#activity-form").attr("action", "/profesor/cursos/unidades/actividades/crear");
                        modal.activity.events.getWeeksByUnit(courseUnitId);
                        modal.activity.object.find("[name='CourseUnitId']").val(courseUnitId);
                        modal.activity.object.modal("show");
                    })
                },
                onEdit: function () {
                    $("#course_units_container").on("click", ".btn-edit-activity", function () {
                        var id = $(this).data("id");

                        modal.activity.object.find(".modal-title").text("Editar Actividad");
                        $("#activity-form").attr("action", "/profesor/cursos/unidades/actividades/editar");
                        modal.activity.events.getActivity(id);
                        modal.activity.object.modal("show");
                    })
                },
                onDelete: function () {
                    $("#course_units_container").on("click", ".btn-delete-activity", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Seguro desea continuar?",
                            text: "La actividad será eliminada de forma permanente",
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
                                        url: `/profesor/cursos/unidades/actividades/eliminar`,
                                        data: {
                                            id: id
                                        },
                                        type: "POST"
                                    })
                                        .done(function () {
                                            events.loadCourseUnits();
                                            swal({
                                                type: "success",
                                                title: "Hecho!",
                                                confirmButtonText: "Aceptar",
                                                text: 'Actividad eliminada con éxito.'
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
                                        });
                                });
                            }
                        });
                    })
                },
                init: function () {
                    this.onAdd();
                    this.onEdit();
                    this.onHidden();
                    this.onDelete();
                }
            },
            init: function () {
                modal.activity.events.init();
            }
        },
        resource: {
            object: $("#unit-resource-modal"),
            form: {
                object: $("#unit-resource-form").validate({
                    submitHandler: function (formElement, e) {

                        var $btn = modal.resource.object.find("button[type='submit']");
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
                                events.loadCourseUnits();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                modal.resource.object.modal("hide");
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

                })
            },
            events: {
                getWeeksByUnit: function (courseUnitId) {
                    modal.resource.object.find("[name='Week']").empty();

                    modal.resource.object.find("[name='Week']").attr("disabled", true);

                    $.ajax({
                        type: "GET",
                        url: `/unidades/${courseUnitId}/semanas/get`
                    })
                        .done(function (e) {
                            modal.resource.object.find("[name='Week']").select2({
                                data: e.items,
                                dropdownParent: modal.resource.object
                            })

                            if (modal.resource.object.find("[name='Resource_Week_Value']").val()) {
                                modal.resource.object.find("[name='Week']").val(modal.resource.object.find("[name='Resource_Week_Value']").val()).trigger("change");
                            }

                            modal.resource.object.find("[name='Week']").attr("disabled", false);
                        })
                },
                getResource: function (resourceId) {

                    mApp.block("#unit-resource-form", {
                        message: "Cargando datos..."
                    });

                    $.ajax({
                        type: "GET",
                        url: `/profesor/cursos/unidades/recursos/get/${resourceId}`
                    })
                        .done(function (data) {
                            modal.resource.object.find("[name='Id']").val(data.id);
                            modal.resource.object.find("[name='CourseUnitId']").val(data.unitId);
                            modal.resource.object.find("[name='Name']").val(data.name);
                            modal.resource.object.find("[name='Resource_Week_Value']").val(data.week);
                            modal.resource.events.getWeeksByUnit(data.unitId);
                            mApp.unblock("#unit-resource-form");
                        })

                },
                onHidden: function () {
                    modal.resource.object.on('hidden.bs.modal', function (e) {
                        modal.resource.form.object.resetForm();
                        modal.resource.object.find("[name='Resource_Week_Value']").val(null);
                        modal.resource.object.find("[name='Week']").val(null).trigger("change");
                    })
                },
                onAdd: function () {
                    $("#course_units_container").on("click", ".btn-add-resource", function () {
                        var courseUnitId = $(this).data("id");

                        modal.resource.object.find(".modal-title").text("Agregar Recurso");
                        $("#unit-resource-form").attr("action", "/profesor/cursos/unidades/recursos/crear");
                        modal.resource.events.getWeeksByUnit(courseUnitId);
                        modal.resource.object.find("[name='CourseUnitId']").val(courseUnitId);
                        modal.resource.object.modal("show");
                    })
                },
                onEdit: function () {
                    $("#course_units_container").on("click", ".btn-edit-resource", function () {
                        var id = $(this).data("id");

                        modal.resource.object.find(".modal-title").text("Editar Recurso");
                        $("#unit-resource-form").attr("action", "/profesor/cursos/unidades/recursos/editar");
                        modal.resource.events.getResource(id);
                        modal.resource.object.modal("show");
                    })
                },
                onDelete: function () {
                    $("#course_units_container").on("click", ".btn-delete-resource", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Seguro desea continuar?",
                            text: "El recurso será eliminado de forma permanente",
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
                                        url: `/profesor/cursos/unidades/recursos/eliminar`,
                                        data: {
                                            id: id
                                        },
                                        type: "POST"
                                    })
                                        .done(function () {
                                            events.loadCourseUnits();
                                            swal({
                                                type: "success",
                                                title: "Hecho!",
                                                confirmButtonText: "Aceptar",
                                                text: 'Recurso eliminado con éxito.'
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
                                        });
                                });
                            }
                        });
                    })
                },
                init: function () {
                    this.onAdd();
                    this.onEdit();
                    this.onHidden();
                    this.onDelete();
                }
            },
            init: function () {
                modal.resource.events.init();
            }
        },
        init: function () {
            modal.courseUnit.init();
            modal.activity.init();
            modal.resource.init();
        }
    }

    var form = {
        configuration: {
            object: $("#form_course_settings").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    var $btn = $("#form_course_settings").find("button[type='submit']");
                    $btn.addLoader();

                    var formData = new FormData(formElement);

                    e.preventDefault();

                    $.ajax({
                        url: '/profesor/cursos/configuracion/actualizar',
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {
                            events.loadCourseUnits();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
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
            })
        }
    }

    var events = {
        loadCourseUnits: function () {
            mApp.block("#course_units_container", {
                message: "Cargando unidades..."
            });

            $.ajax({
                url: `/profesor/cursos/${CourseId}/periodo/${TermId}/unidades/get`,
                html: true,
                type: "GET"
            })
                .done(function (data) {
                    $("#course_units_container").html(data);
                })
                .always(function () {
                    mApp.unblock("#course_units_container");
                })
        },
        init: function () {
            events.loadCourseUnits();
        }
    }

    var select = {
        courseComponent: {
            load: function () {

                $.ajax({
                    url: '/get-componentes-por-curso',
                    type: "GET"
                })
                    .done(function (e) {
                        $("#CourseComponentId").select2({
                            data: e,
                            placeholder: "Seleccionar componentes del curso."
                        });

                        $("#CourseComponentId").val($("#CourseComponentId_Value").val()).trigger("change");
                    })
            },
            init: function () {
                select.courseComponent.load();
            }
        },
        week: {
            load: function () {
                $.ajax({
                    url: `/periodos/${TermId}/semanas/get`,
                    type : "GET"
                })
                    .done(function (e) {
                        modal.courseUnit.object.find("[name='WeekNumberStart']").select2({
                            data: e.items,
                            placeholder: "Seleccionar semana inicio",
                            dropdownParent: modal.courseUnit.object
                        }).val(null).trigger("change");

                        modal.courseUnit.object.find("[name='WeekNumberEnd']").select2({
                            data: e.items,
                            placeholder: "Seleccionar semana fin",
                            dropdownParent: modal.courseUnit.object
                        }).val(null).trigger("change");
                    })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.week.init();
            select.courseComponent.init();
        }
    }

    return {
        init: function () {
            events.init();
            select.init();
            modal.init();
        }
    }
}();

$(() => {
    index.init();
});