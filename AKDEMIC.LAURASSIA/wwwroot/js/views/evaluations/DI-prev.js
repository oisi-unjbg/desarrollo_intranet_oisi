function showAnswers() {
    var count = document.getElementsByName("questions-DDI").length;
    setTimeout(function () {
        for (var i = 1; i <= count; i++) {
            var element = document.getElementById("photo-" + i + "-preview-drag");
            $("#photo-" + i + "-preview").prepend($("#photo-" + i + "-preview-drag"));
            element.style.transform = "translate(0px, 0px) rotate(" + document.getElementById("photo-" + i).getAttribute("angle") + "deg)";
            element.style.top = "0px";
            element.style.left = "0px";
            document.getElementById("photo-" + i + "-preview").style.opacity = 1;
        }
    }, 200);
}
function allowDrop(ev) {
    ev.preventDefault();
    $(ev.target).attr("drop-active", true);
    ev.preventDefault();
}
function leaveDropZone(ev) {
    $(ev.target).removeAttr("drop-active");
}
function drag(ev) {
    if (ev.target.tagName == "DIV") {
        ev.dataTransfer.setData("text", ev.target.id);
        ev.dataTransfer.setData("angle", document.getElementById("photo-" + ev.target.id.split("-")[1]).getAttribute("angle"));
    }
    if (ev.target.tagName == "IMG") {
        var element = ev.target.parentNode;
        ev.dataTransfer.setData("text", element.id);
        ev.dataTransfer.setData("angle", document.getElementById("photo-" + element.id.split("-")[1]).getAttribute("angle"));
    }
}
function drop(ev) {
    ev.preventDefault();
    $(ev.target).removeAttr("drop-active");
    if (ev.currentTarget.id.search("drag") != -1 || ev.currentTarget.innerHTML != "")
        return;
    var data = ev.dataTransfer.getData("text");
    var element = document.getElementById(data);
    if (data == "photo-preview")
        return;
    if (element == null)
        return;
    if (element.parentNode.id.search("photo-") != -1) 
        element.parentNode.style.opacity = 0.5;
    element.style.left = "0px";
    element.style.top = "0px";
    element.style.transform = "translate(0px, 0px) rotate(" + ev.dataTransfer.getData("angle") + "deg)";
    ev.target.appendChild(element);
    element.style.transform = "translate(0px, 0px) rotate(" + ev.dataTransfer.getData("angle") + "deg)";
    ev.target.style.opacity = 1;

    var count = document.getElementById("images-preview-drag").children.length;
    for (var i = 0; i < count; i++) {
        var element = document.getElementById("images-preview-drag").children[i];
        if (element.id != null) {
            if (i < 4) {
                element.style.left = (104.6 * (i)) + "px";
                element.style.top = "0px";
            }
            else {
                element.style.left = (104.6 * (i-4)) + "px";
                element.style.top = "92px";
            }
        }
    }
}

function dropBack(ev) {
    ev.preventDefault();
    $(ev.target).removeAttr("drop-active");
    var data = ev.dataTransfer.getData("text");
    var element = document.getElementById(data);
    if (ev.target.id != "images-preview-drag")
        return;
    if (data == "photo-preview")
        return;
    if (element == null)
        return;
    if (element.parentNode.id != null)
        if (element.parentNode.id == "images-preview-drag")
            return;
    if (element.parentNode.id.search("photo-") != -1)
        element.parentNode.style.opacity = 0.5;
    var count = document.getElementById("images-preview-drag").children.length;
    ev.target.appendChild(element);
    if (count < 4) {
        element.style.left = ((104.6) * count) + "px";
        element.style.top = "0px";
    }
    else {
        element.style.left = ((104.6) * (count-4)) + "px";
        element.style.top = "92px";
    }    
}