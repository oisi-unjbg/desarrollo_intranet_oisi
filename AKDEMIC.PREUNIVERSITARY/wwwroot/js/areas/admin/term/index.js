var PreuniversitaryTerm = function () {

    var termsDatatable = null;
    var createForm = null;
    var editForm = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/periodos/get".proto().parseURL()
        },
        columns: [
            {
                title: "Nombre",
                orderable: false,
                data: null,
                render: function (data, type, row) {
                    return `${row.year}-${row.order}`;
                }
            },
            { title: "Fecha de Inicio", data: "startDate" },
            { title: "Fecha de Fin", data: "endDate" },
            { title: "Inicio de Clases", data: "classStartDate" },
            { title: "Fin de Clases", data: "classEndDate" },
            { title: "Inicio de Postulaciones", data: "postulantStartDate" },
            { title: "Fin de Postulaciones", data: "postulantEndDate" },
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
            if (termsDatatable === null) {
                termsDatatable = $(".terms-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                termsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            termsDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.edit.load(id);
            });

            termsDatatable.on("click", ".btn-delete", function () {
                let id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El período será eliminado permanentemente",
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
                                url: `/admin/periodos/eliminar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    termsDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El período ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Ocurrió un error al intentar eliminar el período"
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
                        termsDatatable.ajax.reload();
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
                    url: `/admin/periodos/${id}/get`.proto().parseURL()
                })
                .always(function () {
                    mApp.unblockPage();
                })
                .done(function (result) {
                    var formElements = $("#edit-form").get(0).elements;
                    formElements["Edit_Id"].value = id;
                    formElements["Edit_Year"].value = result.year;
                    formElements["Edit_Order"].value = result.order;
                    $("#Edit_StartDate").datepicker("setDate", result.startDate);
                    $("#Edit_EndDate").datepicker("setDate", result.endDate);
                    $("#Edit_ClassStartDate").datepicker("setDate", result.classStartDate);
                    $("#Edit_ClassEndDate").datepicker("setDate", result.classEndDate);
                    $("#Edit_PostulantStartDate").datepicker("setDate", result.postulantStartDate);
                    $("#Edit_PostulantEndDate").datepicker("setDate", result.postulantEndDate);
                    $("#edit-modal").modal("show");
                })
                .fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select, textarea").prop("disabled", true);
                let id = $(formElement).find("[name='Edit.Id']").val();
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/admin/periodos/${id}/editar/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select, textarea").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        termsDatatable.ajax.reload();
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

    var datepicker = {
        init: function () {
            var date = new Date();
            date.setDate(date.getDate());
            $(".input-datepicker").datepicker({
                startDate: date
            });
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
            $("#Add_StartDate").datepicker();
            $("#Add_EndDate").datepicker();
            $("#Add_ClassStartDate").datepicker();
            $("#Add_ClassEndDate").datepicker();
            $("#Add_PostulantStartDate").datepicker();
            $("#Add_PostulantEndDate").datepicker();

            $("#Edit_StartDate").datepicker();
            $("#Edit_EndDate").datepicker();
            $("#Edit_ClassStartDate").datepicker();
            $("#Edit_ClassEndDate").datepicker();
            $("#Edit_PostulantStartDate").datepicker();
            $("#Edit_PostulantEndDate").datepicker();



            $("#add-modal").on("hidden.bs.modal", function () {
                form.add.reset();
            });
            $("#edit-modal").on("hidden.bs.modal", function () {
                form.edit.reset();
            });
            $("#Add_StartDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Add_EndDate").datepicker("setStartDate", e.date);
                $("#Add_ClassStartDate").datepicker("setStartDate", e.date);
            });
            $("#Add_EndDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Add_StartDate").datepicker("setEndDate", e.date);
                $("#Add_ClassEndDate").datepicker("setEndDate", e.date);
            });
            $("#Add_ClassStartDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Add_ClassEndDate").datepicker("setStartDate", e.date);
            });
            $("#Add_ClassEndDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Add_ClassStartDate").datepicker("setEndDate", e.date);
            });
            $("#Add_PostulantStartDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Add_PostulantEndDate").datepicker("setStartDate", e.date);
            });
            $("#Add_PostulantEndDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Add_PostulantStartDate").datepicker("setEndDate", e.date);
            });

            $("#Edit_StartDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Edit_EndDate").datepicker("setStartDate", e.date);
                $("#Edit_ClassStartDate").datepicker("setStartDate", e.date);
            });
            $("#Edit_EndDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Edit_StartDate").datepicker("setEndDate", e.date);
                $("#Edit_ClassEndDate").datepicker("setEndDate", e.date);
            });
            $("#Edit_ClassStartDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Edit_ClassEndDate").datepicker("setStartDate", e.date);
            });
            $("#Edit_ClassEndDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Edit_ClassStartDate").datepicker("setEndDate", e.date);
            });
            $("#Edit_PostulantStartDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Edit_PostulantEndDate").datepicker("setStartDate", e.date);
            });
            $("#Edit_PostulantEndDate").on("changeDate", function (e) {
                $(this).valid();
                $("#Edit_PostulantStartDate").datepicker("setEndDate", e.date);
            });
        }
    };

    return {
        init: function () {
            events.init();
            validate.init();
            datatable.init();
        }
    }
}();

$(function () {
    PreuniversitaryTerm.init();
});