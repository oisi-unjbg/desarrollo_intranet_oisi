var internalProcedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        modal: {
            objects: {}
        },
        select2: {
            load: {
                externalUsers: {
                    init: function () {
                        this.ajax();
                        this.onChange();
                    },
                    ajax: function () {
                        $("#ExternalUserId").select2({
                            allowClear: true,
                            placeholder: "Buscar por Apellidos o DNI de Usuario",
                            ajax: {
                                url: ("/dependencia/usuarios/externos2/get").proto().parseURL(),
                                delay: 1000,
                                data: function (params) {
                                    return {
                                        term: params.term
                                    };
                                },
                                processResults: function (result) {
                                    return {
                                        results: $.map(result.results, function (item) {
                                            return {
                                                text: item.text,
                                                id: item.id
                                            }
                                        })
                                    };
                                }
                            },
                            escapeMarkup: function (markup) {
                                return markup;
                            },
                            minimumInputLength: 0
                        });
                    },
                    onChange: function () {
                        $("#ExternalUserId").on("change", function (e) {

                            if ($("#ExternalUserId").val()) {
                                $("#div-user-external-procedure").show();
                            } else {
                                $("#div-user-external-procedure").hide();
                            }
                            $("#UserExternalProcedureId").val(null).trigger("change");
                        });
                    }
                },

                externalProcedures: {
                    init: function () {
                        this.ajax();
                    },
                    ajax: function () {
                        $("#ExternalProcedureId").select2({
                            allowClear: true,
                            placeholder: "Buscar por Código o Nombre de Trámite",
                            ajax: {
                                url: ("/mesa-partes/expedientes-externos/tramites-externos/buscar").proto().parseURL(),
                                delay: 1000,
                                data: function (params) {
                                    return {
                                        searchValue: params.term
                                    };
                                },
                                processResults: function (result) {
                                    private.dependencyNames = {};

                                    return {
                                        results: $.map(result,
                                            function (item) {
                                                private.dependencyNames[item.id] = item.dependencyName;

                                                return {
                                                    text: item.text,
                                                    id: item.id
                                                }
                                            })
                                    };
                                }
                            },
                            escapeMarkup: function (markup) {
                                return markup;
                            },
                            minimumInputLength: 0
                        });

                        $("#ExternalProcedureId").on("select2:select", function (event) {
                            var data = $(this).select2('data')[0];
                            var suggestedDependence = private.dependencyNames[data.id];

                            $("#DependencyId").removeFormHelp();
                            $("#DependencyId").addFormHelp("Dependencia sugerida: " + suggestedDependence);
                        });
                    }
                },
                userDependencies: function () {
                    private.ajax.objects["internal-procedure-dependency-select2-load"] = $.ajax({
                        url: "/dependencia/dependencias/usuarios/usuarios/select2/get".proto().parseURL()
                    }).done(function (result) {
                        $(".dependency-select2").each(function (i, e) {
                            $(e).select2({
                                data: result.items,
                                dropdownParent: $(e).closest(".modal-body")
                            });
                        }).on("change", function () {
                            var form = $(this).closest("form");
                            var formElements = $(form).get(0).elements;
                            $(form).blockLoader()
                            $.ajax({
                                url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${this.value}&documentTypeId=${formElements["DocumentTypeId"].value}`.proto().parseURL()
                            }).always(function () {
                                $(form).unblock();
                            }).done(function (result) {
                                formElements["Code"].value = result.code;
                            });
                        });
                    });
                },
                documentTypes: function () {
                    private.ajax.objects["internal-procedure-document-type-select2-load"] = $.ajax({
                        url: "/dependencia/documentos/tipos/select2/2/get".proto().parseURL()
                    }).done(function (result) {
                        $(".document-type-select2").each(function (i, e) {
                            $(e).select2({
                                data: result.items,
                                dropdownParent: $(e).closest(".modal-body")
                            });
                        }).on("change", function () {
                            var form = $(this).closest("form");
                            var formElements = $(form).get(0).elements;
                            $(form).blockLoader()
                            $.ajax({
                                url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${formElements["DependencyId"].value}&documentTypeId=${this.value}`.proto().parseURL()
                            }).always(function () {
                                $(form).unblock();
                            }).done(function (result) {
                                formElements["Code"].value = result.code;
                            });
                        });
                    });
                },
                procedureType: function () {

                    if ($("#ProcedureType").val() == 1) {
                        $("#ExternalUserId").prop('required', false);
                        $("#ExternalProcedureId").prop('required', false);
                        $(".externo").hide();
                    }
                    if ($("#ProcedureType").val() == 2) {
                        $("#ExternalUserId").prop('required', true);
                        $("#ExternalProcedureId").prop('required', true);
                        $(".externo").show();
                    }

                    $("#ProcedureType").each(function (i, e) {
                        $(e).select2({
                        });
                    }).on("change", function () {

                        if ($("#ProcedureType").val() == 1) {
                            $("#ExternalUserId").prop('required', false);
                            $("#ExternalProcedureId").prop('required', false);
                            $(".externo").hide();
                        } else {
                            $("#ExternalUserId").prop('required', true);
                            $("#ExternalProcedureId").prop('required', true);
                            $(".externo").show();
                        }
                    });
                },

                procedureFolders: function () {
                    $.ajax({
                        url: "/dependencia/tramites/internos/usuarios/archivadores/get".proto().parseURL()
                    }).done(function (result) {
                        $("#folder-select").select2({
                            data: result,
                            dropdownParent: $("#user-internal-procedure-modal-archive")
                        });

                        $("#folder-select-finished").select2({
                            data: result,
                            dropdownParent: $("#user-internal-procedure-modal-finish")
                        });
                    });
                }
            }
        },
        validate: {
            load: {
                create: function () {
                    private.validate.objects["internal-procedure-modal-create-form"] = $("#internal-procedure-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            internalProcedure.ajax.load.create(form, event);
                        }
                    });
                },
                reply: function () {
                    private.validate.objects["internal-procedure-modal-reply-form"] = $("#internal-procedure-modal-reply-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            internalProcedure.ajax.load.reply(form, event);
                        }
                    });
                },
                resend: function () {
                    private.validate.objects["internal-procedure-modal-resend-form"] = $("#internal-procedure-modal-resend-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            internalProcedure.ajax.load.resend(form, event);
                        }
                    });
                }
            },
            objects: {}
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                create: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["internal-procedure-recieved-ajax-create"] = $.ajax({
                        data: {
                            DependencyId: formElements["DependencyId"].value,
                            DocumentTypeId: formElements["DocumentTypeId"].value,
                            Subject: formElements["Subject"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            window.location.href = `/dependencia/tramites/internos/usuarios/editar/${data.id}`.proto().parseURL();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                reply: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["internal-procedure-ajax-reply"] = $.ajax({
                        data: {
                            DependencyId: formElements["DependencyId"].value,
                            InternalProcedureParentId: formElements["InternalProcedureParentId"].value,
                            Subject: formElements["Subject"].value,
                            DocumentTypeId: formElements["DocumentTypeId"].value,
                            UserInternalProcedureId: formElements["UserInternalProcedureId"].value,
                            AnswerType: 1
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });
                            var userId = $("#IPUserId").val();
                            var dependencyId = $("#IPDependencyId").val();
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            window.location.href = `/dependencia/tramites/internos/usuarios/editar/${data.id}?userId=${userId}&dependencyId=${dependencyId}`.proto().parseURL();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                resend: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-reply"] = $.ajax({
                        data: {
                            Content: formElements["Content"].value,
                            InternalProcedureParentId: formElements["InternalProcedureParentId"].value,
                            Subject: formElements["Subject"].value,
                            DependencyId: formElements["DependencyId"].value,
                            DocumentTypeId: formElements["DocumentTypeId"].value,
                            UserInternalProcedureId: formElements["UserInternalProcedureId"].value,
                            AnswerType: 2
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            window.location.href = `/dependencia/tramites/internos/usuarios/editar/${data.id}`.proto().parseURL();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                }
            }
        },
        init: function () {
            private.validate.load.create();
            private.validate.load.resend();
            private.validate.load.reply();
            private.select2.load.documentTypes();
            private.select2.load.userDependencies();
            private.select2.load.procedureType();
            private.select2.load.externalUsers.init();
            private.select2.load.externalProcedures.init();

            private.select2.load.procedureFolders();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    var createInternalProcedureForm = document.getElementById("internal-procedure-modal-create-form");

                    _app.modules.form.reset({
                        element: createInternalProcedureForm
                    });

                    var dependencyId = $("#internal-procedure-modal-create-form .dependency-select2")
                        .val($("#internal-procedure-modal-create-form .dependency-select2 option:first-child").val())
                        .trigger("change.select2").val();
                    var documentTypeId = $("#internal-procedure-modal-create-form .document-type-select2")
                        .val($("#internal-procedure-modal-create-form .document-type-select2 option:first-child").val())
                        .trigger("change.select2").val();
                    var documentTypeId = $("#internal-procedure-modal-create-form .document-type-select2")
                        .val($("#internal-procedure-modal-create-form .document-type-select2 option:first-child").val())
                        .trigger("change.select2").val();

                    $.ajax({
                        url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${dependencyId}&documentTypeId=${documentTypeId}`.proto().parseURL()
                    }).done(function (result) {
                        $("#internal-procedure-modal-create-form [name = 'Code']").val(result.code);
                        private.modal.objects["internal-procedure-modal-create"] = $("#internal-procedure-modal-create").modal("show");
                    });
                },
                reply: function (element, event, url, data) {
                    var internalProcedureModalReplyForm = document.getElementById("internal-procedure-modal-reply-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: internalProcedureModalReplyForm
                    });

                    _app.modules.form.fill({
                        element: internalProcedureModalReplyForm,
                        data: {
                            DependencyId: data.dependencyId,
                            IPDependencyId: data.internalProcedure.dependencyId,
                            IPUserId: data.internalProcedure.userId,
                            InternalProcedureParentId: data.internalProcedureId,
                            UserInternalProcedureId: data.id
                        }
                    });

                    var dependencyId = $("#internal-procedure-modal-reply-form #DependencyId").val();
                    var userInternalProcedureId = $("#internal-procedure-modal-reply-form #UserInternalProcedureId").val();
                    var documentTypeId = $("#internal-procedure-modal-reply-form .document-type-select2")
                        .val($("#internal-procedure-modal-reply-form .document-type-select2 option:first-child").val())
                        .trigger("change.select2").val();

                    $.ajax({
                        url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${dependencyId}&documentTypeId=${documentTypeId}&uId=${userInternalProcedureId}`.proto().parseURL()
                    }).done(function (result) {
                        $("#internal-procedure-modal-reply-form [name = 'Code']").val(result.code);

                        if (result.ipa != null && result.ipa != "00000000-0000-0000-0000-000000000000") {
                            window.location.href = `/dependencia/tramites/internos/usuarios/editar/${result.ipa}`.proto().parseURL();
                        }
                        else {
                            private.modal.objects["internal-procedure-modal-reply"] = $("#internal-procedure-modal-reply").modal("show");
                        }

                    });
                },
                resend: function (element, event, url, data) {
                    var internalProcedureModalResendForm = document.getElementById("internal-procedure-modal-resend-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: internalProcedureModalResendForm
                    });

                    _app.modules.form.fill({
                        element: internalProcedureModalResendForm,
                        data: {
                            Content: data.internalProcedure.content,
                            InternalProcedureParentId: data.internalProcedureId,
                            UserInternalProcedureId: data.id
                        }
                    });

                    var dependencyId = $("#internal-procedure-modal-resend-form .dependency-select2")
                        .val($("#internal-procedure-modal-resend-form .dependency-select2 option:first-child").val())
                        .trigger("change.select2").val();
                    var documentTypeId = $("#internal-procedure-modal-resend-form .document-type-select2")
                        .val($("#internal-procedure-modal-resend-form .document-type-select2 option:first-child").val())
                        .trigger("change.select2").val();

                    $.ajax({
                        url: `/dependencia/tramites/internos/codigos/ultimo/get?dependencyId=${dependencyId}&documentTypeId=${documentTypeId}`.proto().parseURL()
                    }).done(function (result) {
                        $("#internal-procedure-modal-resend-form [name = 'Code']").val(result.code);
                        private.modal.objects["internal-procedure-modal-resend"] = $("#internal-procedure-modal-resend").modal("show");
                    });
                }
            }
        },
        validate: {
            getObject: function (key) {
                return private.validate.objects[key];
            }
        }
    };
}());

