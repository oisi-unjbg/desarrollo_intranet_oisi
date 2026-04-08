var Form = function () {
    const formCreateId = "#register_form";

    var form = {
        submit: function (formElements) {
            var data = $(formElements).serialize();
            var formData = new FormData($(formElements)[0]);
            $(`${formCreateId} input, ${formCreateId} select, ${formCreateId} textarea, ${formCreateId} button`).attr("disabled", true);
            var target = $("#target").val();
            $.ajax({
                url: $(formElements).attr("action"),
                type: "POST",
                data: formData,
                contentType: false,
                processData: false
            }).done(function (e) {
                $(`${formCreateId} input, ${formCreateId} select, ${formCreateId} textarea, ${formCreateId} button`).attr("disabled", false);
                swal({
                    type: "success",
                    title: "Completado",
                    text: e,
                    confirmButtonText: "Excelente"
                }).then(function (isConfirm) {
                    if (isConfirm) {
                        $("#registration_modal").modal("hide");
                        $(formCreateId).resetForm();
                    }
                });
            }).fail(function (e) {
                $(`${formCreateId} input, ${formCreateId} select, ${formCreateId} textarea, ${formCreateId} button`).attr("disabled", false);
                swal({
                    type: "error",
                    title: "Error",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    confirmButtonText: "Entendido",
                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                });
            });
        }
    };

    var modalComplemenets = {
        init: function () {
            $(".btn_trigger_registrationmodal").click(function () {
                let id = $(this).data("id");
                $("#register_form #EventId").val(id);
            });
        }
    };

    var validateRules = {
        Names: {
            required: true,
            maxlength: 100
        },
        SurNames: {
            required: true,
            maxlength: 150
        },
        DocumentOfIdentification: {
            required: true
        }
    };
    var validate = {
        init: function () {
            formCreateValidate = $(formCreateId).validate({
                rules: validateRules,
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };
    return {
        init: function () {
            validate.init();
            modalComplemenets.init();
        }
    };
}();

$(function () {
    Form.init();
});