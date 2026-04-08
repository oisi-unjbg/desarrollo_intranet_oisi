var InitApp = function () {

    var arrayEvaluations = stringArray;
    var arrayExtraCredits = extraCreditsArray;
    var arrayGradeCredits = gradeCreditsArray;
    var arrayConcepts;

    var form = {
        init: function () {
            this.configuration.init();
            this.evaluation.init();
            this.disapprovedConcept.init();

            this.unbeatenCredits.init();
            this.meritCredits.init();

            this.averageGradeCredits.init();
        },
        configuration: {
            init: function () {
                $("#configForm").validate({
                    submitHandler: function (e) {

                        var formData = new FormData(e);

                        swal({
                            title: "Confirmación de cambios",
                            text: "Se actualizaran las variables del sistema. Esto afectará de manera inmediata a las funcionalidades relacionadas.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Confirmar",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {

                                if ($("#EvaluationsByCompetence").prop("checked")) {

                                    var total = 0;

                                    arrayEvaluations.forEach(function (element) {
                                        total += (element.percentage * 1);
                                    });

                                    if (total !== 100) {
                                        swal({
                                            title: "Datos incorrectos",
                                            text: "El porcentaje total de las evaluaciones debe ser igual a 100",
                                            type: "error",
                                            showCancelButton: false,
                                            confirmButtonText: "Ok",
                                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                                        });

                                        return false;
                                    }
                                }

                                mApp.block("#configForm");

                                $.ajax({
                                    url: $(e).attr("action"),
                                    type: "POST",
                                    data: formData,
                                    contentType: false,
                                    processData: false
                                }).done(function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                }).fail(function (error) {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }).always(function () {
                                    mApp.unblock("#configForm");
                                });
                            }
                        });
                    }
                });
            }
        },
        evaluation: {
            init: function () {
                $("#evaluation-form").validate({
                    submitHandler: function (e) {

                        var id = $("#Id").val();
                        var total = 0;

                        var selectdata = $("#type-select").select2("data");

                        var object = {
                            name: $("#Name").val(),
                            typeId: selectdata[0].id,
                            type: selectdata[0].text,
                            percentage: $("#Percentage").val()
                        };

                        if (id === "") {

                            arrayEvaluations.forEach(function (element) {
                                total += (element.percentage * 1);
                            });

                            if (total + 1 * object.percentage > 100) {
                                swal({
                                    title: "Datos incorrectos",
                                    text: "El porcentaje total de las evaluaciones debe ser igual a 100",
                                    type: "error",
                                    showCancelButton: false,
                                    confirmButtonText: "Ok",
                                    confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                                });
                                return false;
                            }

                            arrayEvaluations.push(object);

                        } else {

                            arrayEvaluations.forEach(function (element) {
                                total += (element.percentage * 1);
                            });

                            total = total - arrayEvaluations[id].percentage * 1 + object.percentage * 1;

                            if (total > 100) {
                                swal({
                                    title: "Datos incorrectos",
                                    text: "El porcentaje total de las evaluaciones debe ser igual a 100",
                                    type: "error",
                                    showCancelButton: false,
                                    confirmButtonText: "Ok",
                                    confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                                });
                                return false;
                            }

                            arrayEvaluations[id] = object;
                        }

                        datatable.evaluations.reload();

                        $("#evaluation-modal").modal("hide");

                        $("#evaluation-form").resetForm();

                        return false;
                    }
                });
            }
        },
        disapprovedConcept: {
            object: null,
            init: function () {
                this.object = $("#disapprovedcourse-form").validate({
                    submitHandler: function (e) {

                        var id = $("#disapprovedCourseId").val();

                        var concept = $("#concept-select").select2("data");
                        var admissionType = $("#admission-type-select").select2("data");
                        var paymentCategory = $("#payment-category-select").select2("data");

                        var object = {
                            try: Number($("#try").val()),
                            conceptId: concept[0].id,
                            description: concept[0].text,
                            isCostPerCredit: $("#isCostPerCredit").prop("checked"),
                            admissionTypeId: admissionType.length > 0 ? admissionType[0].id : null,
                            admissionType: admissionType.length > 0 ? admissionType[0].text : null,
                            paymentCategoryId: paymentCategory.length > 0 ? paymentCategory[0].id : null,
                            paymentCategory: paymentCategory.length > 0 ? paymentCategory[0].text : null
                        };

                        if (id === "") {
                            datatable.disapprovedConcepts.add(object);
                        } else {
                            datatable.disapprovedConcepts.edit(id, object);
                        }

                        $("#disapproved-modal").modal("hide");

                        $("#concept-select").val(null).trigger("change");
                        $("#admission-type-select").val(null).trigger("change");
                        form.disapprovedConcept.object.resetForm();

                        return false;
                    }
                });
            }
        },
        meritCredits: {
            object: null,
            init: function () {
                this.object = $("#merit-credits-form").validate({
                    submitHandler: function (e) {

                        var index = $("#meritIndex").val();
                        var id = $("#meritId").val();

                        var type = $("#meritType").val();
                        var name = $("#meritName").val();
                        var credits = $("#meritCredits").val();

                        var object = {
                            credits: credits,
                            end: null,
                            id: id,
                            meritType: type,
                            name: `${name}`,
                            start: null
                        };

                        console.log(object);

                        if (index === "" || index == null) {
                            console.log("creado");
                            datatable.extraCreditsConfiguration.add(object);
                        } else {
                            console.log("editado");
                            datatable.extraCreditsConfiguration.edit(index, object);
                        }

                        $("#merit-credits-modal").modal("hide");
                        form.meritCredits.object.resetForm();
                        return false;
                    }
                });
            }
        },
        unbeatenCredits: {
            object: null,
            init: function () {
                this.object = $("#unbeaten-credits-form").validate({
                    submitHandler: function (e) {

                        var index = $("#unbeatenIndex").val();
                        var id = $("#unbeatenId").val();
                        var start = $("#gradeStart").val();
                        var end = $("#gradeEnd").val();
                        var credits = $("#unbeatenCredits").val();

                        var objectStart = Number(start);
                        var objectEnd = Number(end);

                        if (objectStart > objectEnd) {
                            $("#unbeaten-credits-msg-txt").html("El promedio final no puede ser menor al promedio inicial del rango");
                            $("#unbeaten-credits-modal-form-alert").removeClass("m--hide");
                            return false;
                        }

                        var object = {
                            credits: credits,
                            end: end,
                            id: id,
                            meritType: null,
                            name: `${objectStart.toFixed(2)} - ${objectEnd.toFixed(2)}`,
                            start: start
                        };

                        console.log(object);

                        if (index === "" || index == null) {
                            console.log("creado");
                            datatable.extraCreditsConfiguration.add(object);
                        } else {
                            console.log("editado");
                            datatable.extraCreditsConfiguration.edit(index, object);
                        }

                        $("#unbeaten-credits-modal").modal("hide");
                        form.unbeatenCredits.object.resetForm();

                        return false;
                    }
                });
            }
        },
        averageGradeCredits: {
            object: null,
            init: function () {
                this.object = $("#average-grade-credits-form").validate({
                    submitHandler: function (e) {

                        var index = $("#averageGradeIndex").val();
                        var id = $("#averageGradeId").val();

                        var start = $("#averageGradeStart").val();
                        var end = $("#averageGradeEnd").val();

                        var greaterThan = $("#averageGradeGreaterThanOrEqual").is(":checked");
                        var lessThan = $("#averageGradeLessThanOrEqual").is(":checked");

                        var credits = $("#averageGradeCredits").val();

                        var objectStart = Number(start);
                        var objectEnd = Number(end);

                        if (objectStart > objectEnd) {
                            $("#average-grade-credits-msg-txt").html("El promedio final no puede ser menor al promedio inicial del rango");
                            $("#average-grade-credits-modal-form-alert").removeClass("m--hide");
                            return false;
                        }

                        var name = `${objectStart.toFixed(2)}`;

                        if (greaterThan) name += ` <= y `;
                        else name += ` < y `;

                        if (lessThan) name += ` <= ${objectEnd.toFixed(2)}`;
                        else name += ` < ${objectEnd.toFixed(2)}`;

                        var object = {
                            credits: credits,
                            end: end,
                            id: id,
                            name: name,
                            start: start,
                            greaterThan: greaterThan,
                            lessThan: lessThan
                        };

                        console.log(object);
                        console.log(index);

                        var valid = true;
                        if (index === "" || index == null) {
                            valid = datatable.averageGradeCredits.validate(object);
                        } else {
                            valid = datatable.averageGradeCredits.validate(object, index);
                        }

                        if (!valid) {
                            $("#average-grade-credits-msg-txt").html("Cruce en el rango de promedios semestrales indicados con los existentes");
                            $("#average-grade-credits-modal-form-alert").removeClass("m--hide");
                            return false;
                        }


                        if (index === "" || index == null) {
                            console.log("creado");
                            datatable.averageGradeCredits.add(object);
                        } else {
                            console.log("editado");
                            datatable.averageGradeCredits.edit(index, object);
                        }

                        $("#average-grade-credits-modal").modal("hide");
                        form.averageGradeCredits.object.resetForm();

                        return false;
                    }
                });
            }
        }
    };

    var select = {
        general: {
            init: function () {
                $.ajax({
                    url: ("/tipos-autorizacion/get").proto().parseURL()
                }).done(function (data) {
                    $("#InstitutionAuthorizationType").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#InstitutionAuthorizationType").val($("#institutionAuthorizationType").val()).trigger("change");
                });
                $.ajax({
                    url: ("/tipos-constitucion/get").proto().parseURL()
                }).done(function (data) {
                    $("#InstitutionConstitutionType").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#InstitutionConstitutionType").val($("#institutionConstitutionType").val()).trigger("change");
                });
                $.ajax({
                    url: ("/vigencia/get").proto().parseURL()
                }).done(function (data) {
                    $("#InstitutionValidity").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#InstitutionValidity").val($("#institutionValidity").val()).trigger("change");
                });
                $.ajax({
                    url: ("/tipo-gestion/get").proto().parseURL()
                }).done(function (data) {
                    $("#InstitutionManagementType").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#InstitutionManagementType").val($("#institutionManagementType").val()).trigger("change");
                });


                $("#ExtraCreditsModality").select2({
                    minimumResultsForSearch: -1
                });
            }
        },
        concept: {
            init: function () {
                $.ajax({
                    url: ("/conceptos/get").proto().parseURL()
                }).done(function (data) {
                    $("#reservationProcedureSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#reservationProcedureSelect").val($("#reservationProcedureId").val()).trigger("change");

                    $("#procedureSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#procedureSelect1").val($("#procedureId1").val()).trigger("change");
                    $("#procedureSelect2").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#procedureSelect2").val($("#procedureId2").val()).trigger("change");


                    $("#dcwcProcedureSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#dcwcProcedureSelect1").val($("#dcwcProcedureId1").val()).trigger("change");
                    $("#dcwcProcedureSelect2").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#dcwcProcedureSelect2").val($("#dcwcProcedureId2").val()).trigger("change");

                    $("#specialProcedureSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#specialProcedureSelect1").val($("#specialProcedureId1").val()).trigger("change");
                    $("#specialProcedureSelect2").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#specialProcedureSelect2").val($("#specialProcedureId2").val()).trigger("change");

                    $("#regularProcedureSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#regularProcedureSelect").val($("#regularProcedureId").val()).trigger("change");

                    $("#unbeatenProcedureSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#unbeatenProcedureSelect").val($("#unbeatenProcedureId").val()).trigger("change");

                    $("#admissionProcedureSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#admissionProcedureSelect").val($("#admissionProcedureId").val()).trigger("change");

                    $("#extemporaneousProcedureSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#extemporaneousProcedureSelect").val($("#extemporaneousProcedureId").val()).trigger("change");


                    $("#stctConceptSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#stctConceptSelect1").val($("#secondTimeCourseTotalCostConceptId").val()).trigger("change");

                    $("#stccConceptSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#stccConceptSelect1").val($("#secondTimeCourseCreditCostConceptId").val()).trigger("change");

                    $("#ttctConceptSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#ttctConceptSelect1").val($("#thirdTimeCourseTotalCostConceptId").val()).trigger("change");
                    $("#ttccConceptSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#ttccConceptSelect1").val($("#thirdTimeCourseCreditCostConceptId").val()).trigger("change");



                    $("#ftctConceptSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#ftctConceptSelect1").val($("#fourthTimeCourseTotalCostConceptId").val()).trigger("change");
                    $("#ftccConceptSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#ftccConceptSelect1").val($("#fourthTimeCourseCreditCostConceptId").val()).trigger("change");

                    $("#concept-select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10,
                        dropdownParent: $("#disapproved-modal")
                    });

                    $("#directedCourseConceptSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#directedCourseConceptSelect").val($("#directedCourseConceptId").val()).trigger("change");

                    $("#reentryConceptSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10,
                        allowClear: true
                    });
                    $("#reentryConceptSelect").val($("#reentryConceptId").val()).trigger("change");

                    $("#extraPaymentProcedureSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#extraPaymentProcedureSelect").val($("#extraPaymentProcedureId").val()).trigger("change");

                    $("#exoneratedCourseConceptSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#exoneratedCourseConceptSelect").val($("#exoneratedCourseConceptId").val()).trigger("change");
                });
            }
        },
        evaluationType: {
            init: function () {
                $.ajax({
                    url: ("/tipos-evaluaciones/get").proto().parseURL()
                }).done(function (data) {
                    $("#type-select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        },
        survey: {
            init: function () {
                $.ajax({
                    url: "/get-encuestas-pre-matricula/activas",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#PreEnrollmentSurvey").select2({
                            placeholder: "Seleccionar encuesta",
                            data: e
                        })

                        $("#PreEnrollmentSurvey").val($("#preEnrollmentSurvey_Id").val()).trigger("change");
                    })
            }
        },
        admissionType: {
            init: function () {
                $.ajax({
                    url: "/tiposadmision/get".proto().parseURL(),
                    type: "GET"
                })
                    .done(function (data) {
                        $("#admission-type-select").select2({
                            data: data.items,
                            minimumResultsForSearch: 10,
                            dropdownParent: $("#disapproved-modal"),
                            allowClear: true
                        });

                        $("#admission-type-select").val(null).trigger("change");
                    })
            }
        },
        paymentCategory: {
            init: function () {
                $.ajax({
                    url: "/escalas-pago/get".proto().parseURL(),
                    type: "GET"
                })
                    .done(function (data) {
                        $("#payment-category-select").select2({
                            data: data.items,
                            minimumResultsForSearch: 10,
                            dropdownParent: $("#disapproved-modal"),
                            allowClear: true
                        });

                        $("#payment-category-select").val(null).trigger("change");
                    })
            }
        }
    };

    var datatable = {
        evaluations: {
            object: null,
            data: [],
            options: {
                responsive: true,
                processing: false,
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: false,
                pageLength: 50,
                ordering: true,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                language: {
                    "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                    "lengthMenu": "",
                    "infoEmpty": "",
                    "zeroRecords": "No existen registros",
                    "info": "",
                    "infoFiltered": "_MAX_ / _TOTAL_",
                    "paginate": {
                        "next": ">>",
                        "previous": "<<"
                    }
                },
                data: arrayEvaluations,
                columns: [
                    {
                        title: "Nombre",
                        data: "name",
                        render: function (data, type, full, meta) {
                            var html = `${data}` +
                                `<input name="Evaluations[${meta.row}].Name" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Tipo",
                        data: null,
                        render: function (data, type, full, meta) {
                            var html = `${data.type}` +
                                `<input name="Evaluations[${meta.row}].TypeId" hidden value="${data.typeId}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "%",
                        data: "percentage",
                        render: function (data, type, full, meta) {
                            var html = `${data}` +
                                `<input name="Evaluations[${meta.row}].Percentage" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data, type, full, meta) {

                            var btn = `<button type="button"data-id="${meta.row}" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button>` +
                                ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${meta.row}"><i class="la la-trash"></i></button>`;

                            return btn;
                        }
                    }
                ]
            },
            init: function () {
                datatable.evaluations.object = $("#evaluation-table").DataTable(datatable.evaluations.options);

                $('#evaluation-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    arrayEvaluations.splice(id, 1);

                    datatable.evaluations.reload();
                });

                $('#evaluation-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();

                    var id = $(this).data("id");

                    $("#Name").val(object.name);
                    $("#Type").val(object.typeId).trigger("change");
                    $("#Percentage").val(object.percentage);

                    $("#Id").val(id);

                    $("#evaluation-modal").modal("show");
                });
            },
            reload: function () {
                datatable.evaluations.object.clear().draw();
                datatable.evaluations.object.rows.add(arrayEvaluations); // Add new data
                datatable.evaluations.object.columns.adjust().draw(); // Redraw the DataTable
            }
        },
        disapprovedConcepts: {
            object: null,
            data: [],
            options: {
                ajax: {
                    url: "/admin/configuracion/conceptos-cursos/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    },
                    dataSrc: ""
                },
                serverSide: false,
                filter: false,
                paging: false,
                ordering: true,
                columns: [
                    {
                        title: "Intento",
                        data: "try",
                        render: function (data, type, full, meta) {
                            var html = `${data}` +
                                `<input name="Concepts[${meta.row}].Try" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Concepto",
                        data: null,
                        render: function (data, type, full, meta) {
                            var html = `${data.description}` +
                                `<input name="Concepts[${meta.row}].ConceptId" hidden value="${data.conceptId}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Por cred.",
                        data: "isCostPerCredit",
                        orderable: false,
                        render: function (data, type, full, meta) {
                            var text = data === true ? "Si" : "No";

                            var html = `${text}` +
                                `<input name="Concepts[${meta.row}].IsCostPerCredit" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Modalidad",
                        data: null,
                        render: function (data, type, full, meta) {
                            var text = data.admissionType == null ? "-" : data.admissionType;

                            var html = `${text}` +
                                `<input name="Concepts[${meta.row}].AdmissionTypeId" hidden value="${data.admissionTypeId}"/>` +
                                `<input name="Concepts[${meta.row}].PaymentCategoryId" hidden value="${data.paymentCategoryId}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data, type, full, meta) {

                            var btn = `<button type="button" data-id="${meta.row}" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button>` +
                                ` <button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${meta.row}"><i class="la la-trash"></i></button>`;

                            return btn;
                        }
                    }
                ]
            },
            init: function () {

                this.object = $("#disapproved-table").DataTable(this.options);

                $('#disapproved-table').on('click', '.btn-delete', function (e) {
                    datatable.disapprovedConcepts.object.row($(this).parents('tr')).remove().draw();
                });

                $('#disapproved-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();

                    var id = $(this).data("id");

                    $("#try").val(object.try);
                    $("#concept-select").val(object.conceptId).trigger("change");

                    if (object.isCostPerCredit === true) $("#isCostPerCredit").prop("checked", true);
                    else $("#isCostPerCredit").prop("checked", false);

                    $("#disapprovedCourseId").val(id);

                    $("#admission-type-select").val(object.admissionTypeId).trigger("change");
                    $("#payment-category-select").val(object.paymentCategoryId).trigger("change");
                    $("#disapproved-modal").modal("show");
                });
            },
            add: function (object) {
                var data = this.object.rows().data().toArray();
                var add = true;

                data.forEach(function (element) {
                    if (element.try === object.try && element.admissionTypeId == object.admissionTypeId && element.paymentCategoryId == object.paymentCategoryId) {
                        swal({
                            title: "N° Intento ya existe",
                            text: "Ya existe un concepto asignado al n° intento indicado",
                            type: "error",
                            showCancelButton: false,
                            confirmButtonText: "Ok",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                        });
                        add = false;
                    }
                });
                if (add) {
                    this.object.row.add(object).draw();
                }
            },
            edit: function (index, object) {
                var data = this.object.rows().data().toArray();
                var edit = true;

                data.forEach(function (element, i) {
                    if (element.try === object.try && element.admissionTypeId == object.admissionTypeId && element.paymentCategoryId == object.paymentCategoryId && i !== Number(index)) {
                        swal({
                            title: "N° Intento ya existe",
                            text: "Ya existe un concepto asignado al n° intento indicado",
                            type: "error",
                            showCancelButton: false,
                            confirmButtonText: "Ok",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                        });
                        edit = false;
                    }
                });
                if (edit) {
                    this.object.row(index).data(object).draw();
                }
            }
        },
        extraCreditsConfiguration: {
            object: null,
            data: [],
            options: {
                data: arrayExtraCredits,
                serverSide: false,
                filter: false,
                paging: false,
                ordering: true,
                columns: [
                    {
                        title: "Nombre",
                        data: null,
                        render: function (data, type, full, meta) {
                            var html = `${data.name}`
                                + `<input name="ExtraCreditConfigurations[${meta.row}].Id" hidden value="${data.id}"/>`
                                + `<input name="ExtraCreditConfigurations[${meta.row}].Start" hidden value="${data.start}"/>`
                                + `<input name="ExtraCreditConfigurations[${meta.row}].End" hidden value="${data.end}"/>`
                                + `<input name="ExtraCreditConfigurations[${meta.row}].MeritType" hidden value="${data.meritType}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Créditos",
                        data: null,
                        render: function (data, type, full, meta) {
                            var html = `${data.credits}`
                                + `<input name="ExtraCreditConfigurations[${meta.row}].Credits" hidden value="${data.credits}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data, type, full, meta) {

                            var btn = `<button type="button" data-id="${meta.row}" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button>`;

                            if ($("#ExtraCreditsModality").val() != 2) {
                                btn = btn + ` <button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${meta.row}"><i class="la la-trash"></i></button>`;
                            }

                            return btn;
                        }
                    }
                ]
            },
            init: function () {

                this.object = $("#extracredits-table").DataTable(this.options);

                $('#extracredits-table').on('click', '.btn-delete', function (e) {
                    datatable.extraCreditsConfiguration.object.row($(this).parents('tr')).remove().draw();
                });

                $('#extracredits-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    var index = $(this).data("id");

                    if ($("#ExtraCreditsModality").val() == 1) {
                        $("#unbeatenIndex").val(index);
                        $("#unbeatenId").val(object.id);
                        $("#gradeStart").val(object.start);
                        $("#gradeEnd").val(object.end);
                        $("#unbeatenCredits").val(object.credits);

                        $("#unbeaten-credits-modal").modal("show");
                    }
                    else {
                        $("#meritIndex").val(index);
                        $("#meritId").val(object.id);
                        $("#meritType").val(object.meritType);

                        $("#meritName").val(object.name);
                        $("#meritCredits").val(object.credits);

                        $("#merit-credits-modal").modal("show");
                    }

                });
            },
            add: function (object) {
                var data = this.object.rows().data().toArray();
                var add = true;

                data.forEach(function (element) {

                    console.log(element.start);
                    console.log(element.end);
                    console.log(object.start);
                    console.log(object.end);
                    console.log("----");

                    var elementStart = Number(element.start);
                    var elementEnd = Number(element.end);
                    var objectStart = Number(object.start);
                    var objectEnd = Number(object.end);

                    if ((elementStart <= objectStart && objectStart <= elementEnd)
                        || (elementStart <= objectEnd && objectEnd <= elementEnd)) {
                        swal({
                            title: "Cruce en rango de notas",
                            text: "Ya existe un rango de notas con la nota indicada",
                            type: "error",
                            showCancelButton: false,
                            confirmButtonText: "Ok",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                        });
                        add = false;
                    }
                });

                if (add) {
                    this.object.row.add(object).draw();
                }
            },
            edit: function (index, object) {
                var data = this.object.rows().data().toArray();
                var edit = true;

                if ($("#ExtraCreditsModality").val() == 1) {
                    data.forEach(function (element, i) {
                        console.log(i);
                        console.log(index);

                        var elementStart = Number(element.start);
                        var elementEnd = Number(element.end);
                        var objectStart = Number(object.start);
                        var objectEnd = Number(object.end);

                        if (/*id !== element.id*/ i !== Number(index) && ((elementStart <= objectStart && objectStart <= elementEnd)
                            || (elementStart <= objectEnd && objectEnd <= elementEnd))) {
                            swal({
                                title: "Cruce en rango de notas",
                                text: "Ya existe un rango de notas con la nota indicada",
                                type: "error",
                                showCancelButton: false,
                                confirmButtonText: "Ok",
                                confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                            });
                            edit = false;
                        }
                    });
                }

                if (edit) {
                    this.object.row(index).data(object).draw();
                }
            },
            reset: function () {
                console.log("reinicio");
                console.log(extraCreditsModality);
                console.log($("#ExtraCreditsModality").val());

                this.object.clear();

                if (extraCreditsModality == 1 && $("#ExtraCreditsModality").val() == 2) {

                    var data = [
                        {
                            credits: 0,
                            end: null,
                            id: "00000000-0000-0000-0000-000000000000",
                            meritType: 2,
                            name: "Tercio Superior",
                            start: null
                        },
                        {
                            credits: 0,
                            end: null,
                            id: "00000000-0000-0000-0000-000000000000",
                            meritType: 3,
                            name: "Quinto Superior",
                            start: null
                        },
                        {
                            credits: 0,
                            end: null,
                            id: "00000000-0000-0000-0000-000000000000",
                            meritType: 4,
                            name: "Décimo Superior",
                            start: null
                        }
                    ];

                    this.object.rows.add(data).draw();
                } else if (extraCreditsModality == 2 && $("#ExtraCreditsModality").val() == 1) {
                    var data = [];
                    this.object.rows.add(data).draw();
                } else {
                    this.object.rows.add(extraCreditsArray).draw();
                }
            }
        },
        averageGradeCredits: {
            object: null,
            data: [],
            options: {
                data: arrayGradeCredits,
                serverSide: false,
                filter: false,
                paging: false,
                ordering: true,
                //order: [[0, "asc"]],
                columns: [
                    {
                        title: "Promedio ponderado semestral",
                        data: null,
                        orderable: false,
                        render: function (data, type, full, meta) {
                            var html = `${data.name}`
                                + `<input name="AverageGradeCredits[${meta.row}].Id" hidden value="${data.id}"/>`
                                + `<input name="AverageGradeCredits[${meta.row}].Start" hidden value="${data.start}"/>`
                                + `<input name="AverageGradeCredits[${meta.row}].End" hidden value="${data.end}"/>`
                                + `<input name="AverageGradeCredits[${meta.row}].GreaterThan" hidden value="${data.greaterThan}"/>`
                                + `<input name="AverageGradeCredits[${meta.row}].LessThan" hidden value="${data.lessThan}"/>`
                                + `<input name="AverageGradeCredits[${meta.row}].Name" hidden value="${data.name}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Créditos",
                        data: null,
                        orderable: false,
                        render: function (data, type, full, meta) {
                            var html = `${data.credits}`
                                + `<input name="AverageGradeCredits[${meta.row}].Credits" hidden value="${data.credits}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data, type, full, meta) {

                            var btn = `<button type="button" data-id="${meta.row}" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button>`;
                            btn = btn + ` <button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${meta.row}"><i class="la la-trash"></i></button>`;

                            return btn;
                        }
                    }
                ]
            },
            init: function () {

                this.object = $("#average-grade-credits-table").DataTable(this.options);

                $('#average-grade-credits-table').on('click', '.btn-delete', function (e) {
                    datatable.averageGradeCredits.object.row($(this).parents('tr')).remove().draw();
                });

                $('#average-grade-credits-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    var index = $(this).data("id");

                    $("#averageGradeIndex").val(index);

                    $("#averageGradeId").val(object.id);
                    $("#averageGradeStart").val(object.start);
                    $("#averageGradeEnd").val(object.end);
                    $("#averageGradeCredits").val(object.credits);

                    $("#averageGradeGreaterThanOrEqual").prop('checked', object.greaterThan);
                    $("#averageGradeLessThanOrEqual").prop('checked', object.lessThan);

                    if (object.greaterThan) {
                        $("#gradeGreaterThan").html("<=");
                    } else {
                        $("#gradeGreaterThan").html("<");
                    }

                    if (object.lessThan) {
                        $("#gradeLessThan").html("<=");
                    } else {
                        $("#gradeLessThan").html("<");
                    }

                    $("#average-grade-credits-modal").modal("show");
                });
            },
            add: function (object) {
                //var object = {
                //    credits: credits,
                //    end: end,
                //    id: id,
                //    name: name,
                //    start: start,
                //    greaterThan: greaterThan,
                //    lessThan: lessThan
                //};

                var data = this.object.rows().data().toArray();
                var add = true;

                var objectStart = Number(object.start);
                var objectEnd = Number(object.end);
                var objectGreaterThan = Number(object.greaterThan);
                var objectLessThan = Number(object.lessThan);

                data.forEach(function (element) {

                    var elementStart = Number(element.start);
                    var elementEnd = Number(element.end);
                    var elementGreaterThan = Number(element.greaterThan);
                    var elementLessThan = Number(element.lessThan);

                    if ((objectGreaterThan && elementLessThan && objectStart == elementEnd)
                        || (objectLessThan && elementGreaterThan && elementStart == objectEnd)
                        || (elementStart < objectStart && objectStart < elementEnd)
                        || (elementStart < objectEnd && objectEnd < elementEnd)) {
                        swal({
                            title: "Cruce en rango de notas",
                            text: "Ya existe un rango de notas con la nota indicada",
                            type: "error",
                            showCancelButton: false,
                            confirmButtonText: "Ok",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                        });
                        add = false;
                    }
                });

                if (add) {
                    this.object.row.add(object).draw();
                }
            },
            edit: function (index, object) {
                var data = this.object.rows().data().toArray();
                var edit = true;

                var objectStart = Number(object.start);
                var objectEnd = Number(object.end);
                var objectGreaterThan = Number(object.greaterThan);
                var objectLessThan = Number(object.lessThan);

                data.forEach(function (element, i) {
                    console.log(i);
                    console.log(index);

                    var elementStart = Number(element.start);
                    var elementEnd = Number(element.end);
                    var elementGreaterThan = Number(element.greaterThan);
                    var elementLessThan = Number(element.lessThan);

                    if (i !== Number(index) && ((objectGreaterThan && elementLessThan && objectStart == elementEnd)
                        || (objectLessThan && elementGreaterThan && elementStart == objectEnd)
                        || (elementStart < objectStart && objectStart < elementEnd)
                        || (elementStart < objectEnd && objectEnd < elementEnd))) {
                        swal({
                            title: "Cruce en rango de notas",
                            text: "Ya existe un rango de notas con la nota indicada",
                            type: "error",
                            showCancelButton: false,
                            confirmButtonText: "Ok",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                        });
                        edit = false;
                    }
                });

                if (edit) {
                    this.object.row(index).data(object).draw();
                }
            },
            validate: function (object, index = null) {
                var data = this.object.rows().data().toArray();
                var valid = true;

                var objectStart = Number(object.start);
                var objectEnd = Number(object.end);
                var objectGreaterThan = Number(object.greaterThan);
                var objectLessThan = Number(object.lessThan);

                console.log(this.object.rows().data());

                data.forEach(function (element, i) {
                    console.log(`${index} == ${i}`);
                    if (index == null || (index != null && i !== Number(index))) {
                        console.log("entro");

                        var elementStart = Number(element.start);
                        var elementEnd = Number(element.end);
                        var elementGreaterThan = Number(element.greaterThan);
                        var elementLessThan = Number(element.lessThan);

                        if (((objectGreaterThan && elementLessThan && objectStart == elementEnd)
                            || (objectLessThan && elementGreaterThan && elementStart == objectEnd)
                            || (elementStart < objectStart && objectStart < elementEnd)
                            || (elementStart < objectEnd && objectEnd < elementEnd))) {
                            valid = false;
                            console.log(`${elementStart}${elementGreaterThan} ${elementEnd}${elementLessThan}`);
                        }
                    }
                });

                console.log(valid);
                return valid;
            },
            reset: function () {
                this.object.clear();
                var data = [];
                this.object.rows.add(data).draw();
            }
        }
    };

    var events = {
        init: function () {
            $("input[type=radio][name=TermCreditsModality]").change(function () {
                if (this.value == '1') {
                    $("#unbeaten-student-credits-label").html("Cantidad de créditos adicionales para estudiantes invictos");
                }
                else if (this.value == '2') {
                    $("#unbeaten-student-credits-label").html("Cantidad de créditos disponibles para estudiantes invictos");
                }

                if (this.value == '4') {
                    $("#average-grade-credits-table-container").removeClass("m--hide");
                }
                else {
                    $("#average-grade-credits-table-container").addClass("m--hide");
                }
            });

            $("#EvaluationsByCompetence").change(function () {
                if (this.checked) {
                    $("#table-container").removeClass("m--hide");
                } else {
                    $("#table-container").addClass("m--hide");
                }
            });

            $('#ExonerateRegularStudentsFromPayment').change(function () {
                if (this.checked) {
                    $("#unbeatenProcedureSelect").attr('disabled', true);
                }
                else {
                    $("#unbeatenProcedureSelect").removeAttr('disabled');
                }
            });

            $('#evaluation-modal').on('hidden.bs.modal', function (e) {
                $("#evaluation-form").resetForm();
            });

            $('#disapproved-modal').on('hidden.bs.modal', function (e) {
                $("#disapprovedcourse-form").resetForm();
                $("#concept-select").val(null).trigger("change");
                $("#admission-type-select").val(null).trigger("change");
                $("#payment-category-select").val(null).trigger("change");
            });

            $("#concept-select").on("change", function (e) {
                $(this).valid();
            });

            $('#student-user-format').keyup(function () {
                functions.previewFormat();
            });


            $("#ExtraCreditsModality").on("change", function (e) {
                if ($(this).val() == 1) {
                    $("#unbeaten-by-range-container").removeClass("m--hide");

                    if ($('#UnbeatenStudentsCreditsByRange').prop('checked')) {
                        $("#unbeaten-credits-container").addClass("m--hide");
                        $("#unbeaten-credits-table-container").removeClass("m--hide");
                        $("#new-unbeaten-range").removeClass("m--hide");
                    } else {
                        $("#unbeaten-credits-container").removeClass("m--hide");
                        $("#unbeaten-credits-table-container").addClass("m--hide");
                        $("#new-unbeaten-range").addClass("m--hide");
                    }
                }
                else {
                    $("#unbeaten-by-range-container").addClass("m--hide");

                    $("#unbeaten-credits-container").addClass("m--hide");
                    $("#unbeaten-credits-table-container").removeClass("m--hide");
                    $("#new-unbeaten-range").addClass("m--hide");
                }

                datatable.extraCreditsConfiguration.reset();
            });

            $("#UnbeatenStudentsCreditsByRange").change(function () {
                if (this.checked) {
                    $("#unbeaten-credits-container").addClass("m--hide");
                    $("#unbeaten-credits-table-container").removeClass("m--hide");
                    $("#new-unbeaten-range").removeClass("m--hide");
                } else {
                    $("#unbeaten-credits-container").removeClass("m--hide");
                    $("#unbeaten-credits-table-container").addClass("m--hide");
                    $("#new-unbeaten-range").addClass("m--hide");
                }
            });


            $('#unbeaten-credits-modal').on('hidden.bs.modal', function (e) {
                $("#unbeaten-credits-form").resetForm();
                $("#unbeaten-credits-modal-form-alert").addClass("m--hide");
            });
            $('#merit-credits-modal').on('hidden.bs.modal', function (e) {
                $("#merit-credits-form").resetForm();
            });

            $('#EnableCreditsForLowGradeStudents').change(function () {
                if (this.checked) {
                    $("#LowGradeStudentsMaximumGrade").removeAttr('disabled');
                    $("#LowGradeStudentsCredits").removeAttr('disabled');
                }
                else {
                    $("#LowGradeStudentsMaximumGrade").attr('disabled', true);
                    $("#LowGradeStudentsCredits").attr('disabled', true);
                }
            });

            $('#EnabledPreEnrollmentSurvey').change(function () {
                if (this.checked) {
                    $("#PreEnrollmentSurvey").removeAttr('disabled');
                }
                else {
                    $("#PreEnrollmentSurvey").attr('disabled', true);
                }
            });


            $("#averageGradeGreaterThanOrEqual").change(function () {
                console.log("entro");
                console.log(this.checked);
                if (this.checked) {
                    $("#gradeGreaterThan").html("<=");
                } else {
                    $("#gradeGreaterThan").html("<");
                }
            });

            $("#averageGradeLessThanOrEqual").change(function () {
                if (this.checked) {
                    $("#gradeLessThan").html("<=");
                } else {
                    $("#gradeLessThan").html("<");
                }
            });

            $('#average-grade-credits-modal').on('hidden.bs.modal', function (e) {
                $("#average-grade-credits-form").resetForm();
                $("#average-grade-credits-modal-form-alert").addClass("m--hide");

                $("#gradeGreaterThan").html("<");
                $("#gradeLessThan").html("<");
            });

            $('#EnablePaymentExtraAcademicYears').change(function () {
                if (this.checked) {
                    $("#extraPaymentProcedureSelect").removeAttr('disabled');
                }
                else {
                    $("#extraPaymentProcedureSelect").attr('disabled', true);
                }
            });


            $("#EnableStudentStatusByGrade").change(function () {
                if (this.checked) {
                    $("#UnbeatenStudentLessThanGrade").removeAttr('disabled');
                    $("#HighPerformanceStudentMinGrade").removeAttr('disabled');
                    $("#RegularStudentMinGrade").removeAttr('disabled');
                    $("#RepeaterStudentLessThanGrade").removeAttr('disabled');

                    $("#DisapprovedCoursesLimit").attr('disabled', true);
                } else {
                    $("#UnbeatenStudentLessThanGrade").attr('disabled', true);
                    $("#HighPerformanceStudentMinGrade").attr('disabled', true);
                    $("#RegularStudentMinGrade").attr('disabled', true);
                    $("#RepeaterStudentLessThanGrade").attr('disabled', true);

                    $("#DisapprovedCoursesLimit").removeAttr('disabled');
                }
            });
        }
    };

    var year = "2021";
    var period = "01";
    var facultyCode = "01";
    var careerCode = "01";
    var modality = "001";
    var correlative = "123";
    var racialIdentity = "01";

    var functions = {
        previewFormat: function () {
            var format = $("#student-user-format").val();
            var arrFormat = format.split('');

            var prevChar = "";
            var string = "";

            var result = "";
            $.each(arrFormat, function (index, value) {
                if (prevChar != "") {
                    if (prevChar == value) {
                        string = `${string}${value}`;
                    }
                    else {
                        switch (prevChar) {
                            case "y":
                                var length = string.length;
                                var part = functions.leftPad(year, length);
                                result = `${result}${part}`;
                                break;
                            case "p":
                                var length = string.length;
                                var part = functions.leftPad(period, length);
                                result = `${result}${part}`;
                                break;
                            case "f":
                                var length = string.length;
                                var part = functions.leftPad(facultyCode, length);
                                result = `${result}${part}`;
                                break;
                            case "c":
                                var length = string.length;
                                var part = functions.leftPad(careerCode, length);
                                result = `${result}${part}`;
                                break;
                            case "m":
                                var length = string.length;
                                var part = functions.leftPad(modality, length);
                                result = `${result}${part}`;
                                break;
                            case "r":
                                var length = string.length;
                                var part = functions.leftPad(correlative, length);
                                result = `${result}${part}`;
                                break;
                            case "o":
                                var length = string.length;
                                var part = functions.leftPad(racialIdentity, length);
                                result = `${result}${part}`;
                                break;
                            default:
                                result = `${result}${string}`;
                        }

                        string = value;
                        prevChar = value;
                    }
                }
                else {
                    string = value;
                    prevChar = value;
                }
            });

            //el ultimo caracter q no se reviso
            if (prevChar != "") {
                switch (prevChar) {
                    case "y":
                        var length = string.length;
                        var part = functions.leftPad(year, length);
                        result = `${result}${part}`;
                        break;
                    case "p":
                        var length = string.length;
                        var part = functions.leftPad(period, length);
                        result = `${result}${part}`;
                        break;
                    case "c":
                        var length = string.length;
                        var part = functions.leftPad(careerCode, length);
                        result = `${result}${part}`;
                        break;
                    case "m":
                        var length = string.length;
                        var part = functions.leftPad(modality, length);
                        result = `${result}${part}`;
                        break;
                    case "r":
                        var length = string.length;
                        var part = functions.leftPad(correlative, length);
                        result = `${result}${part}`;
                        break;
                    case "o":
                        var length = string.length;
                        var part = functions.leftPad(racialIdentity, length);
                        result = `${result}${part}`;
                        break;
                    default:
                        result = `${result}${string}`;
                }
            }

            $("#format-example").html(result);
        },
        leftPad: function (value, length) {
            return ('0'.repeat(length) + value).slice(-length);
        }
    };

    var datetime = {
        init: function () {
            var t;
            t = mUtil.isRTL() ? { leftArrow: '<i class="la la-angle-right"></i>', rightArrow: '<i class="la la-angle-left"></i>' }
                : { leftArrow: '<i class="la la-angle-left"></i>', rightArrow: '<i class="la la-angle-right"></i>' };
            $("#m_datepicker_5").datepicker({ rtl: mUtil.isRTL(), todayHighlight: !0, templates: t });
        }
    };

    return {
        init: function () {
            select.general.init();
            select.concept.init();
            select.survey.init();
            select.admissionType.init();
            select.paymentCategory.init();
            form.init();
            select.evaluationType.init();
            datatable.evaluations.init();
            datatable.disapprovedConcepts.init();
            datatable.averageGradeCredits.init();

            datatable.extraCreditsConfiguration.init();

            events.init();
            functions.previewFormat();

            datetime.init();
        }
    };
}();

$(function () {
    InitApp.init();
});