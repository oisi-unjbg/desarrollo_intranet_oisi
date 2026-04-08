var trainig = function () {
    var select = {
        type: {
            init: function () {
                $("#Type").select2();
            }
        },
        init: function () {
            this.type.init();
        }
    }

    return {
        init: function () {
            $(".btn-back").on("click", function () {
                var userid = $(this).data("userid");
                window.location.href = `/educacion/usuarios/${userid}`
            });
            select.init();
            $("#portlet_details").find(":input").attr("disabled", true);
        }
    }
}();

$(() => {
    trainig.init();
})