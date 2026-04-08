const Datatable = function () {
    const id = "#performance-evaluation-datatable";
    const date = $("#date").val();
    let datatable;

    const options = {
        ajax: {
            data: function (data, settings) {
                data["searchValue"] = $("#search").val();
            },
            url: `/admin/evaluacion-desempenio/get`.proto().parseURL(),
            type: "GET"
        },
        columns: [
            {
                data: "term",
                title: "Periodo Académico"
            },
            {
                data: "code",
                title: "Código"
            },
            {
                data: "name",
                title: "Nombre"
            },
            {
                data: "target",
                title: "Dirigido"
            },
            {
                data: "startDate",
                title: "Fecha inicio"
            },
            {
                data: "endDate",
                title: "Fecha fin"
            },
            {
                data: "status",
                title: "Estado",
                className: "text-center",
                orderable: false,
                render: function (data, type, row) {
                    if (row.status === 0)
                        return "No disponible";
                    else if (row.status === 1)
                        return "En proceso";
                    else
                        return "Calificado";
                }
            },
            {
                data: "options",
                title: "Opciones",
                className: "text-center",
                orderable: false,
                render: function (data, type, row) {
                    var template = "";

                    if (row.canExtend && hasPermissions) {
                        template += "<button data-id='" + row.id + "' title='Extender' class='btn btn-dark btn-sm m-btn--icon btn-extend'data-toggle='modal' data-target='#extend_end_date_modal'><i class='la la-edit'></i></button> ";
                    }

                    if (row.status === 2) {
                    }
                    if (row.status !== 0) {
                        //template += "<button class='btn btn-info btn-sm m-btn m-btn--icon' disabled><span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                        //template += "<button class='btn btn-danger btn-sm m-btn--icon' disabled><i class='la la-trash'></i></button> ";
                        template += `<a href='/admin/evaluacion-desempenio/plantilla/${row.id}' title='Detalles' class='btn btn-primary btn-sm m-btn--icon'><i class='la la-eye'></i></a>`;
                        template += `<a href='/admin/evaluacion-desempenio/${row.id}/reportes' title='Reportes' class='ml-1 btn btn-primary btn-sm m-btn--icon'><i class='la la-bar-chart'></i></a>`;

                        //template += `<a href='/admin/evaluacion-desempenio/${row.id}/reporte-detallado' title='Estadístico' class='ml-1 btn btn-primary btn-sm m-btn--icon'><i class='la la-bar-chart'></i></a>`;
                        return template;
                    }
                    if (hasPermissions) {
                        template += "<button data-id='" + row.id + "' class='btn btn-info btn-sm m-btn m-btn--icon btn-edit' data-toggle='modal' data-target='#edit_modal'><span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                        template += "<button data-id='" + row.id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button> ";
                    }
                    //template += "<button data-id='" + row.id + "' class='btn btn-dark btn-sm m-btn--icon btn-rubrics'>Rúbrica</button>";
                    return template;
                }
            }
        ]
    };

    var events = {
        init: function () {
            $(id).on("click", ".btn-delete", function () {
                var dataId = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "La encuesta será eliminada",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise(() => {
                            $.ajax({
                                url: "/admin/evaluacion-desempenio/eliminar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: dataId
                                },
                                success: function (e) {
                                    datatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: e,
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (e) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                    });
                                }
                            });
                        });
                    }
                });
            });
            $(id).on("click", ".btn-edit", function () {
                var dataId = $(this).data("id");
                Form.Edit.show(dataId);
            });

            $(id).on("click", ".btn-extend", function () {
                var dataId = $(this).data("id");
                Form.Extend.show(dataId);
            });
            //$(id).on("click", ".btn-users", function () {
            //    var dataId = $(this).data("id");
            //    window.location.href = `/admin/evaluacion-desempenio/usuarios-evaluados/${dataId}`;
            //});
            $(id).on("click", ".btn-rubrics", function () {
                var dataId = $(this).data("id");
                window.location.href = `/admin/evaluacion-desempenio/rubrica/${dataId}`;
            });
        }
    };

    var select = {
        init: function () {
            $.when(
                $.ajax({
                    url: `/periodos/get/no-verano`.proto().parseURL()
                })
            ).then(function (data) {
                $("#Add_TermId").select2({
                    placeholder: "Seleccione un periodo",
                    minimumResultsForSearch: -1,
                    allowClear: true,
                    data: data.items
                }).trigger("change");
                //$('#Add_TermId').val('').trigger('change');
                $("#Edit_TermId").select2({
                    placeholder: "Seleccione un periodo",
                    minimumResultsForSearch: -1,
                    allowClear: true,
                    data: data.items
                });
                $('#Edit_TermId').val('').trigger('change');

                $('#Add_Target').select2({
                    minimumResultsForSearch: -1
                });
                $('#Edit_Target').select2({
                    minimumResultsForSearch: -1
                });


            });
        }
    };

    var datepickers = {
        init: function () {
            $(".datepicker-input").datepicker({
                startDate: '0d',
                minDate: 0,
                clearBtn: false,
                "setDate": new Date(),
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            }).one("show", function () {
                if ($(".datepicker-input").val() === "") {
                    $(this).datepicker("update").trigger("change");
                }
            });

            $("#Add_StartDate").on("change", function () {
                if ($("#Add_StartDate").val() === date) {
                    $("#add_form_msg_txt").html("Si selecciona la fecha actual la evaluación no podrá ser modificada.");
                    $("#add_form_msg").removeClass("m--hide").show();
                }
                if ($("#Add_EndDate").datepicker('getDate') < $("#Add_StartDate").datepicker('getDate'))
                    $("#Add_EndDate").datepicker('setDate', $("#Add_StartDate").datepicker('getDate'));
            });
            $("#Add_EndDate").on("change", function () {
                if ($("#Edit_StartDate").val() === date) {
                    $("#edit_form_msg_txt").html("Si selecciona la fecha actual la evaluación no podrá ser modificada.");
                    $("#edit_form_msg").removeClass("m--hide").show();
                }
                if ($("#Add_EndDate").datepicker('getDate') < $("#Add_StartDate").datepicker('getDate'))
                    $("#Add_EndDate").datepicker('setDate', $("#Add_StartDate").datepicker('getDate'));
            });

            $("#Edit_StartDate").on("change", function () {
                if ($("#Edit_EndDate").datepicker('getDate') < $("#Edit_StartDate").datepicker('getDate'))
                    $("#Edit_EndDate").datepicker('setDate', $("#Edit_StartDate").datepicker('getDate'));
            });
            $("#Edit_EndDate").on("change", function () {
                if ($("#Edit_EndDate").datepicker('getDate') < $("#Edit_StartDate").datepicker('getDate'))
                    $("#Edit_EndDate").datepicker('setDate', $("#Edit_StartDate").datepicker('getDate'));
            });
        }
    };

    var loadDatatable = function () {
        $("#search").doneTyping(function () {
            datatable.ajax.reload();
        });
        datatable = $(id).DataTable(options);
        events.init();
        select.init();
        datepickers.init();
    };

    return {
        init: function () {
            loadDatatable();
        },
        reload: function () {
            datatable.ajax.reload();
        }
    };
}();

