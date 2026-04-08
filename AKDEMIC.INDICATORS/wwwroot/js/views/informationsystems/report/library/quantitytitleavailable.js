var InitApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
    var formReport = {
        init: function () {
            this.load();
        },
        load: function () {
            $.ajax({
                url: `/sistemas-de-informacion/biblioteca/cantidad-total-de-titulos-disponibles/data`,
                type: "GET",
                data: {
                    startDate: $("#startSearchDate").val(),
                    endDate: $("#endSearchDate").val()
                }
            }).done(function (result) {
                $("#quantityTitle").html(result);
            }).fail(function (error) {
                $("#quantityTitle").html(error);
            });
        }
    };
    return {
        init: function () {          
            formReport.init();
        }
    }
}();

$(function () {
    InitApp.init();
});