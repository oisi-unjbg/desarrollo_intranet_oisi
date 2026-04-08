var Event = (function () {

    var roles = {
        init: function () {
            $.ajax({
                url: "/admin/eventos/roles/get".proto().parseURL()
            }).done(function (data) {
                $(".select2-roles").select2({
                    placeholder: "Roles",
                    minimumInputLength: 0,
                    data: data.items
                });

                $.each($("#SelectedRoles2").val().split(","), function (i, e) {
                    $(".select2-roles option[value='" + e + "']").prop("selected", true);
                });
                $(".select2-roles").trigger("change");
            });
        }
    };

    var loadPicture = function () {
        $("#File").on("change",
            function (e) {
                var tgt = e.target || window.event.srcElement,
                    files = tgt.files;
                console.log(files[0]);
                // FileReader support
                if (FileReader && files && files.length) {
                    var fr = new FileReader();
                    fr.onload = function () {
                        $("#current-picture").attr("src", fr.result);
                    }
                    fr.readAsDataURL(files[0]);
                }
                // Not supported
                else {
                    console.log("File Reader not supported.");
                }
            });
    };

    var initFormValidation = function () {
        formCreate = $("#create-form").validate({
            submitHandler: function (formElements, e) {
                e.preventDefault();
                let formData = new FormData($(formElements)[0]);
                $(`#create-form input, #create-form select,#create-form textarea`).attr("disabled", true);
                $(".add").addLoader();
                $.ajax({
                    url: $(formElements).attr("action"),
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                }).always(function () {
                    $(`#create-form input, #create-form select,#create-form textarea`).attr("disabled", false);
                    $(".add").removeLoader();
                }).done(function () {
                    swal({
                        type: "success",
                        title: 'Éxito',
                        text: 'Evento editado correctamente',
                        confirmButtonText: "Ok"
                    }).then(function () {
                        window.location = "/admin/eventos".proto().parseURL()
                    });
                }).fail(function (e) {
                    var text = "";
                    if (e.responseText !== null)
                        text = e.responseText;
                    else
                        text = _app.constants.toastr.message.error.task;

                    swal({
                        type: "error",
                        title: _app.constants.toastr.title.error,
                        text: text,
                        confirmButtonText: "Ok"
                    });
                });
            }
        });
    };
    var initFormDatepickers = function () {
        $("#cRegistrationStartDate").datepicker()
            .on("changeDate", function (e) {
                $("#cRegistrationEndDate").datepicker("setStartDate", e.date);
            });

        $("#cRegistrationEndDate").datepicker()
            .on("changeDate", function (e) {
                $("#cRegistrationStartDate").datepicker("setEndDate", e.date);
            });
        $("#cEventDate").datepicker();

        $("#Cost").keypress(function (event) {
            if (event.which > 31 && (event.which < 48 || event.which > 57) && event.which != 46) {
                event.preventDefault();
            }
        }).on('paste', function (event) {
            event.preventDefault();
        });

    };


    var initCall = function () {
        $(document).on('change', '.custom-file-input', function (event) {
            $("#File").valid();
            $(this).next('.custom-file-label').html(event.target.files[0].name);

        });

    };

    return {
        init: function () {
            loadPicture();
            roles.init();
            initFormValidation();
            initFormDatepickers();
            initCall();
        }
    }


})();

$(function () {
    Event.init();
});