var internalProcedureDraft = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["internal-procedure-draft-datatable-get"] = $("#internal-procedure-draft-datatable-get").DataTable({
                        ajax: {
                            url: "/dependencia/tramites/internos/borradores/datatable/get",
                            data: function (data) {
                                data.searchValue = $("#search-5").val();
                            }
                        },
                        columns: [
                            {
                                data: "subject",
                                title: "Asunto"
                            },
                            {
                                data: "code",
                                title: "Código"
                            },
                            {
                                data: "parsedCreatedAt",
                                title: "Fecha de Creación"
                            },
                            {
                                data: null,
                                title: "Opciones",
                                render: function (row) {
                                    var template = `
										<a class="btn btn-primary btn-sm m-btn m-btn--icon" title="Editar" href="${"/dependencia/tramites/internos/usuarios/editar".proto().parseURL()}/${row.id}"><span><i class="la la-edit"></i><span> Editar </span></span></a>
										<button class ="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only" title="Eliminar" onclick="internalProcedureDraft.swal.load.delete(this, event, '${"/dependencia/tramites/internos/eliminar/post".proto().parseURL()}', '${row.proto().encode()}')"><i class =\"la la-trash\"></i></button>
									`;
                                    //<a class="btn btn-brand btn-sm m-btn m-btn--icon" href="${"/dependencia/tramites/internos/usuarios/detalle".proto().parseURL()}/${row.id}"><span><i class="la la-eye"></i><span> Ver Detalle </span></span></a>
                                    //<a class ="btn btn-primary btn-sm m-btn m-btn--icon" onclick="internalProcedureDraft.modal.load.reply(this, event, '${row.proto().encode()}')"><span><i class ="la la-mail-reply"></i><span> Reenviar </span></span></a>
                                    return template;
                                }
                            }
                        ]
                    });
                }
            },
            objects: {}
        },
        modal: {
            load: {
                reply: function () {

                }
            }
        },
        swal: {
            objects: {}
        }
    };

    var events = {
        onSearch: function () {
            $("#search-5").doneTyping(function () {
                internalProcedureDraft.datatable.getObject("internal-procedure-draft-datatable-get").ajax.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                delete: function (data, url) {
                    private.ajax.objects["internal-procedure-draft-ajax-delete"] = $.ajax({
                        data: {
                            Id: data.id
                        },
                        type: "POST",
                        url: url
                    })
                        .always(function (data, textStatus, jqXHR) {
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            internalProcedureDraft.datatable.getObject("internal-procedure-draft-datatable-get").ajax.reload();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                }
            }
        },
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            private.datatable.load.get();
            events.init();
        },
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            load: {
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    private.swal.objects["internal-procedure-draft-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                internalProcedureDraft.ajax.load.delete(data, url);
                            });
                        },
                        title: _app.constants.swal.title.delete,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                }
            }
        }
    }
}());

