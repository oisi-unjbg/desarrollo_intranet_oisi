var detail = function () {

    var events = {
        type: {
            object: $("#Type"),
            init: function () {
                var currentValue = events.type.object.val();
                if (currentValue === "1") {
                    $("#div_companyRuc").collapse("show");
                } else {
                    $("#div_companyRuc").collapse("hide");
                }
            }
        },
        init: function () {
            events.type.init();
        }
    };

    return {
        init: function () {
            events.init();
        }
    };
}();

$(function () {
    detail.init();
})