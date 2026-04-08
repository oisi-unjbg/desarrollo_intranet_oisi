//(function () {
//    var currentZoom = window.localStorage.getItem('AkdemicZoom') === null ? 100 : parseInt(window.localStorage.getItem('AkdemicZoom'));
//    let increaseIn = 10;
//    let maxZoom = 180;
//    let minZoom = 60;

//    if (!navigator.userAgent.includes("Firefox")) {
//        if (isNaN(currentZoom))
//            currentZoom = 100;

//        if (currentZoom > maxZoom)
//            currentZoom = 100;

//        window.localStorage.setItem('AkdemicZoom', currentZoom);
//        $("body").css("zoom", `${currentZoom}%`);
//        $("#nav-zoom-custom").removeClass("d-none");
//    }

//    $(".btn-zoom-plus").on("click", function () {
//        if (currentZoom < maxZoom) {
//            currentZoom += increaseIn;
//            $("body").css("zoom", `${currentZoom}%`);
//            window.localStorage.setItem('AkdemicZoom', currentZoom);
//        }
//    });

//    $(".btn-zoom-minus").on("click", function () {
//        if (currentZoom > minZoom) {
//            currentZoom -= increaseIn;
//            $("body").css("zoom", `${currentZoom}%`);
//            window.localStorage.setItem('AkdemicZoom', currentZoom);
//        }
//    });

//    $(".btn-zoom-refresh").on("click", function () {
//        currentZoom = 100;
//        $("body").css("zoom", `${currentZoom}%`);
//        window.localStorage.setItem('AkdemicZoom', currentZoom);
//    });
//})();