var userInternalProcedureArchived = (function () {
    var private = {
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["user-internal-procedure-archived-datatable-get"] = $("#user-internal-procedure-archived-datatable-get").DataTable({
                        ajax: {
                            url: "/dependencia/tramites/internos/usuarios/archivados/datatable/get",
                            type: "GET",
                            data: function (data) {
                                data.status = $("#status-archived").val();
                                data.procedureFolderId = $("#folders-archived").val();
                                data.search = $("#search-4").val();
                                data.startDate = $("#start-date-archived").val();
                                data.endDate = $("#end-date-archived").val();
                            }
                        },
                        columns: [
                            {
                                data: null,
                                title: "Asunto",
                                render: function (row) {
                                    var render = "";

                                    if (row.internalProcedure.isTransparency) {
                                        render += `<span class="m--font-bold m--font-danger">`;
                                    }

                                    render += row.internalProcedure.subject;

                                    if (row.internalProcedure.isTransparency) {
                                        render += `</span>`;
                                    }

                                    return render;

                                }
                            },
                            
                            {
                                data: "dependency.name",
                                title: "Destinatario"
                            },
                            {
                                data: "internalProcedure.code",
                                title: "Código"
                            },
                            //{
                            //    field: "internalProcedure.duration",
                            //    title: "Duración",
                            //    template: function (row) {
                            //        var template = "";
                            //        template += row.internalProcedure.duration;
                            //        template += row.internalProcedure.duration !== 1 ? " días" : " día";

                            //        return template;
                            //    }
                            //},
                            {
                                data : null,
                                title: "Estado",
                                render: function (row) {
                                    var template = "";
                                    template += userInternalProcedureStatusValues[row.status];
                                    return template;
                                }
                            },
                            {
                                data: null,
                                title: "Fecha de Finalización",
                                render: function (row) {
                                    if (row.updatedAt == null)
                                        template = "-";
                                    else {
                                        var update = row.updatedAt;
                                        var createdAtDate = new Date(row.finishAt);
                                        var dateUtc = new Date(row.updatedAt).toUTCString();

                                        //var createdAtDuration = createdAtDate.proto().addDays(row.internalProcedure.duration);
                                        //var createdAtDurationDate = createdAtDuration.proto().toDate();
                                        //var date = new Date().proto().toDate();
                                        //var template = "";
                                        //template = "<span class=\"m--font-"
                                        //
                                        //if (createdAtDate < date) {
                                        //    template += "danger";
                                        //} else if (createdAtDate.valueOf() == date.valueOf()) {
                                        //    template += "warning";
                                        //} else {
                                        //    template += "success";
                                        //}
                                        //var date2 = new Date(row.finishAt).toLocaleDateString();
                                        //template += "\">";
                                        //template += date2;
                                        template = row.parsedUpdatedAt;
                                    }


                                    return template;
                                }
                            },
                            //{
                            //    field: "internalProcedure.parsedCreatedAt",
                            //    title: "Fecha de Creación"
                            //},
                            //{
                            //    field: "updateAt",
                            //    title: "Fecha de Recepción",
                            //    template: function (row) {
                            //        if (row.updatedAt == null)
                            //            template = "-";
                            //        else {
                            //            var update = row.updatedAt;
                            //            var createdAtDate = new Date(row.updatedAt);
                            //            //var createdAtDuration = createdAtDate.proto().addDays(row.internalProcedure.duration);
                            //            //var createdAtDurationDate = createdAtDuration.proto().toDate();
                            //            var date = new Date().proto().toDate();
                            //            var template = "";
                            //            template = "<span class=\"m--font-"
                            //
                            //            if (createdAtDate < date) {
                            //                template += "danger";
                            //            } else if (createdAtDate.valueOf() == date.valueOf()) {
                            //                template += "warning";
                            //            } else {
                            //                template += "success";
                            //            }
                            //
                            //            template += "\">";
                            //            template += moment(row.updatedAt, 'YYYY-MM-DD hh:mm:ss[.nnn]').format("DD/MM/YYYY HH:mm");
                            //            template += "</span>";
                            //        }
                            //
                            //
                            //        return template;
                            //    }
                            //},
                            {
                                data: null,
                                title: "Opciones",
                                render: function (row) {
                                    var template = `
										<a class="btn-ref-detail btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only btn-ref-detail" title="Detalle" href="${"/dependencia/tramites/internos/usuarios/detalle".proto().parseURL()}/${row.id}"><i class ="la la-eye"></i></a>
										 <button data-id="${row.id}" type='button' class="btn-roadmap-user-procedure btn btn-brand btn-sm m-btn m-btn--icon m-btn--icon-only" title="Hoja de Ruta"><i class="la la-sitemap"></i></button>
									`;
                                    //<button class="btn btn-success m-btn m-btn--icon btn-sm m-btn--icon-only" title="Restaurar" onclick="userInternalProcedure.modal.load.restore(this, event, '${" /dependencia / tramites / internos / usuarios / restaurar / post".proto().parseURL()}', '${row.proto().encode()}')" > <i class="la la-backward"></i></button>
                                    return template;
                                }
                            }
                        ]
                    });
                }
            },
            objects: {}
        },
        select2: {
            load: {
                dependency: function () {
                    $("#user-internal-procedure-archived-header-form .dependency-select2").on("select2:select", function (event) {
                        var data = $(this).select2('data')[0];
                        var userInternalProcedureArchivedDatatableGet = userInternalProcedureArchived.datatable.getObject("user-internal-procedure-archived-datatable-get");

                        //userInternalProcedureArchivedDatatableGet.setDataSourceParam("dependencyId", data.id);
                        userInternalProcedureArchivedDatatableGet.ajax.reload();
                    });
                }
            },
            objects: {}
        }
    };


    var select = {
        init: function () {
            this.status.init();
            this.procedureFolders.init();
        },
        status: {
            init: function () {
                $("#search-4").doneTyping(function () {
                    var data = $(this).val();
                    var userInternalProcedureSentDatatableGet = userInternalProcedureArchived.datatable.getObject("user-internal-procedure-archived-datatable-get");

                    //userInternalProcedureSentDatatableGet.setDataSourceParam("search", data);
                    //userInternalProcedureSentDatatableGet.load();

                    userInternalProcedureSentDatatableGet.ajax.reload();

                })

                $("#status-archived").select2({});

                $("#status-archived")
                    .on("change", function () {
                        private.datatable.objects["user-internal-procedure-archived-datatable-get"].ajax.reload();
                        //private.datatable.load.get();
                    }).select2({
                    });
            }
        },
        procedureFolders: {
            init: function () {
                $.ajax({
                    url: "/dependencia/tramites/internos/usuarios/archivadores/get".proto().parseURL()
                }).done(function (result) {
                    result.unshift({ id: _app.constants.guid.empty, text: "Todos" });
                    $("#folders-archived").select2({
                        data: result,
                        minimumResultsForSearch: 10,
                    });
                    $("#folders-archived")
                        .on("change", function () {
                            private.datatable.objects["user-internal-procedure-archived-datatable-get"].ajax.reload();
                            //private.datatable.load.get();
                        });
                });
            }
        }
    }

    var datepicker = {
        init: function () {
            $("#start-date-archived").datepicker();
            $("#end-date-archived").datepicker();

            $("#start-date-archived").on("change", function () {
                var userInternalProcedureArchivedDatatableGet = userInternalProcedureArchived.datatable.getObject("user-internal-procedure-archived-datatable-get");
                userInternalProcedureArchivedDatatableGet.ajax.reload();
            })

            $("#end-date-archived").on("change", function () {
                var userInternalProcedureArchivedDatatableGet = userInternalProcedureArchived.datatable.getObject("user-internal-procedure-archived-datatable-get");
                userInternalProcedureArchivedDatatableGet.ajax.reload();
            })
        }
    }

    return {
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            private.datatable.load.get();
            select.init();
            datepicker.init();
            //private.select2.load.dependency();
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        }
    };
}());

