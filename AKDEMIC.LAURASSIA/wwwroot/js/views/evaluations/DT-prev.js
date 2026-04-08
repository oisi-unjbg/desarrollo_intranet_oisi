function dragStartDDT(item) {
    var id = $(item).attr("id");
    event.dataTransfer.setData("Text", event.target.id);

    var width = $("#" + id).width();
    event.dataTransfer.setData("Width", width + 27);

    var parent = document.getElementById(id).parentNode.getAttribute("name");
    event.dataTransfer.setData("parent", parent);
}
function allowDropDDT(event) {
    event.preventDefault();
}
function dropDDT(event) {
    if (event.currentTarget.id.search("DDT") != -1)
        return;
    if (event.dataTransfer.getData("Text") == "undefined")
        return;
    if (document.getElementsByName(event.dataTransfer.getData("parent"))[0] == event.currentTarget)
        return;
    else if (event.currentTarget.innerHTML == "") {
        if (event.dataTransfer.getData("parent") != "null") {
            document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.width = "100px";
            document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.backgroundColor = "#ffecdc";
            document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.display = "-webkit-inline-box";
        }
        event.preventDefault();
        var data = event.dataTransfer.getData("Text");
        var width = event.dataTransfer.getData("Width");
        event.target.appendChild(document.getElementById(data));
        event.target.style.display = "inline";
        $(event.target).css('width', width);
        $(event.target).css('background-color', '#F1F2F2');
        $(event.target).css('border-width', '0px');
    }
}
function dropBackDDT(event) {
    event.preventDefault();
    var data = event.dataTransfer.getData("Text");
    var element = document.getElementById(data);
    if (event.target.id != "text-preview-drag")
        return;
    if (data.search("DDT") == -1)
        return;
    if (element == null)
        return;
    if (event.dataTransfer.getData("Text") == "undefined")
        return;
    if (document.getElementsByName(event.dataTransfer.getData("parent"))[0] == event.currentTarget)
        return;

    document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.width = "100px";
    document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.backgroundColor = "#ffecdc";
    document.getElementsByName(event.dataTransfer.getData("parent"))[0].style.display = "-webkit-inline-box";
    event.target.appendChild(element);
}