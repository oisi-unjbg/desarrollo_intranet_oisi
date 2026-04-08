var TopicConsult = function () {
    var saveData = function () {
        $("#topic-consult-form").validate({     
            submitHandler: function (form, event) {
                $("#btnSave").addLoader();
                var data = $(form).serializeArray();
                data.push({ name: "MedicalIndication", value: $("#MedicalIndication").val() });
                data.push({ name: "Description", value: $("#Description").val()});
                $.ajax({
                    type: 'POST',
                    url: ("/topico/horario-citas/guardar").proto().parseURL(),
                    data: $.param(data),
                    success: function (data) {
                        $("#btnSave").removeLoader();
                        location.href = `/topico/horario-citas`.proto().parseURL();     
                    },
                    error: function (data) {
                        $("#btnSave").removeLoader();
                        toastr.error(data.responseText, _app.constants.toastr.title.error);
                    }
                });

            }
        });

    }

    var datepickers = function () {
        var date = new Date();
        date.setDate(date.getDate());
        $(".input-datepicker").datetimepicker({
            format: _app.constants.formats.datetimepicker,
            showMeridian: true,
            startDate: date,
            language: "es"
        });

        $.ajax({
            type: 'GET',
            url: '/diagnosticos-medicos-select/get',       
            success: function (data) {
                $("#MedicalDiagnosisId").select2({
                    data: data                    
                });
            }
        });
    }

    return {
        init: function () {            
            saveData();
            datepickers();
        }
    }
}();

$(function () {
    TopicConsult.init();
});