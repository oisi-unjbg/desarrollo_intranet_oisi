var Consult = function () { 

    var select2 = {
        init: function () {
            this.userSpecialty.init();
        },
        userSpecialty: {
            init: function () {
                $.ajax({
                    type: 'GET',
                    url: '/diagnosticos-medicos-select/get',
                    success: function (data) {
                        $("#MedicalDiagnosisId").select2({
                            data: data
                        }).val(medicalDiagnosisId).trigger('change');
                    }
                });
            }
        },
    }

    return {
        load: function () {
            loadDatatable();
            select2.init();
            validate.init();
            events.init();
        }
    }
}();

$(function () {
    historicalDoctor.load();
})