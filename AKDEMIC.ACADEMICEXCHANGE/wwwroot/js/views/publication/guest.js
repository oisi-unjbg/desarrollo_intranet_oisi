const Publications = function () {
    const content = "#publications";

    const events = function () {
        $(".page").on("click", function () {
            Publications.init($(this).data("page"));
        });
        $('.btn-download-document').on("click", function () {
            var url = $(this).data("url");
            window.open(url, '_blank');
        });
    };

    const load = function (page) {
        $(content).html('');
        mApp.blockPage();
        $.ajax({
            url: `/publicaciones/get?page=${page}`.proto().parseURL()
        }).done(function (result) {
            $(content).html(result);
            events();
            mApp.unblockPage();
        }).fail(function () {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
        });
    };

    return {
        init: function (page) {
            load(page);
        }
    }
}();

$(function () {
    Publications.init(0);
});