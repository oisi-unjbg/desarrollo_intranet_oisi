
var resolution = function () {

var modal = {
        init: function () {
            this.events();
        },
        create: {
            object: $("#add-form-modal").validate({
                submitHandler: function (form, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        modal.create.clear();
                        modal.create.update(parseInt($("#Type").val()));
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                    });
                }
            }),
            show: function (type) {
                $("#btnSave").removeLoader();
                switch (type) {
                    case 4:
                        $("#exampleModalLabel").text("Agregar Tipo de Participación");
                        $("#labelName").text("Nombre de Tipo de Participación: ");
                        break;
                }
                $("#Type").val(type);
                $("#addModal").modal("toggle");
            },
            update: function (type) {
                switch (type) {
                    case 4:
                        $("#InvestigationParticipationTypeId").empty();
                        $("#InvestigationParticipationTypeId").html(`<option value="0" selected disabled>Selecciona un Tipo de Participación</option>`);
                        select2.participationType.load();
                        break;
                }
            },
            clear: function () {
                modal.create.object.resetForm();
            }
        },
        events: function () {
            $("#btnInvestigationParticipationTypeAdd").on("click", function () {
                modal.create.show(4)
            });
        }
    };

    var select2 = {
        init: function () {
            this.participationType.init();
            this.documentType.init();
        },
        participationType: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/tipos-de-participacion/get`.proto().parseURL()
                }).done(function (result) {
                    $("#InvestigationParticipationTypeId").select2({
                        data: result
                    });

                    $("#InvestigationParticipationTypeId").val($("#InvestigationParticipationTypeDefault").val()).trigger("change");
                })
            }
        },
        documentType: {
            init: function () {
                $("#DocumentType").select2({
                    allowClear: true,
                    placeholder: _app.sharedLocalizer.general.selectPlaceholder
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            this.dates.init();
        },
        dates: {
            init: function () {
                $("#ExpeditionDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });

                $("#BeginDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#EndDate").datepicker("setStartDate", e.date);
                });

                $("#EndDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#BeginDate").datepicker("setEndDate", e.date);
                });

                $("#PublicationDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });

                $("#EndDate, #BeginDate, #ExpeditionDate, #PublicationDate").datepicker("setEndDate", moment().toDate());
            }
        }
    };

    var form = {
        submit: function (formElement) {
            showPageLoaderForSaving();
            var formData = new FormData($(formElement).get(0));
            $("#edit-form input, select, .btn-submit").attr("disabled", true);

            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
                .done(function (result) {
                    location.href = `/resolucion/usuarios/${result.userId}/investigaciones/tipos/${result.resolutionTypeId}/resoluciones/${result.resolutionId}/detalle`.proto().parseURL();
                })
                .fail(function (e) {
                    $("#edit-form input, select, .btn-submit").attr("disabled", false);
                    hidePageLoader();
                    showToastrFail(e.responseText);
                });
        }
    };

    var validate = {
        init: function () {
            $("#edit-form").validate({              
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };

    return {
        init: function () {
            modal.init();
            select2.init(); 
            datepicker.init();
            validate.init();
        }
    };

}();

$(function () {
    resolution.init();
});
