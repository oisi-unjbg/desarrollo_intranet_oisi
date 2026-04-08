
function readURL(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            var filename = $('#imgInp').val();
            $('#blah').html(filename);
        };
    }
}
$("#imgInp").change(function () {
    var filename = $("#imgInp").val();
    $('#blah').text(filename);
});
function loader() {
    var loader = document.getElementById("loader");
    loader.style.height = loader.parentNode.parentNode.getBoundingClientRect().height + "px";
    loader.style.width = loader.parentNode.parentNode.getBoundingClientRect().width + "px";
    loader.style.marginLeft = "-22px";
    loader.style.marginTop = "-" + (loader.parentNode.parentNode.getBoundingClientRect().height - 22) + "px";
    loader.style.display = "block";
}
$("document").ready(function () {
    $("#DateBegin").on("dp.change", function (e) {
        $('#DateEnd').data("DateTimePicker").minDate($('#DateBegin').data("DateTimePicker").date());
    });
});