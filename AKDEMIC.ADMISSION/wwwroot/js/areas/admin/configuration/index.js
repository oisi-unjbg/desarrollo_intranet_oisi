var ConfigurationManagement = function () {
    var selects = function () {
        $("#SwornDeclarationFormat").select2();

        $(".select2-previous-payment-type").select2();
        $.ajax({
            type: "GET",
            url: `/admin/configuracion/obtener-lista-conceptos`.proto().parseURL()
        }).done(function (data) {
            $("#ExContemporaryConcept").select2({
                data: data
            });
            var ExContemporaryConceptInput = $("#ExContemporaryConceptInput").val();
            $("#ExContemporaryConcept").val(`${ExContemporaryConceptInput}`).trigger('change');

            $("#ReinscriptionConceptId").select2({
                data: data,
                allowClear: true
            });

            var reincriptionConceptId = $("#ReinscriptionConcept").val();
            $("#ReinscriptionConceptId").val(reincriptionConceptId).trigger('change');

            $("#ProspectConcept").select2({
                data: data
            });
            $("#ProspectConcept").val($("#ProspectConceptId_Value").val()).trigger("change");
            if ($("#ProspectConceptEnabled").is(":checked")) {
                $("#ProspectConcept").attr("disabled", false);
            } else {
                $("#ProspectConcept").attr("disabled", true);
            }

            $("#ProspectConceptEnabled").on("change", function () {
                if ($(this).is(":checked")) {
                    $("#ProspectConcept").attr("disabled", false);
                } else {
                    $("#ProspectConcept").attr("disabled", true);
                    $("#ProspectConcept").val(null).trigger("change");
                }

            });
            //if (ExContemporaryConceptInput !== undefined && ExContemporaryConceptInput !== null) {

            //}
        });
    };
    var radioButtons = function () {
        $("#PaymentBank-1, #PaymentBank-2").change(function () {
            var values = $(this).val();
            if (values == "1") {//si lo desactivo                
                $(".previous-payment-type-div").show();
                $(".select2-previous-payment-type").val("0").prop('required', true).trigger("change")
            } else {
                $(".previous-payment-type-div").hide();
                $(".select2-previous-payment-type").val("0").prop('required', false).trigger("change");
            }
        });

        $("#PostulantPictureFlag").on("change", function () {
            console.log(this.checked);
            if (!this.checked) {
                $("#postulantPictureRequiredContainer").addClass('m--hide');
                $("#postulant-picture-size").addClass('m--hide');
            } else {
                $("#postulantPictureRequiredContainer").removeClass('m--hide');
                $("#postulant-picture-size").removeClass('m--hide');
            }
        });


        $("#VocacionalTestVisibilityFlag").change(function () {
            if (!this.checked) {//si lo desactivo                
                $("#VocacionalTestRequiredFlag").prop('checked', false).prop('disabled', true);
            } else {
                $("#VocacionalTestRequiredFlag").prop('checked', true).prop('disabled', false);
            }
        });
        $("#UniversityPreparationVisibilityFlag").change(function () {
            if (!this.checked) {//si lo desactivo                
                $("#UniversityPreparationRequiredFlag").prop('checked', false).prop('disabled', true);
            } else {
                $("#UniversityPreparationRequiredFlag").prop('checked', true).prop('disabled', false);
            }
        });

        $("#postulationCodeUsingDNI").change(function () {
            if (!this.checked) {//si lo desactivo                
                $("#postulant-user-format").prop('checked', true).prop('disabled', false);
            } else {
                $("#postulant-user-format").prop('checked', false).prop('disabled', true);
            }
        });

        $("#FolderForUsersImages").change(function () {
            if (!this.checked) {
                //$("#configForm").validate().resetForm();
                $("#FolderForUsersImagesPath").prop('disabled', true);
                $("#FolderForUsersImagesExtension").prop('disabled', true);

                $("#FolderForFingerprintImagesPath").prop('disabled', true);
                $("#FolderForFingerprintImagesExtension").prop('disabled', true);

            } else {
                $("#FolderForUsersImagesPath").prop('disabled', false);
                $("#FolderForUsersImagesExtension").prop('disabled', false);
                $("#FolderForFingerprintImagesPath").prop('disabled', false);
                $("#FolderForFingerprintImagesExtension").prop('disabled', false);

            }
        });
    };

    var form = {
        configuration: {
            init: function () {
                $("#configForm").validate({
                    submitHandler: function (e) {
                        var formData = new FormData(e);

                        swal({
                            title: "Confirmacíon de cambios",
                            text: "Se actualizaran las variables del sistema. Esto afectará de manera inmediata a las funcionalidades relacionadas.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Confirmar",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {

                                mApp.block("#configForm");
                                $.ajax({
                                    url: '/admin/configuracion/actualizar',
                                    type: "POST",
                                    data: formData,
                                    contentType: false,
                                    processData: false
                                }).done(function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                }).fail(function (error) {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }).always(function () {
                                    mApp.unblock("#configForm");
                                });
                            }
                        });
                    }
                });
            }
        }

    };

    var events = {
        init: function () {
            $('#postulant-user-format').keyup(function () {
                functions.previewFormat();
            });
        }
    }

    var year = "2021";
    var period = "01";
    var careerCode = "01";
    var facultyCode = "01";
    var academicProgramCode = "01";
    var modality = "001";
    var correlative = "123";
    var racialIdentity = "01";

    var functions = {
        previewFormat: function () {
            var format = $("#postulant-user-format").val();
            var arrFormat = format.split('');

            var prevChar = "";
            var string = "";

            var result = "";
            $.each(arrFormat, function (index, value) {
                if (prevChar != "") {
                    if (prevChar == value) {
                        string = `${string}${value}`;
                    }
                    else {
                        switch (prevChar) {
                            case "y":
                                var length = string.length;
                                var part = functions.leftPad(year, length);
                                result = `${result}${part}`;
                                break;
                            case "p":
                                var length = string.length;
                                var part = functions.leftPad(period, length);
                                result = `${result}${part}`;
                                break;
                            case "f":
                                var length = string.length;
                                var part = functions.leftPad(facultyCode, length);
                                result = `${result}${part}`;
                                break;
                            case "c":
                                var length = string.length;
                                var part = functions.leftPad(careerCode, length);
                                result = `${result}${part}`;
                                break;
                            case "a":
                                var length = string.length;
                                var part = functions.leftPad(academicProgramCode, length);
                                result = `${result}${part}`;
                                break;
                            case "m":
                                var length = string.length;
                                var part = functions.leftPad(modality, length);
                                result = `${result}${part}`;
                                break;
                            case "r":
                                var length = string.length;
                                var part = functions.leftPad(correlative, length);
                                result = `${result}${part}`;
                                break;
                            case "o":
                                var length = string.length;
                                var part = functions.leftPad(racialIdentity, length);
                                result = `${result}${part}`;
                                break;
                            default:
                                result = `${result}${string}`;
                        }

                        string = value;
                        prevChar = value;
                    }
                }
                else {
                    string = value;
                    prevChar = value;
                }
            });

            //el ultimo caracter q no se reviso
            if (prevChar != "") {
                switch (prevChar) {
                    case "y":
                        var length = string.length;
                        var part = functions.leftPad(year, length);
                        result = `${result}${part}`;
                        break;
                    case "p":
                        var length = string.length;
                        var part = functions.leftPad(period, length);
                        result = `${result}${part}`;
                        break;
                    case "f":
                        var length = string.length;
                        var part = functions.leftPad(facultyCode, length);
                        result = `${result}${part}`;
                        break;
                    case "c":
                        var length = string.length;
                        var part = functions.leftPad(careerCode, length);
                        result = `${result}${part}`;
                        break;
                    case "a":
                        var length = string.length;
                        var part = functions.leftPad(academicProgramCode, length);
                        result = `${result}${part}`;
                        break;
                    case "m":
                        var length = string.length;
                        var part = functions.leftPad(modality, length);
                        result = `${result}${part}`;
                        break;
                    case "r":
                        var length = string.length;
                        var part = functions.leftPad(correlative, length);
                        result = `${result}${part}`;
                        break;
                    case "o":
                        var length = string.length;
                        var part = functions.leftPad(racialIdentity, length);
                        result = `${result}${part}`;
                        break;
                    default:
                        result = `${result}${string}`;
                }
            }

            $("#format-example").html(result);
        },
        leftPad: function (value, length) {
            return ('0'.repeat(length) + value).slice(-length);
        }
    };

    return {
        load: function () {
            form.configuration.init();
            radioButtons();
            selects();

            events.init();
            functions.previewFormat();
        }
    };

}();

$(function () {
    ConfigurationManagement.load();
});

