var Form = function () {
    var formValidate = null;
    var datePicker = function () {
        $("#Birthday").datepicker();
    };

    var select = {
        department: function () {
            $.ajax({
                type: 'GET',
                url: `/admin/proveedores/obtener-departamentos`.proto().parseURL(),
                success: function (data) {
                    $("#DepartmentId").select2({
                        data: data
                    });
                    if (departmentIdCurrent !== null && departmentIdCurrent !== undefined) {
                        $("#DepartmentId").val(departmentIdCurrent).trigger('change');
                    } else {
                        $("#DepartmentId").trigger('change');
                    }

                }
            });
            //.trigger('change');
        },
        province: function () {
            $("#DepartmentId").on('change', function () {
                var departmentId = $(this).val();
                $.ajax({
                    type: 'GET',
                    url: `/admin/proveedores/obtener-provincias/${departmentId}`.proto().parseURL(),
                    success: function (data) {
                        $("#ProvinceId").empty();
                        $("#ProvinceId").select2({
                            data: data
                        }).trigger('change');
                    }
                });
            });
        },
        district: function () {
            $("#ProvinceId").on('change', function () {
                var provinceId = $(this).val();
                $.ajax({
                    type: 'GET',
                    url: `/admin/proveedores/obtener-distritos/${provinceId}`.proto().parseURL(),
                    success: function (data) {
                        $("#DistrictId").empty();
                        $("#DistrictId").select2({
                            data: data
                        });
                    }
                });
            });
        },
        career: function () {
            $.ajax({
                type: 'GET',
                url: `/admin/proveedores/obtener-carreras`.proto().parseURL(),
                success: function (data) {
                    $("#CareerId").select2({
                        data: data
                    });

                }
            });
        }
    };

    var events = {
        init: function () {
            $("#PhoneNumber").keypress(function (event) {
                if (event.which === 46 || (event.which < 48 || event.which > 57)) {
                    event.preventDefault();
                }
            }).on('paste', function (event) {
                event.preventDefault();
            });
        }
    };
    var form = {
        submit: function (form) {
            var formData = new FormData($(form).get(0));
            $("#edit-form input").attr("disabled", true);
            $("#edit-form select").attr("disabled", true);
            $("#btnSave").addLoader();
            $.ajax({
                data: formData,
                type: "POST",
                contentType: false,
                processData: false,
                url: $(form).attr("action")
            })
                .always(function () {
                    $("#edit-form input").attr("disabled", false);
                    $("#edit-form select").attr("disabled", false);
                    $("#btnSave").removeLoader();
                })
                .done(function (result) {
                    location.href = "/admin/proveedores".proto().parseURL();
                })
                .fail(function (e) {
                    toastr.error(e.responseText, _app.constants.toastr.title.error);
                    if (e.responseText !== null) $("#alert-text").html(e.responseText);
                    else $("#alert-text").html(_app.constants.toastr.message.error.task);
                    $("#m-form_alert").removeClass("m--hide").show();
                });
        }
    };

    var validate = {
        init: function () {
            formValidate = $("#edit-form").validate({
                rules: {                    
                    //ConfirmedPassword: {
                    //    equalTo: "#Password"
                    //}
                },
                messages: {
                    Name: {
                        pattern: "Por favor el nombre solo debe contener letras."
                    },
                    PhoneNumber: {
                    pattern: "El campo no tiene el formato correcto (Ejemplo: 989419189 o 3255564 )"
                    },
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };

    return {
        init: function () {
            datePicker();
            select.department();
            select.province();
            select.district();
            
           
            select.career();
            validate.init();
            events.init();
        }
    }
}();

$(function () {
    Form.init();
})