var userInternalProcedure = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        modal: {
            objects: {}
        },
        swal: {
            objects: {}
        },
        validate: {
            load: {
                accept: function () {
                    private.validate.objects["user-internal-procedure-modal-accept-form"] = $("#user-internal-procedure-modal-accept-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure.ajax.load.accept(form, event);
                        }
                    });
                },
                archive: function () {
                    private.validate.objects["user-internal-procedure-modal-archive-form"] = $("#user-internal-procedure-modal-archive-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure.ajax.load.archive(form, event);
                        }
                    });
                },
                deny: function () {
                    private.validate.objects["user-internal-procedure-modal-deny-form"] = $("#user-internal-procedure-modal-deny-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure.ajax.load.deny(form, event);
                        }
                    });
                },
                restore: function () {
                    private.validate.objects["user-internal-procedure-modal-restore-form"] = $("#user-internal-procedure-modal-restore-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure.ajax.load.restore(form, event);
                        }
                    });
                },
                finish: function () {
                    private.validate.objects["user-internal-procedure-modal-finish-form"] = $("#user-internal-procedure-modal-finish-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            userInternalProcedure.ajax.load.finish(form, event);
                        }
                    });
                }
            },
            objects: {}
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                accept: function (element, event) {
                    var formElements = element.elements;
                    var increasedDuration = formElements["IncreasedDuration"].value * 1;
                    //duration += increasedDuration != null ? increasedDuration : 0;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-accept"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Observation: formElements["Observation"].value,
                            "IncreasedDuration": increasedDuration
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            _app.modules.form.reset({
                                element: element
                            });

                            userInternalProcedure.modal.getObject("user-internal-procedure-modal-accept").modal("hide");
                            userInternalProcedureDispatched.datatable.getObject("user-internal-procedure-dispatched-datatable-get").ajax.reload();
                            userInternalProcedureRecieved.datatable.getObject("user-internal-procedure-recieved-datatable-get").ajax.reload();
                            userInternalProcedureSent.datatable.getObject("user-internal-procedure-sent-datatable-get").ajax.reload();
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                archive: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-archive"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Observation: formElements["Observation"].value,
                            FolderId: formElements["FolderId"].value,
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            userInternalProcedure.modal.getObject("user-internal-procedure-modal-archive").modal("hide");
                            userInternalProcedureArchived.datatable.getObject("user-internal-procedure-archived-datatable-get").ajax.reload();
                            userInternalProcedureRecieved.datatable.getObject("user-internal-procedure-recieved-datatable-get").ajax.reload();
                            userInternalProcedureSent.datatable.getObject("user-internal-procedure-sent-datatable-get").ajax.reload();
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                detailDate: function (element, event, data) {

                    $("#parsedCreatedAt").val("");
                    $("#updateAt").val("");
                    $("#duration").val("");
                    $("#finishAt").val("");
                    $("#observation").val("");
                    $("#passDay").text("");

                    data = data.proto().decode();
                    $("#internal-procedure-modal-detailDate").modal("show");

                    $("#parsedCreatedAt").val(data.parsedCreatedAt);
                    $("#updateAt").val(data.parsedUpdatedAt);
                    $("#duration").val(data.duration);
                    var datehour = new Date(data.parsedUpdatedAt);
                    var ampm = datehour.getHours() >= 12 ? 'PM' : 'AM';

                    $("#finishAt").val(data.parsedFinishAt);
                    $("#observation").val(data.observation);

                    var createdAtDate = new Date(data.finishAt);
                    var date = new Date().proto().toDate();

                    if (createdAtDate < date) {
                        $("#finishAt").css("color", "red");
                    }

                    //------------------------calcul dias pasados
                    //var update2 = row.finishAt.split("-");

                    //var curr_date = update2[0];
                    //var curr_month = update2[1]; //Months are zero based
                    //var curr_year = update2[2].split("T");
                    //var datetimte2 = curr_year[0] + "-" + curr_month + "-" + curr_date;
                    var createdAtDate2 = new Date(data.finishAt);

                    var date2 = new Date();
                    var rest = date2.getTime() - createdAtDate2.getTime();

                    template2 = Math.round(rest / (1000 * 60 * 60 * 24));
                    if (template2 > 0) {
                        if (template2 <= 1) {
                            template2 = "Venció hace " + template2 + " día";
                        }
                        else {
                            template2 = "Venció hace " + template2 + " días";
                        }
                    }
                    else if (template2 == 0) {
                        template2 = "Vence hoy";
                    }
                    else {
                        template2 = template2 * (-1);
                        if (template2 <= 1) {
                            template2 = "Vence en " + template2 + " día";
                        }
                        else {
                            template2 = "Vence en " + template2 + " días";
                        }
                    }

                    //-----------------------------
                    $("#passDay").text(template2);


                },
                finish: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    console.log(formElements["FolderId"].value);

                    private.ajax.objects["user-internal-procedure-ajax-finish"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Observation: formElements["Observation"].value,
                            FolderId: formElements["FolderId"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            userInternalProcedure.modal.getObject("user-internal-procedure-modal-finish").modal("hide");
                            userInternalProcedureArchived.datatable.getObject("user-internal-procedure-archived-datatable-get").ajax.reload();
                            userInternalProcedureRecieved.datatable.getObject("user-internal-procedure-recieved-datatable-get").ajax.reload();
                            userInternalProcedureSent.datatable.getObject("user-internal-procedure-sent-datatable-get").ajax.reload();
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                deny: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-deny"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Observation: formElements["Observation"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            userInternalProcedure.modal.getObject("user-internal-procedure-modal-deny").modal("hide");
                            userInternalProcedureRecieved.datatable.getObject("user-internal-procedure-recieved-datatable-get").ajax.reload();
                            userInternalProcedureSent.datatable.getObject("user-internal-procedure-sent-datatable-get").ajax.reload();
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                restore: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["user-internal-procedure-ajax-restore"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Observation: formElements["Observation"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                            swal.close();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            userInternalProcedure.modal.getObject("user-internal-procedure-modal-restore").modal("hide");
                            userInternalProcedureArchived.datatable.getObject("user-internal-procedure-archived-datatable-get").ajax.reload();
                            userInternalProcedureRecieved.datatable.getObject("user-internal-procedure-recieved-datatable-get").ajax.reload();
                            userInternalProcedureSent.datatable.getObject("user-internal-procedure-sent-datatable-get").ajax.reload();
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            var responseText = jqXHR.responseText;

                            if (responseText != "" && jqXHR.status == 400) {
                                toastr.error(responseText, _app.constants.toastr.title.error);
                            } else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                },
                denyobservation: function (element, event, data) {

                    $("#observationdeny").val("");

                    data = data.proto().decode();
                    $("#internal-procedure-modal-denyobservation").modal("show");

                    $("#observationdeny").val(data.observation);

                },
            }
        },
        init: function () {
            private.validate.load.accept();
            private.validate.load.archive();
            private.validate.load.deny();
            private.validate.load.finish();
            private.validate.load.restore();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                accept: function (element, event, url, data) {
                    var userInternalProcedureModalAcceptForm = document.getElementById("user-internal-procedure-modal-accept-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalAcceptForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalAcceptForm,
                        data: {
                            Id: data.id,
                            "InternalProcedureViewModel.Duration": data.internalProcedure.duration
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-accept"] = $("#user-internal-procedure-modal-accept").modal("show");
                },
                archive: function (element, event, url, data) {
                    var userInternalProcedureModalArchiveForm = document.getElementById("user-internal-procedure-modal-archive-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalArchiveForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalArchiveForm,
                        data: {
                            Id: data.id
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-archive"] = $("#user-internal-procedure-modal-archive").modal("show");
                },
                finish: function (element, event, url, data) {
                    var userInternalProcedureModalFinishForm = document.getElementById("user-internal-procedure-modal-finish-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalFinishForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalFinishForm,
                        data: {
                            Id: data.id
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-finish"] = $("#user-internal-procedure-modal-finish").modal("show");
                },
                deny: function (element, event, url, data) {
                    var userInternalProcedureModalDenyForm = document.getElementById("user-internal-procedure-modal-deny-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalDenyForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalDenyForm,
                        data: {
                            Id: data.id
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-deny"] = $("#user-internal-procedure-modal-deny").modal("show");
                },
                restore: function (element, event, url, data) {
                    var userInternalProcedureModalRestoreForm = document.getElementById("user-internal-procedure-modal-restore-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: userInternalProcedureModalRestoreForm
                    });

                    _app.modules.form.fill({
                        element: userInternalProcedureModalRestoreForm,
                        data: {
                            Id: data.id
                        }
                    });

                    private.modal.objects["user-internal-procedure-modal-restore"] = $("#user-internal-procedure-modal-restore").modal("show");
                }
            }
        },
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            load: {
                accept: function (element, event) {
                    var formElements = element.elements;

                    private.swal.objects["user-internal-procedure-swal-accept"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userInternalProcedure.ajax.load.accept(element, event);
                            });
                        },
                        title: `¿Desea aceptar el trámite "${formElements["Subject"].value}?"`,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                },
                archive: function (element, event) {
                    var formElements = element.elements;

                    private.swal.objects["user-internal-procedure-swal-archive"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userInternalProcedure.ajax.load.archive(element, event);
                            });
                        },
                        title: `¿Desea archivar el trámite "${formElements["Subject"].value}?"`,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                },
                deny: function (element, event) {
                    var formElements = element.elements;

                    private.swal.objects["user-internal-procedure-swal-deny"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userInternalProcedure.ajax.load.deny(element, event);
                            });
                        },
                        title: `¿Desea denegar el trámite "${formElements["Subject"].value}?"`,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                },
                restore: function (element, event) {
                    var formElements = element.elements;

                    private.swal.objects["user-internal-procedure-swal-restore"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                userInternalProcedure.ajax.load.restore(element, event);
                            });
                        },
                        title: `¿Desea restaurar el trámite "${formElements["Subject"].value}?"`,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    });
                }
            }
        },
        validate: {
            getObject: function (key) {
                return private.validate.objects[key];
            }
        }
    };
})();

