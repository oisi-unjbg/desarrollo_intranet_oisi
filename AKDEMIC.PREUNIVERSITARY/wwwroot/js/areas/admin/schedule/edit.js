var Edit = function () {

    var scheduleDatatable = null;
    var addForm = null;
    var editForm = null;
    var defaultValue = null;
    var buildingDefault = null;
    var classroomDefault = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: `${location.pathname}/horarios/get`.proto().parseURL()
        },
        columns: [
            { title: "Día", data: "dayOfWeek" },
            {
                title: "Horario",
                data: null,
                render: function (data, type, row) {
                    var hour = Math.floor(row.duration);
                    var minutes = row.duration % 1;
                    var tmp = "De " + row.startTime + "</br>a " + row.endTime + ((minutes === 0) ? (" (" + hour + "h)") : ("</br>(" + hour + "h " + minutes * 60 + "m)"));
                    return tmp;
                }
            },
            {
                title: "Ubicación",
                data: null,
                render: function (data, type, row) {
                    return `Aula ${row.classroom} - Pabellón ${row.building} [${row.campus}]`;
                }
            },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-edit"></i><span> Editar</span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-edit"></i><span> Eliminar</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            scheduleDatatable = $(".schedules-datatable").DataTable(options);
            this.initEvents();
        },
        reload: function() {
            scheduleDatatable.ajax.reload();
        },
        initEvents: function () {
            scheduleDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.edit.load(id);
            });
            scheduleDatatable.on("click", ".btn-delete", function () {
                let id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El horario será eliminado permanentemente",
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
                                url: `${location.pathname}/horarios/eliminar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    datatable.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El horario ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un error al intentar eliminar al horario"
                                    });
                                }
                            });
                        });
                    }
                });
            });
        }
    };

    var form = {
        add: {
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select").prop("disabled", true);
                let courseId = $(formElement).find("[name='CourseId']").val();
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `${location.pathname}/horarios/crear/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.reload();
                        $("#add-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#createAlertText").html(e.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);
                        $("#createAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                editForm.resetForm();
                $("#createAlert").addClass("m--hide").hide();
                $("#Add_CampusId").prop("selectedIndex", 0).trigger("change");
                $("#Add_DayOfWeek").prop("selectedIndex", 0).trigger("change");
                $("#add-form .timepicker-input").timepicker("setTime", "7:00AM");
            }
        },
        edit: {
            load: function (id) {
                $.ajax({
                    url: `${location.pathname}/horarios/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    var formElements = $("#edit-form").get(0);
                    formElements["Edit_Id"].value = result.id;
                    $("#Edit_DayOfWeek").val(result.dayOfWeek).trigger("change");
                    $("#Edit_StartTime").timepicker("setTime", result.startTime);
                    $("#Edit_EndTime").timepicker("setTime", result.endTime);
                    $("#Edit_CampusId").val(result.campusId).trigger("change");
                    buildingDefault = result.buildingId;
                    classroomDefault = result.classroomId;
                    $("#edit-modal").modal("show");
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select").prop("disabled", true);
                let courseId = $(formElement).find("[name='CourseId']").val();
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `${location.pathname}/horarios/editar/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.reload();
                        $("#edit-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#editAlertText").html(e.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);
                        $("#editAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                editForm.resetForm();
                $("#editAlert").addClass("m--hide").hide();
                $("#Edit_CampusId").prop("selectedIndex", 0).trigger("change");
                $("#Edit_DayOfWeek").prop("selectedIndex", 0).trigger("change");
                $("#edit-form .timepicker-input").timepicker("setTime", "7:00AM");
            }
        },
    };

    var select2 = {
        init: function () {
            this.days.init();
            this.campuses.initEvents();
            this.buildings.initEvents();
            this.campuses.init();
        },
        clasrooms: {
            init: function () {
                $.ajax({
                    url: "/select2/aulas".proto().parseURL()
                }).done(function (result) {
                    $(".select2-classrooms").select2({
                        data: result.items,
                        placeholder: "Aula"
                    });
                });
            }
        },
        days: {
            init: function () {
                $(".select2-days").select2({
                    minimumResultsForSearch: -1
                });
            }
        },
        campuses: {
            init: function () {
                $(".select2-campuses").prop("disabled", true);
                $.ajax({
                    url: "/select2/sedes".proto().parseURL()
                }).done(function (result) {
                    $(".select2-campuses").prop("disabled", false);
                    $("#Add_CampusId").select2({
                        data: result.items,
                        placeholder: "Sede",
                        dropdownParent: $("#add-modal .modal-body")
                    });
                    $("#Edit_CampusId").select2({
                        data: result.items,
                        placeholder: "Sede",
                        dropdownParent: $("#edit-modal .modal-body")
                    });
                    $(".select2-campuses").trigger("change");
                });
            },
            initEvents: function () {
                $(".select2-campuses").on("change", function () {
                    let id = $(this).attr("id");
                    select2.buildings.init(id.replace("Campus", "Building"), this.value);
                });
            }
        },
        buildings: {
            init: function (id, value, defaultValue) {
                if (id) {
                    $(`#${id}`).prop("disabled", true);
                    $(`#${id}`).empty();
                }
                else {
                    $(".select2-buildings").prop("disabled", true);
                    $(".select2-buildings").empty();
                }
                if (!value) {
                    $(".select2-buildings").prop("disabled", false);
                    return;
                }
                $.ajax({
                    url: `/select2/pabellones?campusId=${value}`.proto().parseURL()
                }).done(function (result) {
                    if (id) {
                        $(`#${id}`).prop("disabled", false);
                    }
                    else {
                        $(".select2-buildings").prop("disabled", false);
                    }
                    if (id) {
                        $(`#${id}`).select2({
                            data: result.items,
                            placeholder: "Pabellón",
                            dropdownParent: $(`#${id}`).closest(".modal-body")
                        });
                        if (result.items.length > 0 && defaultValue) {
                            $(`#${id}`).val(defaultValue);
                            defaultValue = null;
                        }
                        if (result.items.length > 0 && buildingDefault) {
                            $(`#${id}`).val(buildingDefault);
                            buildingDefault = null;
                        }
                        $(`#${id}`).trigger("change");
                    }
                    else {
                        $("#Add_BuildingId").select2({
                            data: result.items,
                            placeholder: "Sede",
                            dropdownParent: $("#add-modal .modal-body")
                        });
                        $("#Edit_BuildingId").select2({
                            data: result.items,
                            placeholder: "Sede",
                            dropdownParent: $("#edit-modal .modal-body")
                        });
                        if (result.items.length > 0 && defaultValue) {
                            $(".select2-buildings").val(defaultValue);
                            defaultValue = null;
                        }
                        if (result.items.length > 0 && buildingDefault) {
                            $(".select2-buildings").val(buildingDefault);
                            buildingDefault = null;
                        }
                        $(".select2-buildings").trigger("change");
                    }
                });
            },
            initEvents: function () {
                $(".select2-buildings").on("change", function () {
                    let id = $(this).attr("id");
                    select2.classrooms.init(id.replace("Building", "Classroom"), this.value);
                });
            }
        },
        classrooms: {
            init: function (id, value, defaultValue) {
                if (id) {
                    $(`#${id}`).prop("disabled", true);
                    $(`#${id}`).empty();
                }
                else {
                    $(".select2-classrooms").prop("disabled", true);
                    $(".select2-classrooms").empty();
                }
                if (!value) {
                    $(".select2-classrooms").prop("disabled", false);
                    return;
                }
                $.ajax({
                    url: `/select2/aulas?buildingId=${value}`.proto().parseURL()
                }).done(function (result) {
                    if (id) {
                        $(`#${id}`).prop("disabled", false);
                    }
                    else {
                        $(".select2-classrooms").prop("disabled", false);
                    }
                    if (id) {
                        $(`#${id}`).select2({
                            data: result.items,
                            placeholder: "Aula",
                            dropdownParent: $(`#${id}`).closest(".modal-body")
                        });
                        if (result.items.length > 0 && defaultValue) {
                            $(`#${id}`).val(defaultValue);
                            defaultValue = null;
                        }
                        if (result.items.length > 0 && classroomDefault) {
                            $(`#${id}`).val(classroomDefault);
                            classroomDefault = null;
                        }
                        $(`#${id}`).trigger("change");
                    }
                    else {
                        $("#Add_ClassroomId").select2({
                            data: result.items,
                            placeholder: "Aula",
                            dropdownParent: $("#add-modal .modal-body")
                        });
                        $("#Edit_ClassroomId").select2({
                            data: result.items,
                            placeholder: "Aula",
                            dropdownParent: $("#edit-modal .modal-body")
                        });
                        if (result.items.length > 0 && defaultValue) {
                            $(".select2-classrooms").val(defaultValue);
                            defaultValue = null;
                        }
                        if (result.items.length > 0 && classroomDefault) {
                            $(".select2-classrooms").val(classroomDefault);
                            classroomDefault = null;
                        }
                        $(".select2-classrooms").trigger("change");
                    }
                });
            }
        }
    };

    var timepicker = {
        init: function () {
            $(".timepicker-input").timepicker().timepicker("setTime", "7:00 AM");
        }
    }

    var validate = {
        init: function () {
            addForm = $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.add.submit(formElement);
                }
            });

            editForm = $("#edit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.edit.submit(formElement);
                }
            });
        }
    };

    var events = {
        init: function () {
            $("#add-modal").on("hidden.bs.modal", function () {
                form.add.reset();
            });

            $("#edit-modal").on("hidden.bs.modal", function () {
                form.edit.reset();
            });
        }
    };

    return {
        init: function () {
            events.init();
            select2.init();
            timepicker.init();
            validate.init();
            datatable.init();
        }
    }
}();

$(function () {
    Edit.init();
});