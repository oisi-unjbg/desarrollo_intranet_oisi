var InitApp = function () {
    var datepicker = {
        init: function () {
            $("#StartDate").datepicker({
                startDate: "0d"
            }).on("changeDate", function (e) {
                //$(this).valid();
                $("#EndDate").datepicker("setStartDate", e.date);
            });

            $("#EndDate").datepicker()
                .on("changeDate", function (e) {
                    //$(this).valid();
                    $("#StartDate").datepicker("setEndDate", e.date);
                });
            $("#btn-download").on('click', function (e) {
                e.preventDefault();
                var did = $(this).data('id');
                $.fileDownload(`/empresa/ofertas-laborales/descargar/${did}`.proto().parseURL(), {
                    httpMethod: 'GET', successCallback: function (url) {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });
            });
        }
    };

    var select = {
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
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/carreras/get".proto().parseURL()
                }).done(function (result) {

                    var values = $("#Careers").val();

                    $("#Careers").select2({
                        placeholder: "Seleccione las carreras",
                        minimumInputLength: -1,
                        data: result.items
                    });

                    $("#Careers").val(values);
                    $("#Careers").trigger("change");
                });
            }
        },
        init: function () {
            this.abilities.init();
            this.languages.init();
            this.careers.init();
            this.companies.init();

            $("#WorkType").select2({
                minimumResultsForSearch: -1
            });
            $("#Type").select2({
                minimumResultsForSearch: -1
            });
            $("#abilityLevel").select2({
                minimumResultsForSearch: -1
            });
            $("#languageLevel").select2({
                minimumResultsForSearch: -1
            });
            $("#MinimumFormationRequired").select2({
                minimumResultsForSearch: -1
            });
        }
    };

    var functions = {
        ability: {
            add: function () {
                var data = $("#selectAbilities").select2("data");
                var level = $("#abilityLevel").select2("data");

                if (document.getElementById(`o${data[0].id}`) === null) {
                    $("#Abilities").append(`<option id="o${data[0].id}" value="${data[0].id}|${level[0].id}" selected="selected">${data[0].text} | ${level[0].text}</option>`);

                    $("#abilitiesContainer").append(`<span id="s${data[0].id}" class="m-badge m-badge--brand m-badge--md m-badge--rounded m-badge--level">${data[0].text} | ${level[0].text} <button class="btn btn-remove" type="button" onclick="InitApp.removeAbility('${data[0].id}')"> x </button></span>`);
                } else {
                    $(`#o${data[0].id}`).val(`${data[0].id}|${level[0].id}`);
                    $(`#o${data[0].id}`).text(`${data[0].text} | ${level[0].text}`);

                    $(`#s${data[0].id}`).html(`${data[0].text} | ${level[0].text} <button class="btn btn-remove" type="button" onclick="InitApp.removeAbility('${data[0].id}')"> x </button>`);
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

                if (document.getElementById(`o${data[0].id}`) === null) {
                    $("#Languages").append(`<option id="o${data[0].id}" value="${data[0].id}|${level[0].id}" selected="selected">${data[0].text} | ${level[0].text}</option>`);

                    $("#languagesContainer").append(`<span id="s${data[0].id}" class="m-badge m-badge--primary m-badge--md m-badge--rounded m-badge--level">${data[0].text} | ${level[0].text} <button class="btn btn-remove" type="button" onclick="InitApp.removeLanguage('${data[0].id}')"> x </button></span>`);
                } else {
                    $(`#o${data[0].id}`).val(`${data[0].id}|${level[0].id}`);
                    $(`#o${data[0].id}`).text(`${data[0].text} | ${level[0].text}`);

                    $(`#s${data[0].id}`).html(`${data[0].text} | ${level[0].text} <button class="btn btn-remove" type="button" onclick="InitApp.removeLanguage('${data[0].id}')"> x </button>`);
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
                        NotAcceptSpace: true
                    },
                    Area: {
                        required: true,
                        NotAcceptSpace: true
                    },
                    Location: {
                        required: true,
                        NotAcceptSpace: true
                    },
                    Benefits: {
                        required: true,
                        NotAcceptSpace: true
                    },
                    Functions: {
                        required: true,
                        NotAcceptSpace: true
                    },
                    Requirements: {
                        required: true,
                        NotAcceptSpace: true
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

                    var id = $("#Id").val();
                    $.ajax({
                        type: 'POST',
                        url: `/admin/ofertas-laborales/${id}/actualizar`.proto().parseURL(),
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
        }
    };

    return {
        init: function () {
            datepicker.init();
            select.init();
            form.init();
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
    };
}();

$(function () {
    InitApp.init();
});