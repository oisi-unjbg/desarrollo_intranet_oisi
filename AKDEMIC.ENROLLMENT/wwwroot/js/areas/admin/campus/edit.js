var Form = function () {
    const formEditId = "#edit-campus";
    const id = $("#Id").val();
    let loading = true;

    var form = {
        submit: function (formElements) {
            var formData = new FormData($(formElements)[0]);
            $(`${formEditId} input, ${formEditId} select, ${formEditId} textarea, ${formEditId} button`).attr("disabled", true);
            $.ajax({
                url: $(formElements).attr("action"),
                type: "POST",
                data: formData,
                contentType: false,
                processData: false
            }).always(function () {
                $(`${formEditId} input, ${formEditId} select, ${formEditId} textarea, ${formEditId} button`).attr("disabled", false);
            }).done(function (e) {
                swal({
                    type: "success",
                    title: "Completado",
                    text: e,
                    confirmButtonText: "Excelente"
                });
            }).fail(function (e) {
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

    var load = {
        init: function () {
            $.ajax({
                url: `/admin/campus/${id}/get`.proto().parseURL()
            }).done(function (result) {

                $("#Id").val(result.id);
                $("#Code").val(result.code);
                $("#Name").val(result.name);
                $("#INEI").val(result.inei);
                $("#RENIEC").val(result.reniec);
                $("#Address").val(result.address);
                $("#Capacity").val(result.capacity);
                $("#Comments").val(result.comments);
                $("#BuiltArea").val(result.builtArea);
                $("#Telephone").val(result.telephone);
                $("#Reference").val(result.reference);
                $("#GroundArea").val(result.groundArea);
                $("#EndAuthorization").val(result.endAuthorization);
                $("#StartAuthorization").val(result.startAuthorization);

                $('#ServiceType').val(result.serviceType).trigger('change');
                $('#AuthorizationType').val(result.authorizationType).trigger('change');

                $("#OtherServiceType").val(result.otherServiceType);

                result.isPrincipal ? $("#IsPrincipal").prop("checked", true) : $("#IsPrincipal").prop("checked", false);
                result.isValid ? $("#IsValid").prop("checked", true) : $("#IsValid").prop("checked", false);

                loading = true;

                $('#DepartmentId').val(result.departmentId).trigger('change');

                $('#ProvinceId').empty().select2();

                $.ajax({
                    url: `/departamentos/${result.departmentId}/provincias/get`.proto().parseURL()
                }).done(function (data) {
                    $("#ProvinceId").select2({
                        placeholder: "Seleccione provincia",
                        data: data.items,
                        minimumResultsForSearch: 1
                    });
                    $("#ProvinceId").val(result.provinceId).trigger("change");

                    $.ajax({
                        url: `/departamentos/${result.departmentId}/provincias/${result.provinceId}/distritos/get`.proto().parseURL()
                    }).done(function (data) {
                        $("#DistrictId").select2({
                            placeholder: "Seleccione provincia",
                            data: data.items,
                            minimumResultsForSearch: 1
                        });
                        $("#DistrictId").val(result.districtId).trigger("change");
                        loading = false;
                    });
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
                    dropdownParent: $(formEditId)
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
                    dropdownParent: $(formEditId)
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
                    dropdownParent: $(formEditId)
                });
                $("#DepartmentId").val(null).trigger("change");

                load.init();
            });

            $('#DepartmentId').change(function () {

                if (loading) return;

                $('#ProvinceId').empty().select2();
                $.ajax({
                    url: `/departamentos/${$('#DepartmentId').val()}/provincias/get`.proto().parseURL()
                }).done(function (data) {
                    $("#ProvinceId").select2({
                        placeholder: "Seleccione provincia",
                        data: data.items,
                        minimumResultsForSearch: 1,
                        dropdownParent: $(formEditId)
                    });
                    $("#ProvinceId").val(null).trigger("change");
                });
            });

            $('#ProvinceId').change(function () {

                if (loading) return;

                $('#DistrictId').empty().select2();
                $.ajax({
                    url: `/departamentos/${$('#DepartmentId').val()}/provincias/${$('#ProvinceId').val()}/distritos/get`.proto().parseURL()
                }).done(function (data) {
                    $("#DistrictId").select2({
                        placeholder: "Seleccione distrito",
                        data: data.items,
                        minimumResultsForSearch: 1,
                        dropdownParent: $(formEditId)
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
            formCreateValidate = $(formEditId).validate({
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