var procedure = (function () {
    var title = $("#h3-text").text();

    var private = {
        ajax: {
            objects: {}
        },
        other: {
            procedureSubcategories: null
        },
        select2: {
            load: {
                procedureCategory: function () {
                    $("#procedure-update-form .procedure-category-select2").on("select2:select", function (event) {
                        var data = $(this).select2('data')[0];
                        var tmpProcedureSubcategories = [];
                        var procedureSubcategories = private.other.procedureSubcategories;

                        for (var key in procedureSubcategories) {
                            var procedureSubcategory = procedureSubcategories[key];

                            if (procedureSubcategory.procedureCategoryId == data.id) {
                                tmpProcedureSubcategories.push(procedureSubcategory);
                            }
                        }

                        $("#procedure-update-form .procedure-subcategory-select2").proto().htmlElement(function (element) {
                            var jQueryElement = $(element);
                            var jQueryElementVal = jQueryElement.val();


                            if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                jQueryElement.select2("destroy");
                                jQueryElement.html("");
                            }

                            _app.modules.select.fill({
                                data: tmpProcedureSubcategories,
                                element: element,
                                nullable: true,
                                selectedValue: jQueryElementVal
                            });

                            jQueryElement.select2();
                        });
                    });
                },
                score: function () {
                    $(".score-select2").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);

                        _app.modules.select.fill({
                            data: procedureScores,
                            element: element,
                            selectedValue: score
                        });

                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var select2Options = {
                            placeholder: "Calificación del Trámite"
                        };

                        if (jQueryElementModalParent.length > 0) {
                            select2Options.dropdownParent = jQueryElementModalParent;
                        }

                        jQueryElement.select2(select2Options);

                        var value = jQueryElement.val();
                        if (value == 1 || value == 3) {
                            $(".div_procedure_task_record_history_type").removeClass("d-none");
                        } else {
                            $(".div_procedure_task_record_history_type").addClass("d-none");
                        }
                    });
                },
                type: function () {
                    $(".procedure-type-select2").select2({
                        allowClear: false,
                        minimumResultsForSearch: -1
                    }).on("change", function () {
                        var value = $(this).val();

                        if (value == 1) {
                            $("#text-dependency").text("Dependencia");
                            $(".procedure-dependency-select2").val(null).trigger("change");
                        }
                        else if (value == 2) {
                            $("#text-dependency").text("Facultad");

                            if ($('.procedure-dependency-select2').find("option[value='" + '0' + "']").length) {
                                $('.procedure-dependency-select2').val('0').trigger('change');
                            } else {
                                var newOption = new Option('SIN ASIGNAR', '0', true, true);
                                $('.procedure-dependency-select2').append(newOption).trigger('change');
                            }
                        }
                        else if (value == 3) {
                            $("#text-dependency").text("Escuela Profesional");

                            if ($('.procedure-dependency-select2').find("option[value='" + '0' + "']").length) {
                                $('.procedure-dependency-select2').val('0').trigger('change');
                            } else {
                                var newOption = new Option('SIN ASIGNAR', '0', true, true);
                                $('.procedure-dependency-select2').append(newOption).trigger('change');
                            }
                        }

                    })
                },
                dependency: function () {
                    $(".procedure-dependency-select2").select2({
                        ajax: {
                            delay: 1000,
                            url: `/get-dependencia-tramite-tipo-select`,
                            data: function (params) {
                                var query = {
                                    search: params.term,
                                    procedureType: $(".procedure-type-select2").val()
                                };
                                return query;
                            },
                            processResults: function (data) {
                                var procedureType = $(".procedure-type-select2").val();

                                if (procedureType != 1) {
                                    data.results.unshift({ id: '0', text: "SIN ASIGNAR" });
                                }
                                return {
                                    results: data.results
                                };
                            }
                        },
                        placeholder: "Seleccionar una opción..."
                    });

                    if ($("#DependencyId_Value_Id").val() != null && $("#DependencyId_Value_Id").val() != "") {
                        var dependencyName = $("#DependencyId_Value_Text").val();
                        var dependencyId = $("#DependencyId_Value_Id").val();

                        if ($('.procedure-dependency-select2').find("option[value='" + dependencyId + "']").length) {
                            $('.procedure-dependency-select2').val(dependencyId).trigger('change');
                        } else {
                            var newOption = new Option(dependencyName, dependencyId, true, true);
                            $('.procedure-dependency-select2').append(newOption).trigger('change');
                        }
                    }
                    else {
                        var procedureType = $(".procedure-type-select2").val();

                        if (procedureType != 1) {
                            if ($('.procedure-dependency-select2').find("option[value='" + '0' + "']").length) {
                                $('.procedure-dependency-select2').val('0').trigger('change');
                            } else {
                                var newOption = new Option('SIN ASIGNAR', '0', true, true);
                                $('.procedure-dependency-select2').append(newOption).trigger('change');
                            }
                        }
                    }

                    $.ajax({
                        url: `/dependencias/get`,
                        type: "get"
                    })
                        .done(function (e) {
                            var startDependencyId = $("#StartDependencyId_Value_Id").val();

                            e.items.unshift({ id: '0', text: "SIN ASIGNAR" });

                            $(".procedure-start-dependency-select2").select2({
                                data: e.items,
                                placeholder: "Seleccionar área de inicio..."
                            });

                            if (startDependencyId == "" || startDependencyId == null || startDependencyId == undefined) {
                                $(".procedure-start-dependency-select2").val('0').trigger("change");
                            }
                            else {
                                $(".procedure-start-dependency-select2").val(startDependencyId).trigger("change");
                            }
                        })
                }
            },
            objects: {}
        },
        validate: {
            load: {
                update: function () {
                    private.validate.objects["procedure-update-form"] = $("#procedure-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedure.ajax.load.update(form, event);
                        }
                    });
                }
            },
            objects: {}
        }
    };

    var summernote = {
        description: {
            object: $(".input-description-summernote").summernote({
                height: 350,
            })
        },
        legalBase: {
            object: $("[name='LegalBase']").summernote({
                height: 350,
            })
        }
    }

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                concept: function () {
                    var data = [];

                    if (concept != null) {
                        data.push({
                            id: conceptId,
                            name: concept.description
                        });
                    }

                    $(".concept-select2").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);

                        _app.modules.select.fill({
                            data: data,
                            element: element,
                            nullable: true,
                            selectedValue: conceptId
                        });

                        jQueryElement.select2();
                    });


                    private.ajax.objects["procedure-ajax-concept"] = $(".concept-select2").select2({
                        ajax: {
                            delay: 1000,
                            url: "/admin/tramites/concept/get".proto().parseURL()
                        },
                        allowClear: true,
                    });

                    $(".concept-select2").on("change", function () {
                        procedure.ajax.load.changeConcept(this.value);
                    });

                },
                changeConcept: function (element) {
                    mApp.block(".m-portlet");

                    private.ajax.objects["procedure-ajax-changeConcept"] = $.ajax({
                        data: {
                            Id: id,
                            ConceptId: element
                        },
                        type: "POST",
                        url: "/admin/tramites/change/concept/post".proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".m-portlet");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            $(".m-portlet__head-text").proto().htmlElement(function (element) {
                                element.innerHTML = data.name;
                            });
                            $("#h3-text").text(title);
                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
                        });
                },
                classifier: function () {
                    var data = [];

                    if (classifier != null) {
                        data.push({
                            id: classifierId,
                            name: classifier.name
                        });
                    }

                    $(".classifier-select2").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);

                        _app.modules.select.fill({
                            data: data,
                            element: element,
                            nullable: true,
                            selectedValue: classifierId
                        });

                        jQueryElement.select2();
                    });

                    private.ajax.objects["procedure-ajax-classifier"] = $.ajax({
                        type: "GET",
                        url: "/admin/clasificadores/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $(".classifier-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    nullable: true,
                                    selectedValue: jQueryElementVal
                                });

                                jQueryElement.select2();
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                faculty: function () {
                    var data = [];

                    if (faculty != null) {
                        data.push({
                            id: facultyId,
                            name: faculty.name
                        });
                    }

                    $(".faculty-select2").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);

                        _app.modules.select.fill({
                            data: data,
                            element: element,
                            nullable: true,
                            selectedValue: facultyId
                        });

                        jQueryElement.select2();
                    });

                    private.ajax.objects["procedure-ajax-faculty"] = $.ajax({
                        type: "GET",
                        url: "/admin/facultades/get2".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $(".faculty-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    nullable: true,
                                    selectedValue: jQueryElementVal
                                });

                                jQueryElement.select2();
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                procedureCategory: function () {
                    var data = [];

                    if (procedureCategory != null) {
                        data.push({
                            id: procedureCategoryId,
                            name: procedureCategory.name
                        });
                    }

                    $(".procedure-category-select2").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);

                        _app.modules.select.fill({
                            data: data,
                            element: element,
                            nullable: true,
                            selectedValue: procedureCategoryId
                        });

                        jQueryElement.select2();
                    });

                    private.ajax.objects["procedure-ajax-procedure-category"] = $.ajax({
                        type: "GET",
                        url: "/admin/tramites/categorias/get".proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            procedure.ajax.load.procedureSubcategory();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            $(".procedure-category-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    nullable: true,
                                    selectedValue: jQueryElementVal
                                });

                                jQueryElement.select2();
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                procedureSubcategory: function () {
                    var data = [];

                    if (procedureSubcategory != null) {
                        data.push({
                            id: procedureSubcategoryId,
                            name: procedureSubcategory.name
                        });
                    }

                    $(".procedure-subcategory-select2").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);

                        _app.modules.select.fill({
                            data: data,
                            element: element,
                            nullable: true,
                            selectedValue: procedureSubcategoryId
                        });

                        jQueryElement.select2();
                    });

                    private.ajax.objects["procedure-ajax-procedure-subcategory"] = $.ajax({
                        type: "GET",
                        url: "/admin/tramites/subcategorias/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            private.other.procedureSubcategories = data;

                            $("#procedure-update-form .procedure-category-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);

                                jQueryElement.trigger("select2:select");
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".m-portlet");
                    private.ajax.objects["procedure-ajax-update"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            ClassifierId: formElements["ClassifierId"].value,
                            Enabled: $('#Enabled').is(":checked"),
                            //FacultyId: formElements["FacultyId"].value,
                            ProcedureCategoryId: formElements["ProcedureCategoryId"].value,
                            ProcedureSubcategoryId: formElements["ProcedureSubcategoryId"].value,
                            Name: formElements["Name"].value,
                            Code: formElements["Code"].value,
                            Duration: formElements["Duration"].value,
                            MaximumRequestByTerm: formElements["MaximumRequestByTerm"].value,
                            EnabledStartDate: formElements["EnabledStartDate"].value,
                            EnabledEndDate: formElements["EnabledEndDate"].value,
                            Score: formElements["Score"].value,
                            LegalBase: formElements["LegalBase"].value,
                            Description: formElements["Description"].value,
                            DependencyId: formElements["DependencyId"].value,
                            Type: formElements["Type"].value,
                            StartDependencyId: formElements["StartDependencyId"].value,
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".m-portlet");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            $(".m-portlet__head-text").proto().htmlElement(function (element) {
                                element.innerHTML = data.name;
                            });

                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                            procedureRole.datatable.getObject("procedure-role-datatable-get").ajax.reload();
                            procedureRole.datatable.getObject("assigned_roles_datatable").ajax.reload();

                            if ($(".score-select2").val() == 1 || $(".score-select2").val() == 3) {
                                $(".div_procedure_task_record_history_type").removeClass("d-none");
                            } else {
                                $(".div_procedure_task_record_history_type").addClass("d-none");
                            }

                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(jqXHR.responseText, _app.constants.toastr.title.error);
                        });
                }
            }
        },
        init: function () {
            private.select2.load.procedureCategory();
            private.select2.load.score();
            private.select2.load.type();
            private.select2.load.dependency();

            private.validate.load.update();
            procedure.ajax.load.concept();
            procedure.ajax.load.classifier();
            procedure.ajax.load.faculty();
            procedure.ajax.load.procedureCategory();

            $("#EnabledStartDate").datepicker();
            $("#EnabledEndDate").datepicker();

            $("#Enabled").on("change", function () {
                var isChecked = $("#Enabled").is(":checked");

                if (isChecked) {
                    $("#EnabledStartDate").attr("disabled", false);
                    $("#EnabledEndDate").attr("disabled", false);
                } else {
                    $("#EnabledStartDate").attr("disabled", true);
                    $("#EnabledEndDate").attr("disabled", true);

                    $("#EnabledStartDate").val(null);
                    $("#EnabledEndDate").val(null);
                }

              
            })



        },
        other: {
            getProcedureSubcategories: function () {
                return private.other.procedureSubcategories;
            }
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        },
        validate: {
            getObject: function (key) {
                return private.validate.objects[key];
            }
        }
    };
}());

