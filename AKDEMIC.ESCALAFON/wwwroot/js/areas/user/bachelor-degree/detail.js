
var bachelorDegree = function () {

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
    bachelorDegree.init();
});
