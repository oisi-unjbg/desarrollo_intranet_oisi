var detail = function () {

    var requirementCount = $(".requirement-container").length;

    var student = {
        requirements: [],
        form: {
            object: $("#scholarship_form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();

                    if (requirementCount != student.requirements.length) {
                        swal({
                            type: "info",
                            title: "Información",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Aceptar",
                            text: 'Es necesario ingresar todos los requerimientos.'
                        });

                        return;
                    }

                    var formData = new FormData(formElement);

                    for (var i = 0; i < student.requirements.length; i++) {
                        formData.append(`Student.Requirements[${i}].RequirementId`, student.requirements[i].requirementId);
                        formData.append(`Student.Requirements[${i}].StudentRequirementFile`, student.requirements[i].file);
                    }

                    $("#scholarship_form").find(":input").attr("disabled", true);

                    $.ajax({
                        url: "/estudiante/becas/postular",
                        type: "post",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Solicitud enviada satisfactoriamente.",
                                confirmButtonText: "Aceptar",
                                allowOutsideClick: false
                            }).then(function (isConfirm) {
                                if (isConfirm) {
                                    window.location.reload();
                                }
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
                            $("#scholarship_form").find(":input").attr("disabled", false);
                        });
                }
            })
        }
    }

    var modal = {
        requirement: {
            object: $("#modal_requirement"),
            form: {
                object: $("#form_requirement").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var requirementId = modal.requirement.object.find("[name='RequirementId']").val();
                        var file = modal.requirement.object.find("[name='File']")[0].files[0];

                        var dataRequirement = {
                            requirementId,
                            file
                        }

                        student.requirements.push(dataRequirement);

                        var $button = $("#main-requirements-container").find(`button[data-id='${requirementId}']`);
                        $button.addClass("d-none");
                        $button.parent().find(".confirm_requirement_container").removeClass("d-none");
                        modal.requirement.object.modal("hide");

                    }
                })
            },
            events: {
                show: function (requirementId) {
                    modal.requirement.object.find("[name='RequirementId']").val(requirementId);
                    modal.requirement.object.modal("show");
                },
                onHidden: function () {
                    modal.requirement.object.on('hidden.bs.modal', function (e) {
                        modal.requirement.form.object.resetForm();
                        modal.requirement.object.find(".custom-file-label").text("Seleccionar archivo");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.requirement.events.init();
            }
        },
        init: function () {
            modal.requirement.init();
        }
    }

    var events = {
        onAttachRequirement: function () {
            $("#main-requirements-container").on("click", ".btn-add-requirement", function () {
                var id = $(this).data("id");
                modal.requirement.events.show(id);
            })
        },
        onRemoveAttachRequirement: function () {
            

            $("#main-requirements-container").on("click", ".remove-attach-requirement", function () {
                var requirementId = $(this).data("id");
                var $button = $("#main-requirements-container").find(`button[data-id='${requirementId}']`);
                $(this).parent().addClass("d-none");
                $button.removeClass("d-none");

                var data = student.requirements.filter((v) => v.requirementId === requirementId)[0];
                var indexOf = student.requirements.indexOf(data);
                student.requirements.splice(indexOf, 1);
            })
        },
        init: function () {
            this.onAttachRequirement();
            this.onRemoveAttachRequirement();
        }
    }

    return {
        init: function () {
            modal.init();
            events.init();
        }
    }
}();

$(() => {
    detail.init();
});