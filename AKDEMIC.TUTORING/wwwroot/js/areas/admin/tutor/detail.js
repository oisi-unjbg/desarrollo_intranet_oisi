var TutorDetail = function () {

    var select2 = {
        init: function () {
            this.faculties.init();
            this.careers.init();
        },
        faculties: {
            init: function () {
                $.ajax({
                    url: "/api/facultades/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-faculties")
                        .select2({
                            data: result.items
                        });
                    $(".select2-faculties").val($("#FacultyIdDefault").val()).trigger("change");
                });
            }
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
    }

    return {
        init: function () {
            select2.init();
        }
    }
}();

$(function () {
    TutorDetail.init();
});