var index = function () {

    var datatable = {
        dependency: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/dependencia/get-datatable`,
                    type: "GEt",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title : "Nombre"
                    },
                    {
                        data: "acronym",
                        title: "Acrónimo",
                        orderable  : false
                    },
                    {
                        data: "legalSecretary",
                        title: "Secretario Jurídico",
                        orderable: false,
                        render: function (row) {
                            if (row == "" || row == null) {
                                return `Sin asignar`;
                            }

                            return row;
                        }
                    },
                    {
                        data: "resolutiveActsDirector",
                        title: "Director de actas",
                        orderable: false,
                        render: function (row) {
                            if (row == "" || row == null) {
                                return `Sin asignar`;
                            }

                            return row;
                        }
                    },
                    {
                        data: "resolutiveActsValidator",
                        title: "Validador de actas",
                        orderable: false,
                        render: function (row) {
                            if (row == "" || row == null) {
                                return `Sin asignar`;
                            }

                            return row;
                        }
                    },
                    {
                        data: null,
                        orderable: false,
                        title: "¿Habilitada para emitir?",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<span class="m-switch m-switch--icon"><label><input data-id="${row.id}" type="checkbox" class="cbk_enable_resolutive_acts" ${row.enabledResolutiveActs ? "checked" : ""}><span></span></label></span>`;
                            return tpm;
                        }
                    },
                    {
                        data: null,
                        orderable: false,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = `<button data-code="${row.proto().encode()}" type='button' class="btn-assign btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-edit"></i><span>Asignar</span></span></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.dependency.object.ajax.reload();
            },
            events: {
                onAssign: function () {
                    $("#dependency-datatable").on("click", ".btn-assign", function () {
                        var data = $(this).data("code").proto().decode();
                        $("#modal_dependency").find(".modal-title").text(data.name);

                        $(`[name='Id']`).val(data.id).trigger("change");
                        $(`[name='LegalSecretaryId']`).val(null).trigger("change");
                        $(`[name='ResolutiveActsDirectorId']`).val(null).trigger("change");
                        $(`[name='ResolutiveActsValidatorId']`).val(null).trigger("change");

                        if (data.legalSecretaryId != "" && data.legalSecretaryId != null) {
                            if ($(`[name='LegalSecretaryId']`).find("option[value='" + data.legalSecretaryId + "']").length) {
                                $(`[name='LegalSecretaryId']`).val(data.legalSecretaryId).trigger('change');
                            } else {
                                var newOption = new Option(data.legalSecretary, data.legalSecretaryId, true, true);
                                $(`[name='LegalSecretaryId']`).append(newOption).trigger('change');
                            } 
                        }

                        if (data.resolutiveActsDirector != "" && data.resolutiveActsDirector != null) {
                            if ($(`[name='ResolutiveActsDirectorId']`).find("option[value='" + data.resolutiveActsDirectorId + "']").length) {
                                $(`[name='ResolutiveActsDirectorId']`).val(data.resolutiveActsDirectorId).trigger('change');
                            } else {
                                var newOption = new Option(data.resolutiveActsDirector, data.resolutiveActsDirectorId, true, true);
                                $(`[name='ResolutiveActsDirectorId']`).append(newOption).trigger('change');
                            }
                        }

                        if (data.resolutiveActsValidator != "" && data.resolutiveActsValidator != null) {
                            if ($(`[name='ResolutiveActsValidatorId']`).find("option[value='" + data.resolutiveActsValidatorId + "']").length) {
                                $(`[name='ResolutiveActsValidatorId']`).val(data.resolutiveActsValidatorId).trigger('change');
                            } else {
                                var newOption = new Option(data.resolutiveActsValidator, data.resolutiveActsValidatorId, true, true);
                                $(`[name='ResolutiveActsValidatorId']`).append(newOption).trigger('change');
                            }
                        }

                        $("#modal_dependency").modal("show");
                    })
                },
                onEnable: function () {
                    $("#dependency-datatable").on("change", ".cbk_enable_resolutive_acts", function () {
                        var id = $(this).data("id");

                        mApp.block("#dependency-datatable", {
                            message : "Guardando datos.."
                        });

                        $.ajax({
                            url: `/admin/dependencia/habilitar?dependenciId=${id}`,
                            type : "POST"
                        })
                            .done(function (e) {
                                toastr.success("Tarea realizada satisfactoriamente.", "Hecho!");
                                datatable.dependency.reload();
                                mApp.unblock("#dependency-datatable");
                            })
                    })
                },
                init: function () {
                    this.onAssign();
                    this.onEnable();
                }
            },
            init: function () {
                datatable.dependency.object = $("#dependency-datatable").DataTable(datatable.dependency.options);
                datatable.dependency.events.init();
            }
        },
        init: function () {
            datatable.dependency.init();
        }
    }

    var select = {
        user: {
            init: function () {
                $(".user-select").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/get-administrativos`).proto().parseURL(),
                        data: function (params) {
                            var query = {
                                searchValue: params.term,
                                page: params.page || 1
                            };
                            return query;
                        }
                    },
                    dropdownParent: $("#modal_dependency"),
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione usuario..."
                })
            }
        },
        init: function () {
            select.user.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.dependency.reload();
            })
        },
        init: function () {
            events.onSearch();
        }
    };

    var form = {
        object: $("#form_dependency").validate({
            submitHandler: function (e) {
                mApp.block("#modal_dependency .modal-content", {
                    message: "Guardando información..."
                });

                $.ajax({
                    url: `/admin/dependencia/asignar-roles`,
                    type: "POST",
                    data: $(e).serialize()
                }).done(function () {
                    datatable.dependency.reload();
                    $("#modal_dependency").modal("hide");
                    swal({
                        type: "success",
                        title: "Completado",
                        text: "Datos actualizados.",
                        confirmButtonText: "Aceptar",
                        allowOutsideClick: false
                    })
                }).fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        confirmButtonText: "Entendido",
                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                    });
                }).always(function () {
                    mApp.unblock("#modal_dependency .modal-content");
                });
            }
        })
    }

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});