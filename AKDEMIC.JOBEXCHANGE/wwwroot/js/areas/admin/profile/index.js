var Profile = function () {

    var modalProfileId = "#profile_modal";
    var formProfileId = "#profile-form";
    var formProfileValidate;

    var modalPersonalDataId = "#personal_data_modal";
    var formPersonalDataId = "#personal-data-form";
    var formPersonalDataValidate;

    var loadData = {
        init: function () {
            $(".datepicker-input").datepicker({
                minDate: 0,
                clearBtn: false,
                "setDate": new Date(),
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).one("show", function () {
                if ($(".datepicker-input").val() === "") {
                    $(this).datepicker("update").trigger("change");
                }
            });
            $.ajax({
                url: ("/admin/perfil/data/get").proto().parseURL(),
                type: "GET",
                success: function (result) {
                    $("#id").val(result.id);
                    $("#sex").text(result.sex);
                    $("#number").text(result.number);
                    $("#birthday").text(result.birthday);
                    $("#civilStatus").text(result.civilStatus);
                    $("#email").text(result.email);
                    $("#name").text(result.name.toUpperCase());
                    $("#picture").attr("src", result.picture);
                },
                error: function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }
            });
        }
    };

    var events = {
        init: function () {
            $(modalPersonalDataId).on("shown.bs.modal", function () {
                mApp.blockPage();
                $(`${modalPersonalDataId} input, ${modalPersonalDataId} select, ${modalPersonalDataId} textarea`).attr("disabled", true);
                $.ajax({
                    url: ("/admin/perfil/data/get/values").proto().parseURL(),
                    type: "GET",
                    success: function (result) {
                        var formElements = $(formPersonalDataId).get(0).elements;
                        formElements["Edit_PhoneNumber"].value = result.phoneNumber;
                        formElements["Edit_BirthDate"].value = result.birthDate;
                        formElements["Edit_Email"].value = result.email;
                        formElements["Edit_Id"].value = result.id;
                        $('#Edit_Sex').val(result.sex).trigger('change');
                        $("#Edit_Sex>option").prop('disabled', false);
                        $("#Edit_Sex").select2({
                            minimumResultsForSearch: -1
                        });
                        $('#Edit_CivilStatus').val(result.civilStatus).trigger('change');
                        $("#Edit_CivilStatus>option").prop('disabled', false);
                        $("#Edit_CivilStatus").select2({
                            minimumResultsForSearch: -1
                        });
                        mApp.unblockPage();
                        $(`${modalPersonalDataId} input, ${modalPersonalDataId} select, ${modalPersonalDataId} textarea`).attr("disabled", false);
                    },
                    error: function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }
                });
            });

            $(modalPersonalDataId).on("hidden.bs.modal", function () {
                var formElements = $(formPersonalDataId).get(0).elements;
                formElements["Edit_PhoneNumber"].value = '';
                formElements["Edit_BirthDate"].value = '';
                formElements["Edit_Email"].value = '';
                $("#Edit_Sex").val(null).trigger("change.select2");
                $("#Edit_CivilStatus").val(null).trigger("change.select2");
            });
            
            $(modalProfileId).on("shown.bs.modal", function () {
                var formElements = $(formProfileId).get(0).elements;
                formElements["Edit_Id"].value = $("#id").val();
            });

            $(modalProfileId).on("hidden.bs.modal", function () {
                var formElements = $(formProfileId).get(0).elements;
                formElements["Edit_Picture"].value = '';
            });
        }
    };

    var validateRules = {
        Edit_PhoneNumber: {
            required: true,
            maxlength: 9
        },
        Edit_Email: {
            required: true,
            maxlength: 100
        },
        Edit_Picture: {
            required: true
        }
    };

    var validate = {
        init: function () {
            formProfileValidate = $(formProfileId).validate({
                rules: validateRules,
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.profile(formElement);
                }
            });
            formPersonalDataValidate = $(formPersonalDataId).validate({
                rules: validateRules,
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit.personalData(formElement);
                }
            });
        }
    };

    var form = {
        submit: {
            profile: function (formElements) {
                var data = $(formElements).serialize();
                var formData = new FormData($(formElements)[0]);
                $(`${modalProfileId} input, ${modalProfileId} select, ${modalProfileId} textarea`).attr("disabled", true);
                $("#btnSaveProfile").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).always(function () {
                    $(`${modalProfileId} input, ${modalProfileId} select, ${modalProfileId} textarea`).attr("disabled", false);
                    $("#btnSaveProfile").removeLoader();
                }).done(function (result) {
                    $(modalProfileId).modal("toggle");
                    $("#picture").attr("src", result.picture);
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText != null) $("#edit_form_msg_txt").html(e.responseText);
                    else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#edit_form_msg").removeClass("m--hide").show();
                });
            },
            personalData: function (formElements) {
                var data = $(formElements).serialize();
                var formData = new FormData($(formElements)[0]);
                $(`${modalPersonalDataId} input, ${modalPersonalDataId} select, ${modalPersonalDataId} textarea`).attr("disabled", true);
                $("#btnSavePersonalData").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).always(function () {
                    $(`${modalPersonalDataId} input, ${modalPersonalDataId} select, ${modalPersonalDataId} textarea`).attr("disabled", false);
                    $("#btnSavePersonalData").removeLoader();
                }).done(function (result) {
                    $(modalPersonalDataId).modal("toggle");
                    $("#sex").text(result.sex);
                    $("#number").text(result.number);
                    $("#birthday").text(result.birthday);
                    $("#civilStatus").text(result.civilStatus);
                    $("#email").text(result.email);
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                }).fail(function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (e.responseText != null) $("#edit_form_msg_txt").html(e.responseText);
                    else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#edit_form_msg").removeClass("m--hide").show();
                });
            }
        }
    };

    return {
        init: function () {
            loadData.init();
            events.init();
            validate.init();
        }
    };
}();

$(function () {
    Profile.init();
});