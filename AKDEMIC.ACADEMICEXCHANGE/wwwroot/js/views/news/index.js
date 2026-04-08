const newsindex = function () {
    const content = "#news";

    const events = function () {
        $(".page").on("click", function () {
            newsindex.init($(this).data("page"));
        });
    };

    const load = function (page) {
        $(content).html('');
        mApp.blockPage();
        $.ajax({
            url: `/noticias/get?page=${page}`.proto().parseURL()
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
    };
}();

$(function () {
    newsindex.init(0);
});