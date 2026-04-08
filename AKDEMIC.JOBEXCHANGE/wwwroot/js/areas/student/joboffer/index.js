InitApp = function () {

    var offers = {
        init: function () {
            mApp.block("#joboffer-list");

            $.ajax({
                url: "/alumno/ofertas-laborales/lista".proto().parseURL()
            }).done(function (data) {
                $("#joboffer-list").html(data);
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#joboffer-list");
            });
        }
    };

    return {
        init: function () {
            offers.init();
        }
    };
}();

$(function () {
    InitApp.init();
});