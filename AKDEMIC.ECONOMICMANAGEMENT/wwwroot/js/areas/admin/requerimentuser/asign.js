var Asign = function () {

    var procurementOfficeValidate = function () {
        $("#edit-procurements-office-form").validate({
            rules: {
                'Cost': {
                    number: true
                }
            },
            submitHandler: function (form) {
                $(form).find('button[type=submit]').addLoader();
                var formData = new FormData($(form).get(0));
                $.ajax({
                    type: "POST",
                    url: `/listado-de-requerimientos-de-usuario/asignar-requerimiento`.proto().parseURL(),
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function () {
                        window.location.href = `/listado-de-requerimientos-de-usuario`.proto().parseURL();
                    },
                    error: function (e) {
                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#alert-text").html(e.responseText);
                        else $("#alert-text").html(_app.constants.toastr.message.error.task);
                        $("#m-form_alert").removeClass("m--hide").show();
                    },
                    complete: function () {
                        $(form).find('button[type=submit]').removeLoader();
                    }
                });
            }


        });
    };

    var form = {
        code: {
            submit: function (formElement) {

                $(formElement).find("#btnSaveCode").addLoader();
                $(formElement).find("input").prop("disabled", true);

                $.ajax({
                    url: `/listado-de-requerimientos-de-usuario/obtener-orden/${$("#codeId option:selected").text()}/get`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find("#btnSaveCode").removeLoader();
                        $(formElement).find("input").prop("disabled", false);
                    })
                    .done(function (result) {
                        $("#cNumber").html("");
                        $("#cNumber").val($("#codeId option:selected").text());

                        $("#poTitle").val(result.title);
                        $("#poDescription").val(result.description);
                        $("#poStartDate").val(moment(result.startDate).format('YYYY/MM/DD'));
                        $("#poStartDate-input").val(moment(result.startDate).format('YYYY/MM/DD'));
                        $("#poEndDate").val(moment(result.endDate).format('YYYY/MM/DD'));
                        $("#poEndDate-input").val(moment(result.endDate).format('YYYY/MM/DD'));
                        $("#poCost").val(result.cost);
                        $("#upIsDelivered").val(result.status).trigger("change");
                        $("#upIsDelivered-input").val(result.status);
                        $("#upFundingSource").val(result.fundingSource).trigger("change");
                        $("#upFundingSource-input").val(result.fundingSource);

                        $("#edit-procurements-office-form").find("input").prop("readonly", true);
                        $("#edit-procurements-office-form").find("select").prop("disabled", true);
                        $("#edit-procurements-office-form").find("textarea").prop("readonly", true);
                        $(".vdisabled").prop("disabled", true);

                        $("#type-re").attr("value", "True");
                        $("#code_modal").modal("hide");


                        $("#add_reference_msg").addClass("m--hide").hide();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });

            },
            reset: function () {
                $("#cNumber").val("");

                $("#poTitle").val("");
                $("#poDescription").val("");
                $("#poStartDate").val("");
                $("#poEndDate").val("");
                $("#poCost").val("");
                $("#upIsDelivered").val("").trigger("change");
                $("#upFundingSource").val("").trigger("change");

                $("#type-re").attr("value", "False");

                $("#edit-procurements-office-form").find("input").prop("readonly", false);
                $("#edit-procurements-office-form").find("select").prop("disabled", false);
                $("#edit-procurements-office-form").find("textarea").prop("readonly", false);
                $("#upType").prop("disabled", true);
                $(".vdisabled").prop("disabled", false);
            }
        }
    }
    var custom = function () {
        $(document).on('change', '.custom-file-input', function (event) {
            $(this).valid();
            $(this).next('.custom-file-label').html(event.target.files[0].name);
        });
        $("#poStartDate").datepicker()
            .on("changeDate", function (e) {
                $(this).valid();
                $("#poEndDate").datepicker("setStartDate", e.date);
            });
        $("#poEndDate").datepicker()
            .on("changeDate", function (e) {
                $(this).valid();
                $("#poStartDate").datepicker("setEndDate", e.date);
            });
    };

    var select = {
        init: function () {
            this.typeOrden.init();
            this.isDelivered.init();
            this.upFundingSource.init();
            this.codeId.init();
            this.status.init();
        },
        typeOrden: {
            init: function () {
                $("#upType").select2({});
            }
        },
        isDelivered: {
            init: function () {
                $("#upIsDelivered").select2({});
            }
        },
        upFundingSource: {
            init: function () {
                $("#upFundingSource").select2({});
            }
        },
        codeId: {
            init: function () {
                $.ajax({
                    url: "/code-orden-requirement/get".proto().parseURL()
                }).done(function (data) {
                    $("#codeId").select2({
                        data: data.items,
                        placeholder: "Seleccione Código de Orden",
                        allowClear: true,
                        dropdownParent: $("#codeId").closest(".modal-body"),
                    });

                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        },
        status: {
            init: function () {
                $.ajax({
                    url: "/ordenes/estado/get".proto().parseURL()
                }).done(function (result) {
                    $("#upIsDelivered")
                        .select2({
                            data: result.items,
                            dropdownParent: $("#upIsDelivered").closest(".modal-body")
                        });
                });
            }
        }
    };

    var validate = {
        init: function () {
            createForm = $("#form-code").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.code.submit(formElement);
                }
            });
        }
    };

    var events = {
        init: function () {
            $("#clear_search").on("click",
                function () {
                    form.code.reset();
                });
        }
    };
    return {
        init: function () {
            custom();
            procurementOfficeValidate();
            select.init();
            events.init();
            validate.init();
        }
    };
}();

$(function () {
    Asign.init();
});