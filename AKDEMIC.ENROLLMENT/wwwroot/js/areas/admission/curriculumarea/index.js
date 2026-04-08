var CurriculumArea = function() {
    var areaDatatable = null;
    var formCreateValidate = null;
    var formEditValidate = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: false,
        ajax: {
            url: "/admision/areas-curriculares/get".proto().parseURL()
        },
        columns: [
            { title: "Nombre", data: "name" },
            {
                title: "Opciones",
                data: null, 
                render: function (data, type, row) {
                    var tmp = `<button data-id='${row.id
                        }' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit'><span><i class='la la-edit'></i><span>Editar</span></span></button> `;
                    tmp += `<button data-id='${row.id
                        }' class='btn btn-danger btn-sm m-btn m-btn--icon btn-sm m-btn--icon-only btn-delete'><i class='la la-trash'></i></button>`;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (areaDatatable !== null) {
                areaDatatable.destroy();
                areaDatatable = null;
            }
            areaDatatable = $("#areas-datatable").DataTable(options);
            this.initEvents();
        },
        initEvents: function () {
            $(".btn-add").on("click",
                function () {
                    form.load.create();
                });

            areaDatatable.on("click",
                ".btn-edit",
                function () {
                    var id = $(this).data("id");
                    form.load.edit(id);
                });

            areaDatatable.on("click",
                ".btn-delete",
                function () {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El área será eliminada permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarla",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: "/admision/areas-curriculares/eliminar/post".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        areaDatatable.ajax.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El área ha sido eliminada con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Ocurrió un error al intentar eliminar el área"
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
        submit: {
            create: function (formElement) {
                var data = $(formElement).serialize();
                $("#btnCreate").addLoader();
                $("#add-area-form input").attr("disabled", true);
                $("#add-area-form select").attr("disabled", true);

                $.ajax({
                    data: data,
                    type: "POST",
                    url: "/admision/areas-curriculares/crear/post".proto().parseURL()
                })
                    .always(function () {
                        $("#btnCreate").removeLoader();
                        $("#add-area-form input").attr("disabled", false);
                        $("#add-area-form select").attr("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#add-area-modal").modal("hide");
                        areaDatatable.ajax.reload();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#question_create_msg_txt").html(e.responseText);
                        else $("#question_create_msg_txt").html(_app.constants.ajax.message.error);
                        $("#question_create_msg").removeClass("m--hide").show();
                    });
            },
            edit: function (formElement) {
                var data = $(formElement).serialize();
                $("#btnEdit").addLoader();
                $("#edit-area-form input").attr("disabled", true);
                $("#edit-area-form select").attr("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: "/admision/areas-curriculares/editar/post".proto().parseURL()
                })
                    .always(function () {
                        $("#btnEdit").removeLoader();
                        $("#edit-area-form input").attr("disabled", false);
                        $("#edit-area-form select").attr("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#edit-area-modal").modal("hide");
                        areaDatatable.ajax.reload();
                    })
                    .fail(function (jqXhr, textStatus, e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#edit_msg_txt").html(e.responseText);
                        else $("#edit_msg_txt").html(_app.constants.ajax.message.error);
                        $("#edit_msg").removeClass("m--hide").show();
                    });
            }
        },
        load: {
            create: function () {
                $("#add-area-modal").modal("show");
                $("#add-area-modal").one("shown.bs.modal", function() {
                    $("#Add_FacultiesId").val([]).trigger("change");
                });
                $("#add-area-modal").one("hidden.bs.modal",
                    function () {
                        form.reset.create();
                    });
            },
            edit: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admision/areas-curriculares/${id}/get`.proto().parseURL()
                })
                    .always(function () {
                        mApp.unblockPage();
                    })
                    .done(function (result) {
                        var formElements = $("#edit-area-form").get(0).elements;
                        formElements["Edit_Id"].value = result.id;
                        formElements["Edit_Name"].value = result.name;
                        $("#Edit_FacultiesId").val(result.facultyCurriculumAreas.map(r => r.facultyId)).trigger("change");
                        $("#edit-area-modal").modal("show");
                        $("#edit-area-modal").one("hidden.bs.modal",
                            function () {
                                form.reset.edit();
                            });
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            }
        },
        reset: {
            create: function () {
                formCreateValidate.resetForm();
                $("#Add_FacultiesId").val([]).trigger("change");
            },
            edit: function () {
                formEditValidate.resetForm();
                $("#Edit_FacultiesId").val([]).trigger("change");
            }
        }
    };

    var select2 = {
        init: function() {
            this.faculties.init();
        },
        faculties: {
            init: function() {
                $.ajax({
                    type: "GET",
                    url: "/facultades/get".proto().parseURL()
                }).done(function(result) {
                    $(".select2-faculties").select2({
                        data: result.items,
                        placeholder: "Facultades",
                        allowClear: true
                    });
                });
            }
        }
    }

    var validate = {
        init: function () {
            formCreateValidate = $("#add-area-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.create(formElement);
                }
            });

            formEditValidate = $("#edit-area-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit(formElement);
                }
            });
        }
    };
    return {
        init: function() {
            datatable.init();
            validate.init();
            select2.init();
        }
    }
}();

$(function() {
    CurriculumArea.init();
});