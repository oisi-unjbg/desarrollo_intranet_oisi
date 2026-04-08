var index = function () {

    var form = {
        object: $("#main_form").validate({
            submitHandler: function (formElement, e) {
                var formData = new FormData(formElement);
                $("#main_form").find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                mApp.block("#main_form", {
                    message: "Enviando formulario..."
                })

                $.ajax({
                    url: "/guardar",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (data) {
                        swal({
                            type: "success",
                            title: "Completado",
                            confirmButtonClass: "btn btn-primary m-btn m-btn--custom",
                            text: `Registro guardado con éxito.`,
                            confirmButtonText: "Aceptar"
                        })
                            .then(function (isConfirm) {
                                if (isConfirm) {
                                    location.href = '/';
                                }
                            });
                    })
                    .fail(function (e) {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Aceptar",
                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                        });
                    })
                    .always(function () {
                        mApp.unblock("#main_form");
                        $("#main_form").find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    });
            }
        })
    }

    var select = {
        campuses: {
            init: function () {
                $.ajax({
                    url: `/get-campuses/select`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#CampusId").select2({
                            data: e,
                            placeholder: "Seleccionar campus..."
                        });

                        $("#CampusId").val(null).trigger("change");
                    })
            }
        },
        complaintTypes: {
            init: function () {
                $.ajax({
                    url: `/get-tipo-reclamo/select`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#ComplaintTypeId").select2({
                            data: e,
                            placeholder: "Seleccionar campus..."
                        });

                        $("#ComplaintTypeId").val(null).trigger("change");
                    })
            }
        },
        dependencies: {
            init: function () {
                $.ajax({
                    url: `/get-dependencias/select`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#DependencyId").select2({
                            data: e,
                            placeholder: "Seleccionar dependencia..."
                        });

                        $("#DependencyId").val(null).trigger("change");
                    })
            }
        },
        init: function () {
            select.campuses.init();
            select.complaintTypes.init();
            select.dependencies.init();
        }
    }

    return {
        init: function () {
            select.init();
        }
    }

}();

$(() => {
    index.init();
});