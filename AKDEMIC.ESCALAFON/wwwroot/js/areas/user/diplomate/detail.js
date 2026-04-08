
var study = function () {

    var config = {
        init: function () {
            $("#detail-info input, select").attr("disabled", true);
        }
    };
    
    return {
        init: function () {
            config.init();
        }
    };

}();

$(function () {
    study.init();
});
