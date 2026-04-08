InitApp = function () {
    var selectedData = {
        year: null,
        month: null,
        day: null,
        page: null,
        word: null,
        page2: null
    };

    var offers = {
        actions: function () {

            $("body").on("click", ".has-events", function () {
                selectedData.year = null;
                selectedData.month = null;
                selectedData.day = null;
                selectedData.page = null;

                var year = $(this).data("year");
                var month = $(this).data("month");
                var day = $(this).data("day");

                selectedData.year = year;
                selectedData.month = month;
                selectedData.day = day;

                offers.refreshModal();
            });
        },
        refreshModal: function () {

            mApp.block("#listofevents_modal .listofevents_content");

            $.ajax({
                url: `/lista-de-eventos?dia=${selectedData.day}&mes=${selectedData.month}&anio=${selectedData.year}&page=${selectedData.page}`
            }).done(function (data) {
                $("#listofevents_modal .listofevents_content").html(data);
                $("#listofevents_modal").modal("show");
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#listofevents_modal .listofevents_content");
            });
        },
        prevandnext: function () {
            $("#listofevents_modal #events_list").on("click", "#prev", function () {
                var _this = $(this);
                selectedData.page = _this.data('id') - 1;

                offers.refreshModal();
            });

            $("#listofevents_modal #events_list").on("click", "#next", function () {
                var _this = $(this);
                selectedData.page = _this.data('id') + 1;

                offers.refreshModal();
            });
        },
        refresh: function () {
            mApp.block(".calendar-content");

            $.ajax({
                url: "/calendario"
            }).done(function (data) {
                $(".calendar-content").html(data);
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock(".calendar-content");
            });
        },
        init: function () {
            offers.refresh();
            offers.prevandnext();
            offers.actions();
        }
    };

    var filter = {
        filterbox: $("#filterbox_events"),
        refreshModal: function () {

            mApp.block("#listofevents_modal2 .listofevents_content");

            $.ajax({
                url: `/filtro-de-eventos?keyname=${selectedData.word}&page=${selectedData.page2}`
            }).done(function (data) {
                $("#listofevents_modal2 .listofevents_content").html(data);
                mApp.unblock(filter.filterbox);
                $("#listofevents_modal2").modal("show");
            }).fail(function () {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock("#listofevents_modal2 .listofevents_content");
            });
        },
        prevandnext: function () {
            $("#listofevents_modal2 #events_list").on("click", "#prev", function () {
                var _this = $(this);
                selectedData.page2 = _this.data('id') - 1;

                filter.refreshModal();
            });

            $("#listofevents_modal2 #events_list").on("click", "#next", function () {
                var _this = $(this);
                selectedData.page2 = _this.data('id') + 1;

                filter.refreshModal();
            });
        },
        onkeydown: function () {
            filter.filterbox.keydown(function (e) {
                var code = e.keyCode || e.which;
                selectedData.word = $(this).val();
                if (code === 13) {
                    mApp.block(filter.filterbox);
                    filter.refreshModal();
                }
            });
        },
        init: function () {
            filter.onkeydown();
            filter.prevandnext();
        }
    };

    return {
        init: function () {
            offers.init();
            filter.init();
        }
    };
}();

$(function () {
    InitApp.init();
});