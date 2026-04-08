var RequirementDetail = function () {
    var Id = $("#Id").val();

    var validateSelectDate = {
        init: function () {
            var data = [
                {
                    id: "Sí",
                    text: "Sí"
                },
                {
                    id: "No",
                    text: "No"
                }
            ];

            var data2 = [
                {
                    id: "Orden de Compra",
                    text: "Orden de Compra"
                },
                {
                    id: "Orden de Servicio",
                    text: "Orden de Servicio"
                }
            ];
            $('#summoned').select2({
                data: data
            });
            $('#awarded').select2({
                data: data
            });
            $('#grantingGoodPro').select2({
                data: data
            });
            $('#spoiled').select2({
                data: data
            });
            $('#serviceOrPurchaseOrder').select2({
                data: data2
            });


            $("#descriptionAwardedDiv").hide();
            $("#ratioAwarded").hide();

            $('#summoned').on('change', function () {
                $("#summonedDate").val("");

                if ($("#summoned option:selected").val() == "No") {
                    $("#summonedDate").removeAttr("required");
                    $("#summonedDate").hide();
                    $("#summonedDateLb").hide();
                }

                if ($("#summoned option:selected").val() == "Sí") {
                    $("#summonedDate").attr("required");
                    $("#summonedDate").show();
                    $("#summonedDateLb").show();
                }

            });

            $('#awarded').on('change', function () {
                $("#awardedDate").val("");

                if ($("#awarded option:selected").val() == "No") {
                    $("#awardedDate").removeAttr("required");
                    $("#descriptionAwardedDiv").show();
                    $("#ratioAwarded").show();
                }
                if ($("#awarded option:selected").val() == "Sí") {
                    $("#awardedDate").attr("required");
                    $("#descriptionAwardedDiv").hide();
                    $("#ratioAwarded").hide();
                    $('input[name="ratioAwarded"]').prop('checked', false);
                    $("#descriptionAwarded").removeAttr("required");
                }

            });

            $('#grantingGoodPro').on('change', function () {
                $("#grantingGoodProDate").val("");

                if ($("#grantingGoodPro option:selected").val() == "No") {
                    $("#grantingGoodProDate").removeAttr("required");
                    $("#grantingGoodProDate").hide();
                    $("#grantingGoodProDateLb").hide();
                }

                if ($("#grantingGoodPro option:selected").val() == "Sí") {
                    $("#grantingGoodProDate").attr("required");
                    $("#grantingGoodProDate").show();
                    $("#grantingGoodProDateLb").show();
                }

            });

            $('#spoiled').on('change', function () {
                $("#spoiledDate").val("");

                if ($("#spoiled option:selected").val() == "No") {
                    $("#spoiledDate").removeAttr("required");
                    $("#spoiledDate").hide();
                    $("#spoiledDateLb").hide();
                    $("#descriptionSpoiledDiv").hide();

                    $("#descriptionSpoiled").removeAttr("required");
                }

                if ($("#spoiled option:selected").val() == "Sí") {
                    $("#spoiledDate").attr("required");
                    $("#spoiledDate").show();
                    $("#spoiledDateLb").show();
                    $("#descriptionSpoiledDiv").show();
                }

            });

        }
    };

    var selectionProcessOfficeValidate = {
        init: function () {

            $("#edit-selection-process-office-form").validate({
                submitHandler: function (form) {
                    $(form).find('button[type=submit]').addLoader();
                    var formData = new FormData($(form)[0]);
                    
                    //formData.append("phaseId", Id);
                    $("#edit-selection-process-office-form input").attr("disabled", true);
                    $("#edit-selection-process-office-form select").attr("disabled", true);
                    $("#edit-selection-process-office-form radio").attr("disabled", true);
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/editar-proceso-de-seleccion`.proto().parseURL(),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        window.location.href = `/listado-de-requerimientos-de-usuario`.proto().parseURL();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                        else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                    }).always(function () {
                        $("#edit-selection-process-office-form input").attr("disabled", false);
                        $("#edit-selection-process-office-form select").attr("disabled", false);
                        $("#edit-selection-process-office-form radio").attr("disabled", false);
                        $(form).find('button[type=submit]').removeLoader();
                    });
                }
            });

        }
    }

    var datepicker = {
        init: function () {
            $("#summonedDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();
                });

            $("#awardedDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();
                });

            $("#grantingGoodProDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();
                });

            $("#spoiledDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();
                });

            //$("#startDateExecution").datepicker()
            //    .on("changeDate", function (e) {
            //        $(this).valid();
                    
            //        if ($("#termDateExecution").val() != "")
            //        {
            //            startdate = $("#startDateExecution").val();
            //            var new_date = moment(startdate, "DD/MM/YYYY").add('days', parseInt($("#termDateExecution").val()));
            //            var day = new_date.format('DD');
            //            var month = new_date.format('MM');
            //            var year = new_date.format('YYYY');
            //            $('#endDateExecution').val(new_date.format("DD/MM/YYYY"));
            //            $('#endDateExecutionSet').val(new_date.format("DD/MM/YYYY"));
            //        }

            //    });

           
        }
    };

    var term = {
        init: function () {
            $("#termDateExecution").on('keyup', function () {

                if ($("#startDateExecution").val() != "") {
                    startdate = $("#startDateExecution").val();
                    var new_date = moment(startdate, "DD/MM/YYYY").add('days', parseInt($("#termDateExecution").val()));
                    var day = new_date.format('DD');
                    var month = new_date.format('MM');
                    var year = new_date.format('YYYY');
                    $('#endDateExecution').val(new_date.format("DD/MM/YYYY"));
                    $('#endDateExecutionSet').val(new_date.format("DD/MM/YYYY"));
                }

                if ($("#termDateExecution").val() == "")
                {
                    $('#endDateExecution').val("");
                    $('#endDateExecutionSet').val("");
                }
            });
        }
    }

    var selectSuppliers = function () {
        $("#endDateExecution").attr("disabled", false);
        $.ajax({
            type: 'GET',
            url: `/listado-de-requerimientos-de-usuario/obtener-proceso-de-seleccion/${Id}`.proto().parseURL()
        }).done(function (data) {

            if (data != "") {


                $(".select2-supplier").val(data.supplierId).trigger("change");


                $("#summoned").val(data.summoned);
                $('#summoned').select2().trigger('change');

                $("#summonedDate").val(data.summonedDate);


                $("#awarded").val(data.awarded);
                $('#awarded').select2().trigger('change');

                $("#awardedDate").val(data.awardedDate);


                $("#grantingGoodPro").val(data.grantingGoodPro);
                $('#grantingGoodPro').select2().trigger('change');

                $("#grantingGoodProDate").val(data.grantingGoodProDate);


                $("#spoiled").val(data.spoiled);
                $('#spoiled').select2().trigger('change');

                $("#spoiledDate").val(data.spoiledDate);

                $("#contractNumber").val(data.contractNumber);
                $("#serviceOrPurchaseOrder").val(data.serviceOrPurchaseOrder);
                $('#serviceOrPurchaseOrder').select2().trigger('change');
                $("#serviceOrPurchaseOrderNumber").val(data.serviceOrPurchaseOrderNumber);

                $("#descriptionAwarded").val(data.descriptionAwarded);
                var $radios = $('input:radio[name=ratioAwarded]');
                $radios.filter('[value=' + data.ratioAwarded + ']').prop('checked', true);
                $("#descriptionSpoiled").val(data.descriptionSpoiled);

                $("#amountAwarded").val(data.amountAwarded);

                $("#startDateExecution").val(data.startDateExecution);
                $("#termDateExecution").val(data.termDateExecution);
                $("#endDateExecution").val(data.endDateExecution);
                $("#endDateExecutionSet").val(data.endDateExecution);

                $("#endDateExecution").attr("disabled", true);
            }
            else {
                $("#endDateExecution").attr("disabled", true);
                clearModal();
            }
                
        });

    }

    var supplierSelect = {
        init: function () {

            $.ajax({
                type: 'GET',
                url: `/listado-de-requerimientos-de-usuario/proveedor-requerimiento-get/${Id}`.proto().parseURL()
            }).done(function (data) {
                $("#spofSupplierId").select2({
                    placeholder: "Seleccione Proveedor",
                    allowClear: true,
                    data: data,
                    minimumResultsForSearch: 0
                });
            });
        }
    }

    var clearModal = function () {

        $("#summoned").val($("#summoned option:first").val()).trigger("change");
        $("#summonedDate").val("");
        $("#awarded").val($("#awarded option:first").val()).trigger("change");
        $("#awardedDate").val("");
        $("#grantingGoodPro").val($("#grantingGoodPro option:first").val()).trigger("change");
        $("#grantingGoodProDate").val("");
        $("#spoiled").val($("#spoiled option:first").val()).trigger("change");
        $("#spoiledDate").val("");
        $("#contractNumber").val("");
        $("#serviceOrPurchaseOrder").val($("#documentType option:first").val()).trigger("change");
        $("#serviceOrPurchaseOrderNumber").val("");

        $("#descriptionAwarded").val("");
        $("#descriptionSpoiled").val("");


        $("#amountAwarded").val("");
        $("#startDateExecution").val("");
        $("#termDateExecution").val("");
        $("#endDateExecution").val("");
        $("#endDateExecutionSet").val("");

    };

    return {
        init: function () {
            selectSuppliers();
            validateSelectDate.init();
            datepicker.init();
            term.init();
            supplierSelect.init();
            selectionProcessOfficeValidate.init();
        }
    };
}();
$(function () {
    RequirementDetail.init();
});