var procedureRequirement = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["procedure-requirement-datatable-get"] = $("#procedure-requirement-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/admin/tramites/requisitos/tramites/".proto().parseURL() + id + "/get-requisitos-usuario",
                                },
                            },
                        },
                        columns: [
                            {
                                field: "name",
                                title: "Nombre del Requisito",
                                template: function (row) {
                                    var template = "";

                                    template += "<span class=\"name\">";
                                    template += row.name;
                                    template += "</span>";

                                    return template;
                                }
                            },
                            {
                                field: "code",
                                title: "Código"
                            },
                            {
                                field: "cost",
                                title: "Costo",
                                template: function (row) {
                                    var template = "";

                                    if (row.type == 2) {
                                        template += "S/. ";
                                        template += row.cost.toFixed(2);
                                    }
                                    else {
                                        template += "Sin Costo";
                                    }

                                    return template;
                                }
                            },
                            {
                                field: "type",
                                title: "Tipo",
                                template: function (row) {
                                    var template = "";

                                    switch (row.type) {
                                        case 1:
                                            template = `<span class="m-badge m-badge--primary m-badge--wide">Informativo</span>`;
                                            break;
                                        case 2:
                                            template = `<span class="m-badge m-badge--success m-badge--wide">Costo</span>`;
                                            break;
                                        case 3:
                                            template = `<span class="m-badge m-badge--metal m-badge--wide">Digital</span>`;
                                            break;
                                        case 4:
                                            template = `<span class="m-badge m-badge--warning m-badge--wide">Validación del Sistema</span>`;
                                            break;
                                        default:
                                            break;
                                    }

                                    return template;
                                }
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                template: function (row) {
                                    var template = "";
                                    //template += "<button class=\"btn btn-primary btn-sm m-btn m-btn--icon\" onclick=\"procedureRequirement.modal.load.detail(this, event, '";
                                    //template += row.proto().encode();
                                    //template += "')\"><span><i class=\"la la-eye\"></i><span> Detalle </span></span></button> ";
                                    template += "<button class=\"btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only\" onclick=\"procedureRequirement.modal.load.update(this, event, '";
                                    template += row.proto().encode();
                                    template += "')\"><i class=\"la la-edit\"></i></button> ";
                                    template += "<button class=\"btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only\" onclick=\"procedureRequirement.swal.load.delete(this, event, '";
                                    template += "/admin/tramites/requisitos/eliminar/post".proto().parseURL();
                                    template += "', '";
                                    template += row.proto().encode();
                                    template += "')\"><i class=\"la la-trash\"></i></button>";

                                    return template;
                                }
                            }
                        ],
                        search: {
                            input: $("#search-2")
                        }
                    });
                },
                get_system_validation: function () {
                    private.datatable.objects["procedure-requirement-system-validation-datatable-get"] = $("#procedure-requirement-system-validation-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/admin/tramites/requisitos/tramites/".proto().parseURL() + id + "/get-requisitos-validaciones-sistema",
                                },
                            },
                        },
                        columns: [
                            {
                                field: "name",
                                title: "Validación",
                                template: function (row) {
                                    var template = "";

                                    template += "<span class=\"name\">";
                                    template += row.name;
                                    template += "</span>";

                                    return template;
                                }
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                template: function (row) {
                                    var template = "";
                                    template += "<button class=\"btn btn-primary m-btn btn-sm m-btn--icon m-btn--icon-only\" onclick=\"procedureRequirement.modal.load.update(this, event, '";
                                    template += row.proto().encode();
                                    template += "')\"><i class=\"la la-edit\"></i></button> ";
                                    template += "<button class=\"btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only\" onclick=\"procedureRequirement.swal.load.delete(this, event, '";
                                    template += "/admin/tramites/requisitos/eliminar/post".proto().parseURL();
                                    template += "', '";
                                    template += row.proto().encode();
                                    template += "')\"><i class=\"la la-trash\"></i></button>";

                                    return template;
                                }
                            }
                        ],
                        search: {
                            input: $("#search-2")
                        }
                    });
                }
            },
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
                create: function () {
                    private.validate.objects["procedure-requirement-modal-create-form"] = $("#procedure-requirement-modal-create-form").validate({
                        rules: {
                            Cost: {
                                required: true,
                                decimal: [16, 2]
                            }
                        },
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedureRequirement.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["procedure-requirement-modal-update-form"] = $("#procedure-requirement-modal-update-form").validate({
                        rules: {
                            Cost: {
                                required: true,
                                decimal: [16, 2]
                            }
                        },
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedureRequirement.ajax.load.update(form, event);
                        }
                    });
                }
            },
            objects: {}
        }
    };

    var select = {
        type: {
            init: function () {
                //$(".select-procedure-requirement-type").select2({
                //    minimumResultsForSearch: -1
                //});

                $("#procedure-requirement-modal-create").find(".select-procedure-requirement-type").on("change", function () {
                    var value = $(this).val();
                    if (value != 2) {
                        $("#procedure-requirement-modal-create").find("[name='Cost']").attr("disabled", true);
                        $("#procedure-requirement-modal-create").find(".div_input_cost").addClass("d-none");
                    } else {
                        $("#procedure-requirement-modal-create").find("[name='Cost']").attr("disabled", false);
                        $("#procedure-requirement-modal-create").find(".div_input_cost").removeClass("d-none");
                    }

                    if (value == 4) {
                        $("#procedure-requirement-modal-create").find(".select-procedure-system-validation-type").attr("disabled", false);
                        $("#procedure-requirement-modal-create").find(".div_system_validation_type").removeClass("d-none");
                        $("#procedure-requirement-modal-create").find(".select-procedure-system-validation-type").val(null).trigger("change");
                    } else {
                        $("#procedure-requirement-modal-create").find(".select-procedure-system-validation-type").attr("disabled", true);
                        $("#procedure-requirement-modal-create").find(".div_system_validation_type").addClass("d-none");
                    }
                })

                $("#procedure-requirement-modal-update").find(".select-procedure-requirement-type").on("change", function () {
                    var value = $(this).val();
                    if (value != 2) {
                        $("#procedure-requirement-modal-update").find("[name='Cost']").attr("disabled", true);
                        $("#procedure-requirement-modal-update").find(".div_input_cost").addClass("d-none");
                    } else {
                        $("#procedure-requirement-modal-update").find("[name='Cost']").attr("disabled", false);
                        $("#procedure-requirement-modal-update").find(".div_input_cost").removeClass("d-none");
                    }

                    if (value == 4) {
                        $("#procedure-requirement-modal-update").find(".select-procedure-system-validation-type").attr("disabled", false);
                        $("#procedure-requirement-modal-update").find(".div_system_validation_type").removeClass("d-none");
                        $("#procedure-requirement-modal-update").find(".select-procedure-system-validation-type").val(null).trigger("change");
                    } else {
                        $("#procedure-requirement-modal-update").find(".select-procedure-system-validation-type").attr("disabled", true);
                        $("#procedure-requirement-modal-update").find(".div_system_validation_type").addClass("d-none");
                    }
                })
            }
        },
        validation_type: {
            init: function () {
                $("#procedure-requirement-modal-create").find(".select-procedure-system-validation-type").select2({
                    dropdownParent: $('#procedure-requirement-modal-create')
                });

                $("#procedure-requirement-modal-update").find(".select-procedure-system-validation-type").select2({
                    dropdownParent: $('#procedure-requirement-modal-update')
                });
            }
        },
        init: function () {
            select.validation_type.init();
            select.type.init();
        }
    }

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                create: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["procedure-requirement-ajax-create"] = $.ajax({
                        data: {
                            ProcedureId: formElements["ProcedureId"].value,
                            Name: formElements["Name"].value,
                            Cost: formElements["Cost"].value,
                            Type: formElements["Type"].value,
                            SystemValidationType: formElements["SystemValidationType"].value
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
                            procedureRequirement.datatable.getObject("procedure-requirement-datatable-get").reload();
                            procedureRequirement.datatable.getObject("procedure-requirement-system-validation-datatable-get").reload();
                            procedureRequirement.modal.getObject("procedure-requirement-modal-create").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            $("#procedure-requirement-modal-create").find(".select-procedure-requirement-type").val(1).trigger("change");
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(jqXHR.responseText, _app.constants.toastr.title.error);
                        });
                },
                delete: function (data, url) {
                    private.ajax.objects["procedure-requirement-ajax-delete"] = $.ajax({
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
                            procedureRequirement.datatable.getObject("procedure-requirement-datatable-get").reload();
                            procedureRequirement.datatable.getObject("procedure-requirement-system-validation-datatable-get").reload();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(jqXHR.responseText, _app.constants.toastr.title.error);
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["procedure-requirement-ajax-update"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            Name: formElements["Name"].value,
                            Cost: formElements["Cost"].value, Type: formElements["Type"].value,
                            SystemValidationType: formElements["SystemValidationType"].value,
                            Type: formElements["Type"].value,
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            procedureRequirement.datatable.getObject("procedure-requirement-datatable-get").reload();
                            procedureRequirement.modal.getObject("procedure-requirement-modal-update").modal("hide");
                            procedureRequirement.datatable.getObject("procedure-requirement-system-validation-datatable-get").reload();
                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                            $("#procedure-requirement-modal-update").find(".select-procedure-requirement-type").val(1).trigger("change");
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(jqXHR.responseText, _app.constants.toastr.title.error);
                        });
                },
                change: function (element, event, procedureId) {
                    var changeD = element.checked;
                    private.ajax.objects["procedure-dependency-ajax-switch"] = $.ajax({
                        data: {
                            Id: procedureId,
                            change: changeD
                        },
                        type: "POST",
                        url: "/admin/tramites/switch/picture/post".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            element.checked = data;

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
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
            private.datatable.load.get_system_validation();
            private.validate.load.create();
            private.validate.load.update();
            select.init();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    private.modal.objects["procedure-requirement-modal-create"] = $("#procedure-requirement-modal-create").modal("show");
                    $("#procedure-requirement-modal-create").find("[name='Name']").attr("disabled", false);
                    $("#procedure-requirement-modal-create").find("[name='Name']").parent().removeClass("d-none");

                    $("#procedure-requirement-modal-create").find("[name='Cost']").parent().removeClass("d-none");

                    $("#procedure-requirement-modal-create").find("[name='Type']").val(1).trigger("change");
                    $("#procedure-requirement-modal-create").find("[name='Type']").parent().removeClass("d-none");

                },
                create_system_requirement: function (element, event) {
                    private.modal.objects["procedure-requirement-modal-create"] = $("#procedure-requirement-modal-create").modal("show");

                    $("#procedure-requirement-modal-create").find("[name='Name']").attr("disabled", true);
                    $("#procedure-requirement-modal-create").find("[name='Name']").parent().addClass("d-none");

                    $("#procedure-requirement-modal-create").find("[name='Cost']").attr("disabled", true);
                    $("#procedure-requirement-modal-create").find("[name='Cost']").parent().addClass("d-none");

                    $("#procedure-requirement-modal-create").find("[name='Type']").val(4).trigger("change");
                    $("#procedure-requirement-modal-create").find("[name='Type']").parent().addClass("d-none");
                },
                detail: function (element, event, data) {
                    var procedureRequirementModalDetailForm = document.getElementById("procedure-requirement-modal-detail-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: procedureRequirementModalDetailForm
                    });

                    _app.modules.form.fill({
                        element: procedureRequirementModalDetailForm,
                        data: {
                            Name: data.name,
                            Cost: data.cost
                        }
                    });

                    private.modal.objects["procedure-requirement-modal-detail"] = $("#procedure-requirement-modal-detail").modal("show");
                },
                update: function (element, event, data) {
                    var procedureRequirementModalUpdateForm = document.getElementById("procedure-requirement-modal-update-form");
                    data = data.proto().decode();
                    _app.modules.form.reset({
                        element: procedureRequirementModalUpdateForm
                    });

                    _app.modules.form.fill({
                        element: procedureRequirementModalUpdateForm,
                        data: {
                            Id: data.id,
                            Name: data.name,
                            Cost: data.cost,
                            Type: data.type,
                            SystemValidationType: data.systemValidationType
                        }
                    });

                    $("#procedure-requirement-modal-update").find(".select-procedure-requirement-type").val(data.type).trigger("change");
                    $("#procedure-requirement-modal-update").find(".select-procedure-system-validation-type").val(data.systemValidationType).trigger("change");

                    if (data.type == 4) {
                        $("#procedure-requirement-modal-update").find("[name='Name']").attr("disabled", true);
                        $("#procedure-requirement-modal-update").find("[name='Name']").parent().addClass("d-none");

                        $("#procedure-requirement-modal-update").find("[name='Cost']").attr("disabled", true);
                        $("#procedure-requirement-modal-update").find("[name='Cost']").parent().addClass("d-none");

                        $("#procedure-requirement-modal-update").find("[name='Type']").parent().addClass("d-none");
                    } else {
                        $("#procedure-requirement-modal-update").find("[name='Name']").attr("disabled", false);
                        $("#procedure-requirement-modal-update").find("[name='Name']").parent().removeClass("d-none");

                        $("#procedure-requirement-modal-update").find("[name='Type']").parent().removeClass("d-none");
                    }

                    private.modal.objects["procedure-requirement-modal-update"] = $("#procedure-requirement-modal-update").modal("show");
                }
            }
        },
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            load: {
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    private.swal.objects["procedure-requirement-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                procedureRequirement.ajax.load.delete(data, url);
                            });
                        },
                        title: _app.constants.swal.title.delete,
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
}());

