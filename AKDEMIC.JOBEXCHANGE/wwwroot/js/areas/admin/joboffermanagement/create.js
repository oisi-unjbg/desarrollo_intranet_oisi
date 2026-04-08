var InitApp = function () {
    var datepicker = {
        init: function () {
            $("#StartDate").datepicker({
                startDate: "0d"
            }).on("changeDate", function (e) {
                $(this).valid();
                $("#EndDate").datepicker("setStartDate", e.date);
            });

            $("#EndDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();
                    $("#StartDate").datepicker("setEndDate", e.date);
                });

            $(document).on('change', '.custom-file-input', function (event) {
                var validator = $("#form").data('validator');
                if (event.target.files[0] !== undefined) {
                    if (validator.check('#DocumentFile')) {
                        $("#DocumentFile").valid();
                        $("#DocumentFile").next('.custom-file-label').html(event.target.files[0].name);

                    } else {
                        //cuando esta mal                        
                        $("#DocumentFile").next('.custom-file-label').html(event.target.files[0].name);
                        $("#DocumentFile").valid();

                    }
                } else {
                    $(this).next('.custom-file-label').val("Seleccione archivo");
                }


            });

        }
    };
    var select = {
        init: function () {
            this.workType.init();
            this.jobOfferType.init();
            this.minimumFormationRequired.init();
            this.abilities.init();
            this.languages.init();
            this.careers.init();
            this.companies.init();

            $("#abilityLevel").select2({
                minimumResultsForSearch: -1
            });

            $("#languageLevel").select2({
                minimumResultsForSearch: -1
            });
        },
        companies: {
            init: function () {
                this.load();
            },
            load: function () {
                $("#companies").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/empresas/select/get`).proto().parseURL(),
                        data: function (params) {
                            var query = {
                                searchValue: params.term,
                                page: params.page || 1,
                            };
                            return query;
                        }
                    },
                    placeholder: "Seleccionar una empresa"
                });
            }
        },
        workType: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/oferta-laboral/tipo-de-trabajo/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#workTypes").select2({
                        data: result
                    });
                });
            }
        },
        jobOfferType: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/nivel-postulante/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#jobOfferTypes").select2({
                        data: result
                    });
                });
            }
        },
        minimumFormationRequired: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/formacion-minima-requerida/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#minimumFormationRequired").select2({
                        data: result
                    });
                });
            }
        },
        abilities: {
            init: function () {
                $.ajax({
                    url: "/habilidades/get".proto().parseURL()
                }).done(function (result) {
                    $("#selectAbilities").select2({
                        placeholder: "Seleccione las habilidades",
                        minimumInputLength: -1,
                        data: result.items
                    });
                });
                $("#selectAbilities").on('change', function () {
                    $(this).valid();
                });
            },
            refresh: function () {
                $("#selectAbilities").empty();
                select.abilities.init();
            }
        },
        languages: {
            init: function () {
                $.ajax({
                    url: "/lenguajes/get".proto().parseURL()
                }).done(function (result) {
                    $("#selectLanguages").select2({
                        placeholder: "Seleccione los idiomas",
                        minimumInputLength: -1,
                        data: result.items
                    });
                });
                $("#selectLanguages").on('change', function () {
                    $(this).valid();
                });
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $("#Careers").select2({
                        placeholder: "Seleccione las carreras",
                        minimumInputLength: -1,
                        data: result.items
                    });
                });
                $("#Careers").on('change', function () {
                    $(this).valid();
                });
            }
        },
        

    };

    var functions = {
        ability: {
            add: function () {
                var data = $("#selectAbilities").select2("data");
                var level = $("#abilityLevel").select2("data");

                if (data[0] != null) {
                    if (data[0].id != null && data[0].id != "") {
                        if (document.getElementById(`o${data[0].id}`) === null) {

                            $("#Abilities").append(`<option id="o${data[0].id}" value="${data[0].id}|${level[0].id}" selected="selected">${data[0].text} | ${level[0].text}</option>`);

                            $("#abilitiesContainer").append(`<span style="margin-right: 10px;" id="s${data[0].id}" class="m-badge m-badge--brand m-badge--md m-badge--rounded m-badge--level">${data[0].text} | ${level[0].text} <button class="btn btn-remove" type="button" onclick="InitApp.removeAbility('${data[0].id}')"> x </button></span>`);


                        } else {
                            $(`#o${data[0].id}`).val(`${data[0].id}|${level[0].id}`);
                            $(`#o${data[0].id}`).text(`${data[0].text} | ${level[0].text}`);

                            $(`#s${data[0].id}`).html(`${data[0].text} | ${level[0].text} <button class="btn btn-remove" type="button" onclick="InitApp.removeAbility('${data[0].id}')"> x </button>`);
                        }
                    }
                }


            },
            remove: function (id) {
                $(`#o${id}`).remove();
                $(`#s${id}`).remove();
            }
        },
        language: {
            add: function () {
                var data = $("#selectLanguages").select2("data");
                var level = $("#languageLevel").select2("data");
                if (data[0] != null) {
                    if (data[0].id != null && data[0].id != "") {
                        if (document.getElementById(`o${data[0].id}`) === null) {
                            $("#Languages").append(`<option id="o${data[0].id}" value="${data[0].id}|${level[0].id}" selected="selected">${data[0].text} | ${level[0].text}</option>`);

                            $("#languagesContainer").append(`<span style="margin-right: 10px;" id="s${data[0].id}" class="m-badge m-badge--primary m-badge--md m-badge--rounded m-badge--level">${data[0].text} | ${level[0].text} <button class="btn btn-remove" type="button" onclick="InitApp.removeLanguage('${data[0].id}')"> x </button></span>`);
                        } else {
                            $(`#o${data[0].id}`).val(`${data[0].id}|${level[0].id}`);
                            $(`#o${data[0].id}`).text(`${data[0].text} | ${level[0].text}`);

                            $(`#s${data[0].id}`).html(`${data[0].text} | ${level[0].text} <button class="btn btn-remove" type="button" onclick="InitApp.removeLanguage('${data[0].id}')"> x </button>`);
                        }
                    }
                }

            },
            remove: function (id) {
                $(`#o${id}`).remove();
                $(`#s${id}`).remove();
            }
        }
    };

    var form = {
        init: function () {
            $("#form").validate({
                rules: {
                    Position: {
                        required: true,

                    },
                    Area: {
                        required: true,

                    },
                    Location: {
                        required: true,

                    },
                    Benefits: {
                        required: true,

                    },
                    Functions: {
                        required: true,

                    },
                    Requirements: {
                        required: true,

                    }
                },
                submitHandler: function (form) {
                    var formData = new FormData($(form).get(0));
                    var btn = $(form).find("button[type='submit']");
                    btn.addLoader();
                    if ($('#Abilities').has('option').length === 0 && $('#Languages').has('option').length === 0) {
                        toastr.warning("Se necesita registrar almenos una habilidad requerida y un idioma", _app.constants.toastr.title.warning);
                        btn.removeLoader();
                        return false;
                    }
                    if ($('#Languages').has('option').length === 0 && $('#Abilities').has('option').length !== 0) {
                        toastr.warning("Se necesita registrar almenos un idioma", _app.constants.toastr.title.warning);
                        btn.removeLoader();
                        return false;
                    }
                    if ($('#Abilities').has('option').length === 0 && $('#Languages').has('option').length !== 0) {
                        toastr.warning("Se necesita registrar almenos una habilidad requerida", _app.constants.toastr.title.warning);
                        btn.removeLoader();
                        return false;
                    }
                    $.ajax({
                        type: 'POST',
                        url: `/admin/ofertas-laborales/guardar`.proto().parseURL(),
                        data: formData,
                        contentType: false,
                        processData: false,
                        success: function () {
                            window.location.href = `/admin/ofertas-laborales`.proto().parseURL();
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                        }
                    });

                }
            });


            $("#add-ability-form").validate({
                submitHandler: function (form) {
                    var btn = $(form).find("button[type='submit']");
                    btn.addLoader();
                    $.ajax({
                        type: 'POST',
                        url: `/admin/ofertas-laborales/guardar-habilidad`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            toastr.success("Tarea realizada correctamente", _app.constants.toastr.title.success);
                            select.abilities.refresh();
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            $("#AddAbilityModal").modal('hide');
                            $("#add-ability-form").validate().resetForm();
                            btn.removeLoader();
                        }
                    });

                }
            });
        }
    };

    var addNewAbility = function () {
        $("#add-ability-new").on('click', function (e) {
            e.preventDefault();
            $("#AddAbilityModal").modal('show');
        })
    };

    return {
        init: function () {
            select.init();
            datepicker.init();
            form.init();
            addNewAbility();
        },
        addAbility: function () {
            functions.ability.add();
        },
        removeAbility: function (id) {
            functions.ability.remove(id);
        },
        addLanguage: function () {
            functions.language.add();
        },
        removeLanguage: function (id) {
            functions.language.remove(id);
        }
    }
}();

$(function () {
    InitApp.init();
})