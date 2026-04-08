var InitApp = function () {
    var form = {
        init: function() {
            $("#termForm").validate({
                submitHandler: function (e) {
                    mApp.block();
                    e.submit();
                }
            });
        }
    };
    
    var datepicker = {
        init: function () {
            $("#StartDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#EndDate").datepicker("setStartDate", e.date);

                    $("#PreEnrollmentStartDate").datepicker("setStartDate", e.date);
                    $("#EnrollmentStartDate").datepicker("setStartDate", e.date);
                    $("#ComplementaryEnrollmentStartDate").datepicker("setStartDate", e.date);
                    $("#RectificationStartDate").datepicker("setStartDate", e.date);
                    $("#ClassStartDate").datepicker("setStartDate", e.date);

                    $("#PreEnrollmentEndDate").datepicker("setStartDate", e.date);
                    $("#EnrollmentEndDate").datepicker("setStartDate", e.date);
                    $("#ComplementaryEnrollmentEndDate").datepicker("setStartDate", e.date);
                    $("#RectificationEndDate").datepicker("setStartDate", e.date);
                    $("#ClassEndDate").datepicker("setStartDate", e.date);
                });

            $("#EndDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#StartDate").datepicker("setEndDate", e.date);

                    $("#PreEnrollmentEndDate").datepicker("setEndDate", e.date);
                    $("#EnrollmentEndDate").datepicker("setEndDate", e.date);
                    $("#ComplementaryEnrollmentEndDate").datepicker("setEndDate", e.date);
                    $("#RectificationEndDate").datepicker("setEndDate", e.date);
                    $("#ClassEndDate").datepicker("setEndDate", e.date);

                    $("#PreEnrollmentStartDate").datepicker("setEndDate", e.date);
                    $("#EnrollmentStartDate").datepicker("setEndDate", e.date);
                    $("#ComplementaryEnrollmentStartDate").datepicker("setEndDate", e.date);
                    $("#RectificationStartDate").datepicker("setEndDate", e.date);
                    $("#ClassStartDate").datepicker("setEndDate", e.date);
                });

            $("#PreEnrollmentStartDate").datepicker({
                startDate: $("#StartDate").val(),
                endDate: $("#PreEnrollmentEndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();
                    $("#PreEnrollmentEndDate").datepicker("setStartDate", e.date);
                });

            $("#PreEnrollmentEndDate").datepicker({
                startDate: $("#PreEnrollmentStartDate").val(),
                endDate: $("#EndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();
                    $("#PreEnrollmentStartDate").datepicker("setEndDate", e.date);
                });

            $("#EnrollmentStartDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#EnrollmentEndDate").datepicker("setStartDate", e.date);
                });

            $("#EnrollmentEndDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#EnrollmentStartDate").datepicker("setEndDate", e.date);
                });

            $("#ComplementaryEnrollmentStartDate").datepicker({
                startDate: $("#StartDate").val(),
                endDate: $("#ComplementaryEnrollmentEndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();
                    $("#ComplementaryEnrollmentEndDate").datepicker("setStartDate", e.date);
                });

            $("#ComplementaryEnrollmentEndDate").datepicker({
                startDate: $("#ComplementaryEnrollmentStartDate").val(),
                endDate: $("#EndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#ComplementaryEnrollmentStartDate").datepicker("setEndDate", e.date);
                });

            $("#RectificationStartDate").datepicker({
                startDate: $("#StartDate").val(),
                endDate: $("#RectificationEndDate").val()
            })
            .on("changeDate", function (e) {
                $(this).valid();
                $("#RectificationEndDate").datepicker("setStartDate", e.date);
            });

            $("#RectificationEndDate").datepicker({
                startDate: $("#RectificationStartDate").val(),
                endDate: $("#EndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#RectificationStartDate").datepicker("setEndDate", e.date);
                });

            $("#ClassStartDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#ClassEndDate").datepicker("setStartDate", e.date);
                });

            $("#ClassEndDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#ClassStartDate").datepicker("setEndDate", e.date);
                });

            $("#ResolutionDate").datepicker({
                endDate: "0d"
            });
        }
    };

    return {
        init: function () {
            form.init();
            datepicker.init();
        }
    };
}();

jQuery(document).ready(function () {
    InitApp.init();
});
