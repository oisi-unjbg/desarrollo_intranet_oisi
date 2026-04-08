var TutoringStudentDetail = function () {

    var select2 = {
        init: function () {
            this.careers.init();
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/api/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers")
                        .select2({
                            data: result.items
                        });
                    $(".select2-careers").val($("#CareerIdDefault").val()).trigger("change");
                });
            }
        }
    };

    return {
        init: function () {
            select2.init();
        }
    }
}();

$(function () {
    TutoringStudentDetail.init();
});