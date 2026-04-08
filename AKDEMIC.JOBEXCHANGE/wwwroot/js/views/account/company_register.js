var CompanyRegister = function () {

    var jqueryFunction = function () {
        $.extend($.validator.messages, {
            accept: "Por favor, ingrese un archivo con un formato válido.",
            cifES: "Por favor, escriba un CIF válido.",
            creditcard: "Por favor, escriba un número de tarjeta válido.",
            date: "Por favor, escriba una fecha válida.",
            dateISO: "Por favor, escriba una fecha (ISO) válida.",
            digits: "Por favor, escriba sólo dígitos.",
            email: "Por favor, escriba un correo electrónico válido.",
            equalTo: "Por favor, escriba el mismo valor de nuevo.",
            extension: "Por favor, escriba un valor con una extensión permitida.",
            max: $.validator.format("Por favor, escriba un valor menor o igual a {0}."),
            maxlength: $.validator.format("Por favor, no escriba más de {0} caracteres."),
            min: $.validator.format("Por favor, escriba un valor mayor o igual a {0}."),
            minlength: $.validator.format("Por favor, no escriba menos de {0} caracteres."),
            nieES: "Por favor, escriba un NIE válido.",
            nifES: "Por favor, escriba un NIF válido.",
            number: "Por favor, escriba un número válido.",
            pattern: "Por favor, escriba un formato válido.",
            range: $.validator.format("Por favor, escriba un valor entre {0} y {1}."),
            rangelength: $.validator.format("Por favor, escriba un valor entre {0} y {1} caracteres."),
            remote: "Por favor, llene este campo.",
            required: "Este campo es obligatorio.",
            url: "Por favor, escriba una URL válida.",
            step: "Por favor, ingrese un número entero."
        });
    };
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
                        data: data
                    });
                });

            }
        }
    };

    var events = {
        onSearchRuc: function () {
            $("#btn_search_ruc").on("click", function () {
                var $btn = $(this);


                var ruc = $("[name='ruc']").val();

                if (ruc == null || ruc == "" || ruc.length != 11) {
                    toastr.info("Debe ingresar un RUC válido.", "Información");
                    return;
                }
                $btn.addLoader();

                $.ajax({
                    url: `/api/obtener-empresa?ruc=${ruc}`,
                    type : "GET"
                })
                    .done(function (e) {
                        $("[name='organizationName']").val(e.ddp_nombre);
                        $("[name='description']").val(e.desc_ciiu);
                    })
                    .fail(function (e) {
                        toastr.info("No se pudo obtener los datos de la empresa", "Información");
                    })
                    .always(function (e) {
                        $btn.removeLoader();
                    })
            })
        },
        init: function () {
            this.onSearchRuc();
        }
    }

    return {
        init: function () {         
            jqueryFunction();
            select2.company_types.init();
            select2.company_sizes.init();
            select2.economic_activities.init();
            select2.sectors.init();
            events.init();
        }
    };
}();

$(function () {
    CompanyRegister.init();
});