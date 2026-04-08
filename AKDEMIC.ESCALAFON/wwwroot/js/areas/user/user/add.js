var userForm = function () {
    
    var select2 = {
        init: function () {
            this.roles.init();
            this.user_states.init();
        },
        roles: {
            init: function () {
                showPageLoaderForLoading();
                $.ajax({
                    url: ("/roles/get").proto().parseURL()
                }).always(function () {
                    hidePageLoader();
                }).done(function (result) {
                    $(".select2-roles").select2({
                        placeholder: _app.sharedLocalizer.other.roles,
                        minimumInputLength: 0,
                        data: result.items
                    });
                });
            }
        },
        user_states: {
            init: function () {
                showPageLoaderForLoading();
                $.ajax({
                    url: ("/usuario-estados/get").proto().parseURL()
                }).always(function () {
                    hidePageLoader();
                }).done(function (result) {
                    $(".select2-state").select2({
                        data: result
                    });
                });
            }
        }
    }

    var fileInput = {
        init: function () {
            this.picture.init();
        },
        picture: {
            init: function () {
                $("#Picture").on("change",
                    function(e) {
                        var tgt = e.target || window.event.srcElement,
                            files = tgt.files;
                        // FileReader support
                        if (FileReader && files && files.length) {
                            var fr = new FileReader();
                            fr.onload = function() {
                                $("#current-picture").attr("src", fr.result);
                            }
                            fr.readAsDataURL(files[0]);
                        }
                    });
            }
        }
    }

    var datepicker = {
        init: function () {
            this.birthDate.init();
        },
        birthDate: {
            init: function () {
                $("#BirthDate").datepicker({
                    format: _app.constants.formats.datepicker
                }).one("show", function () {
                    $(this).val("01/01/1990").datepicker("update").trigger("change");
                });
            }
        }
    }

    var form = {
        submit: function (formElement) {
            var formData = new FormData($(formElement).get(0));
            
            $("#add-form input").attr("disabled", true);
            $("#add-form select").attr("disabled", true);
            $("#btnSave").attr("disabled", true);
            showPageLoaderForSaving();

            $.ajax({
                type: "POST",
                data: formData,
                contentType: false,
                processData: false,
                url: $(formElement).attr("action").proto().parseURL()
            })
            .always(function() {
                $("#add-form input").attr("disabled", false);
                $("#add-form select").attr("disabled", false);
                $("#btnSave").attr("disabled", false);
                hidePageLoader();
            })
            .done(function (result) {
                var id = result.id;
                location.href = `/user/usuarios/${id}/detalle`.proto().parseURL();
            })
            .fail(function(e) {
                showToastrFail(e.responseText);
            });
        }
    };

    var validate = {
        init: function() {
            $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    };

    return {
        init: function () {
            select2.init();
            fileInput.init();
            datepicker.init();
            validate.init();
        }
    }

}();

$(function() {
    userForm.init();
});
