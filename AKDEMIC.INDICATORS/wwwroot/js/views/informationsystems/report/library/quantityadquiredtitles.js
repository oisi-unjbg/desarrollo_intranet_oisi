var InitApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
    var formReport = {
        init: function () {
            this.load();
        },
        load: function () {
            $.ajax({
                url: `/sistemas-de-informacion/biblioteca/cantidad-total-de-titulos-adquiridos-por-bibliotecas/data`,
                type: "GET",
                data: {
                    startDate: $("#startSearchDate").val(),
                    endDate: $("#endSearchDate").val()
                }
            }).done(function (result) {
                $("#quantityTitle").html(result);
            }).fail(function (error) {
                $("#quantityTitle").html(error);
            });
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
            datepicker.init();
            formReport.init();
        }
    }
}();

$(function () {
    InitApp.init();
});