var Form = function () {
    const formCreateId = "#add-campus";

    var form = {
        submit: function (formElements) {
            var formData = new FormData($(formElements)[0]);
            $(`${formCreateId} input, ${formCreateId} select, ${formCreateId} textarea, ${formCreateId} button`).attr("disabled", true);
            $.ajax({
                url: $(formElements).attr("action"),
                type: "POST",
                data: formData,
                contentType: false,
                processData: false
            }).done(function (e) {
                swal({
                    type: "success",
                    title: "Completado",
                    text: e,
                    confirmButtonText: "Excelente"
                }).then(function (isConfirm) {
                    if (isConfirm) {
                        location.href = `${location.origin}/admin/campus`;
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

    var datetimepicker = {
        init: function () {
            $(".datepicker-input").datepicker({
                minDate: 0,
                clearBtn: true,
                "setDate": new Date(),
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            }).one("show", function () {
                if ($(".datepicker-input").val() === "") {
                    $(this).datepicker("update").trigger("change");
                }
            });
            $("#StartAuthorization").on("changeDate", function (e) {
                $(this).valid();
                $("#EndAuthorization").datepicker("setStartDate", e.date);
            });
        }
    };

    var select = {
        init: function () {
            $("#DepartmentId").select2();
            $("#ProvinceId").select2();
            $("#DistrictId").select2();
            $("#ServiceType").select();
            $("#AuthorizationType").select();

            $.ajax({
                url: `/campus/tipos-servicio/get`.proto().parseURL()
            }).done(function (data) {
                $("#ServiceType").select2({
                    placeholder: "Seleccione tipo de servicio",
                    data: data.items,
                    minimumResultsForSearch: 1,
                    dropdownParent: $(formCreateId)
                });
                $("#ServiceType").val(null).trigger("change");
                
                $('#ServiceType').change(function () {

                    $(this).valid();

                    if ($("#ServiceType").val() == 255) {
                        $(".service-type").show();
                        $("#OtherServiceType").val('');
                        $("#OtherServiceType").attr("required", true);
                    }
                    else {
                        $(".service-type").hide();
                        $("#OtherServiceType").val('');
                        $("#OtherServiceType").attr("required", false)
                    }
                });
            });

            $.ajax({
                url: `/campus/tipos-autorizacion/get`.proto().parseURL()
            }).done(function (data) {
                $("#AuthorizationType").select2({
                    placeholder: "Seleccione tipo de autorización",
                    data: data.items,
                    minimumResultsForSearch: 1,
                    dropdownParent: $(formCreateId)
                });
                $("#AuthorizationType").val(null).trigger("change");

                $('#AuthorizationType').change(function () {
                    $(this).valid();
                });
            });

            $.ajax({
                url: `/departamentos/get`.proto().parseURL()
            }).done(function (data) {
                $("#DepartmentId").select2({
                    placeholder: "Seleccione departamento",
                    data: data.items,
                    minimumResultsForSearch: 1,
                    dropdownParent: $(formCreateId)
                });
                $("#DepartmentId").val(null).trigger("change");
            });

            $('#DepartmentId').change(function () {
                $('#ProvinceId').empty().select2();
                $.ajax({
                    url: `/departamentos/${$('#DepartmentId').val()}/provincias/get`.proto().parseURL()
                }).done(function (data) {
                    $("#ProvinceId").select2({
                        placeholder: "Seleccione provincia",
                        data: data.items,
                        minimumResultsForSearch: 1,
                        dropdownParent: $(formCreateId)
                    });
                    $("#ProvinceId").val(null).trigger("change");
                });
            });

            $('#ProvinceId').change(function () {
                $('#DistrictId').empty().select2();
                $.ajax({
                    url: `/departamentos/${$('#DepartmentId').val()}/provincias/${$('#ProvinceId').val()}/distritos/get`.proto().parseURL()
                }).done(function (data) {
                    $("#DistrictId").select2({
                        placeholder: "Seleccione distrito",
                        data: data.items,
                        minimumResultsForSearch: 1,
                        dropdownParent: $(formCreateId)
                    });
                    $("#DistrictId").val(null).trigger("change");
                });
            });

            $("#btn-back").click(function () {
                location.href = `/admin/campus`;
            });
        }
    };

    var validateRules = {
        Phone: {
            required: true,
            pattern: /^[0-9]*$/,
            minlength: 7,
            maxlength: 9
        },
        RENIEC: {
            required: false,
            pattern: /^[0-9]*$/,
            minlength: 6,
            maxlength: 6
        },
        INEI: {
            required: false,
            pattern: /^[0-9]*$/,
            minlength: 6,
            maxlength: 6
        },
        Telephone: {
            required: false,
            pattern: /^[0-9]*$/
        },
        Capacity: {
            required: false,
            pattern: /^[0-9]*$/
        },
        BuiltArea: {
            required: false,
            pattern: /^[0-9]*$/
        },
        GroundArea: {
            required: false,
            pattern: /^[0-9]*$/
        }
    };

    var validateMessages = {
        Phone: {
            minlength: "El campo debe contar como mínimo 7 carácteres",
            maxlength: "El campo debe contar como máximo 9 carácteres",
            pattern: "Escriba solo dígitos"
        },
        RENIEC: {
            minlength: "El campo debe contar con 6 dígitos",
            maxlength: "El campo debe contar con 6 dígitos",
            pattern: "Escriba solo dígitos"
        },
        INEI: {
            minlength: "El campo debe contar con 6 dígitos",
            maxlength: "El campo debe contar con 6 dígitos",
            pattern: "Escriba solo dígitos"
        },
        Telephone: {
            pattern: "Escriba solo dígitos"
        },
        Capacity: {
            pattern: "Escriba solo dígitos"
        },
        BuiltArea: {
            pattern: "Escriba solo dígitos"
        },
        GroundArea: {
            pattern: "Escriba solo dígitos"
        }
    };

    var validate = {
        init: function () {
            formCreateValidate = $(formCreateId).validate({
                rules: validateRules,
                messages: validateMessages,
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };
    return {
        init: function () {
            datetimepicker.init();
            validate.init();
            select.init();
        }
    };
}();

$(function () {
    Form.init();
});