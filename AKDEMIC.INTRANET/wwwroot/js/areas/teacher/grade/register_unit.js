var index = function () {

    var SectionId = $("#SectionId").val();
    var CourseUnitId = $("#CourseUnitId").val();
    var IsPublishGrade = false;

    var form = {
        object: null,
        rules: function () {
            $.validator.addMethod("grade", function (value, element, params, message) {
                if (value.toLowerCase() == "nr")
                    return true;

                if (/^\d{0,2}(\.\d{0,3})?$/.test(value)) {
                    var grade = parseFloat(value);
                    if (isNaN(grade))
                        return false;

                    if (grade > 20 || grade < 0)
                        return false;

                    return true;
                }
                return false;

            }, 'Por favor ingrese una nota válida.');
        },
        validate: function () {
            form.object = $("#form-validation").validate({
                submitHandler: function (formElement) {

                    if (IsPublishGrade) {
                        form.publishGrades(formElement);
                    } else {
                        form.saveGrades(formElement);
                    }
                }
            })
        },
        saveGrades: function (form) {
            if (SavingGradesRequiresTwoFactor) {
                var htmlTextValidation = `
                            <h4 class="font-weight-bold text-dark">Guardar Notas</h4>
                                <div class="form-grade-validation-container">
                                    <p class="text-dark">Enviando código de verificación...<p/>
                                </div>
                            `;

                swal.fire({
                    icon: 'info',
                    html: htmlTextValidation,
                    input: 'text',
                    inputValue: new Promise((resolve) => {

                        $.ajax({
                            url: '/profesor/notas/enviar-codigo-validacion',
                            data: {
                                sectionId: SectionId,
                                courseUnitId: CourseUnitId
                            },
                            type: "POST"
                        }).done(function (e) {
                            $(".swal2-cancel").css("display", "");
                            $(".form-grade-validation-container").html(`
                                            <p class="text-dark form-grade-token-text">Ingrese el código enviado a <b>${e}</b><p/>
                                        `);
                            resolve('');
                        }).fail(function (e) {
                            toastr.error("Error al enviar el código de verificación.", _app.constants.toastr.title.success);
                            swal.close();
                        })
                    }),

                    inputPlaceholder: "Ingresar código...",
                    inputAttributes: {
                        autocapitalize: 'off',
                    },
                    inputValidator: (value) => {
                        if (!value) {
                            return 'Por favor ingresar el código de verificación.'
                        }
                    },
                    allowOutsideClick: false,
                    allowEscapeKey: false,
                    cancelButtonText: 'Cancelar',
                    showCancelButton: false,
                    confirmButtonText: 'Confirmar',
                    showLoaderOnConfirm: true,
                    preConfirm: (value) => {
                        var formData = new FormData(form);

                        formData.append("token", value);

                        return new Promise((resolve) => {
                            $.ajax({
                                url: $(form).attr("action"),
                                type: "POST",
                                data: formData,
                                processData: false,
                                contentType: false
                            })
                                .done(function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    swal.close();
                                })
                                .fail(function (e) {
                                    swal.hideLoading();
                                    if (e.responseText != null && e.responseText != "") {
                                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                                        return;
                                    }
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                })
                        });
                    },
                })
            }
            else {

                mApp.block(".m-portlet", {
                    message: "Guardando notas..."
                });

                $.ajax({
                    url: $(form).attr("action"),
                    type: "POST",
                    data: $(form).serialize(),
                    success: function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (e) {
                        if (e.responseText != null && e.responseText != "") {
                            toastr.error(e.responseText, _app.constants.toastr.title.error);
                            return;
                        }
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        mApp.unblock(".m-portlet");
                    }
                });
            }
        },
        publishGrades: function (form) {
            if (PublishGradesRequiresTwoFactor) {
                var htmlTextValidation = `
                            <h4 class="font-weight-bold text-dark">Publicar Notas</h4>
                                <div class="form-grade-validation-container">
                                    <p class="text-dark">Enviando código de verificación...<p/>
                                </div>
                            `;

                swal.fire({
                    icon: 'info',
                    html: htmlTextValidation,
                    input: 'text',
                    inputValue: new Promise((resolve) => {

                        $.ajax({
                            url: '/profesor/notas/enviar-codigo-validacion',
                            data: {
                                sectionId: SectionId,
                                courseUnitId: CourseUnitId
                            },
                            type: "POST"
                        }).done(function (e) {
                            $(".swal2-cancel").css("display", "");
                            $(".form-grade-validation-container").html(`
                                            <p class="text-dark form-grade-token-text">Ingrese el código enviado a <b>${e}</b><p/>
                                        `);
                            resolve('');
                        }).fail(function (e) {
                            toastr.error("Error al enviar el código de verificación.", _app.constants.toastr.title.success);
                            swal.close();
                        })
                    }),

                    inputPlaceholder: "Ingresar código...",
                    inputAttributes: {
                        autocapitalize: 'off',
                    },
                    inputValidator: (value) => {
                        if (!value) {
                            return 'Por favor ingresar el código de verificación.'
                        }
                    },
                    allowOutsideClick: false,
                    allowEscapeKey: false,
                    cancelButtonText: 'Cancelar',
                    showCancelButton: false,
                    confirmButtonText: 'Confirmar',
                    showLoaderOnConfirm: true,
                    preConfirm: (value) => {
                        var formData = new FormData(form);

                        formData.append("token", value);

                        return new Promise((resolve) => {
                            $.ajax({
                                url: $(form).attr("action"),
                                type: "POST",
                                data: formData,
                                processData: false,
                                contentType: false
                            })
                                .done(function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                                    swal({
                                        type: "success",
                                        title: "Notas publicadas",
                                        allowOutsideClick: false,
                                        text: "Las notas han sido publicadas y seran visibles para los estudiantes",
                                        confirmButtonText: "Aceptar"
                                    }).then(function (isConfirm) {
                                        if (isConfirm) {
                                            window.location.href = `/profesor/notas/detalle/${SectionId}`;
                                        }
                                    });
                                })
                                .fail(function (e) {
                                    swal.hideLoading();
                                    if (e.responseText != null && e.responseText != "") {
                                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                                        return;
                                    }
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                })
                        });
                    },
                })
            }
            else {
                mApp.block(".m-portlet", {
                    message: "Publicando notas..."
                });

                $.ajax({
                    url: $(form).attr("action"),
                    type: "POST",
                    data: $(form).serialize(),
                    success: function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        swal({
                            type: "success",
                            title: "Notas publicadas",
                            allowOutsideClick: false,
                            text: "Las notas han sido publicadas y seran visibles para los estudiantes",
                            confirmButtonText: "Aceptar"
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                window.location.href = `/profesor/notas/detalle/${SectionId}`;
                            }
                        });
                    },
                    error: function (e) {
                        if (e.responseText != null && e.responseText != "") {
                            toastr.error(e.responseText, _app.constants.toastr.title.error);
                            return;
                        }
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        mApp.unblock(".m-portlet");
                    }
                });
            }
        },
        init: function () {
            form.rules();
            form.validate();
        }


    }

    var events = {
        onGetStudents: function () {

            mApp.block(".m-portlet", {
                message: "Cargando alumnos..."
            })

            $.ajax({
                url: `/profesor/notas/registrar/getalumnos-unidad/${SectionId}/${CourseUnitId}`,
                type: "GET"
            })
                .done(function (e) {
                    $("#container_datatable").html(e);
                    mApp.unblock(".m-portlet");

                    $('.input-grade').each(function () {
                        $(this).rules('add', {
                            grade: true,
                        });
                    });
                })
        },
        onChangeSubmit: function () {
            $("#publish-btn").on("click", function () {
                $("#form-validation").attr("action", "/profesor/notas/registrar-notas-unidades/publicar");
                IsPublishGrade = true;
                $("#form-validation").submit();
            });

            $("#save-btn").on("click", function () {
                $("#form-validation").attr("action", "/profesor/notas/registrar-notas-unidades/post");
                IsPublishGrade = false;
                $("#form-validation").submit();
            });
        },
        onValidate: function () {
            $("#container_datatable").on("keydown", ".input-grade", function (e) {
                var key = e.charCode || e.keyCode || 0;
                // allow backspace, tab, delete, enter, arrows, numbers and keypad numbers ONLY
                // home, end, period, and numpad decimal
                return (
                    //NR
                    key == 78 || key == 82 ||
                    //Digits
                    key == 8 ||
                    key == 9 ||
                    key == 13 ||
                    key == 46 ||
                    key == 110 ||
                    key == 190 ||
                    (key >= 35 && key <= 40) ||
                    (key >= 48 && key <= 57) ||
                    (key >= 96 && key <= 105));
            })

            $("#container_datatable").on("keyup", ".input-grade", function (e) {
                var students = $("#container_datatable").find(".studentsection-tr");

                $.each(students, function (i, v) {
                    var index = $(v).data("index");
                    var evaluations = $(v).find(".input-grade");
                    var totalPercentage = 0;
                    var gradeSum = 0;

                    $.each(evaluations, function (index, eva) {
                        var percentage = $(eva).data("percentage");
                        var grade = parseFloat($(eva).val());

                        if (isNaN(grade)) grade = 0;
                        totalPercentage += percentage;
                        gradeSum += grade * percentage;
                    })

                    if (totalPercentage == 0) totalPercentage = 1;

                    var average = (gradeSum / totalPercentage).toFixed(2);

                    $("#container_datatable").find(`[name='StudentSections[${index}].AverageByUnit']`).val(average);
                })

            })
        },
        init: function () {
            events.onGetStudents();
            events.onChangeSubmit();
            events.onValidate();
        }
    }

    return {
        init: function () {
            events.init();
            form.init();
        }
    }
}();

$(() => {
    index.init();
});