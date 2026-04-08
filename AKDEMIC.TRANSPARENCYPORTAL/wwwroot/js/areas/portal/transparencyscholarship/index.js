var index = function () {

    var events = {
        loadScholarship: function () {
            $.ajax({
                url: "/becas-otorgadas/lista",
                type: "GET",
                dataType : "html"
            })
                .done(function (e) {
                    $("#container_scholarship").html(e);
                })
        },
        init: function () {
            this.loadScholarship();
        }
    }


    return {
        init: function () {
            events.init();
        }
    }
}();

$(() => {
    index.init();
});