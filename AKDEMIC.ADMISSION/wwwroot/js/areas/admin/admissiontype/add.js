var AddAdmissionType = function () {
    var aid;
    var exoneratedCheck = function () {
        $("#IsExonerated").change(function () {
            if (!this.checked) {//si lo desactivo                
                $("#PublicConceptId").prop('disabled', false);
                $("#PrivateConceptId").prop('disabled', false);
                $("#ForeignConceptId").prop('disabled', false);
            } else {
                $("#PublicConceptId").val(null).trigger("change").prop('disabled', true);
                $("#PrivateConceptId").val(null).trigger("change").prop('disabled', true);
                $("#ForeignConceptId").val(null).trigger("change").prop('disabled', true);
            }
        }); 
    };
    var concepSelect = function () {
        $.ajax({
            url: ("/admin/tipos-admision/conceptos").proto().parseURL()
        }).done(function (result) {
            $(".select2-concepts").select2({
                data: result
            });
        });
    };
    var initFormValidation = function () {
        formEdit = $("#edit-form").validate({
            submitHandler: function (form, event) {
                var formData = new FormData(document.getElementById('edit-form'));

                //secciones
                var countsect = $(".sectioncount").data("sectioncount");
                for (var h = 0; h < countsect; h++) {
                    var sectionId = $("." + h + "-PostulantCardSectionId").val();
                    var status = $("#" + h + "-status").is(":checked");
                    var isrequired = $("#" + h + "-isrequired").is(":checked");
                    var isfilerequired = $("#" + h + "-isfilerequired").is(":checked");

                    formData.append(`Sections[${h}].SectionId`, sectionId);
                    formData.append(`Sections[${h}].IsVisible`, status);
                    formData.append(`Sections[${h}].IsRequired`, isrequired);
                    formData.append(`Sections[${h}].IsFileRequired`, isfilerequired);
                }
                //$(this).addLoader();
                mApp.block("#edit-form");

                $.ajax({
                    url: form.action,
                    type: "POST",
                    //cache: false,
                    contentType: false,
                    processData: false,
                    data: formData,
                    beforeSend: function () {
                        mApp.block("#edit-form");
                    },
                    success: function (result) {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        window.location = '/admin/tipos-admision/editar/' + result;
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        mApp.unblock("#edit-form");
                    }
                });
            }
        });
    };
    var initChecks = function () {
        var countsect = $(".sectioncount").data("sectioncount");
        for (var h = 0; h < countsect; h++) {
            //seccion
            $("#" + h + "-status").change(function () {
                var id = this.id.split("-")[0];
                //var count = $("."+id+"-postulatcardfield").data("count");
                if (!this.checked) {//si lo desactivo
                    $("#" + id + "-isrequired").prop('checked', false).prop('disabled', true);
                    $("#" + id + "-isfilerequired").prop('checked', false).prop('disabled', true);
                } else {
                    $("#" + id + "-isrequired").prop('checked', true).prop('disabled', false);
                    $("#" + id + "-isfilerequired").prop('checked', false).prop('disabled', false);
                }
            });
        }
    };
    var sections = function () {
        $.ajax({
            type: 'GET',
            url: `/admin/ficha/get`.proto().parseURL(),
            processData: false,
            contentType: false,
            success: function (data) {
                $("#postulantCardSections").html(data);
                initChecks();
            },
            error: function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            },
        });
    };
    var initFormDatepickers = function () {
        $("#ValidityStart").datepicker()
            .on("changeDate", function (e) {
                $("#ValidityEnd").datepicker("setStartDate", e.date);
            });

        $("#ValidityEnd").datepicker()
            .on("changeDate", function (e) {
                $("#ValidityStart").datepicker("setEndDate", e.date);
            });
        $("#ResolutionDate").datepicker({
            endDate: "0d"
        });

        $("#IsPermanent").on("change", function (e) {
            $("#ValidityStart").attr("disabled", e.target.checked);
            $("#ValidityEnd").attr("disabled", e.target.checked);
        });
    };

  
    return {
        init: function () {
            concepSelect();
            initFormValidation();
            initFormDatepickers();
            sections();
            exoneratedCheck();
        },
    };
}();

$(function () {
    AddAdmissionType.init();
});