var userInternalProcedureDispatched = (function () {
    var private = {
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["user-internal-procedure-dispatched-datatable-get"] = $("#user-internal-procedure-dispatched-datatable-get").DataTable({
                        ajax: {
                            url: "/dependencia/tramites/internos/usuarios/despachados/datatable/get",
                            data: function (data) {
                                data.search = $("#search-2").val();
                            }
                        },
                        //data: {
                        //    source: {
                        //        read: {
                        //            method: "GET",
                        //            url: "/dependencia/tramites/internos/usuarios/despachados/get".proto().parseURL(),
                        //        },
                        //    },
                        //},
                        columns: [
                            {
                                //data: "internalProcedure.subject",
                                data: null,
                                title: "Asunto",
                                render: function (row) {
                                    var render = "";

                                    if (row.internalProcedure.isTransparency) {
                                        render += `<span class="m--font-bold m--font-danger">`;
                                    }

                                    render += row.internalProcedure.subject;

                                    if (row.internalProcedure.isTransparency) {
                                        render += `</span>`;
                                    }

                                    return render;
                                }
                            },
                            {
                                //field: "internalProcedure.priority",
                                data: null,
                                title: "Prioridad",
                                render: function (row) {
                                    var template = "";
                                    template += internalProcedurePrioritiesValues[row.internalProcedure.priority];

                                    return template;
                                }
                            },
                            {
                                data: "dependency.name",
                                title: "Destinatario"
                            },
                            {
                                data: "internalProcedure.code",
                                title: "Código"
                            },
                            //{
                            //    field: "internalProcedure.duration",
                            //    title: "Duración",
                            //    template: function (row) {
                            //        var template = "";
                            //        template += row.internalProcedure.duration;
                            //        template += row.internalProcedure.duration !== 1 ? " días" : " día";

                            //        return template;
                            //    }
                            //},
                            {
                                data: null,
                                //data: "internalProcedure.parsedCreatedAt",
                                title: "Fecha de Creación",
                                render: function (row) {
                                    var createdAtDate = new Date(row.internalProcedure.createdAt);
                                    var createdAtDuration = createdAtDate.proto().addDays(row.internalProcedure.duration);
                                    var createdAtDurationDate = createdAtDuration.proto().toDate();
                                    var date = new Date().proto().toDate();
                                    var template = "";
                                    template = "<span class=\"m--font-"

                                    if (createdAtDurationDate < date) {
                                        template += "danger";
                                    } else if (createdAtDurationDate.valueOf() == date.valueOf()) {
                                        template += "warning";
                                    } else {
                                        template += "success";
                                    }

                                    template += "\">";
                                    template += row.internalProcedure.parsedCreatedAt;
                                    template += "</span>";

                                    return template;
                                }
                            },
                            {
                                data: "parsedCreatedAt",
                                title: "Fecha de Envío"
                            },
                            {
                                data: null,
                                //data: "options",
                                title: "Opciones",
                                render: function (row) {
                                    var template = `
										<a class ="btn-ref-detail btn btn-primary btn-sm m-btn m-btn--icon" title="Detalle" href="${"/dependencia/tramites/internos/usuarios/detalle".proto().parseURL()}/${row.id}"><span><i class ="la la-eye"></i><span> Detalle </span></span></a>
												 <button data-id="${row.id}" type='button' class="btn-roadmap-user-procedure btn btn-brand btn-sm m-btn m-btn--icon m-btn--icon-only" title="Hoja de Ruta"><i class="la la-sitemap"></i></button>

									`;

                                    return template;
                                }
                            }
                        ],

                    });
                }
            },
            objects: {}
        },
        select2: {
            load: {
                dependency: function () {
                    $("#user-internal-procedure-dispatched-header-form .dependency-select2").on("select2:select", function (event) {
                        var data = $(this).select2('data')[0];
                        var userInternalProcedureSentDatatableGet = userInternalProcedureSent.datatable.getObject("user-internal-procedure-dispatched-datatable-get");
                        userInternalProcedureSentDatatableGet.ajax.reload();
                    });

                    $("#search-2").doneTyping(function () {
                        var data = $(this).val();
                        var userInternalProcedureDispatchedDatatableGet = userInternalProcedureDispatched.datatable.getObject("user-internal-procedure-dispatched-datatable-get");
                        userInternalProcedureDispatchedDatatableGet.ajax.reload();
                    })
                }
            },
            objects: {}
        }
    };

    return {
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            private.datatable.load.get();
            private.select2.load.dependency();
        }
    };
}());