var Form = function () {
    var modalCreateId = "#add_modal";
    var formCreateId = "#add-form";
    var formCreateValidate;

    var modalEditId = "#edit_modal";
    var formEditId = "#edit-form";
    var formEditValidate;

    var modalExtendId = "#extend_end_date_modal";
    var formExtendId = "#extend_end_date_form";
    var formExtenValidate;

    var events = {
        init: function () {
            $(modalCreateId).on("hidden.bs.modal", function () {
                form.reset.create();
                $('#Add_TermId').val('').trigger('change');
            });
        }
    };

    var form = {
        submit: {
            create: function (formElements) {
                var formData = new FormData($(formElements)[0]);
                $(`${modalCreateId} input, ${modalCreateId} select, ${modalCreateId} textarea`).attr("disabled", true);
                $("#btnCreate").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).always(function () {
                    $(`${modalCreateId} input, ${modalCreateId} select, ${modalCreateId} textarea`).attr("disabled", false);
                    $("#btnCreate").removeLoader();
                }).done(function () {
                    $(modalCreateId).modal('hide');
                    swal({
                        type: "success",
                        title: "Completado",
                        text: "La encuesta se creó correctamente",
                        confirmButtonText: "Excelente"
                    });
                    Datatable.reload();
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText !== null) $("#add_form_msg_txt").html(e.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                });
            },
            edit: function (formElements) {
                var formData = new FormData($(formElements)[0]);
                $(`${modalEditId} input, ${modalEditId} select, ${modalEditId} textarea`).attr("disabled", true);
                $("#btnEdit").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).always(function () {
                    $(`${modalEditId} input, ${modalEditId} select, ${modalEditId} textarea`).attr("disabled", false);
                    $("#btnEdit").removeLoader();
                }).done(function () {
                    $(modalEditId).modal('hide');
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    Datatable.reload();
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText !== null) $("#edit_form_msg_txt").html(e.responseText);
                    else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#edit_form_msg").removeClass("m--hide").show();
                });
            },
            extend: function (formElements) {
                var formData = new FormData(formElements);
                $(`${modalExtendId} input, ${modalExtendId} select, ${modalExtendId} textarea`).attr("disabled", true);
                $("#btnExtend").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).always(function () {
                    $(`${modalExtendId} input, ${modalExtendId} select, ${modalExtendId} textarea`).attr("disabled", false);
                    $("#btnExtend").removeLoader();
                }).done(function () {
                    $(modalExtendId).modal('hide');
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    Datatable.reload();
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText !== null) $("#extend_form_msg").html(e.responseText);
                    else $("#extend_form_msg").html(_app.constants.ajax.message.error);
                    $("#extend_form_msg").removeClass("m--hide").show();
                });
            }
        },
        reset: {
            create: function () {
                $("#add_form_msg").addClass("m--hide").hide();
                $('#Add_CareerId').val('').trigger('change');
                $('#Add_TermId').val(null).trigger('change');
                $('#Add_Target').val(1).trigger('change');
                formCreateValidate.resetForm();
            },
            edit: function () {
                $("#edit_form_msg").addClass("m--hide").hide();
                formEditValidate.reset();
            }
        },
        show: {
            edit: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/evaluacion-desempenio/${id}/get`.proto().parseURL()
                }).done(function (result) {
                    console.log(result);
                    var formElements = $("#edit-form").get(0).elements;
                    formElements["Edit_Id"].value = result.id;
                    //formElements["Edit_Code"].value = result.code;
                    formElements["Edit_Name"].value = result.name;
                    formElements["Edit_StartDate"].value = result.startDate;
                    formElements["Edit_EndDate"].value = result.endDate;
                    $('#Edit_TermId').val(result.termId).trigger('change');
                    $('#Edit_Target').val(result.target).trigger('change');
                    $('#Edit_Target').attr("disabled", true);
                    $("#Edit_TermId>option").prop('disabled', false);
                    $("#Edit_TermId").select2({
                        placeholder: "Seleccione un periodo académico",
                        minimumResultsForSearch: -1,
                        allowClear: true
                    });
                    mApp.unblockPage();
                    $(modalEditId).on("hidden.bs.modal", function () {
                        form.reset.edit();
                    });
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            extend: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/evaluacion-desempenio/${id}/get`.proto().parseURL()
                }).done(function (result) {

                    $(modalExtendId).find("[name='Id']").val(result.id);
                    $(modalExtendId).find("[name='EndDate']").val(result.endDate);
                    mApp.unblockPage();
                    $(modalExtendId).on("hidden.bs.modal", function () {
                        form.reset.edit();
                    });
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        }
    };

    var validateRules = {
        Add_Name: {
            required: true,
            maxlength: 100
        },
        Edit_Name: {
            required: true,
            maxlength: 100
        }
    };

    var validate = {
        init: function () {
            formCreateValidate = $(formCreateId).validate({
                rules: validateRules,
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.create(formElement);
                }
            });
            formEditValidate = $(formEditId).validate({
                rules: validateRules,
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.edit(formElement);
                }
            });
            formExtenValidate = $(formExtendId).validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.extend(formElement);
                }
            });
        }
    };
    return {
        init: function () {
            events.init();
            validate.init();
        },
        Edit: {
            show: function (id) {
                form.show.edit(id);
            }
        },
        Extend: {
            show: function (id) {
                form.show.extend(id);
            }
        }
    };
}();

$(function () {
    Datatable.init();
    Form.init();
});