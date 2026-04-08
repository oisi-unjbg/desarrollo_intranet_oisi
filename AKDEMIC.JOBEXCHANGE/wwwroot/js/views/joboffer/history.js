InitApp = function () {

    var offers = {
        init: function () {
            mApp.block("#joboffer-list");
            var obj = new Array();

            $('#select-careers-1 option:selected').each(function (i) {
                obj.push($(this).val());
            });
            $.ajax({
                url: "/ofertas-laborales/get".proto().parseURL(),
                type: "post",
                dataType: "html",
                contextType: "application/json",
                data: { careers: obj, historyRecord: true }
            })
                .done(function (data) {
                    console.log(data);
                    $("#joboffer-list").html(data);
                })
                .fail(function (data) {
                    console.log(data);
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    mApp.unblock("#joboffer-list");
                });
        }
    };
    var select = {
        init: function () {
            //Todas las Escuela
            $("#select-careers-1")
                .on("change", function () {
                    $("#joboffer-list").html("");
                    offers.init();
                });
            $.ajax({
                url: `/carreras/condicion`.proto().parseURL()
            }).done(function (data1) {
                $("#select-careers-1").select2({
                    data: data1
                });
                $("#select-careers-1").val(_app.constants.guid.empty).trigger('change');

            });
        }
    };
    return {
        init: function () {
            select.init();
            //offers.init();

        }
    };
}();

$(function () {
    InitApp.init();
});