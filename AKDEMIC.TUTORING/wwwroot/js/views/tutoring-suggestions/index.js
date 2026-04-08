var TutoringSuggestion = function () {

    var createForm = null;

    var form = {
        add: {
            submit: function (formElement) {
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
                        //$("#form_portlet").hide();
                        $("#success_alert").removeClass("m--hide").show();
                        form.add.reset();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#error_alert_text").html(e.responseText);
                        else $("#error_alert_text").html(_app.constants.ajax.message.error);
                        $("#error_alert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                createForm.resetForm();
                //$("#error_alert_text").addClass("m--hide").hide();
                $("#Title").val("");
                $("#Message").val("");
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
        }
    };

    return {
        init: function () {
            validate.init();
        }
    }
}();

$(function () {
    TutoringSuggestion.init();
});