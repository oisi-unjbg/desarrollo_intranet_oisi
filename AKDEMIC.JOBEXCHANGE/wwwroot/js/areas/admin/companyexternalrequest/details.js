var ExternalRequests = function () {

    var select2 = {
        company_types: {
            init: function () {
                $.ajax({
                    url: `/listar-tipos-empresas`.proto().parseURL()
                }).done(function (data) {
                    $(".select2-company-types").select2({
                        minimumInputLength: 0,
                        placeholder: "Tipos de Empresa",
                        data: data
                    });
                    $(".select2-company-types").val(companyType).trigger('change');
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
                        minimumInputLength: 0,
                        data: data
                    });
                    $(".select2-company-sizes").val(companySize).trigger('change');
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
                $(".select2-company-sizes").val(economicActivity).trigger('change');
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
                    $(".select2-sectors").val(sectorId).trigger('change');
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
                $("#FormationTime").datepicker({
                    format: _app.constants.formats.datepicker
                });
            }
        }
    };

    return {
        init: function () {
            datepicker.init();
            select2.company_types.init();
            select2.company_sizes.init();
            select2.economic_activities.init();
            select2.sectors.init();
        }
    };
}();

$(function () {
    ExternalRequests.init();
});