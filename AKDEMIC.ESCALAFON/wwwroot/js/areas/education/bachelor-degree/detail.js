
var bachelorDegree = function () {

    var config = {
        init: function () {           
            if ($('#IsApprovedBySuneduDefault').val() == "Sí") {
                $("#SuneduFileContainer").css("display", "flex");
            } else {
                $("#SuneduFileContainer").css("display", "none");
            }
            $("#detail-info input, select").attr("disabled", true);
            $(".btn-back").on("click", function () {
                var userid = $(this).data("userid");
                window.location.href = `/educacion/usuarios/${userid}`
            });
            $(".btn-edit").on("click", function () {
                var userid = $(this).data("userid");
                var studyid = $(this).data("studyid");
                window.location.href = `/educacion/usuarios/${userid}/bachilleratos/${studyid}/editar`
            });
        }
    };
    
    return {
        init: function () {
            config.init();
        }
    };

}();

$(function () {
    bachelorDegree.init();
});
