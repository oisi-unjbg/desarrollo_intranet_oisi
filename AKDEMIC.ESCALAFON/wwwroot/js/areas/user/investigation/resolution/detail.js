
var annex = function () {
    var select2 = {
        init: function () {
            this.participationType.init();
        },
        participationType: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/tipos-de-participacion/get`.proto().parseURL()
                }).done(function (result) {
                    $("#InvestigationParticipationTypeId").select2({
                        data: result
                    });

                    $("#InvestigationParticipationTypeId").val($("#InvestigationParticipationTypeDefault").val()).trigger("change");
                })
            }
        }
    };


    var config = {
        init: function () {
            $("#detail-info input, select").attr("disabled", true);
        }
    };

    return {
        init: function () {
            select2.init();
            config.init();
        }
    };

}();

$(function () {
    annex.init();
});
