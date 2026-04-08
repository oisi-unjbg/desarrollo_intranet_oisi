
var annex = function () {

    var select2 = {
        init: function () {
            this.benefitType.init();
        },
        benefitType: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/tipos-de-beneficios/get`.proto().parseURL()
                }).done(function (result) {
                    $("#BenefitTypeId").select2({
                        data: result
                    });

                    $("#BenefitTypeId").val($("#BenefitTypeDefault").val()).trigger("change");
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