var userInternalProcedureRecieved = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["user-internal-procedure-recieved-datatable-get"] = $("#user-internal-procedure-recieved-datatable-get").DataTable({
                        ajax: {
                            url: "/dependencia/tramites/internos/usuarios/recibidos/datatable/get",
                            data: function (data) {
                                delete data.columns;
                                data.status = $("#status").val();
                                data.search = $("#search").val();
                            }
                        },
                        columns: [
                            {
                                data: null,
                                title: "",
                                render: function (row) {
                                    var template = "";
                                    if (row.status == userInternalProceduresStatusIndices["DISPATCHED"]) {
                                        template += `<label class="m-checkbox m-checkbox--single m-checkbox--solid m-checkbox--brand"><input type="checkbox" class="m-checkable input_cbx_recived_datatable" data-id="${row.id}"><span></span></label>`;
                                    } else {
                                        template += "-";
                                    }

                                    return template;
                                }
                            },
                            {
                                //data: "internalProcedure.subject",
                                data: null,
                                title: "Asunto",
                                render: function (row) {
                                    var render = "";

                                    if (row.internalProcedure.isTransparency) {
                                        render += `<span class="m--font-bold m--font-danger">`;
                                    }

                                    render += row.internalProcedure.subject;

                                    if (row.internalProcedure.isTransparency) {
                                        render += `</span>`;
                                    }
                                    return render;
                                }
                            },
                            {
                                //data: "internalProcedure.priority",
                                data: null,
                                title: "Prioridad",
                                render: function (row) {
                                    var template = "";
                                    template += internalProcedurePrioritiesValues[row.internalProcedure.priority];
                                    return template;
                                }
                            },
                            //{
                            //    data: "internalProcedure.user.fullName",
                            //    title: "Remitente",
                            //},
                            {
                                data: "internalProcedure.dependency.name",
                                title: "Remitente",
                            },
                            {
                                data: "internalProcedure.code",
                                title: "Código",
                            },
                            {
                                data: "userExternalProcedureCode",
                                title: "Código del Trámite Externo",
                            },
                            {
                                data: null,
                                title: "Estado",
                                render: function (row) {
                                    var template = "";
                                    template += userInternalProcedureStatusValues[row.status];
                                    return template;
                                }
                            },
                            {
                                data: "parsedCreatedAt",
                                title: "Fecha de Derivación",
                            },
                            {
                                //data: "updateAt",
                                data: null,
                                title: "Fecha de Recepción",
                                render: function (row) {
                                    if (row.updatedAt == null)
                                        template = "-";
                                    else {
                                        var update = row.updatedAt;
                                        var createdAtDate = new Date(row.finishAt);
                                        var dateUtc = new Date(row.updatedAt).toUTCString();

                                        //var createdAtDuration = createdAtDate.proto().addDays(row.internalProcedure.duration);
                                        //var createdAtDurationDate = createdAtDuration.proto().toDate();
                                        var date = new Date().proto().toDate();


                                        var template2 = "";
                                        //------------------------calcul dias pasados
                                        if (row.finishAt != null) {
                                            //var update2 = row.finishAt.split("-");

                                            //var curr_date = update2[0];
                                            //var curr_month = update2[1]; //Months are zero based
                                            //var curr_year = update2[2].split("T");
                                            //var datetimte2 = curr_year[0] + "-" + curr_month + "-" + curr_date;
                                            var createdAtDate2 = new Date(row.finishAt);

                                            var date2 = new Date();
                                            var rest = date2.getTime() - createdAtDate2.getTime();

                                            template2 = Math.round(rest / (1000 * 60 * 60 * 24));
                                            if (template2 > 0) {
                                                if (template2 <= 1) {
                                                    template2 = "Venció hace " + template2 + " día";
                                                }
                                                else {
                                                    template2 = "Venció hace " + template2 + " días";
                                                }
                                            }
                                            else if (template2 == 0) {
                                                template2 = "Vence hoy";
                                            }
                                            else {
                                                template2 = template2 * (-1);
                                                if (template2 <= 1) {
                                                    template2 = "Vence en " + template2 + " día";
                                                }
                                                else {
                                                    template2 = "Vence en " + template2 + " días";
                                                }
                                            }

                                            //-----------------------------
                                        }



                                        var template = "";
                                        template = `<span title="${template2}" class=\"m--font-`

                                        if (createdAtDate < date) {
                                            template += "danger";
                                        } else if (createdAtDate.valueOf() == date.valueOf()) {
                                            template += "warning";
                                        } else {
                                            template += "success";
                                        }

                                        var date2 = row.parsedUpdatedAt;
                                        template += "\">";
                                        template += date2
                                        template += `  </span> <a class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only" title="Detalle" onclick="userInternalProcedure.ajax.load.detailDate(this, event, '${row.proto().encode()}')"><i class="la la-eye" style="color:white;"></i></a>`;
                                    }


                                    return template;
                                }
                            },
                            {
                                //data: "options",
                                data: null,
                                title: "Opciones",
                                render: function (row) {

                                    var template = `
										<a class="btn-ref-detail btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only" title="Detalle" href="${"/dependencia/tramites/internos/usuarios/detalle".proto().parseURL()}/${row.id}"><i class="la la-eye"></i></a>
										<button data-id="${row.id}" type='button' class="btn-roadmap-user-procedure btn btn-brand btn-sm m-btn m-btn--icon m-btn--icon-only" title="Hoja de Ruta"><i class="la la-sitemap"></i></button>`

                                    if (row.status == userInternalProceduresStatusIndices["NOT_APPLICABLE"] || row.status == userInternalProceduresStatusIndices["DERIVED"]) {
                                        template += ` 
                                        <a class="btn btn-light btn-sm m-btn m-btn--icon m-btn--icon-only" style="background-color:aliceblue;" title="Observación" onclick="userInternalProcedure.ajax.load.denyobservation(this, event, '${row.proto().encode()}')"><i class="la la-archive"></i></a>`

                                        return template;
                                    }
                                    else {
                                        template += ` 
                                        <span class="dropdown">
											<a href="#" title="Opciones" class="btn m-btn m-btn--hover-brand m-btn--icon m-btn--icon-only m-btn--pill" data-toggle="dropdown" aria-expanded="true">
												<i class="la la-ellipsis-h"></i>
											</a>
											<div class ="dropdown-menu dropdown-menu-right">
                                           `;
                                        if (row.status == userInternalProceduresStatusIndices["DISPATCHED"]) {
                                            template += `   
											<a class ="dropdown-item" href="#" title="Aceptar" onclick="userInternalProcedure.modal.load.accept(this, event, '${"/dependencia/tramites/internos/usuarios/aceptar/post".proto().parseURL()}', '${row.proto().encode()}')">
												<span><i class ="la la-check"></i><span>Aceptar</span></span>
											</a>
											<a class ="dropdown-item" href="#" title="Rechazar" onclick="userInternalProcedure.modal.load.deny(this, event, '${"/dependencia/tramites/internos/usuarios/denegar/post".proto().parseURL()}', '${row.proto().encode()}')">
												<span><i class ="la la-remove"></i><span>Denegar</span></span>
											</a>
										`;
                                        } else if (row.status == userInternalProceduresStatusIndices["ACCEPTED"]) {

                                            template += `
												<a class ="dropdown-item" href="#" title="Responder" onclick="internalProcedure.modal.load.reply(this, event, '${"/dependencia/tramites/internos/crear/post".proto().parseURL()}', '${row.proto().encode()}')">
													<span><i class ="la la-mail-reply"></i><span>Responder</span></span>
												</a>
												<a class ="dropdown-item" href="#" title="Reenviar" onclick="internalProcedure.modal.load.resend(this, event, '${"/dependencia/tramites/internos/crear/post".proto().parseURL()}', '${row.proto().encode()}')">
													<span><i class ="la la-paper-plane-o"></i><span>Reenviar</span></span>
												</a>

												<a class ="dropdown-item" href="#" title="Archivar" onclick="userInternalProcedure.modal.load.archive(this, event, '${"/dependencia/tramites/internos/usuarios/archivar/post".proto().parseURL()}', '${row.proto().encode()}')">
													<span><i class ="la la-archive"></i><span>Archivar</span></span>
												</a>
												<a class ="dropdown-item" href="#" title="Finalizar" onclick="userInternalProcedure.modal.load.finish(this, event, '${"/dependencia/tramites/internos/usuarios/finalizar/post".proto().parseURL()}', '${row.proto().encode()}')">
													<span><i class ="la la-tasks"></i><span>Finalizar</span></span>
												</a>
										`;
                                        }
                                    }
                                    template += `</div></span>`;
                                    return template;
                                }
                            }
                        ]
                    });
                }
            },
            objects: {}
        },
        select2: {
            load: {
                user: function () {
                    $("#user-internal-procedure-recieved-header-form .user-select2").on("select2:select", function (event) {
                        var data = $(this).select2('data')[0];
                        var userInternalProcedureRecievedDatatableGet = userInternalProcedureRecieved.datatable.getObject("user-internal-procedure-recieved-datatable-get");
                        userInternalProcedureRecievedDatatableGet.ajax.reload();
                    });

                    $("#search").doneTyping(function () {
                        var data = $(this).val();
                        var userInternalProcedureRecievedDatatableGet = userInternalProcedureRecieved.datatable.getObject("user-internal-procedure-recieved-datatable-get");
                        userInternalProcedureRecievedDatatableGet.ajax.reload();
                    })
                }
            },
            objects: {}
        }
    };

    var select = {
        init: function () {
            this.status.init();
        },
        status: {
            init: function () {
                $(".status-select2").select2({});

                $(".status-select2")
                    .on("change", function () {
                        private.datatable.objects["user-internal-procedure-recieved-datatable-get"].ajax.reload();
                    }).select2({
                    });
            }
        }
    }

    var events = {
        init: function () {
            $("#user-internal-procedure-recieved-datatable-get").on("change", ".input_cbx_recived_datatable", function () {
                var checks = $(".input_cbx_recived_datatable:checked");

                var selected = [];

                $.each(checks, function (key, value) {
                    selected.push($(value).data("id"));
                })

                if (selected.length) {
                    $("#btn_accept_block").removeClass("d-none");
                } else {
                    $("#btn_accept_block").addClass("d-none");
                }
            })

            $("#btn_accept_block").on("click", function () {
                var $btn = $(this);
                $btn.addLoader();
                var checks = $(".input_cbx_recived_datatable:checked");

                var selected = [];

                $.each(checks, function (key, value) {
                    selected.push($(value).data("id"));
                })

                $.ajax({
                    url: `/dependencia/tramites/internos/usuarios/aceptar-bloque/post`,
                    type: "POST",
                    data: {
                        ids: selected
                    }
                })
                    .done(function () {
                        private.datatable.objects["user-internal-procedure-recieved-datatable-get"].ajax.reload();
                    })
                    .fail(function (e) {
                        toastr.error(e.responseText, "Error!")
                    })
                    .always(function () {
                        $("#btn_accept_block").addClass("d-none");
                        $btn.removeLoader();
                    })
            })
        }
    }

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                dependency: function () {
                    private.ajax.objects["user-internal-procedure-recieved-ajax-dependency"] = $.ajax({
                        type: "GET",
                        url: "/dependencia/dependencias/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $("#user-internal-procedure-sent-header-form .dependency-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    name: "name",
                                    nullable: true
                                });

                                var jQueryElementModalParent = jQueryElement.parents(".modal");
                                var select2Options = {};

                                if (jQueryElementModalParent.length > 0) {
                                    select2Options.dropdownParent = jQueryElementModalParent;
                                }

                                jQueryElement.select2(select2Options);
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                documentType: function () {
                    private.ajax.objects["user-internal-procedure-recieved-ajax-document-type"] = $.ajax({
                        type: "GET",
                        url: "/dependencia/documentos/tipos/select2/2/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $("#user-internal-procedure-modal-create-form .document-type-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element
                                });

                                var jQueryElementModalParent = jQueryElement.parents(".modal");
                                var select2Options = {};

                                if (jQueryElementModalParent.length > 0) {
                                    select2Options.dropdownParent = jQueryElementModalParent;
                                }

                                jQueryElement.select2(select2Options);
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                user: function () {
                    private.ajax.objects["user-internal-procedure-recieved-ajax-user"] = $.ajax({
                        type: "GET",
                        url: "/dependencia/usuarios/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $("#user-internal-procedure-recieved-header-form .user-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    name: "fullName",
                                    nullable: true
                                });

                                var jQueryElementModalParent = jQueryElement.parents(".modal");
                                var select2Options = {};

                                if (jQueryElementModalParent.length > 0) {
                                    select2Options.dropdownParent = jQueryElementModalParent;
                                }

                                jQueryElement.select2(select2Options);
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                userDependency: function () {
                    private.ajax.objects["user-internal-procedure-recieved-ajax-user-dependency"] = $.ajax({
                        type: "GET",
                        url: "/dependencia/dependencias/usuarios/usuarios/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $("#user-internal-procedure-modal-create-form .dependency-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    name: function (dataRow) {
                                        return `${dataRow.dependency.name} - ${dataRow.dependency.acronym}`;
                                    },
                                    value: "dependencyId"
                                });

                                var jQueryElementModalParent = jQueryElement.parents(".modal");
                                var select2Options = {};

                                if (jQueryElementModalParent.length > 0) {
                                    select2Options.dropdownParent = jQueryElementModalParent;
                                }

                                jQueryElement.select2(select2Options);
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                }
            }
        },
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        events: {
            init: function () {

            }
        },
        init: function () {
            private.datatable.load.get();
            private.select2.load.user();
            events.init();
            select.init();
            //userInternalProcedureRecieved.ajax.load.documentType();
            //userInternalProcedureRecieved.ajax.load.user();
            //userInternalProcedureRecieved.ajax.load.userDependency();
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        }
    };
}());

