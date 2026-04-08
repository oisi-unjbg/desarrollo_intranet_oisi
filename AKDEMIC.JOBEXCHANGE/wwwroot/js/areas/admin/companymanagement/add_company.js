var EnterpriseAddManagement = function () {

    var select2 = {
        company_types: {
            init: function () {
                $.ajax({
                    url: `/listar-tipos-empresas`.proto().parseURL()
                }).done(function (data) {
                    $(".select2-company-types").select2({                        
                        placeholder: "Tipos de Empresa",
                        data: data
                    });
                });
            }
        },
        company_sizes: {
            init: function () {
                $.ajax({
                    url: `/listar-tamano-empresas`.proto().parseURL()
                }).done(function (data) {
                    $(".select2-company-sizes").select2({
                        placeholder: "Tamaños de empresa",                        
                        data: data
                    });
                });
            }
        },
        economic_activities: {
            init: function () {
                $.ajax({
                    url: `/actividades-economicas-por-clase/get`.proto().parseURL()
                }).done(function (data) {
                    $(".select2-economic-activities").select2({
                        placeholder: "Actividades económicas",                        
                        data: data
                    });
                });
            }
        },
        sectors: {
            init: function () {
                $.ajax({
                    url: `/listar-sectores`.proto().parseURL()
                }).done(function (data) {
                    $(".select2-sectors").select2({
                        placeholder: "Sectores",
                        minimumInputLength: 0,
                        data: data
                    });
                });
            }
        },
        agreements:  {
            init: function () {
                $.ajax({
                    url: `/admin/gestion-de-empresas/obtener-convenios`.proto().parseURL()
                }).done(function (data) {
                    $(".select2-agreements").select2({
                        placeholder: "Convenios",
                        minimumInputLength: 0,
                        data: data
                    });
                });
            }
        }
    };   

    var datepicker = {
        init: function () {
            this.formationTime.init();
        },
        formationTime: {
            init: function () {
                $("#formationTime").datepicker({
                    endDate: "0d",
                    format: _app.constants.formats.datepicker,
                });
            }
        }
    };

    var validate = {
        init: function () {
            formValidate = $("#companyAddForm").validate({
                rules: {
                    'url': "url",
                    'phone': "number",
                    userName: {
                        required: true,
                        NotAcceptSpace: true
                    },
                    password: {
                        minlength: 6,
                        containCapitalLetter: true,
                        containSmallLetter: true,
                        notContainAlphanumeric: true,
                        containOneDigit: true
                    },
                    confirmedPassword: {
                        minlength: 6,
                        containCapitalLetter: true,
                        containSmallLetter: true,
                        notContainAlphanumeric: true,
                        containOneDigit: true
                    },
                    organizationName: {
                        required: true,
                        NotAcceptSpace: true
                    }
                },
                messages: {                    
                    description: {
                        maxlength: "La cantidad máxima de caracteres es de 500"
                    },
                    RUC: {
                        pattern: "Por favor, el RUC sólo debe contener números.",
                        maxlength: "Por favor, el RUC sólo debe 11 contener dígitos.",
                        minlength: "Por favor, el RUC sólo debe 11 contener dígitos."
                    },
                    password: {
                        pattern: "La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.",
                        minlength: "La contraseña debe contener como mínimo debe 6 dígitos."
                    },
                    confirmedPassword: {
                        pattern: "La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.",
                        minlength: "La contraseña debe contener como mínimo debe 6 dígitos."
                    },
                    phone: {
                        pattern: "Por favor, el teléfono sólo debe contener números.",
                        maxlength: "Por favor, el teléfono sólo debe 9 contener dígitos.",
                        minlength: "Por favor, el teléfono sólo debe 7 contener dígitos."
                    }

                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    $("#btnSave").addLoader();
                    $.ajax({
                        data: $(formElement).serialize(),
                        type: "POST",
                        url: `/admin/gestion-de-empresas/agregar-empresa`.proto().parseURL(),
                        success: function () {
                            location.href = `/admin/gestion-de-empresas`.proto().parseURL();
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            $("#btnSave").removeLoader();
                        }

                    });
                 
                }
            });
        }
    };
   

    return {
        init: function () {         
            datepicker.init();
            select2.company_types.init();
            select2.company_sizes.init();
            select2.economic_activities.init();
            select2.sectors.init();
            select2.agreements.init();
            validate.init();
        }
    };
}();

$(function () {
    EnterpriseAddManagement.init();
    //$("#formationTime").val("01/01/1990").datepicker("update").trigger("change");
});