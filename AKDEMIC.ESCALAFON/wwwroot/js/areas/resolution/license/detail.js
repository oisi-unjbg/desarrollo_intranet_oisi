
var study = function () {

    var select2 = {
        init: function () {
            this.licenseResolutionType.init();
        },
        licenseResolutionType: {
            init: function () {
                $("#LicenseResolutionTypeId").select2();
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/tipos-de-licencia/get`.proto().parseURL()
                }).done(function (result) {
                    $("#LicenseResolutionTypeId").select2({
                        data: result,
                    });

                    $("#LicenseResolutionTypeId").val($("#LicenseResolutionTypeDefault").val()).trigger("change");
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
    study.init();
});
