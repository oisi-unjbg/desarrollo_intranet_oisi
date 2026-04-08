var InitApp = function () {
    var page = {
        init: function () {
            this.forums.init();
        },
        forums: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: '/foro/obtener-foros',
                    data: {
                        search: $("#search").val()
                    }
                }).done(function (data) {
                    $("#forumContainer").html(data);
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {

                });
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                page.forums.load();
            });
        }
    };


    return {
        init: function () {
            page.init();
            search.init();
        }
    }
}();


$(function () {
    InitApp.init();
});