var userInternalProcedureSent = (function () {
    var private = {
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["user-internal-procedure-sent-datatable-get"] = $("#user-internal-procedure-sent-datatable-get").DataTable({
                        ajax: {
                            url: "/dependencia/tramites/internos/usuarios/aceptados/datatable/get",
                            data: function (data) {
                                data.search = $("#search-3").val();
                            }
                        },
                        columns: [
                            {
                                //data: "internalProcedure.subject",
                                data: null,
                                title: "Asunto",
                                render: function (row) {
                                    var render = "";

                                    if (row.internalProcedure.isTransparency) {
                                        render += `<span class="m--font-bold m--font-danger">`;
                                    }

                                    render += row.internalProcedure.subject;

                                    if (row.internalProcedure.isTransparency) {
                                        render += `</span>`;
                                    }



                                    return render;
                                }
                            },
                            {
                                //data: "internalProcedure.priority",
                                data: null,
                                title: "Prioridad",
                                render: function (data, type, row, meta) {
                                    var template = "";
                                    template += internalProcedurePrioritiesValues[data.internalProcedure.priority];


                                    if (data.status == 4) {
                                        $("#user-internal-procedure-sent-datatable-get tr[data-row='" + meta + "']").addClass("not-applicable");
                                    }

                                    return template;
                                }
                            },
                            {
                                data: "dependency.name",
                                title: "Destinatario"
                            },
                            {
                                data: "internalProcedure.code",
                                title: "Código"
                            },
                            //{
                            //    field: "internalProcedure.duration",
                            //    title: "Duración",
                            //    template: function (row) {
                            //        var template = "";
                            //        template += row.internalProcedure.duration;
                            //        template += row.internalProcedure.duration !== 1 ? " días" : " día";

                            //        return template;
                            //    }
                            //},
                            {
                                data: null,
                                //data: "internalProcedure.parsedCreatedAt",
                                title: "Fecha de Creación",
                                render: function (row) {
                                    var createdAtDate = new Date(row.internalProcedure.createdAt);
                                    var createdAtDuration = createdAtDate.proto().addDays(row.internalProcedure.duration);
                                    var createdAtDurationDate = createdAtDuration.proto().toDate();
                                    var date = new Date().proto().toDate();
                                    var template = "";
                                    template = "<span class=\"m--font-"

                                    if (createdAtDurationDate < date) {
                                        template += "danger";
                                    } else if (createdAtDurationDate.valueOf() == date.valueOf()) {
                                        template += "warning";
                                    } else {
                                        template += "success";
                                    }

                                    template += "\">";
                                    template += row.internalProcedure.parsedCreatedAt;
                                    template += "</span>";

                                    return template;
                                }
                            },
                            {
                                data: "parsedCreatedAt",
                                title: "Fecha de Envío"
                            },
                            {
                                data: null,
                                //data: "options",
                                title: "Opciones",
                                render: function (row) {
                                    var template = `
										<a class ="btn-ref-detail btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only" title="Detalle" href="${"/dependencia/tramites/internos/usuarios/detalle".proto().parseURL()}/${row.id}"><i class ="la la-eye"></i></a>
												
										 <button data-id="${row.id}" type='button' class="btn-roadmap-user-procedure btn btn-brand btn-sm m-btn m-btn--icon m-btn--icon-only" title="Hoja de Ruta"><i class="la la-sitemap"></i></button>

									`;

                                    /*if (row.status == userInternalProceduresStatusIndices["ARCHIVED"]) {
                                        template += `
                                            <button class="btn btn-info m-btn m-btn--icon btn-sm m-btn--icon-only" onclick="userInternalProcedureDerivation.modal.load.restore(this, event, '${"/dependencia/tramites/internos/usuarios/restaurar/post".proto().parseURL()}', '${row.proto().encode()}')"><i class="la la-undo"></i></button>
                                        `;
                                    }*/

                                    return template;
                                }
                            }
                        ],
                        //createdRow: function (row, data, dataIndex) {
                        //    if (data.status == 4) {
                        //        $(row).addClass("disapproved-course");
                        //    }
                        //}
                    });
                }
            },
            objects: {}
        },
        select2: {
            load: {
                dependency: function () {
                    //$("#user-internal-procedure-sent-header-form .dependency-select2").on("select2:select", function (event) {
                    //    var data = $(this).select2('data')[0];
                    //    var userInternalProcedureSentDatatableGet = userInternalProcedureSent.datatable.getObject("user-internal-procedure-sent-datatable-get");

                    //    userInternalProcedureSentDatatableGet.setDataSourceParam("dependencyId", data.id);
                    //    userInternalProcedureSentDatatableGet.load();
                    //});

                    $("#search-3").doneTyping(function () {
                        var data = $(this).val();
                        var userInternalProcedureSentDatatableGet = userInternalProcedureSent.datatable.getObject("user-internal-procedure-sent-datatable-get");
                        userInternalProcedureSentDatatableGet.ajax.reload();
                        //userInternalProcedureSentDatatableGet.setDataSourceParam("search", data);
                        //userInternalProcedureSentDatatableGet.load();
                    })
                }
            },
            objects: {}
        }
    };

    return {
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            private.datatable.load.get();
            private.select2.load.dependency();
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        }
    };
}());

