var InitApp = function () {
    var form = {
        init: function () {
            $("#configForm").validate({
                submitHandler: function (e) {
                    swal({
                        title: "Confirmación de cambios",
                        text: "Se actualizarán las variables del sistema. Esto afectará de manera inmediata a las funcionalidades relacionadas.",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Confirmar",
                        confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $(".btn-submit").addLoader();

                            $.ajax({
                                url: $(e).attr("action"),
                                type: "POST",
                                data: $(e).serialize()
                            }).done(function () {
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                window.location.reload();
                            }).fail(function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }).always(function () {
                                $(".btn-submit").removeLoader();
                            });
                        }
                    });
                }
            });
        }
    };

    var select = {
        init: function () {
            this.supportoffice.init();
        },
        supportoffice: {
            init: function () {
                $.ajax({
                    url: "/oficina-soporte/get".proto().parseURL()
                }).done(function (result) {
                    $("#SupportOfficeId").select2({
                        data: result.items
                    });
                    $("#SupportOfficeId").val($("#supportOfficeIdHi").val()).trigger("change"); 
                });
            }
        }
    };

    var events = {
        init: function() {
            $('#StudentInformationVisibility').change(function () {
                // this will contain a reference to the checkbox   
                if (this.checked) {
                    $("#studentInformationContainer").css("display", "block");
                } else {
                    $("#studentInformationContainer").css("display", "none");
                }
            });

            if ($('#StudentInformationVisibility').is(':checked'))
            {
                $("#studentInformationContainer").css("display", "block");
            }
            

            $('#InstitutionalWelfareSurveyVisibility').change(function () {
                // this will contain a reference to the checkbox   
                if (this.checked) {
                    $("#institutionalWelfareSurveyContainer").css("display", "block");
                } else {
                    $("#institutionalWelfareSurveyContainer").css("display", "none");
                }
            });

            if ($('#InstitutionalWelfareSurveyVisibility').is(':checked')) {
                $("#institutionalWelfareSurveyContainer").css("display", "block");
            }

        }
    }



    return {
        init: function () {
            form.init();
            select.init();
            events.init();
        }
    };
}();

jQuery(document).ready(function () {
    InitApp.init();
});