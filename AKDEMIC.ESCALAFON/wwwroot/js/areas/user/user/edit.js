
var userForm = function () {

    var select2 = {
        init: function () {
            this.roles.init();
        },
        roles: {
            init: function () {
                select2.roles.loadData();
            },
            loadAjax: function () {
                $.ajax({
                    url: ("/roles/get").proto().parseURL()
                }).done(function (result) {
                    $(".select2-roles").select2({
                        placeholder: _app.sharedLocalizer.other.roles,
                        minimumInputLength: 0,
                        data: result.items
                    });
                });
            },
            loadData: function () {
                var id = $("#Id").val();
                showPageLoaderForLoading();
                $.ajax({
                    url: `/user/usuarios/${id}/roles/get`.proto().parseURL()
                }).always(function () {
                    hidePageLoader();
                }).done(function (data) {
                    data.items.forEach(function (item) {
                        var opt = new Option(item.text, item.id, true, true);
                        $(".select2-roles").append(opt).trigger("change");
                    });
                    select2.roles.loadAjax();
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
                    function (e) {
                        var tgt = e.target || window.event.srcElement,
                            files = tgt.files;
                        // FileReader support
                        if (FileReader && files && files.length) {
                            var fr = new FileReader();
                            fr.onload = function () {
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
                });
            }
        }
    }

    var formSwitch = {
        init: function() {
            this.status.init();
        },
        status: {
            init: function() {
                $("#IsActive").on("change",
                    function () {
                        var isActive = $(this).prop("checked");
                        var prevValue = !isActive;
                        var msg = isActive ? "habilitando" : "deshabilitando";
                        swal({
                            title: `Estás ${msg} al usuario <strong>${$("#current-username").val()}</strong> ¿Desea continuar?`,
                            text: "Los cambios se guardarán permanentemente",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            confirmButtonText: "Sí, continuar",
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `/user/usuarios/${$("#Id").val()}/editar/estado/post`.proto().parseURL(),
                                        data: {
                                            isActive: isActive
                                        },
                                        type: "POST",
                                        success: function(result) {
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: `Se actualizó el estado del usuario ${$("#current-username").val()
                                                    }`,
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function(errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: "Ocurrió un error al intentar actualizar el estado del usuario"
                                            });
                                            $("#IsActive").prop("checked", prevValue);
                                        }
                                    });
                                });
                            }
                        }).then((result) => {
                            if (!result.value) {
                                $("#IsActive").prop("checked", prevValue);
                            }
                        });
                    });
            }
        }
    }
    
    var form = {
        submit: function (formElement) {
            var formData = new FormData($(formElement).get(0));

            $("#edit-form input").attr("disabled", true);
            $("#edit-form select").attr("disabled", true);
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
                $("#edit-form input").attr("disabled", false);
                $("#edit-form select").attr("disabled", false);
                $("#btnSave").attr("disabled", false);
                hidePageLoader();
            })
            .done(function (result) {
                showToastrSuccess();
            })
            .fail(function(e) {
                showToastrFail(e.responseText);
            });
        }
    };

    var validate = {
        init: function () {
            $("#edit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        },
        reset: function() {
            validate.form.resetForm();
        }
    };

    return {
        init: function () {
            select2.init();
            fileInput.init();
            datepicker.init();
            formSwitch.init();
            validate.init();
        }
    }
}();

$(function () {
    userForm.init();
});
