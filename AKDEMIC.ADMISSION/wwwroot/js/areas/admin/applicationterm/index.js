var InitApp = function () {

    var datatable = {
        terms: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/procesos-admision/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "term",
                        title: "Periodo"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "startDate",
                        title: "Inicio",
                        orderable: false
                    },
                    {
                        data: "endDate",
                        title: "Finaliza",
                        orderable: false
                    },
                    {
                        data: "status",
                        title: "Estado",
                        orderable: false,
                        render: function (data) {
                            var status = {
                                0: { title: "Inactivo", class: " m-badge--metal" },
                                1: { title: "Activo", class: " m-badge--success" },
                                2: { title: "Finalizado", class: " m-badge--danger" }
                            };
                            return `<span class="m-badge ${status[data].class} m-badge--wide">${status[data].title
                                }</span>`;
                        }
                    },
                    {
                        data: null,
                        title: "¿Periodo Activo?",
                        render: function (row) {
                            var template = "";
                            var checked = "";

                            if (row.status === 1) {
                                checked = 'checked="checked"';
                            } else {
                                checked = '';
                            }

                            template += ` <span class="m-switch">
                                <label>
                                    <input type="checkbox" ${checked} class="checkbox-status" data-id="${row.id}">
                                    <span></span>
                                </label>
                            </span>`;

                            return template;

                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "300px",
                        render: function (data) {
                            var template = "";
                            var url = `/admin/procesos-admision/gestion/${data.id}`;
                            var urlmanagers = `/admin/procesos-admision/encargados/${data.id}`;

                            if (data.status !== _app.constants.termStates.finished.value) {
                                template += `<button class="btn btn-info m-btn btn-sm m-btn--icon btn-edit" data-object="${data.proto().encode()}"><span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                                template += `<a class="btn btn-brand m-btn btn-sm m-btn--icon btn-manage" href="${url}"><span><i class="la la-gear"></i><span>Gestionar</span></span></a> `;
                                template += `<a class="btn btn-primary m-btn btn-sm m-btn--icon btn-managers" href="${urlmanagers}"><span><i class="la la-list-ul"></i><span>Encargados</span></span></a> `;
                                if (data.canDelete) {
                                    template += `<button class="btn btn-danger btn-delete m-btn btn-sm  m-btn--icon-only" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                                } 
                            } else
                                if (data.status === _app.constants.termStates.inactive.value||data.canDelete) {
                                    template += `<button class="btn btn-default m-btn btn-sm m-btn--icon btn-detail" data-object="${data.proto().encode()}"><span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                                    template += `<button class="btn btn-danger btn-delete m-btn btn-sm  m-btn--icon-only" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                                } else {
                                    template += `<button class="btn btn-default m-btn btn-sm m-btn--icon btn-detail" data-object="${data.proto().encode()}"><span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                                }

                            return template;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table").on("click", ".btn-edit", function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.edit.load(object);
                });

                $("#data-table").on("click", ".btn-detail", function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.detail.load(object);
                });

                $("#data-table").on("click", ".btn-delete", function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });

                $("#data-table").on("change", ".checkbox-status", function () {

                    mApp.block("#data-table", {
                        message: "Procesando datos..."
                    });


                    var id = $(this).data("id");
                    var value = $(this).is(":checked");
                    $.ajax({
                        url: `/admin/procesos-admision/activar/finalizar?id=${id}&active=${value}`,
                        type : "POST"
                    })
                        .done(function (e) {
                            mApp.unblock("#data-table");
                            datatable.terms.reload();
                            toastr.success("Tarea realizada con éxito", "Hecho!");
                        })
                        .fail(function (e) {
                            mApp.unblock("#data-table");
                            toastr.error(e.responseText, "Error!");
                        })
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    mApp.block("#create-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.terms.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-alert-text").html(error.responseText);
                        else $("#create-alert-text").html(_app.constants.ajax.message.error);

                        $("#create-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                this.object.resetForm();
                $("#cFacultyId").val(null).trigger("change");

                $("#AllowReinscription").prop('checked', false);
                $("#Fields_AllowReinscription").prop('checked', false);
                $(".reinscriptionday-container").addClass("m--hide");
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.terms.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-alert-text").html(error.responseText);
                        else $("#edit-alert-text").html(_app.constants.ajax.message.error);

                        $("#edit-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                $(".datepicker-input").prop("disabled", false);
                $(".select2-terms").prop("disabled", false);

                var formElements = $("#edit-form").get(0).elements;

                formElements["Id"].value = object.id;
                console.log(object);
                $("#Fields_StartDate").datepicker("setDate", object.startDate);
                $("#Fields_StartDate").datepicker("setEndDate", object.endDate);
                $("#Fields_ExtraStartDate").val(object.extraStartDate);
                $("#Fields_ExtraStartDate").datetimepicker("setEndDate", object.extraEndDate);
                $("#Fields_Description").val(object.name);

                $("#Fields_EndDate").datepicker("setDate", object.endDate);
                $("#Fields_EndDate").datepicker("setStartDate", object.startDate);
                $("#Fields_ExtraEndDate").val(object.extraEndDate);
                $("#Fields_ExtraEndDate").datetimepicker("setStartDate", object.extraStartDate);

                $("#Fields_InscriptionStartDate").val(object.inscriptionStartDate);
                $("#Fields_InscriptionEndDate").val(object.inscriptionEndDate);

                $("#Fields_PublicationDate").datepicker("setDate", object.publicationDate);
                $("#Fields_PublicationDate").datepicker("setStartDate", object.startDate);
                $("#Fields_PublicationDate").datepicker("setEndDate", object.endDate);

                $("#Fields_TermId").val(object.termId).trigger("change");
                $("#Fields_ReinscriptionDays").val(object.reinscriptionDays);

                if (object.allowReinscription) {
                    $("#Fields_AllowReinscription").prop('checked', true);
                    $(".reinscriptionday-container").removeClass("m--hide");
                }
                else {
                    $("#Fields_AllowReinscription").prop('checked', false);
                    $(".reinscriptionday-container").addClass("m--hide");
                }

                mApp.unblock("#edit-modal .modal-content");

                $("#edit-modal").modal("toggle");

                $("#edit-modal").one("hidden.bs.modal",
                    function (e) {
                        form.edit.clear();
                    });
            },
            clear: function () {
                this.object.resetForm();
                $("#Fields_TermId").val(null).trigger("change");

                $("#AllowReinscription").prop('checked', false);
                $("#Fields_AllowReinscription").prop('checked', false);
                $(".reinscriptionday-container").addClass("m--hide");
            }
        },
        detail: {
            load: function (object) {
                $("#btnSave").addClass("m--hide");
                $("#edit-modal").modal("toggle");

                $("#edit-modal").one("shown.bs.modal",
                    function (e) {
                        $("#Fields_Description").attr("disabled", true);
                        $(".datepicker-input").prop("disabled", true);
                        $(".select2-terms").prop("disabled", true);

                        mApp.block("#edit-modal .modal-content", { type: "loader", message: "Cargando..." });

                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Id"].value = object.id;
                        formElements["Fields_TermId"].value = object.termId;

                        $("#Fields_TermId").trigger("change");
                        formElements["Fields_Description"].value = object.name;
                        formElements["Fields_StartDate"].value = object.startDate;
                        formElements["Fields_ExtraStartDate"].value = object.extraStartDate;
                        formElements["Fields_EndDate"].value = object.endDate;
                        formElements["Fields_ExtraEndDate"].value = object.extraEndDate;
                        formElements["Fields_InscriptionStartDate"].value = object.inscriptionStartDate;
                        formElements["Fields_InscriptionEndDate"].value = object.inscriptionEndDate;
                        formElements["Fields_PublicationDate"].value = object.publicationDate;

                        mApp.unblock("#edit-modal .modal-content");
                    });
                $("#edit-modal").one("hidden.bs.modal",
                    function (e) {
                        form.edit.clear();
                        $(".datepicker-input").prop("disabled", false);
                        $(".select2-terms").prop("disabled", false);
                        $("#Fields_Description").attr("disabled", false);
                        $("#btnSave").removeClass("m--hide");
                    });
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "El periodo de admisión seleccionado será eliminada.",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/procesos-admision/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.terms.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.terms.reload();
            });
        }
    };

    var select = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: ("/periodos/get").proto().parseURL()
                }).done(function (result) {
                    $("#create-form .select2-terms").select2({
                        data: result.items,
                        dropdownParent: $('#create-modal'),
                        minimumResultsForSearch: 10
                    });

                    $("#edit-form .select2-terms").select2({
                        data: result.items,
                        dropdownParent: $('#edit-modal'),
                        minimumResultsForSearch: 10
                    });
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            $(".datepicker-input").datepicker({
                format: _app.constants.formats.datepicker
            });

            $(".datetimepicker-input").datetimepicker({
                autoclose: true,
                format: 'dd/mm/yyyy HH:ii P',
                showMeridian: true,
                pickerPosition: 'bottom-left'
            })

            $("#StartDate").on("changeDate",
                function (e) {
                    $("#EndDate").datepicker("setStartDate", e.date);

                    $("#InscriptionStartDate").datetimepicker("setStartDate", e.date);
                    $("#InscriptionEndDate").datetimepicker("setStartDate", e.date);

                    $("#ExtraStartDate").datetimepicker("setStartDate", e.date);
                    $("#ExtraEndDate").datetimepicker("setStartDate", e.date);

                    $("#PublicationDate").datepicker("setStartDate", e.date);
                });

            $("#EndDate").on("changeDate",
                function (e) {
                    $("#StartDate").datepicker("setEndDate", e.date);

                    $("#InscriptionEndDate").datetimepicker("setEndDate", e.date);
                    $("#InscriptionStartDate").datetimepicker("setEndDate", e.date);

                    $("#ExtraStartDate").datetimepicker("setEndDate", e.date);
                    $("#ExtraEndDate").datetimepicker("setEndDate", e.date);

                    $("#PublicationDate").datepicker("setEndDate", e.date);
                });

            $("#ExtraStartDate").on("changeDate",
                function (e) {
                    $("#ExtraEndDate").datetimepicker("setStartDate", e.date);
                });

            $("#ExtraEndDate").on("changeDate",
                function (e) {
                    $("#ExtraStartDate").datetimepicker("setEndDate", e.date);
                });

            //$("#InscriptionStartDate").on("changeDate",
            //    function (e) {
            //        $("#InscriptionEndDate").datetimepicker("setStartDate", e.date);

            //        if ($("#ExtraStartDate").val() === "") {
            //            $("#ExtraStartDate").val($("#InscriptionStartDate").val());
            //        }
            //    });

            //$("#InscriptionEndDate").on("changeDate",
            //    function (e) {
            //        $("#InscriptionStartDate").datetimepicker("setEndDate", e.date);

            //        if ($("#ExtraEndDate").val() === "") {
            //            $("#ExtraEndDate").val($("#InscriptionEndDate").val());
            //        }
            //    });

            //Edit DatePickers

            $("#Fields_StartDate").on("changeDate",
                function (e) {
                    $("#Fields_EndDate").datepicker("setStartDate", e.date);

                    $("#Fields_InscriptionStartDate").datetimepicker("setStartDate", e.date);
                    $("#Fields_InscriptionEndDate").datetimepicker("setStartDate", e.date);

                    $("#Fields_ExtraStartDate").datetimepicker("setStartDate", e.date);
                    $("#Fields_ExtraEndDate").datetimepicker("setStartDate", e.date);

                    $("#Fields_PublicationDate").datepicker("setStartDate", e.date);
                });

            $("#Fields_EndDate").on("changeDate",
                function (e) {
                    $("#Fields_StartDate").datepicker("setEndDate", e.date);

                    $("#Fields_InscriptionEndDate").datetimepicker("setEndDate", e.date);
                    $("#Fields_InscriptionStartDate").datetimepicker("setEndDate", e.date);

                    $("#Fields_ExtraStartDate").datetimepicker("setEndDate", e.date);
                    $("#Fields_ExtraEndDate").datetimepicker("setEndDate", e.date);

                    $("#Fields_PublicationDate").datepicker("setEndDate", e.date);
                });

            $("#Fields_ExtraStartDate").on("changeDate",
                function (e) {
                    $("#Fields_ExtraEndDate").datetimepicker("setStartDate", e.date);
                });

            $("#Fields_ExtraEndDate").on("changeDate",
                function (e) {
                    $("#Fields_ExtraStartDate").datetimepicker("setEndDate", e.date);
                });

            //$("#Fields_InscriptionStartDate").on("changeDate",
            //    function (e) {
            //        $("#Fields_InscriptionEndDate").datetimepicker("setStartDate", e.date);

            //        if ($("#Fields_ExtraStartDate").val() === "") {
            //            $("#Fields_ExtraStartDate").val($("#Fields_InscriptionStartDate").val());
            //        }
            //    });

            //$("#Fields_InscriptionEndDate").on("changeDate",
            //    function (e) {
            //        $("#Fields_InscriptionStartDate").datetimepicker("setEndDate", e.date);

            //        if ($("#Fields_ExtraEndDate").val() === "") {
            //            $("#Fields_ExtraEndDate").val($("#Fields_InscriptionEndDate").val());
            //        }
            //    });
        }
    };

    var events = {
        init: function () {
            $("#AllowReinscription").change(function () {
                if (this.checked) {
                    $(".reinscriptionday-container").removeClass("m--hide");
                } else {
                    $(".reinscriptionday-container").addClass("m--hide");
                }
            });

            $("#Fields_AllowReinscription").change(function () {
                if (this.checked) {
                    $(".reinscriptionday-container").removeClass("m--hide");
                } else {
                    $(".reinscriptionday-container").addClass("m--hide");
                }
            });
        }
    };

    return {
        init: function () {
            datatable.terms.init();
            search.init();
            select.init();
            datepicker.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});