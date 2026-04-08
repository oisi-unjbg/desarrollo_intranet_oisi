var add = function () {

    var form = {
        object: $("#new_Visit"),
        events: {
            validate: function () {
                form.object.validate({
                    rules: {
                        Name: {
                            required: true,
                            maxlength: 100
                        },
                        PaternalSurname: {
                            required: true,
                            maxlength: 100
                        },
                        MaternalSurname: {
                            required: true,
                            maxlength: 100
                        },
                        WorkPosition: {
                            required: true,
                            maxlength: 100
                        },
                        Type: {
                            required: true
                        },
                        DependencyId: {
                            required: true
                        },
                        UserToVisitId: {
                            required: true
                        },
                        Reason: {
                            required: true,
                            maxlength: 300
                        },
                        Dni: {
                            required: true,
                            maxlength: 8,
                            digits : true
                        }
                    },
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.events.submit(formElement);
                    }
                });
            },
            submit: function (formElement) {
                form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                var formData = new FormData($(formElement)[0]);
                $.ajax({
                    url: "/admin/visitas/registrar",
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function () {
                        swal({
                            type: "success",
                            title: "Hecho!",
                            text: "La visita ha sido registrada satisfactoriamente.",
                            confirmButtonText: "Aceptar"
                        }).then(function (isConfirm) {
                            if (isConfirm) {
                                window.location.href = "/admin/visitas";
                            }
                        });
                    })
                    .fail(function (e) {
                        if (e.responseJSON !== undefined && e.responseJSON !== null) {
                            swal({
                                type: "warning",
                                title: "Advertencia!",
                                text: "El 'Cargo' asociado al usuario es diferente. ¿Desea actualizarlo?.",
                                confirmButtonText: "Sí",
                                showCancelButton: true,
                                showLoaderOnConfirm: true,
                                allowOutsideClick: () => !swal.isLoading(),
                                preConfirm: () => {
                                    return new Promise(() => {

                                        var data = {
                                            Dni : $("#Dni").val(),
                                            WorkPosition : $("#WorkPosition").val()
                                        };

                                        $.ajax({
                                            type: "POST",
                                            url: `/admin/visitas/actualizar-usuario-externo`.proto().parseURL(),
                                            data: data
                                        })
                                            .done(function () {
                                                form.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                                                swal({
                                                    type: "success",
                                                    title: "Usuario Actualizado",
                                                    text: "¿Desea continuar con el registro de la visita?.",
                                                    confirmButtonText: "Sí",
                                                    showCancelButton: true
                                                }).then(function (isConfirm) {
                                                    if (isConfirm.value) {
                                                        form.events.submit(formElement);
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
                                            });
                                    });
                                }
                            });
                        } else {
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Aceptar",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            });
                        }
                    })
                    .always(function () {
                        mApp.unblock("#new__portlet");
                        form.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    });
            },
            init: function () {
                this.validate();
            }
        },
        init: function () {
            this.events.init();
        }
    };

    var select2 = {
        type: {
            object : $("#Type"),
            load: function () {
                select2.type.object.select2({
                    placeholder: "Seleccionar tipo",
                    minimumResultsForSearch: -1
                });
            },
            events: {
                onChange: function () {
                    select2.type.object.on("change", function () {
                        var currentValue = $(this).val();
                        if (currentValue === "1") {
                            $("#div_companyRuc").collapse("show");
                            $("#CompanyRUC").rules("add", {
                                required: true,
                                maxlength: 10,
                                digits : true
                            });
                        } else {
                            $("#div_companyRuc").collapse("hide");
                            $("#CompanyRUC").rules("remove");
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
        dependecy: {
            object: $("#DependencyId"),
            load: function () {
                $.ajax({
                    url: "/get/dependencias",
                    type: "GET"
                })
                    .done(function (e) {
                        select2.dependecy.object.select2({
                            placeholder: "Seleccionar Dependencia",
                            data : e
                        });
                    });
            },
            events: {
                onChange: function () {
                    select2.dependecy.object.on("change", function () {
                        var currentValue = $(this).val();
                        events.searchChief(currentValue);
                        if (currentValue !== "" && currentValue !== undefined || currentValue !== null) {
                            $("#div_userToVisit").collapse("show");
                            select2.userToVisit.clean();
                        } else {
                            $("#div_userToVisit").collapse("hide");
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
        userToVisit: {
            object: $("#UserToVisitId"),
            load: function () {
                select2.userToVisit.object.select2({
                    ajax: {
                        url: "/get/usuarios-dependencia",
                        delay: 300,
                        data: function (params) {
                            var query = {
                                search: params.term,
                                dependencyId: $(select2.dependecy.object).val()
                            };
                            return query;
                        }
                    },
                    minimumInputLength: 2,
                    placeholder: 'Seleccione usuario',
                    allowClear: true
                });
            },
            clean: function () {
                select2.userToVisit.object.val("").trigger("change");
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.type.init();
            this.dependecy.init();
            this.userToVisit.init();
        }
    };

    var events = {
        onSearchExternalUser: function () {
            $("#search_external_user").click(function () {
                var dni = $("#Dni").val();

                if (dni.length < 8) {
                    toastr.error("El DNI ingresado no es válido.", "Error");
                    return;
                }
                $("#search_external_user").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                $.ajax({
                    url: "/admin/visitas/buscar-usuario-externo?dni=" + dni,
                    type: "GET"
                })
                    .done(function (data) {
                        $("#Name").val(data.name);
                        $("#PaternalSurname").val(data.paternalSurname);
                        $("#MaternalSurname").val(data.maternalSurname);
                        $("#WorkPosition").val(data.workPosition);
                    })
                    .fail(function (e) {
                        toastr.info("El DNI no ha sido encontrado en el sistema.", "Informacion!");
                    })
                    .always(function () {
                        $("#search_external_user").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                    });
            });
        },
        searchChief: function (dependencyId) {
            $.ajax({
                url: `/get/jefe-dependencia?dependencyId=${dependencyId}`,
                type: "GET"
            })
                .done(function (e) {
                    var $div = $("#div_suggestion");

                    if (e.userId !== null) {
                        var html = `<div class="m-alert m-alert--icon m-alert--outline alert alert-primary" role="alert">
                                    <div class="m-alert__icon">
                                        <i class="la la-info-circle"></i>
                                    </div>
                                    <div class="m-alert__text">
                                        <strong>Jefe de Dependencia : </strong> ${e.userName}.
                                    </div>
                                    <div class="m-alert__actions">
                                        <button type="button" data-name="${e.userName}" data-id="${e.userId}" class="btn_accept_suggestion btn btn-primary btn-sm m-btn m-btn--pill m-btn--wide">
                                            <i class="la la-check"></i>
                                        </button>
                                        <button type="button" class="btn btn-danger btn-sm m-btn m-btn--pill m-btn--wide" data-dismiss="alert" aria-label="Close">
                                            <i class="la la-close"></i>
                                        </button>
                                    </div>
                                </div>`;

                        $div.html(html);
                    } else {
                        $div.html("");
                    }
                })
                .fail(function (e) {
                    return null;
                });
        },
        onSelectSuggestion: function () {
            $("#div_suggestion").on("click", ".btn_accept_suggestion", function () {
                var userId = $(this).data("id");
                var userName = $(this).data("name");
                var newOption = new Option(userName, userId, true, true);
                select2.userToVisit.object.append(newOption).trigger("change");
                $("#div_suggestion").html("");
            });
        },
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
                        window.location.href = "/admin/visitas";
                    }
                });
            });
        },
        init: function () {
            events.onSearchExternalUser();
            events.onBack();
            events.onSelectSuggestion();
        }
    };

    return {
        init: function () {
            select2.init();
            form.init();
            events.init();
        }
    };
}();

$(function () {
    add.init();
});

