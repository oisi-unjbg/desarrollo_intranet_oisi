var trainig = function () {

    var form = {
        validate: function () {
            $("#edit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    showPageLoaderForSaving();
                    var formData = new FormData($(formElement).get(0));
                    $("#edit-form input, select, .btn-submit").attr("disabled", true);

                    $.ajax({
                        type: formElement.method,
                        url: formElement.action,
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (result) {
                            location.href = `/educacion/usuarios/${result.userId}/capacitaciones/${result.workerTrainingId}/detalle`.proto().parseURL();
                        })
                        .fail(function (e) {
                            $("#edit-form input, select, .btn-submit").attr("disabled", false);
                            hidePageLoader();
                            showToastrFail(e.responseText);
                        });
                }
            })
        },
        init: function () {
            this.validate();
        }
    }

    var select = {
        init: function () {
            this.type.init();
            this.workerStudyModality.init();
        },
        workerStudyModality: {
            init: function () {
                $("#WorkerStudyModality").select2();
            }
        },
        type: {
            init: function () {
                $("#Type").select2();
            }
        }
    }

    var datepicker = {
        startDate: {
            init: function () {
                $("#StartDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#EndDate").datepicker("setStartDate", e.date);
                });
            }
        },
        endDate: {
            init: function () {
                $("#EndDate").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                }).on("changeDate", function (e) {
                    $("#StartDate").datepicker("setEndDate", e.date);
                });
            }
        },
        init: function () {
            this.startDate.init();
            this.endDate.init();
        }
    }


    return {
        init: function () {
            $(".btn-back").on("click", function () {
                var userid = $(this).data("userid");
                window.location.href = `/educacion/usuarios/${userid}`
            });
            select.init();
            datepicker.init();
            form.init();
        }
    }
}();

$(() => {
    trainig.init();
})