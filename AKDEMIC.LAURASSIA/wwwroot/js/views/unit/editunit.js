function angularloader() {
    try {
        var document = $('#UnitForm')
        var angulardata = angular.element(document.scope())[0];
        if (angulardata != null || angulardata != undefined) {
            var forumid = angulardata.UnitId;
            var getUnit = angulardata.unit.name;
            if (forumid != undefined) {
                if (forumid != null ? (getUnit == null || getUnit == undefined) : false)
                    loader();
                else {
                    unloader();
                    return;
                }
            }
        }
    } catch (exeption) { }
    setTimeout(angularloader, 0);
}
angularloader();
function loader() {
    var loader = document.getElementById("loader");
    loader.style.height = loader.parentNode.parentNode.getBoundingClientRect().height + "px";
    loader.style.width = loader.parentNode.parentNode.getBoundingClientRect().width + "px";
    loader.style.marginLeft = "-22px";
    loader.style.marginTop = "-" + (loader.parentNode.parentNode.getBoundingClientRect().height - 22) + "px";
    loader.style.display = "block";
}
function unloader() {
    var loader = document.getElementById("loader");
    loader.style.display = "none";
}
$('#addforum').submit(function () {
    loader();
    return true;
});