var tabUs = {
    init: function () {
        this.tab.init();
    },
    tab: {
        init: function () {
            var tab = $("#us-tab-value").val();

            switch (parseInt(tab)) {
                case 1:
                    $("#us-tab-1").addClass('nav-link m-tabs__link active');
                    $("#user-internal-procedure-tab-1").addClass('tab-pane active');
                    break;
                case 2:
                    $("#us-tab-2").addClass('nav-link m-tabs__link active');
                    $("#user-internal-procedure-tab-2").addClass('tab-pane active');
                    break;
                case 3:
                    $("#us-tab-3").addClass('nav-link m-tabs__link active');
                    $("#user-internal-procedure-tab-3").addClass('tab-pane active');
                    break;
                case 4:
                    $("#us-tab-4").addClass('nav-link m-tabs__link active');
                    $("#user-internal-procedure-tab-4").addClass('tab-pane active');
                    break;
                case 5:
                    $("#us-tab-5").addClass('nav-link m-tabs__link active');
                    $("#user-internal-procedure-tab-5").addClass('tab-pane active');
                    break;
                default:
                    $("#us-tab-1").addClass('nav-link m-tabs__link active');
                    $("#user-internal-procedure-tab-1").addClass('tab-pane active');
            }
        }
    }
};

var roadMap = (function () {
    var CurrentUserProcedureId = null;

    var events = {
        onShowRoadMap: function () {
            $(".m-content").on("click", ".btn-roadmap-user-procedure", function () {
                CurrentUserProcedureId = $(this).data("id");
                datatable.roadMap.reload();
                $("#roadmap_modal").modal("show");
            })
        },
        init: function () {
            this.onShowRoadMap();
        }
    }

    var datatable = {
        roadMap: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: ``
                        }
                    }
                },
                columns: [
                    {
                        field: "from",
                        title: "Remite",
                        template: function (row) {
                            return `${row.fromdependency}`;
                        }
                    },
                    {
                        field: "to",
                        title: "Para",
                        template: function (row) {
                            return `${row.todependency}`;

                        }
                    },
                    {
                        field: "date",
                        title: "Fecha Envío"
                    },
                    {
                        field: "observation",
                        title: "Observación"
                    },
                    {
                        field: "status",
                        title: "Estado"
                    }
                ]
            },
            reload: function () {
                if (datatable.roadMap.object != null) {
                    datatable.roadMap.object.destroy();
                }
                datatable.roadMap.options.data.source.read.url = `/dependencia/tramites/internos/usuarios/hojaruta/avanzado/get?id=${CurrentUserProcedureId}&sd=${$("#RoadMap_StartStringDate").val()}&ed=${$("#RoadMap_EndStringDate").val()}`;
                datatable.roadMap.object = $("#roadmap_datatable").mDatatable(datatable.roadMap.options);
            }
        }
    }

    var datepicker = {
        init: function () {
            $("#RoadMap_EndStringDate").datepicker();

            $("#RoadMap_EndStringDate").on("change", function () {
                datatable.roadMap.reload();
            });

            $("#RoadMap_StartStringDate").datepicker();

            $("#RoadMap_StartStringDate").on("change", function () {
                datatable.roadMap.reload();
            });
        }
    }

    var modal = {
        init: function () {
            $('#roadmap_modal').on('hidden.bs.modal', function (e) {
                $("#RoadMap_EndStringDate").val(null);
                $("#RoadMap_StartStringDate").val(null);
            })
        }
    }

    return {
        init: function () {
            events.init();
            datepicker.init();
            modal.init();
        }
    }
}());

$(function () {
    tabUs.init();
    internalProcedure.init();
    internalProcedureDraft.init();
    userInternalProcedure.init();
    userInternalProcedureArchived.init();
    userInternalProcedureDispatched.init();
    userInternalProcedureRecieved.init();
    userInternalProcedureSent.init();
    roadMap.init();

    $(".m-portlet--tabs").on("click", ".btn-ref-detail", function () {
        mApp.block("body", {
            message: "Cargando información..."
        });
    })

    $(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
        //internalProcedureDraft.datatable.getObject("internal-procedure-draft-datatable-get").adjustCellsWidth();
        //userInternalProcedureArchived.datatable.getObject("user-internal-procedure-archived-datatable-get").adjustCellsWidth();
        //userInternalProcedureDispatched.datatable.getObject("user-internal-procedure-dispatched-datatable-get").adjustCellsWidth();
        //userInternalProcedureRecieved.datatable.getObject("user-internal-procedure-recieved-datatable-get").adjustCellsWidth();
        //userInternalProcedureSent.datatable.getObject("user-internal-procedure-sent-datatable-get").adjustCellsWidth();
    });

    $(".input-summernote").summernote({
        height: 250,
        toolbar: [
            ['style', ['bold', 'italic', 'underline']],
            ['fontsize', ['fontsize']],
            ['color', ['color']],
            ['para', ['ul', 'ol', 'paragraph']],
            ['height', ['height']]
        ]
    });
});