var procedureResolution = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["procedure-resolution-datatable-get"] = $("#procedure-resolution-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/admin/tramites/resoluciones/tramites/".proto().parseURL() + id + "/get",
                                },
                            },
                        },
                        columns: [
                            {
                                field: "dependency.name",
                                title: "Autoridad"
                            },
                            {
                                field: "resolutionType",
                                title: "Tipo de Resolución",
                                template: function (row) {
                                    var template = "";
                                    template += procedureResolutionResolutionTypes[row.resolutionType];

                                    return template;
                                }
                            },
                            {
                                field: "presentationTerm",
                                title: "Plazo de Presentación",
                                template: function (row) {
                                    var template = "";
                                    template += row.presentationTerm;
                                    template += row.presentationTerm != 1 ? " días" : " día";

                                    return template;
                                }
                            },
                            {
                                field: "resolutionTerm",
                                title: "Plazo de Resolución",
                                template: function (row) {
                                    var template = "";
                                    template += row.resolutionTerm;
                                    template += row.resolutionTerm != 1 ? " días" : " día";

                                    return template;
                                }
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                template: function (row) {
                                    var template = "";
                                    template += "<button class=\"btn btn-primary btn-sm m-btn m-btn--icon\" onclick=\"procedureResolution.modal.load.update(this, event, '";
                                    template += row.proto().encode();
                                    template += "')\"><span><i class=\"la la-edit\"></i><span> Editar </span></span></button> ";
                                    template += "<button class=\"btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only\" onclick=\"procedureResolution.swal.load.delete(this, event, '";
                                    template += "/admin/tramites/resolucion/eliminar/post".proto().parseURL();
                                    template += "', '";
                                    template += row.proto().encode();
                                    template += "')\"><i class=\"la la-trash\"></i></button>";

                                    return template;
                                }
                            }
                        ],
                        search: {
                            input: $("#search-3")
                        }
                    });
                }
            },
            objects: {}
        },
        modal: {
            objects: {}
        },
        select2: {
            load: {
                resolutionType: function () {
                    $(".resolution-type-select2").proto().htmlElement(function (element) {
                        var jQueryElement = $(element);
                        var jQueryElementVal = jQueryElement.val();

                        _app.modules.select.fill({
                            data: procedureResolutionResolutionTypes,
                            element: element,
                            selectedValue: jQueryElementVal
                        });

                        var jQueryElementModalParent = jQueryElement.parents(".modal");
                        var select2Options = {
                            placeholder: "Tipo de Resolución"
                        };

                        if (jQueryElementModalParent.length > 0) {
                            select2Options.dropdownParent = jQueryElementModalParent;
                        }

                        jQueryElement.select2(select2Options);
                    });
                }
            },
            objects: {}
        },
        swal: {
            objects: {}
        },
        validate: {
            load: {
                create: function () {
                    private.validate.objects["procedure-resolution-modal-create-form"] = $("#procedure-resolution-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedureResolution.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["procedure-resolution-modal-update-form"] = $("#procedure-resolution-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedureResolution.ajax.load.update(form, event);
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

                    private.ajax.objects["procedure-resolution-ajax-create"] = $.ajax({
                        data: {
                            DependencyId: formElements["DependencyId"].value,
                            ProcedureId: formElements["ProcedureId"].value,
                            PresentationTerm: formElements["PresentationTerm"].value,
                            ResolutionTerm: formElements["ResolutionTerm"].value,
                            ResolutionType: formElements["ResolutionType"].value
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

                            $("#procedure-resolution-modal-create-form .select2-hidden-accessible").val(null).trigger("change");
                            procedureResolution.datatable.getObject("procedure-resolution-datatable-get").reload();
                            procedureResolution.modal.getObject("procedure-resolution-modal-create").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                        });
                },
                delete: function (data, url) {
                    private.ajax.objects["procedure-resolution-ajax-delete"] = $.ajax({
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
                            procedureResolution.datatable.getObject("procedure-resolution-datatable-get").reload();
                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                },
                dependency: function () {
                    $(".dependency-select2").select2({
                        placeholder: "Nombre de la Dependencia del Trámite"
                    });

                    private.ajax.objects["procedure-ajax-dependency"] = $.ajax({
                        type: "GET",
                        url: "/admin/dependencias/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $(".dependency-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    selectedValue: jQueryElementVal
                                });

                                var jQueryElementModalParent = jQueryElement.parents(".modal");
                                var select2Options = {
                                    placeholder: "Nombre de la Dependencia del Trámite"
                                };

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
                update: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["procedure-resolution-ajax-update"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            DependencyId: formElements["DependencyId"].value,
                            PresentationTerm: formElements["PresentationTerm"].value,
                            ResolutionTerm: formElements["ResolutionTerm"].value,
                            ResolutionType: formElements["ResolutionType"].value
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            procedureResolution.datatable.getObject("procedure-resolution-datatable-get").reload();
                            procedureResolution.modal.getObject("procedure-resolution-modal-update").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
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
            private.select2.load.resolutionType();
            private.validate.load.create();
            private.validate.load.update();
            procedureResolution.ajax.load.dependency();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    private.modal.objects["procedure-resolution-modal-create"] = $("#procedure-resolution-modal-create").modal("show");
                },
                update: function (element, event, data) {
                    var procedureResolutionModalUpdateForm = document.getElementById("procedure-resolution-modal-update-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: procedureResolutionModalUpdateForm
                    });

                    _app.modules.form.fill({
                        element: procedureResolutionModalUpdateForm,
                        data: {
                            Id: data.id,
                            DependencyId: data.dependencyId,
                            PresentationTerm: data.presentationTerm,
                            ResolutionTerm: data.resolutionTerm,
                            ResolutionType: data.resolutionType
                        }
                    });

                    $("#procedure-resolution-modal-update .dependency-select2").val(data.dependencyId).trigger("change");
                    $("#procedure-resolution-modal-update .resolution-type-select2").val(data.resolutionType).trigger("change");

                    private.modal.objects["procedure-resolution-modal-update"] = $("#procedure-resolution-modal-update").modal("show");
                }
            }
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        },
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            load: {
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    private.swal.objects["procedure-resolution-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                procedureResolution.ajax.load.delete(data, url);
                            });
                        },
                        title: _app.constants.swal.title.delete,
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
}());

var procedureDependency = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["procedure-dependency-datatable-get"] = $("#procedure-dependency-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/admin/tramites/dependencias/tramites/".proto().parseURL() + id + "/get",
                                },
                            },
                        },
                        columns: [
                            {
                                field: "",
                                title: "#",
                                width: 40,
                                template: function (row, index, datatable) {
                                    var currentPage = datatable.getCurrentPage();
                                    var pageSize = datatable.getPageSize();
                                    var template = (index + 1) + ((currentPage - 1) * pageSize);

                                    return template;
                                }
                            },
                            {
                                field: "dependency.name",
                                title: "Nombre de la Dependencia"
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                template: function (row) {
                                    var template = "";
                                    template += "<button class=\"btn btn-primary btn-sm m-btn m-btn--icon\" onclick=\"procedureDependency.modal.load.update(this, event, '";
                                    template += row.proto().encode();
                                    template += "')\"><span><i class=\"la la-edit\"></i><span> Editar </span></span></button> ";
                                    template += "<button class=\"btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only\" onclick=\"procedureDependency.swal.load.delete(this, event, '";
                                    template += "/admin/tramites/dependencias/eliminar/post".proto().parseURL();
                                    template += "', '";
                                    template += row.proto().encode();
                                    template += "')\"><i class=\"la la-trash\"></i></button>";

                                    return template;
                                }
                            }
                        ],
                        search: {
                            input: $("#search-4")
                        }
                    });
                }
            },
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
                create: function () {
                    private.validate.objects["procedure-dependency-modal-create-form"] = $("#procedure-dependency-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedureDependency.ajax.load.create(form, event);
                        }
                    });
                },
                update: function () {
                    private.validate.objects["procedure-dependency-modal-update-form"] = $("#procedure-dependency-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            procedureDependency.ajax.load.update(form, event);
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

                    private.ajax.objects["procedure-dependency-ajax-create"] = $.ajax({
                        data: {
                            DependencyId: formElements["DependencyId"].value,
                            ProcedureId: formElements["ProcedureId"].value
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

                            //$("#procedure-dependency-modal-create-form .select2-hidden-accessible").val(null).trigger("change");
                            procedureDependency.datatable.getObject("procedure-dependency-datatable-get").reload();
                            procedureDependency.modal.getObject("procedure-dependency-modal-create").modal("hide");
                            $("#procedure-dependency-modal-create-form").find("[name='DependencyId']").val(null).trigger("change");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(jqXHR.responseText, _app.constants.toastr.title.error);
                        });
                },
                delete: function (data, url) {
                    private.ajax.objects["procedure-dependency-ajax-delete"] = $.ajax({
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
                            procedureDependency.datatable.getObject("procedure-dependency-datatable-get").reload();

                            toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                        });
                },
                update: function (element, event) {
                    var formElements = element.elements;

                    mApp.block(".modal-content");

                    private.ajax.objects["procedure-dependency-ajax-update"] = $.ajax({
                        data: {
                            Id: formElements["Id"].value,
                            DependencyId: formElements["DependencyId"].value,
                        },
                        type: element.method,
                        url: element.action
                    })
                        .always(function (data, textStatus, jqXHR) {
                            mApp.unblock(".modal-content");
                        })
                        .done(function (data, textStatus, jqXHR) {
                            procedureDependency.datatable.getObject("procedure-dependency-datatable-get").reload();

                            procedureDependency.modal.getObject("procedure-dependency-modal-update").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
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
            private.validate.load.create();
            private.validate.load.update();
        },
        modal: {
            getObject: function (key) {
                return private.modal.objects[key];
            },
            load: {
                create: function (element, event) {
                    private.modal.objects["procedure-dependency-modal-create"] = $("#procedure-dependency-modal-create").modal("show");
                },
                update: function (element, event, data) {
                    var procedureDependencyModalUpdateForm = document.getElementById("procedure-dependency-modal-update-form");
                    data = data.proto().decode();

                    _app.modules.form.reset({
                        element: procedureDependencyModalUpdateForm
                    });

                    _app.modules.form.fill({
                        element: procedureDependencyModalUpdateForm,
                        data: {
                            Id: data.id,
                            DependencyId: data.dependencyId
                        }
                    });

                    $("#procedure-dependency-modal-update .dependency-select2").val(data.dependencyId).trigger("change");

                    private.modal.objects["procedure-dependency-modal-update"] = $("#procedure-dependency-modal-update").modal("show");
                }
            }
        },
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            load: {
                delete: function (element, event, url, data) {
                    data = data.proto().decode();

                    private.swal.objects["procedure-dependency-swal-delete"] = swal({
                        preConfirm: function () {
                            return new Promise(function (resolve, reject) {
                                procedureDependency.ajax.load.delete(data, url);
                            });
                        },
                        title: _app.constants.swal.title.delete,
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
}());

var procedureRole = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    $("#search-5").doneTyping(function () {
                        procedureRole.datatable.getObject("procedure-role-datatable-get").draw();
                    });

                    private.datatable.objects["procedure-role-datatable-get"] = $("#procedure-role-datatable-get").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["searchValue"] = $("#search-5").val().toUpperCase();
                            },
                            url: "/admin/tramites/roles/tramites/".proto().parseURL() + id + "/get",
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre del Rol"
                            },
                            {
                                data: "options",
                                name: "options",
                                title: "Opciones",
                                sortable: false,
                                render: function (data, type, row, meta) {
                                    var template = "";
                                    template += "<span class=\"m-switch m-switch--outline m-switch--icon m-switch--primary\"><label>";
                                    template += "<input type=\"checkbox\" ";

                                    if (row.isInProcedure) {
                                        template += "checked=\"checked\" ";
                                    }

                                    template += "name=\"\" onclick=\"procedureRole.ajax.load.update(this, event, '";
                                    template += id
                                    template += "', '";
                                    template += row.id;
                                    template += "')\"><span></span></label></span>";

                                    return template;
                                }
                            }
                        ],
                        search: {
                            input: $("#search-5")
                        }
                    });

                    private.datatable.objects["assigned_roles_datatable"] = $("#assigned_roles_datatable").DataTable({
                        ajax: {
                            data: function (data, settings) {
                                data["pid"] = $("#search-5").val().toUpperCase();
                            },
                            url: "/admin/tramites/roles/tramites/".proto().parseURL() + id + "/get-asignados",
                            type: "GET"
                        },
                        columns: [
                            {
                                data: "name",
                                name: "name",
                                title: "Nombre del Rol"
                            }
                        ]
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
                update: function (element, event, procedureId, roleId) {
                    var permit = element.checked;
                    $("#procedure-edit-tab-5").find(":input").attr("disabled", true);

                    mApp.block("#procedure-role-datatable-get", {
                        message: "Guardando datos..."
                    })

                    private.ajax.objects["procedure-dependency-ajax-create"] = $.ajax({
                        data: {
                            ProcedureId: procedureId,
                            RoleId: roleId
                        },
                        type: "POST",
                        url: "/admin/tramites/roles/editar/post".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            element.checked = data;
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            procedureRole.datatable.getObject("assigned_roles_datatable").ajax.reload();
                            procedureAdmissionType.reloadAdmissionType();
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            element.checked = false;
                            toastr.error(jqXHR.responseText, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            $("#procedure-edit-tab-5").find(":input").attr("disabled", false);
                            mApp.unblock("#procedure-role-datatable-get");
                        })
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
        }
    };
}());

var procedureTask = function () {

    var datatable = {
        task: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/tramites/tareas/get-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.procedureId = id;
                    }
                },
                columns: [
                    {
                        data: null,
                        title: "Nª",
                        orderable: false,
                        render: function (data, type, row, meta) {
                            var tpm = meta.row + 1;
                            return tpm;
                        }
                    },
                    {
                        data: "description",
                        title: "Descripción",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button title="Editar" type="button" data-object="${row.proto().encode()}" class="btn-edit btn btn-primary m-btn m-btn--icon m-btn--icon-only"><i class="la la-edit"></i></button> `;
                            tpm += `<button title="Eliminar" type="button" data-id="${row.id}" class="btn-delete btn btn-danger m-btn m-btn--icon m-btn--icon-only"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.task.object.ajax.reload();
            },
            events: {
                onEdit: function () {
                    $("#procedure-task-datatable").on("click", ".btn-edit", function () {
                        var data = $(this).data("object").proto().decode();
                        modal.task.edit(data);
                    })
                },
                onDelete: function () {
                    $("#procedure-task-datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");

                        swal({
                            title: "¿Está seguro?",
                            text: "El registro será eliminado permanentemente",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarlo",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `/admin/tramites/tareas/eliminar`,
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            datatable.task.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "El registro ha sido eliminado con éxito.",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (e) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                            });
                                        }
                                    });
                                });
                            }
                        });

                    })
                },
                init: function () {
                    this.onEdit();
                    this.onDelete();
                }
            },
            init: function () {
                datatable.task.object = $("#procedure-task-datatable").DataTable(datatable.task.options);
                datatable.task.events.init();
            }
        },
        init: function () {
            datatable.task.init();
        }
    }

    var events = {
        onAdd: function () {
            $("#btn_add_procedure_task").on("click", function () {
                modal.task.add();
            })
        },
        init: function () {
            this.onAdd();
        }
    }

    var modal = {
        task: {
            object: $("#modal_procedure_task"),
            add: function () {
                modal.task.object.modal("show");
                modal.task.object.find(".modal-title").text("Agregar tarea");
                $("#form_procedure_task").attr("action", "/admin/tramites/tareas/agregar");
            },
            edit: function (data) {
                console.log(data);
                modal.task.object.modal("show");
                modal.task.object.find(".modal-title").text("Editar tarea");
                $("#form_procedure_task").attr("action", "/admin/tramites/tareas/editar");
                modal.task.object.find("[name='Description']").val(data.description);
                modal.task.object.find("[name='Id']").val(data.id);
                modal.task.object.find("[name='Type']").val(data.type).trigger("change");
                modal.task.object.find("[name='ActivityType']").val(data.activityType).trigger("change");
                modal.task.object.find("[name='RecordHistoryType']").val(data.recordHistoryType).trigger("change");
            },
            events: {
                onHidden: function () {
                    modal.task.object.on('hidden.bs.modal', function (e) {
                        form.task.object.resetForm();
                        $("#modal_procedure_task").find("[name='Type']").val(null).trigger("change");
                        $("#modal_procedure_task").find("[name='RecordHistoryType']").val(null).trigger("change");
                        $("#modal_procedure_task").find("[name='ActivityType']").val(null).trigger("change");
                    });
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.task.events.init();
            }
        },
        init: function () {
            modal.task.init();
        }
    }

    var form = {
        task: {
            object: $("#form_procedure_task").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    var formData = new FormData(formElement);
                    formData.append("ProcedureId", id);

                    mApp.block("#modal_procedure_task .modal-content", {
                        message: "Guardando datos..."
                    });

                    $.ajax({
                        url: $("#form_procedure_task").attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            modal.task.object.modal("hide");
                            datatable.task.reload();
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        })
                        .fail(function (e) {
                            toastr.error(e.responseText, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock("#modal_procedure_task .modal-content");
                        });
                }
            })
        }
    }

    var select = {
        type: {
            init: function () {
                $("#modal_procedure_task").find("[name='Type']").select2({
                    dropdownParent: $('#modal_procedure_task'),
                    placeholder: "Seleccionar tipo..."
                });

                $("#modal_procedure_task").find("[name='Type']").val(null).trigger("change");

                $("#modal_procedure_task").find("[name='Type']").on("change", function () {
                    var value = $(this).val();

                    if (value == 2) {
                        $("#modal_procedure_task").find(".div_procedure_task_record_history").removeClass("d-none");
                        $("#modal_procedure_task").find(".div_procedure_task_activity").addClass("d-none");
                    }
                    else if (value == 3) {
                        $("#modal_procedure_task").find(".div_procedure_task_record_history").addClass("d-none");
                        $("#modal_procedure_task").find(".div_procedure_task_activity").removeClass("d-none");
                    }
                    else {
                        $("#modal_procedure_task").find("[name='RecordHistoryType']").val(null).trigger("change");
                        $("#modal_procedure_task").find("[name='ActivityType']").val(null).trigger("change");
                        $("#modal_procedure_task").find(".div_procedure_task_record_history").addClass("d-none");
                        $("#modal_procedure_task").find(".div_procedure_task_activity").addClass("d-none");
                    }

                });
            }
        },
        document: {
            init: function () {
                $("#modal_procedure_task").find("[name='RecordHistoryType']").select2({
                    dropdownParent: $('#modal_procedure_task'),
                    placeholder: "Seleccionar tipo de documento..."
                });
            }
        },
        acvitiy: {
            init: function () {
                $("#modal_procedure_task").find("[name='ActivityType']").select2({
                    dropdownParent: $('#modal_procedure_task'),
                    placeholder: "Seleccionar tipo de actividad..."
                });
            }
        },
        init: function () {
            select.document.init();
            select.type.init();
            select.acvitiy.init();
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            modal.init();
            select.init();
        }
    }
}();

