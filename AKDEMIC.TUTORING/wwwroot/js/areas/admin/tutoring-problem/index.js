var TutoringProblem = function () {

    var problemsDatatable = null;
    var filesDatatable = null;
    var createForm = null;
    var editForm = null;
    var createFileForm = null;
    var editFileForm = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/problemas/get".proto().parseURL(),
            data: function (d) {
                d.category = $("#category-filter").val();
                d.search = $("#search").val().toUpperCase();
            }
        },
        columns: [
            { title: "Código", data: "code" },
            { title: "Categoría", data: "category" },
            { title: "Descripción", data: "description" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-files">`;
                    tmp += `<span><i class="la la-file"></i><span>Archivos</span></span></button>`;
                    return tmp;
                }
            }
        ]
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };
    var options2 = {
        responsive: true,
        processing: true,
        serverSide: false,
        ajax: {
            url: "",
            dataSrc: ""
        },
        columns: [
            { title: "Nombre", data: "name" },
            {
                title: "Tipo",
                data: "isUrl",
                render: function (data) {
                    return data ? "Enlace" : "Archivo";
                }
            },
            {
                title: "Enlace/Archivo",
                data: null,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.isUrl) {
                        tmp += `<a href="${row.url}" target="_blank">${row.name}</a>`;
                    }
                    else {
/*                        tmp += `<button class="btn btn-link m-btn--link btn-download" data-id="${row.id}"><i class="la la-paperclip"></i> ${row.name}</button>`;*/
                        tmp += `<a href="/api/archivos/descargar/${row.url}" download>${row.name}</a>`;
                    }
                    return tmp;
                }
            },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                    return tmp;
                }
            }
        ]
    };


    var datatable = {
        init: function () {
            if (problemsDatatable === null) {
                problemsDatatable = $(".problems-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                problemsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            problemsDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.edit.load(id);
            });

            problemsDatatable.on("click", ".btn-files", function () {
                let id = $(this).data("id");
                form.file.add.load(id);
            });

            problemsDatatable.on("click", ".btn-delete", function () {
                let id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El problema será eliminado permanentemente",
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
                                url: `/admin/problemas/eliminar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    problemsDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El problema ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un error al intentar eliminar el problema"
                                    });
                                }
                            });
                        });
                    }
                });
            });
        },
        files: {
            init: function (id) {
                if (filesDatatable === null) {
                    options2.ajax.url = `/admin/problemas/${id}/archivos/get`.proto().parseURL();
                    filesDatatable = $(".files-datatable").DataTable(options2);
                    this.initEvents();
                }
                else {
                    filesDatatable.ajax.reload();
                }
            },
            destroy: function () {
                filesDatatable.destroy();
                $(".files-datatable").empty();
                filesDatatable = null;
            },
            initEvents: function () {
                filesDatatable.on("click", ".btn-download", function () {
                    let id = $(this).data("id");
                    $.fileDownload(`/admin/problemas/archivo/${id}/descargar`.proto().parseURL())
                        .done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function () {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
                });

                filesDatatable.on("click", ".btn-edit", function () {
                    let id = $(this).data("id");
                    let problemId = $("#Add_ProblemId").val();
                    mApp.blockPage();
                    $.ajax({
                        url: `/admin/problemas/${problemId}/archivos/${id}/get`.proto().parseURL()
                    }).done(function (result) {
                        $("#Edit_IdProblemFile").val(id);
                        $("#Edit_Name").val(result.name);
                        $("#Edit_IsUrl").val(result.isUrl).trigger("change");
                        //if (result.isUrl) {
                        //    $("#Edit_IsUrl").val(result.isUrl);
                        //}
                        $("#Edit_ProblemId").val(problemId);
                        mApp.unblockPage();
                        $("#files-modal").modal("hide");
                        $("#edit-file-modal").modal("show");
                    });
                });

                filesDatatable.on("click", ".btn-delete", function () {
                    let id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El archivo será eliminado permanentemente",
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
                                    url: `/admin/problemas/archivo/eliminar/post`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        tutoringProblemFileId: id
                                    },
                                    success: function (result) {
                                        filesDatatable.ajax.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El archivo ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Ocurrió un error al intentar eliminar el archivo"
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

    var select2 = {
        init: function () {
            this.categories.init();
            this.types.init();
        },
        types: {
            init: function () {
                $(".select2-types").select2({
                    minimumResultsForSearch: -1
                });
            }
        },
        categories: {
            init: function () {
                $(".select2-categories")
                    .select2({
                        minimumResultsForSearch: -1
                    });
                $("#category-filter").on("change", function () {
                    datatable.init();
                }).trigger("change");
            }
        }
    };

    var form = {
        add: {
            submit: function(formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select, textarea").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select, textarea").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        problemsDatatable.ajax.reload();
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
                createForm.resetForm();
                $("#createAlert").addClass("m--hide").hide();
                $("#Add_Category").prop("selectedIndex", 0).trigger("change");
            }
        },
        edit: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/problemas/${id}/get`.proto().parseURL()
                })
                .always(function () {
                    mApp.unblockPage();
                })
                .done(function (result) {
                    var formElements = $("#edit-form").get(0).elements;
                    formElements["Edit_Id"].value = id;
                    formElements["Edit_Code"].value = result.code;
                    formElements["Edit_Description"].value = result.description;
                    $("#Edit_Category").val(result.category).trigger("change");
                    $("#edit-modal").modal("show");
                })
                .fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            submit: function(formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select, textarea").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select, textarea").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        problemsDatatable.ajax.reload();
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
                $("#Edit_Category").prop("selectedIndex", 0).trigger("change");
            }
        },
        file: {
            add: {
                load: function (id) {
                    $("#files-modal").one("shown.bs.modal", function () {
                        datatable.files.init(id);
                    });
                    $("#Add_ProblemId").val(id);
                    $("#files-modal").modal("show");
                },
                submit: function (formElement) {
                    var data = new FormData($(formElement)[0]);
                    $(formElement).find(".btn-submit").addLoader();
                    $(formElement).find("input, select").prop("disabled", true);
                    $.ajax({
                        data: data,
                        type: "POST",
                        url: $(formElement).attr("action"),
                        contentType: false,
                        processData: false
                    })
                        .always(function () {
                            $(formElement).find(".btn-submit").removeLoader();
                            $(formElement).find("input, select").prop("disabled", false);
                        })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            filesDatatable.ajax.reload();
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#add_file_alert_text").html(e.responseText);
                            else $("#add_file_alert_text").html(_app.constants.ajax.message.error);
                            $("#add_file_alert").removeClass("m--hide").show();
                        });
                },
                reset: function () {
                    let problemId = $("#Add_ProblemId").val();
                    createFileForm.resetForm();
                    $("#Add_ProblemId").val(problemId);
                    $("#add_file_alert").addClass("m--hide").hide();
                    $("#Add_IsUrl").attr("selectedIndex", 0).trigger("change");
                }
            },
            edit: {
                submit: function (formElement) {
                    var data = new FormData($(formElement)[0]);
                    $(formElement).find(".btn-submit").addLoader();
                    $(formElement).find("input, select").prop("disabled", true);
                    $.ajax({
                        data: data,
                        type: "POST",
                        url: $(formElement).attr("action"),
                        contentType: false,
                        processData: false
                    })
                        .always(function () {
                            $(formElement).find(".btn-submit").removeLoader();
                            $(formElement).find("input, select").prop("disabled", false);
                        })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#file-edit-modal").modal("hide");
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#edit_file_alert_text").html(e.responseText);
                            else $("#edit_file_alert_text").html(_app.constants.ajax.message.error);
                            $("#edit_file_alert").removeClass("m--hide").show();
                        });
                },
                reset: function () {
                    let problemId = $("#Edit_ProblemId").val();
                    editFileForm.resetForm();
                    $("#Edit_ProblemId").val(courseId);
                    $("#edit_file_alert").addClass("m--hide").hide();
                    $("#Edit_IsUrl").attr("selectedIndex", 0).trigger("change");
                }
            }
        }
    };

    var validate = {
        init: function () {
            createForm = $("#add-form").validate({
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

            createFileForm = $("#files-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.file.add.submit(formElement);
                }
            });

            editFileForm = $("#edit-file-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.file.edit.submit(formElement);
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
            $("#files-modal").on("hidden.bs.modal", function () {
                form.file.add.reset();
                datatable.files.destroy();
            });
            $("#edit-file-modal").on("hidden.bs.modal", function () {
                form.file.add.load($("#Edit_ProblemId").val());
            });
            $("#Add_IsUrl").on("change", function () {
                if ($(this).val() === "True") {
                    $("#Add_url_container").removeClass("m--hide").show();
                    $("#Add_file_container").addClass("m--hide").hide();
                    $("#Add_Url").prop("disabled", false);
                    $("#Add_File").prop("disabled", true);
                }
                else {
                    $("#Add_url_container").addClass("m--hide").hide();
                    $("#Add_file_container").removeClass("m--hide").show();
                    $("#Add_Url").prop("disabled", true);
                    $("#Add_File").prop("disabled", false);
                }
            }).trigger("change");
            $("#Edit_IsUrl").on("change", function () {
                if ($(this).val() === "True") {
                    $("#Edit_url_container").removeClass("m--hide").show();
                    $("#Edit_file_container").addClass("m--hide").hide();
                    $("#Edit_Url").prop("disabled", false);
                    $("#Edit_File").prop("disabled", true);
                }
                else {
                    $("#Edit_url_container").addClass("m--hide").hide();
                    $("#Edit_file_container").removeClass("m--hide").show();
                    $("#Edit_Url").prop("disabled", true);
                    $("#Edit_File").prop("disabled", false);
                }
            }).trigger("change");
        }
    };

    return {
        init: function () {
            search.init();
            events.init();
            select2.init();
            validate.init();
        }
    };
}();

$(function () {
    TutoringProblem.init();
});