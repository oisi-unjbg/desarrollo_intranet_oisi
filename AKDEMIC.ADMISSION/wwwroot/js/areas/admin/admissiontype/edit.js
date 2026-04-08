var SurveyTable = function () {
    var datatable;
    var formEdit = null;
    var options = {
        ajax: {
            url: ("/admin/tipos-admision/requisitos/get/" + $("#Id").val()).proto().parseURL(),
        },
        serverSide: false,
        pageLength: 10,
        columns: [
            {
                data: "name",
                title: "Nombre"
            },
            {
                data: null,
                title: "Es opcional",
                render: function (row) {
                    var status = {
                        "true": { "title": "Opcional", "class": " m-badge--success" },
                        "false": { "title": "Obligatorio", "class": " m-badge--metal" }
                    };
                    return '<span class="m-badge ' + status[row.isOptional.toString()].class + ' m-badge--wide">' + status[row.isOptional.toString()].title + "</span>";
                }
            },
            {
                data: null,
                title: "Opciones",
                render: function (row) {
                    return '<button class="btn btn-info btn-sm m-btn m-btn--icon edit" data-id="' + row.id + '"><span><i class="la la-edit"></i><span> Editar</span></span></button>' +
                        ' <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="' + row.id + '"><i class="la la-trash"></i></button>';
                }
            }
        ]
    };
    var events = {
        addRequirement: function () {
            var id = $("#Id").val();
            $.ajax({
                url: "/admin/tipos-admision/registrar/requisito/post",
                type: "POST",
                data: {
                    id: $("#requirementId").val(),
                    admissionTypeId: id,
                    name: $('#rName').val(),
                    isOptional: $("#IsOptional").prop('checked')
                },
                beforeSend: function () {
                    DefaultAjaxFunctions.beginAjaxCall();
                },
                success: function () {
                    $("#question_modal").modal("hide");
                    $('#IsOptional').prop('checked', false);
                    $('#rName').val("");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                },
                error: function () {
                    toastr.error("No se pudo agregar el requisito", _app.constants.toastr.title.error);
                },
                complete: function () {
                    //loadQuestions(id);
                    datatable.ajax.reload();
                    DefaultAjaxFunctions.endAjaxCall();
                }
            });
        },
        loadData: function (id) {
            mApp.block("#edit-form", {
                message: "Cargando datos..."
            });

            $.ajax({
                url: ("/admin/tipos-admision/get/" + id).proto().parseURL(),
                type: "GET",
                data: {
                    id: id
                },
                success: function (result) {
                    if (result == "")
                        return;
                    $("#Abreviation").val(result.abreviation);
                    if (result.resolutionFile == null) {
                        $(".selected").html("Subir un archivo");
                    }
                    else {
                        $(".selected").html("Sobreescribir el archivo");
                    }
                    $("#Type").val(result.type).trigger("change");
                    $("#Name").val(result.name);
                    $("#ResolutionFile").val(result.resolutionFile);
                    //$("#Cost").val(result.cost.toFixed(2));
                    $("#Resolution").val(result.resolution);
                    $("#ResolutionDate").val(result.resolutionDate);
                    $("#ValidityStart").val(result.validityStart);
                    $("#ValidityEnd").val(result.validityEnd);
                    $("#ValidityStart").datepicker({
                        endDate: result.validityEnd
                    })
                        .on("changeDate", function (e) {
                            $("#ValidityEnd").datepicker("setStartDate", e.date);
                        });
                    $("#ValidityEnd").datepicker({
                        startDate: result.validityStart
                    })
                        .on("changeDate", function (e) {
                            $("#ValidityStart").datepicker("setEndDate", e.date);
                        });
                    //$("#IsRegular").prop('checked', result.isRegular);
                    $("#IsPermanent").prop('checked', result.isPermanent);
                    $("#IsTransfer").prop('checked', result.isTransfer);
                    $("#IsExonerated").prop('checked', result.isExonerated);
                    $("#IsExonerated").trigger('change');
                    $("#IsPermanent").trigger('change');

                    $("#IsActive").prop('checked', result.isActive);
                    $("#IsActive").trigger('change');

                    $("#PublicConceptId").val(result.publicConceptId).trigger('change');
                    $("#PrivateConceptId").val(result.privateConceptId).trigger('change');
                    $("#ForeignConceptId").val(result.foreignConceptId).trigger('change');
                    if (result.resolutionFile != undefined && result.resolutionFile != null && result.resolutionFile!= '') {
                        $("#label-download").html(`Descargue la resoluci&oacute;n actual <a target="_blank" href="/admin/tipos-admision/descargar/${result.id}">aqu&iacute;</a>`);
                    } else {
                        $("#label-download").html('No cuenta con resoluci&oacute;n actual');
                    }

                    mApp.unblock("#edit-form");

                },
                error: function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }
            });
        },
        clickevents: function () {
            $("#data-table")
                .on("click", ".delete", function () {
                    var id = $(this).data("id");
                    events.deleteConfirmation(id);
                })
                .on("click", ".edit", function () {
                    events.loadRequirement($(this).data("id"));
                });

            $(".add").click(function () {
                events.addRequirement();
            });
        },
        deleteConfirmation: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El requisito será eliminado permanentemente",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Si, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: "/admin/tipos-admision/requisito/eliminar",
                        type: "POST",
                        data: {
                            id: id
                        },
                        success: function () {
                            datatable.ajax.reload();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error("El requisito tiene información relacionada", _app.constants.toastr.title.error);
                        }
                    });
                }
            });
        },
        datepickers: function () {
            $("#ValidityStart").datepicker()
                .on("changeDate", function (e) {
                    $("#ValidityEnd").datepicker("setStartDate", e.date);
                });

            $("#ValidityEnd").datepicker()
                .on("changeDate", function (e) {
                    $("#ValidityStart").datepicker("setEndDate", e.date);
                });

            $("#ResolutionDate").datepicker({
                endDate: "0d"
            });
        },
        checks: {
            specialCaseExonerated: function () {
                $('#special-cases-form input[name$="specialCaseIsExonerated"]').change(function () {
                    if (!this.checked) {//si lo desactivo                
                        $("#special-cases-form #specialCasePublicConceptId").prop('disabled', false).prop('required', true);
                        $("#special-cases-form #specialCasePrivateConceptId").prop('disabled', false).prop('required', true);
                        $("#special-cases-form #specialCaseForeignConceptId").prop('disabled', false).prop('required', true);
                    } else {
                        $("#special-cases-form #specialCasePublicConceptId").val(null).trigger("change").prop('disabled', true).prop('required', false);
                        $("#special-cases-form #specialCasePrivateConceptId").val(null).trigger("change").prop('disabled', true).prop('required', false);
                        $("#special-cases-form #specialCaseForeignConceptId").val(null).trigger("change").prop('disabled', true).prop('required', false);
                    }
                });
            },
            exonerated: function () {
                $("#IsExonerated").change(function () {
                    if (!this.checked) {//si lo desactivo                
                        $("#PublicConceptId").prop('disabled', false);
                        $("#PrivateConceptId").prop('disabled', false);
                        $("#ForeignConceptId").prop('disabled', false);
                    } else {
                        $("#PublicConceptId").val(null).trigger("change").prop('disabled', true);
                        $("#PrivateConceptId").val(null).trigger("change").prop('disabled', true);
                        $("#ForeignConceptId").val(null).trigger("change").prop('disabled', true);
                    }
                });
            },
            permanent: function () {
                $("#IsPermanent").on("change", function (e) {
                    if ($(this).is(':checked')) {
                        $("#ValidityStart").attr("disabled", true);
                        $("#ValidityEnd").attr("disabled", true);
                    }
                    else {
                        $("#ValidityStart").attr("disabled", false);
                        $("#ValidityEnd").attr("disabled", false);
                    }
                });
            },
            sections: function () {
                //checks secciones
                var countsect = $(".sectioncount").data("sectioncount");
                for (var h = 0; h < countsect; h++) {
                    //seccion
                    $("#" + h + "-status").change(function () {
                        var id = this.id.split("-")[0];
                        //var count = $("."+id+"-postulatcardfield").data("count");
                        if (!this.checked) {//si lo desactivo
                            $("#" + id + "-isrequired").prop('checked', false).prop('disabled', true);
                            $("#" + id + "-isfilerequired").prop('checked', false).prop('disabled', true);
                        } else {
                            $("#" + id + "-isrequired").prop('checked', true).prop('disabled', false);
                            $("#" + id + "-isfilerequired").prop('checked', false).prop('disabled', false);
                        }
                    });
                }
            },
            init: function () {
                this.exonerated();
                this.permanent();
                this.specialCaseExonerated();
            }
        },
        select2s: {
            concepts: function () {
                $.ajax({
                    url: ("/admin/tipos-admision/conceptos").proto().parseURL()
                }).done(function (result) {
                    $("#edit-form .select2-concepts").select2({
                        data: result
                    });

                    events.loadData($("#Id").val());

                    if ($("#IsExonerated").is(":checked")) {
                        $("#edit-form .select2-concepts").val(null).trigger("change");
                    }
                });
            },
            specialCaseConcepts: function () {
                $.ajax({
                    url: ("/admin/tipos-admision/conceptos").proto().parseURL()
                }).done(function (result) {
                    $("#special-cases-form .select2-concepts").select2({
                        data: result,
                        dropdownParent: $("#special_cases_modal")
                    });
                    if ($("#specialCaseIsExonerated").is(":checked")) {
                        $("#special-cases-form .select2-concepts").val(null).trigger("change");
                    }
                });
            },
            careers: function () {
                $.ajax({
                    url: ("/carreras/get").proto().parseURL()
                }).done(function (result) {
                    $("#specialCaseCareer").select2({
                        data: result.items
                    });                    
                });
            },
            init: function () {
                this.concepts();
                this.careers();
                this.specialCaseConcepts();
            }
        },
        loadSections: function () {
            $.ajax({
                type: 'GET',
                url: `/admin/ficha/${$("#Id").val()}/get`.proto().parseURL(),
                processData: false,
                contentType: false,
                success: function (data) {
                    $("#postulantCardSections").html(data);
                    events.checks.sections();
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                },
            });
        },
        loadRequirement: function (id) {
            $.ajax({
                url: ("/admin/tipos-admision/requisito/get/" + id).proto().parseURL(),
                type: "GET",
                data: {
                    id: id
                },
                success: function (result) {

                    $("#question_modal").modal("show");
                    $("#requirementId").val(result.id);
                    $("#rName").val(result.name);
                    $('#IsOptional').prop('checked', result.isOptional);
                },
                error: function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }
            });
        },
        saveData: function () {
            var formData = new FormData(document.getElementById('edit-form'));

            //secciones
            var countsect = $(".sectioncount").data("sectioncount");
            for (var h = 0; h < countsect; h++) {
                var sectionId = $("." + h + "-PostulantCardSectionId").val();
                var status = $("#" + h + "-status").is(":checked");
                var isrequired = $("#" + h + "-isrequired").is(":checked");
                var isfilerequired = $("#" + h + "-isfilerequired").is(":checked");

                formData.append(`Sections[${h}].SectionId`, sectionId);
                formData.append(`Sections[${h}].IsVisible`, status);
                formData.append(`Sections[${h}].IsRequired`, isrequired);
                formData.append(`Sections[${h}].IsFileRequired`, isfilerequired);
            }


            $.ajax({
                url: "/admin/tipos-admision/editar/post".proto().parseURL(),
                type: "POST",
                //cache: false,
                contentType: false,
                processData: false,
                data: formData,
                beforeSend: function () {
                    mApp.block("#edit-form");
                },
                success: function (result) {
                    //if ($("#Id").val() == "0")
                    //    window.location = '/admin/tipos-admision/editar/' + result;
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    setTimeout(function () {
                        location.reload();
                    },2000)
                },
                error: function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                },
                complete: function () {
                    mApp.unblock("#edit-form");
                }
            });
        },
        initFormValidation: function () {
            formEdit = $("#edit-form").validate({
                submitHandler: function () {
                    events.saveData();
                }
            });
        },
        init: function () {
            if ($("#Id").val() != "0") {
                $("#requirements").css("display", "block");
                $("#special-cases").css("display", "block");
            }

            var id = $("#Id").val();
            this.select2s.init();
            //this.loadData(id);
            this.clickevents();
            this.datepickers();
            this.loadSections();
            this.checks.init();
            this.initFormValidation();

            $('#question_modal').on('hidden.bs.modal', function () {
                $('#IsOptional').prop('checked', false);
                $('#rName').val("");
                $("#requirementId").val(null);
            })
        }
    };

    var specialCases = {
        datatable: null,
        formAction:null,
        formCreate: null,
        options: {
            ajax: {
                url: (`/admin/tipos-admision/casos-especiales/${$("#Id").val()}/get-all`).proto().parseURL(),
            },
            serverSide: false,
            pageLength: 10,
            columns: [
                {
                    data: "career",
                    title: "Escuela"
                },
                {
                    data: "cost",
                    title: "Costo"
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        return '<button class="btn btn-info btn-sm m-btn m-btn--icon edit" data-id="' + row.id + '"><span><i class="la la-edit"></i><span> Editar</span></span></button>' +
                            ' <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only special-case-delete" data-id="' + row.id + '"><i class="la la-trash"></i></button>';
                    }
                }
            ]
        },
        initFormValidation: function () {
            formCreate = $("#special-cases-form").validate({
                submitHandler: function () {
                    var formData = new FormData(document.getElementById('special-cases-form'));
                    $.ajax({
                        url: specialCases.formAction,
                        type: "POST",
                        contentType: false,
                        processData: false,
                        data: formData,
                        beforeSend: function () {
                            mApp.block("#special-cases-form");
                        },
                        success: function (result) {
                            $("#special_cases_modal").modal("hide");
                            specialCases.datatable.ajax.reload();
                            swal({
                                type: "success",
                                title: _app.constants.toastr.title.success,
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Aceptar",
                                text: _app.constants.toastr.message.success.task
                            });
                        },
                        error: function (e) {
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Aceptar",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            });
                        },
                        complete: function () {
                            mApp.unblock("#special-cases-form");
                        }
                    });
                }
            });
        },
        events: {
            deleteConfirmation: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "La Escuela será eliminada permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: `/admin/tipos-admision/casos-especiales/${id}/eliminar`.proto().parseURL(),
                            type: "POST",
                            success: function () {
                                specialCases.datatable.ajax.reload();
                                swal({
                                    type: "success",
                                    title: _app.constants.toastr.title.success,
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: _app.constants.toastr.message.success.task
                                });
                            },
                            error: function () {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            }
                        });
                    }
                });
            },
            loadSpecialCase: function (id) {
                $.ajax({
                    url: (`/admin/tipos-admision/casos-especiales/${id}/get`).proto().parseURL(),
                    type: "GET",
                    success: function (result) {
                        specialCases.formAction = `/admin/tipos-admision/casos-especiales/${$("#Id").val()}/editar`.proto().parseURL(),
                        $("#special_cases_modal").modal("show");
                        $("#specialCaseId").text(result.id).val(result.id);
                        $("#specialCaseCareer").val(result.careerId).trigger("change");
                        $('#special-cases-form input[name$="specialCaseIsExonerated"]').prop('checked', result.isExonerated);

                        if (!result.isExonerated) {//si lo desactivo                
                            $("#special-cases-form #specialCasePublicConceptId").prop('disabled', false).val(result.publicConceptId).trigger("change").prop('required', true);
                            $("#special-cases-form #specialCasePrivateConceptId").prop('disabled', false).val(result.privateConceptId).trigger("change").prop('required', true);
                            $("#special-cases-form #specialCaseForeignConceptId").prop('disabled', false).val(result.foreignConceptId).trigger("change").prop('required', true);
                        } else {
                            $("#special-cases-form #specialCasePublicConceptId").val(null).trigger("change").prop('disabled', true).prop('required', false);
                            $("#special-cases-form #specialCasePrivateConceptId").val(null).trigger("change").prop('disabled', true).prop('required', false);
                            $("#special-cases-form #specialCaseForeignConceptId").val(null).trigger("change").prop('disabled', true).prop('required', false);
                        }
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }
                });
            },
            datatableClicks: function(){
                $("#data-table-special-cases")
                    .on("click", ".special-case-delete", function () {
                        var id = $(this).data("id");
                        specialCases.events.deleteConfirmation(id);
                    })
                    .on("click", ".edit", function () {
                        specialCases.events.loadSpecialCase($(this).data("id"));
                    });
            },
            newSpecialCaseClick: function () {
                $("#btn-add-special-case").on("click", function () {
                    $("#specialCaseId").val(null);
                    specialCases.formAction = `/admin/tipos-admision/casos-especiales/${$("#Id").val()}/registrar`.proto().parseURL(),
                    $("#special_cases_modal").modal("show");
                });
            },
            init: function () {
                this.newSpecialCaseClick();
                this.datatableClicks();
            }
        },
        init: function () {
            specialCases.datatable = $("#data-table-special-cases").DataTable(specialCases.options);
            this.initFormValidation();
            this.events.init();
        }
    };

    return {
        init: function () {
            datatable = $("#data-table").DataTable(options);
            events.init();
            specialCases.init();
        },
        reloadTable: function () {
            datatable.ajax.reload();
        }
    };
}();

