var PreuniversitaryCourse = function () {

    var coursesDatatable = null;
    var groupsDatatable = null;
    var groupForm = null;
    var editGroupForm = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/cursos/get".proto().parseURL()
        },
        columns: [
            { title: "Código", data: "code" },
            { title: "Nombre", data: "name" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-users"></i><span>Gestionar Grupos</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var options2 = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "",
        },
        columns: [
            { title: "Código", data: "code" },
            { title: "Profesor", data: "teacher" },
            { title: "Capacidad", data: "capacity" },
            {
                title: "Opciones",
                data: null,
                width: "270px",
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-schedule">`;
                    tmp += `<span><i class="la la-calendar"></i><span> Horarios</span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-edit"></i><span> Editar</span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span> Eliminar</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var options3 = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "",
        },
        columns: [
            { title: "Código", data: "code" },
            { title: "Profesor", data: "teacher" },
            { title: "Capacidad", data: "capacity" }
        ]
    };

    var datatable = {
        init: function () {
            if (coursesDatatable === null) {
                coursesDatatable = $(".courses-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                coursesDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            coursesDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.group.load(id, true);
            });
        },
        groups: {
            init: function (courseId, initEvents) {
                let termId = $("#term_filter").val();
                options2.ajax.url = `/admin/horarios/curso/${courseId}/periodo/${termId}/grupos/get`.proto().parseURL();
                groupsDatatable = $(".groups-datatable").DataTable(options2);
                if (initEvents) {
                    this.initEvents();
                }
            },
            reload: function() {
                groupsDatatable.ajax.reload();
            },
            destroy: function() { 
                groupsDatatable.destroy();
                $(".groups-datatable").empty();
                groupsDatatable = null;
            },
            initEvents: function () {
                groupsDatatable.on("click", ".btn-schedule", function () {
                    let id = $(this).data("id");
                    let courseId = $("#CourseId").val();
                    let termId = $("#term_filter").val();
                    location.href = `/admin/horarios/curso/${courseId}/periodo/${termId}/grupo/${id}`.proto().parseURL();
                });
                groupsDatatable.on("click", ".btn-edit", function () {
                    let id = $(this).data("id");
                    let courseId = $("#CourseId").val();
                    mApp.blockPage();
                    $.ajax({
                        url: `/admin/horarios/curso/${courseId}/periodo/${$("#term_filter").val()}/grupos/${id}/get`.proto().parseURL()
                    }).done(function (result) {
                        $("#Edit_Id").val(result.id);
                        $("#Edit_Code").val(result.code);
                        $("#Edit_TeacherId").val(result.teacherId).trigger("change");
                        $("#Edit_Capacity").val(result.capacity);
                        $("#Edit_CourseId").val(courseId);
                        mApp.unblockPage();
                        $("#group-modal").modal("hide");
                        $("#edit-group-modal").modal("show");
                    });
                });
                groupsDatatable.on("click", ".btn-delete", function () {
                    let id = $(this).data("id");
                    let courseId = $("#CourseId").val();
                    let termId = $("#term_filter").val();
                    swal({
                        title: "¿Está seguro?",
                        text: "El grupo será eliminado permanentemente del curso en el período",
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
                                    url: `/admin/horarios/curso/${courseId}/periodo/${termId}/grupos/eliminar/post`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        datatable.groups.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El grupo ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Ocurrió un error al intentar eliminar al grupo"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            }
        }
    };

    var form = {
        group: {
            load: function (id, initEvents) {
                $("#group-modal").one("shown.bs.modal", function () {
                    datatable.groups.init(id, initEvents);
                });
                $("#CourseId").val(id);
                $("#group-modal").modal("show");
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select").prop("disabled", true);
                let courseId = $(formElement).find("[name='CourseId']").val();
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/admin/horarios/curso/${courseId}/periodo/${$("#term_filter").val()}/grupos/crear/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.groups.reload();
                    })
                    .fail(function (e) {
                        if (e.responseText != null) $("#createAlertText").html(e.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    });
            },
            editSubmit: function(formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select").prop("disabled", true);
                let courseId = $(formElement).find("[name='Edit.CourseId']").val();
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/admin/horarios/curso/${courseId}/periodo/${$("#term_filter").val()}/grupos/editar/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#edit-group-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#editAlertText").html(e.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);
                        $("#editAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                let courseId = $("#CourseId").val();
                groupForm.resetForm();
                $("#CourseId").val(courseId);
                $("#createAlert").addClass("m--hide").hide();
                $("#TeacherId").attr("selectedIndex", 0).trigger("change");
            },
            editReset: function () {
                let courseId = $("#Edit_CourseId").val();
                editGroupForm.resetForm();
                $("#Edit_CourseId").val(courseId);
                $("#editAlert").addClass("m--hide").hide();
                $("#Edit_TeacherId").attr("selectedIndex", 0).trigger("change");
            }
        },
    };

    var select2 = {
        init: function () {
            this.teachers.init();
            this.terms.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/select2/periodos".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items,
                        placeholder: "Período",
                        minimumResultsForSearch: -1
                    });
                    if (result.selected) {
                        $("#term_filter").val(result.selected.id).trigger("change");
                    } 
                });
            }
        },
        teachers: {
            init: function () {
                $.ajax({
                    url: "/select2/profesores-preuniversitarios".proto().parseURL()
                }).done(function (result) {
                    $("#TeacherId").select2({
                        data: result.items,
                        placeholder: "Profesor",
                        dropdownParent: $("#group-modal .modal-body")
                    });
                    $("#Edit_TeacherId").select2({
                        data: result.items,
                        placeholder: "Profesor",
                        dropdownParent: $("#edit-group-modal .modal-body")
                    });
                });
            }
        }
    };

    var validate = {
        init: function () {
            groupForm = $("#group-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.group.submit(formElement);
                }
            });
            editGroupForm = $("#edit-group-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.group.editSubmit(formElement);
                }
            });
        }
    };

    var events = {
        init: function () {
            $("#group-modal").on("hidden.bs.modal", function () {
                form.group.reset();
                datatable.groups.destroy();
            });
            $("#edit-group-modal").on("hidden.bs.modal", function () {
                form.group.load($("#Edit_CourseId").val(), false);
            });
        }
    };

    return {
        init: function () {
            events.init();
            select2.init();
            validate.init();
            datatable.init();
        }
    }
}();

$(function () {
    PreuniversitaryCourse.init();
});