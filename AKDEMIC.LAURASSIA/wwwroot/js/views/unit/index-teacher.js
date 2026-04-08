
audiojs.events.ready(function () {
    var as = audiojs.createAll();
});
function showNormalSection() {

    var view = document.getElementById("fileviewerAudio");
    if (view.style.display == "block") {
        try {
            view.children[0].children[0].pause();
        } catch (err) { }
    }
    view = document.getElementById("fileviewerVideo");
    if (view.style.display == "block") {
        try {
            view.children[0].pause();
        } catch (err) { }
    }
    viewer = document.getElementById("fileviewerPDF");
    viewer.setAttribute("data", "");
    viewer.style.display = "none";
    viewer.innerHTML = "";
    try {
        viewer = document.getElementById("fileviewerImg");
        viewer.style.display = "none";
        viewer.setAttribute("src", "");
    } catch (exeption) { }
    try {
        viewer = document.getElementById("fileviewer");
        viewer.style.display = "none";
        viewer.setAttribute("src", "");
    } catch (exeption) { }
    try {
        viewer = document.getElementById("fileviewerOffice");
        viewer.style.display = "none";
        viewer.setAttribute("src", "");
    } catch (exeption) { }
    try {
        viewer = document.getElementById("fileviewerAudio");
        viewer.style.display = "none";
        viewer.children[0].children[0].setAttribute("src", "");
    } catch (exeption) { }
    try {
        viewer = document.getElementById("youtubeviewer");
        viewer.style.display = "none";
        viewer.setAttribute("src", "");
    } catch (exeption) { }
    try {
        viewer = document.getElementById("fileviewerVideo");
        viewer.style.display = "none";
        viewer.children[0].pause();
        viewer.children[0].children[0].setAttribute("src", "");
        viewer.children[0].children[1].setAttribute("src", "");
        viewer.children[0].children[2].setAttribute("src", "");
    } catch (err) { }

    document.getElementById("sectionviewer").style.display = "none";
    document.getElementById("seccionNormal").style.display = "block";
}
