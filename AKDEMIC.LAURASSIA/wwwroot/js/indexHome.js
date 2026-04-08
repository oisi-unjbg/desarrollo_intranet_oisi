$(document).ready(function () {
    //$('.box-courses').perfectScrollbar();

    $("#owl-demo").owlCarousel({
        navigation: false, // Show next and prev buttons
        slideSpeed: 300,
        paginationSpeed: 400,
        autoHeight: true,
        singleItem: true,
        pagination: false,
        center: true,
        autoPlay: true,
        nav: true,
        navText: ["<div class='icon-left'></div>", "<div class='icon-right'></div>"]
    });


});