var DefaultAjaxFunctions = function () {
    var beginAjaxCall = function () {
        $(".btn-submit").each(function (index, element) {
            $(this).addLoader();
        });
    };
    var endAjaxCall = function () {
        $(".btn-submit").each(function (index, element) {
            $(this).removeLoader();
        });
    };
    var ajaxSuccess = function () {
        $("#question_modal").modal("hide");
        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
    };
    var createFailure = function (e) {
        if (e.responseText !== null && e.responseText !== "") $("#create_msg_txt").html(e.responseText);
        else $("#create_msg_txt").html(_app.constants.ajax.message.error);

        $("#create_msg").removeClass("m--hide").show();
    };
    var editFailure = function (e) {
        if (e.responseText !== null && e.responseText !== "") $("#edit_msg_txt").html(e.responseText);
        else $("#edit_msg_txt").html("asdasd");

        $("#edit_msg").removeClass("m--hide").show();
    };

    return {
        beginAjaxCall: function () {
            beginAjaxCall();
        },
        endAjaxCall: function () {
            endAjaxCall();
        },
        ajaxSuccess: function () {
            ajaxSuccess();
        },
        createFailure: function (e) {
            createFailure(e);
        },
        editFailure: function (e) {
            editFailure(e);
        }
    };
}();

jQuery(document).ready(function () {
    SurveyTable.init();
});