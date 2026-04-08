var InitApp = function () {
    var i = 0;
    var datatable = {
        courses: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                //pageLength: 50,
                paging: false,
                ajax: {
                    url: `/admin/convalidaciones/convalidar/${$("#Id").val()}/cursos`.proto().parseURL(),
                    type: "GET"
                },
                columns: [
                    {
                        title: "Ciclo",
                        data: "year"
                    }, {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Tipo",
                        data: null,
                        render: function (data) {
                            if (data.isElective === true) {
                                return '<label>Elec.</label>';
                            }
                            return '<label>Oblig.</label>';
                        }
                    },
                    {
                        title: "Cred.",
                        data: "credits"
                    },
                    {
                        title: " ",
                        data: null,
                        render: function (data) {
                            return '<label class="m-checkbox m-checkbox--single m-checkbox--solid m-checkbox--brand"><input type="checkbox" name="Course" value="' + data.id + '"/><span></span></label>';
                        }
                    },
                    {
                        title: "Nota (Opcional)",
                        data: null,
                        render: function (data) {
                            //var tmp = "<input disabled data-id='" + data.id + "' type='text' class='m-input form-control-md form-control " + data.id + " input_qualifications' name='input_qualifications_" + i + "'></input>";
                            var tmp = `<input disabled data-id='${data.id}' type='number' min='${$("#minGrade").val()}' max='20' step='1' class='m-input form-control-md form-control ${data.id} input_qualifications' name='input_qualifications_${i}'></input>`;

                            tmp += `<input type='hidden' type='text' class='${data.id}_evaluationreport_termid m-input form-control-md form-control'></input>`;
                            tmp += `<input type='hidden' type='text' class='${data.id}_evaluationreport_code m-input form-control-md form-control'></input>`;
                            tmp += `<input type='hidden' type='text' class='${data.id}_evaluationreport_id m-input form-control-md form-control'></input>`;
                            tmp += `<input type='hidden' type='text' class='${data.id}_evaluationreport_observations m-input form-control-md form-control'></input>`;

                            i++;
                            return tmp;
                        }
                    },
                    {
                        title: "Detalles",
                        data: null,
                        render: function (data) {
                            var tpm = `<button type='button' disabled data-id='${data.id}' class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only evaluation_report_validate evaluation_report_${data.id}"><i class="la la-edit"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onChecked: function () {
                    $("#form-validate").on("change", "[name='Course']", function () {
                        var value = $(this).val();
                        if ($(this).is(':checked')) {
                            $("." + value).prop("disabled", false);
                            $(".evaluation_report_" + value).prop("disabled", false);
                        } else {
                            $("." + value).prop("disabled", true).val("").trigger("keyup");
                            $(".evaluation_report_" + value).prop("disabled", true);

                            $(`.${value}_evaluationreport_id`).val(null);
                            $(`.${value}_evaluationreport_code`).val(null);
                            $(`.${value}_evaluationreport_termid`).val(null);
                            $(`.${value}_evaluationreport_observations`).val(null);

                        }
                    });
                },
                onKeyDown: function () {
                    //$("#form-validate").on("keydown", ".input_qualifications", function (e) {
                    //    if ((e.keyCode >= 48 && e.keyCode <= 57) || (e.keyCode >= 96 && e.keyCode <= 105) || e.keyCode === 8) {
                    //        console.log(e);
                    //        return true;
                    //    } else {
                    //        return false;
                    //    }
                    //});
                },
                onDrawTable: function () {
                    $('#course_table').on('draw.dt', function () {
                        $(".input_qualifications").each(function () {
                            $(this).rules('add', {
                                isQualification: true
                            });
                        });
                    });
                },
                onEvaluationReportValidaet: function () {
                    $("#course_table").on("click", ".evaluation_report_validate", function () {
                        var id = $(this).data("id");
                        modal.evaluationReportValidate.events.show(id);
                    });
                },
                init: function () {
                    this.onChecked();
                    this.onKeyDown();
                    this.onDrawTable();
                    this.onEvaluationReportValidaet();
                }
            },
            init: function () {
                datatable.courses.object = $("#course_table").DataTable(datatable.courses.options);
                this.events.init();
            }
        },
        history: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                pageLength: 10,
                ajax: {
                    url: `/admin/convalidaciones/convalidar/${$("#Id").val()}/historial`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search_academic_history").val();
                    }
                },
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Periodo",
                        data: "term"
                    },
                    {
                        title: "Acta Asignada",
                        data: "evaluationReport"
                    },
                    {
                        title: "Nota",
                        data: null,
                        render: function (data) {
                            if (data.validated === true) return "<span>Convalidado</span>";

                            else return `<span>${data.grade}</span>`;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (row) {
                            var tpm = `<button type='button' data-id='${row.academichistoryId}' class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only btn-edit-evaluation-report"><i class="la la-edit"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            events: {
                onEditEvaluationReport: function () {
                    $("#history_table").on("click", ".btn-edit-evaluation-report", function () {
                        var id = $(this).data("id");
                        modal.onEditEvaluationReport.events.show(id);
                    });
                },
                init: function () {
                    this.onEditEvaluationReport();
                }
            },
            init: function () {
                datatable.history.object = $("#history_table").DataTable(datatable.history.options);
                datatable.history.events.init();
            }
        }
    };

    var datepicker = {
        init: function () {
            $("#ResolutionDate").datepicker().on("change", function () {
                $(this).valid();
            });
        }
    };

    var validate = {
        init: function () {
            $("#form-validate").validate({
                submitHandler: function (formElement, e) {
                    var check = false;
                    $('input[type=checkbox]').each(function () {
                        if (this.checked) {
                            check = true;
                        }
                    });

                    if (!check) {
                        toastr.error("Debe seleccionar por lo menos un curso", "Error");
                        return false;
                    } else {
                        e.preventDefault();

                        $("#button_submit").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        var formData = new FormData($(formElement)[0]);
                        var i = 0;

                        $('input[type=checkbox]').each(function () {
                            if (this.checked) {
                                var value = $(this).val();
                                console.log(value);
                                var qualification = $("." + value).val();
                                var evaluationReportId = $("." + value + "_evaluationreport_id").val();
                                var termId = $("." + value + "_evaluationreport_termid").val();
                                var observations = $("." + value + "_evaluationreport_observations").val();
                                formData.append(`Courses[${i}].Id`, value);
                                formData.append(`Courses[${i}].Qualification`, qualification);
                                formData.append(`Courses[${i}].EvaluationReportId`, evaluationReportId);
                                formData.append(`Courses[${i}].TermId`, termId);
                                formData.append(`Courses[${i}].Observations`, observations);
                                i++;
                            }
                        });

                        $.ajax({
                            url: "/admin/convalidaciones/convalidar/post",
                            type: "post",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (result) {
                                window.location.href = "/admin/convalidaciones/detalle/" + result;
                            })
                            .fail(function (e) {
                                if (e.responseText != null && e.responseText != '') {
                                    toastr.error(e.responseText, "Error!");
                                }
                                else
                                    toastr.error("Error al convalidar los cursos.", "Error!");
                            }).
                            always(function () {
                                $("#button_submit").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                }
            });
        }
    };

    var modal = {
        onEditEvaluationReport: {
            object: $("#evaluation_report_modal"),
            events: {
                show: function (academicHistoryId) {
                    modal.onEditEvaluationReport.object.modal("show");

                    $.ajax({
                        url: `/admin/convalidaciones/get-acta?id=${academicHistoryId}`,
                        type: "GET"
                    })
                        .done(function (e) {
                            modal.onEditEvaluationReport.object.find("[name='AcademicHistoryId']").val(academicHistoryId);
                            modal.onEditEvaluationReport.object.find("[name='EvaluationReportId']").val(e.evaluationReportId);
                            modal.onEditEvaluationReport.object.find("[name='EvaluationReportCode']").val(e.evaluationReportCode);

                            modal.onEditEvaluationReport.object.find("[name='TermId']").val(e.termId).trigger("change");
                            modal.onEditEvaluationReport.object.find("[name='Observation']").val(e.observation);

                        });
                },
                onHidden: function () {
                    modal.onEditEvaluationReport.object.on('hidden.bs.modal', function (e) {
                        modal.onEditEvaluationReport.object.find("[name='AcademicHistoryId']").val("");
                        modal.onEditEvaluationReport.object.find("[name='EvaluationReportId']").val("");
                        modal.onEditEvaluationReport.object.find("[name='EvaluationReportCode']").val("");
                        modal.onEditEvaluationReport.object.find("[name='TermId']").val(null).trigger("change");
                        modal.onEditEvaluationReport.object.find("[name='Observation']").val("");
                        modal.onEditEvaluationReport.object.find("[name='File']").val("");
                        modal.onEditEvaluationReport.object.find(".custom-file-label").text("Seleccione un archivo");

                    });
                },
                init: function () {
                    this.onHidden();
                }
            },
            form: {
                object: $("#evaluation_report_form").validate({
                    submitHandler: function (formElement, e) {
                        var formData = new FormData(formElement);
                        modal.onEditEvaluationReport.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: `/admin/convalidaciones/actualizar-acta`,
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                datatable.history.reload();
                                modal.onEditEvaluationReport.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El registro ha sido actualizar satisfactoriamente.",
                                    confirmButtonText: "Aceptar"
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
                                modal.onEditEvaluationReport.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
            init: function () {
                this.events.init();
            }
        },
        evaluationReportValidate: {
            object: $("#evaluation_report_validate_modal"),
            events: {
                show: function (id) {
                    modal.evaluationReportValidate.object.modal("show");
                    modal.evaluationReportValidate.object.find("[name='CurentTempId']").val(id);
                    var code = $(`.${id}_evaluationreport_code`).val();
                    var termid = $(`.${id}_evaluationreport_termid`).val();
                    //var id = $(`.${id}_evaluationreport_id`).val();
                    var observations = $(`.${id}_evaluationreport_observations`).val();

                    modal.evaluationReportValidate.object.find("[name='TermId']").val(termid).trigger("change");
                    modal.evaluationReportValidate.object.find("[name='Code']").val(code);
                    modal.evaluationReportValidate.object.find("[name='Observations']").val(observations);
                }
            },
            form: {
                object: $("#evaluation_report_validate_form").validate({
                    submitHandler: function (formElement, e) {
                        var formData = new FormData(formElement);
                        modal.evaluationReportValidate.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                        $.ajax({
                            url: `/admin/convalidaciones/get-acta-detalles`,
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                var tpmId = modal.evaluationReportValidate.object.find("[name='CurentTempId']").val();
                                $(`.${tpmId}_evaluationreport_id`).val(e.id);
                                $(`.${tpmId}_evaluationreport_code`).val(e.code);
                                $(`.${tpmId}_evaluationreport_termid`).val(e.termId);
                                $(`.${tpmId}_evaluationreport_observations`).val(e.observations);

                                modal.evaluationReportValidate.object.modal("hide");
                                toastr.success("Datos asignados.", "Hecho!");
                            })
                            .fail(function (e) {
                                toastr.info(e.responseText, "Información!");
                            })
                            .always(function () {
                                modal.evaluationReportValidate.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                            });
                    }
                })
            },
        },
        init: function () {
            this.onEditEvaluationReport.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search_academic_history").doneTyping(function () {
                datatable.history.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get",
                    type: "GET"
                })
                    .done(function (e) {
                        modal.onEditEvaluationReport.object.find("[name='TermId']").select2({
                            data: e.items,
                            dropdownParent: modal.onEditEvaluationReport.object
                        });

                        modal.evaluationReportValidate.object.find("[name='TermId']").select2({
                            data: e.items,
                            //dropdownParent: $("#evaluation_report_validate_modal")
                        });
                    });
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.term.init();
        }
    };

    return {
        init: function () {
            datepicker.init();

            datatable.courses.init();
            datatable.history.init();

            validate.init();
            modal.init();
            events.init();

            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
