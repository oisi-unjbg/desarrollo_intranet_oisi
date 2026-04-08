var InitApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
    var formReport = {
        init: function () {
            this.load();
        },
        load: function () {
            $.ajax({
                url: `/sistemas-de-informacion/biblioteca/cantidad-total-de-prestamos-realizados/data`,
                type: "GET",
                data: {
                    startDate: $("#startSearchDate").val(),
                    endDate: $("#endSearchDate").val(),
                    careers: JSON.stringify($(".select2-careers").val()),
                    librarys: JSON.stringify($(".select2-librarys").val())
                }
            }).done(function (result) {
                $("#quantityTitle").html(result);
            }).fail(function (error) {
                $("#quantityTitle").html(error);
            });
        }
    };
    var select2 = {
        init: function () {
            this.careers.init();
            this.librarys.init();
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/carreras/v3/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result,
                    });
                })
            },
            events: function () {
                $(".select2-careers").on("change", function () {
                    formReport.load();
                });
            }
        },
        librarys: {
            init: function () {
                $(".select2-librarys").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/bibliotecas-especializadas/get`.proto().parseURL()
                }).done(function (result) {
                    $(".select2-librarys").select2({
                        data: result,
                    });
                })
            },
            events: function () {
                $(".select2-librarys").on("change", function () {
                    formReport.load();
                });
            }
        }

    };
    var datepicker = {
        init: function () {
            $("#startSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#endSearchDate").datepicker("setStartDate", moment(e.date).toDate());
                beforeStartDate = $("#startSearchDate").val();
                formReport.load();
            });

            $("#endSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#startSearchDate").datepicker("setEndDate", e.date);
                beforeEndDate = $("#endSearchDate").val();
                formReport.load();
            });

            $("#startSearchDate").datepicker().on("hide", function () {
                var actualDate = $("#startSearchDate").val();

                var testStart = $("#startSearchDate").datepicker('getDate');

                if (testStart == null) {
                    $("#endSearchDate").datepicker("setStartDate", -Infinity);
                }


                if (actualDate != beforeStartDate) {
                    formReport.load();
                    beforeStartDate = actualDate;
                }

            });

            $("#endSearchDate").datepicker().on("hide", function (e) {
                var actualDate = $("#endSearchDate").val();
                var testEnd = $("#endSearchDate").datepicker('getDate');

                if (testEnd == null) {
                    $("#startSearchDate").datepicker("setEndDate", Infinity);
                }

                if (actualDate != beforeEndDate) {
                    formReport.load();
                    beforeEndDate = actualDate;
                }
            });
        }
    };
    return {
        init: function () {
            select2.init();
            datepicker.init();
            formReport.init();
        }
    }
}();

$(function () {
    InitApp.init();
});