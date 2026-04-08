$(document).on("mousemove", function (i) {
    function e(e, t) {
        return {
            "margin-top": -((i.pageY - $(window).scrollTop() - $(window).innerHeight() / 2) / t * 0.25).toFixed(1) + "px",
            "margin-left": -((i.pageX - $(window).innerWidth() / 2) / e * 0.25).toFixed(1) + "px"
        };
    }
    1024 <= $(window).width() && ($(".container-shape").css(e(30, 30)));
});

$(".group>i").hide();
$(".group>i").click(function () {
    var x = document.getElementById("Password");
    if (x.type === "password") {
        x.type = "text";
        this.className = "fa fa-eye-slash";
    }
    else {
        x.type = "password";
        this.className = "fa fa-eye";
    }
});
$("#Password").on("focus", function () {
    $(".group>i").show();
    $(".ico:eq(1)").hide();
}).on("blur", function () {
    if (this.value != "") return;
    $(".group>i").hide();
    $(".ico:eq(1)").show();
});