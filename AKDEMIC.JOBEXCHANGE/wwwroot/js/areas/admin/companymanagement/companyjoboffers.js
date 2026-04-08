var InitApp = function () {
    var companyId = $("#companyId").val();
    var offers = {
        init: function () {
            mApp.block("#joboffer-list");

            $.ajax({
                url: `/admin/gestion-de-empresas/${companyId}/ofertas-laborales/get`.proto().parseURL(),
                type: "GET",
                dataType: "html",
                contextType: "application/json",
            })
            .done(function (data) {
                $("#joboffer-list").html(data);
            })
            .fail(function (data) {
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