var YearsPortlet = function () {
    var portlet;

    var portletInitializer = function() {
        portlet = new mPortlet("m_portlet_years");
        portlet.on("reload", function (p) {
            mApp.block(portlet.getSelf(), {
                overlayColor: "#ffffff",
                type: "loader",
                state: "accent",
                opacity: 0.3,
                size: "lg"
            });
            $.ajax({
                type: "GET",
                url: "/admin/plan-estudios/ciclos/get",
                data: {
                    id: $("#curriculum").val()
                },
                success: function (data) {
                    $("#academicyears_container").html(data);
                    
                    $(".m-year-portlet").each(function (i) {
                        new mPortlet($(this).prop("id"));
                    });
                    
                    $(".m-course-portlet").each(function (i) {
                        new mPortlet($(this).prop("id"));
                    });

                    $(".m-scrollable").each(function (i) {
                        //mApp.initScroller($(this), {});
                    });
                },
                complete: function () {
                    mApp.unblock(p.getSelf());
                }
            });
        });
        portlet.reload();
    }

    return {
        init: function () {
            portletInitializer();
        }
    }
}();

jQuery(document).ready(function () {
    YearsPortlet.init();
});