var procedureAdmissionType = function () {

    var datatable = {
        admissionTypes: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/tramites/procesos-admision/get-asignar-datatable`,
                    type: "GET",
                    data: function (data) {
                        data.procedureId = id;
                        data.search = $("#search-admission-type").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title : "Nombre"
                    },
                    {
                        data: "abbreviation",
                        title : "Abreviación"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<span class="m-switch m-switch--outline m-switch--icon m-switch--primary"><label><input data-id="${row.id}" class="cbk_assigned_admission_type" type="checkbox" ${row.assigned ?"checked='checked'" : ""}"><span></span></label></span>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.admissionTypes.object.ajax.reload();
            },
            events: {
                onAssigned: function () {
                    $("#procedure-admission-types-datatable-get").on("click",".cbk_assigned_admission_type", function () {
                        var admissionTypeId = $(this).data("id");
                        mApp.block("#procedure-admission-types-datatable-get", {
                            message: "Guardando datos..."
                        });

                        $.ajax({
                            url: `/admin/tramites/procesos-admision/agregar-eliminar?procedureId=${id}&admissionTypeId=${admissionTypeId}`,
                            type : "POST"
                        })
                            .done(function () {
                                datatable.admissionTypes.reload();
                                toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                            })
                            .fail(function () {
                                toastr.error(e.responseText, _app.constants.toastr.title.error);
                            })
                            .always(function () {
                                mApp.unblock("#procedure-admission-types-datatable-get");
                            })

                    })
                },
                init: function () {
                    this.onAssigned();
                }
            },
            init: function () {
                datatable.admissionTypes.object = $("#procedure-admission-types-datatable-get").DataTable(datatable.admissionTypes.options);
                datatable.admissionTypes.events.init();
            }
        },
        init: function () {
            datatable.admissionTypes.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search-admission-type").doneTyping(function () {
                datatable.admissionTypes.reload();
            })
        },
        init: function () {
            events.onSearch();
        }
    }

    return {
        reloadAdmissionType: function () {
            datatable.admissionTypes.reload();
        },
        init: function () {
            datatable.init();
            events.init();
        }
    }
}();


$(function () {
    procedure.init();
    procedureRequirement.init();
    procedureResolution.init();
    procedureDependency.init();
    procedureRole.init();
    procedureTask.init();
    procedureAdmissionType.init();
    $(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
        procedureRequirement.datatable.getObject("procedure-requirement-datatable-get").adjustCellsWidth();
        procedureResolution.datatable.getObject("procedure-resolution-datatable-get").adjustCellsWidth();
        procedureDependency.datatable.getObject("procedure-dependency-datatable-get").adjustCellsWidth();
        //procedureRole.datatable.getObject("procedure-role-datatable-get").adjustCellsWidth();
    });
});
