var PreuniversitaryCourse = function () {

    var coursesDatatable = null;
    var createForm = null;
    var editForm = null;    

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
            { title: "Carrera", data: "career" },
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
                form.edit.load(id);
            });

            coursesDatatable.on("click", ".btn-delete", function () {
                let id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El curso será eliminado permanentemente",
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
                                url: `/admin/cursos/eliminar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    coursesDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El curso ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un error al intentar eliminar el curso"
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
                $(formElement).find("input").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        coursesDatatable.ajax.reload();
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
            }
        },
        edit: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/cursos/${id}/get`.proto().parseURL()
                })
                .always(function () {
                    mApp.unblockPage();
                })
                .done(function (result) {
                    var formElements = $("#edit-form").get(0).elements;
                    formElements["Edit_Id"].value = id;
                    formElements["Edit_Code"].value = result.code;
                    formElements["Edit_Name"].value = result.name;
                    $("#edit-form select[id='Edit_CareerId']").val(result.careerId).trigger('change');
                    $("#edit-modal").modal("show");
                })
                .fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input").prop("disabled", true);
                let id = $(formElement).find("[name='Edit.Id']").val();
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/admin/cursos/${id}/editar/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        coursesDatatable.ajax.reload();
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
            $.ajax({
                type: 'GET',
                url: '/carreras/get'.proto().parseURL(),
                success: function (data) {
                    $("#Add_CareerId").select2({
                        data: data.items,
                        dropdownParent : $("#add-modal")
                    });
                    $("#Edit_CareerId").select2({
                        data: data.items,
                        dropdownParent: $("#edit-modal")
                    });
                }
            });
            
            events.init();
            validate.init();
            datatable.init();
        }
    }
}();

$(function () {
    PreuniversitaryCourse.init();
});