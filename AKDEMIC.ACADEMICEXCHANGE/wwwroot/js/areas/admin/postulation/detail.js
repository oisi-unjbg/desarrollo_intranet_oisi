var detail = function () {

    var form = {
        object: $("#edit_postulation"),
        events: {
            validate: function () {
                form.object.validate({
                    rules: {
                        State: {
                            required: true
                        },
                        Commentary: {
                            maxlength : 800
                        }
                    },
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.events.submit(formElement);
                    }
                });
            },
            submit(formElement) {
                var formData = $(formElement).serialize();
             
                form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                mApp.block("#edit_postulation");

                $.ajax({
                    url: "/admin/postulaciones/actualizar",
                    type: "POST",
                    data: formData
                })
                    .done(function (e) {
                        swal({
                            type: "success",
                            title: "Hecho!",
                            text: "La postulación ha sido actualizada satisfactoriamente.",
                            confirmButtonText: "Aceptar"
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                window.location.href = "/admin/postulaciones";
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
                        form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        mApp.unblock("#edit_postulation");
                    });
            },
            init: function () {
                this.validate();
            }
        },
        init: function () {
            form.events.init();
        }
    };

    var select2 = {
        status: {
            object : $("#State"),
            load: function () {
                select2.status.object.select2({
                    minimumResultsForSearch: -1
                });
                var value = select2.status.object.val();
                if (value === "2") {
                    var admitted = $("#admitted_input").val();
                    if (admitted === "") admitted = null;
                    $("[name='Admitted'][value=" + admitted + "]").attr('checked', 'checked');
                    $("#admitted_section").collapse("show");
                } else if (value === "1") {
                    $("#commentary_section").collapse("show");
                }
            },
            events: {
                onChange: function () {
                    select2.status.object.on("change", function () {
                        var value = $(this).val();
                        if (value === "2") {
                            $("#admitted_section").collapse("show");
                            $("#commentary_section").collapse("hide");
                            $("[name='Admitted']").rules("add", {
                                required: true
                            });
                        }
                        else if (value === "1") {
                            $("#commentary_section").collapse("show");
                            $("#admitted_section").collapse("hide");
                            $("[name='Admitted']").rules("remove");
                        }
                        else {
                            $("#admitted_section").collapse("hide");
                            $("#commentary_section").collapse("hide");
                            $("[name='Admitted']").rules("remove");
                        }
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            this.status.init();
        }
    };

    var events = {
        onBack: function () {
            $("#btn-back").click(function () {
                swal({
                    type: "warning",
                    title: "¿Seguro que desea salir?",
                    text: "Los datos no han sido guardados.",
                    confirmButtonText: "Aceptar",
                    showCancelButton: true
                }).then(function (isConfirm) {
                    if (isConfirm.value) {
                        window.location.href = "/admin/postulaciones";
                    }
                });
            });
        },
        getRequirements: function () {
            mApp.block('#postulation_files', {
                message: 'Cargando documentos adjuntos..'
            });

            $.ajax({
                url: `/admin/postulaciones/get-requerimientos?postulationId=${$("#Id").val()}`
            })
                .done(function (e) {
                    var newHtml = "";
                    $.each(e, function (i, v) {
                        var url = `/descargar/becas/postulaciones/archivos/${v}`;
                        newHtml += `<li>Archivo ${i + 1} : Descargar <a href="${url}" class="m-link m--font-boldest">Aqui</a></li>`;
                    });
                    $("#ul_files").append(newHtml);
                })
                .always(function () {
                    mApp.unblock("#postulation_files");
                });
        },
        onQuestionnaire: function () {
            $("#view_questionnaire").click(function () {
                window.location.href = `/admin/postulaciones/${$("#Id").val()}/cuestionario`;
            });
        },
        switch : {
            load: function() {
                $('[data-switch=true]').bootstrapSwitch();
            },
            init: function() {
                this.load();
            }
        },
        init: function () {
            this.onBack();
            this.switch.init();
            this.onQuestionnaire();
            this.getRequirements();
        }
    };

    return {
        init: function () {
            select2.init();
            events.init();
            form.init();
        }
    };
}();

$(function () {
    detail.init();
});