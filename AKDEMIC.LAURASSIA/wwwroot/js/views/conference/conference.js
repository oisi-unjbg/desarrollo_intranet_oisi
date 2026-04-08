function loader() {
    var loader = document.getElementById("loader");
    loader.style.height = loader.parentNode.parentNode.getBoundingClientRect().height + "px";
    loader.style.width = loader.parentNode.parentNode.getBoundingClientRect().width + "px";
    loader.style.marginLeft = "-15px";
    loader.style.marginTop = "-15px";// "-" + (loader.parentNode.parentNode.getBoundingClientRect().height) + "px";
    loader.style.display = "block";
    loader.style.zIndex = 13;

}
function unloader() {
    var loader = document.getElementById("loader");
    loader.style.display = "none";
}

$(document).ready(function () {

    //$('.timepicker-end-init').datetimepicker({
    //    widgetPositioning: {
    //        horizontal: 'left'
    //    },
    //    date: thirtyMinutesLater,
    //    icons: {
    //        time: "fa fa-clock-o",
    //        date: "fa fa-calendar",
    //        up: "fa fa-arrow-up",
    //        down: "fa fa-arrow-down"
    //    },
    //    format: 'LT'
    //});
    
})