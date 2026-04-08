
var Term = function () {
    var form = {
        init: function () {
            $("#termForm").validate({
                submitHandler: function (e) {

                    $(".m-alert").addClass("m--hide");

                    mApp.block("#termForm");
                    $(".btn-submit").addLoader();

                    var formData = new FormData($(e)[0]);

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        Calendar.reload();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        $("#cStartDate").datepicker("setStartDate", $("#StartDate").val());
                        $("#cStartDate").datepicker("setEndDate", $("#EndDate").val());
                        $("#cEndDate").datepicker("setStartDate", $("#StartDate").val());
                        $("#cEndDate").datepicker("setEndDate", $("#EndDate").val());

                        $("#eStartDate").datepicker("setStartDate", $("#StartDate").val());
                        $("#eStartDate").datepicker("setEndDate", $("#EndDate").val());
                        $("#eEndDate").datepicker("setStartDate", $("#StartDate").val());
                        $("#eEndDate").datepicker("setEndDate", $("#EndDate").val());

                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#termAlertText").html(error.responseText);
                        else $("#termAlertText").html(_app.constants.toastr.message.error.task);

                        $("#termAlert").removeClass("m--hide").show();
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                        mApp.unblock("#termForm");
                    });

                    return false;
                }
            });
        }

    };
    var datepicker = {
        init: function () {
            $("#StartDate").datepicker({
                endDate: $("#EndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#EndDate").datepicker("setStartDate", e.date);

                    $("#PreEnrollmentStartDate").datepicker("setStartDate", e.date);
                    $("#EnrollmentStartDate").datepicker("setStartDate", e.date);
                    $("#ComplementaryEnrollmentStartDate").datepicker("setStartDate", e.date);
                    $("#RectificationStartDate").datepicker("setStartDate", e.date);
                    $("#ClassStartDate").datepicker("setStartDate", e.date);

                    $("#PreEnrollmentEndDate").datepicker("setStartDate", e.date);
                    $("#EnrollmentEndDate").datepicker("setStartDate", e.date);
                    $("#ComplementaryEnrollmentEndDate").datepicker("setStartDate", e.date);
                    $("#RectificationEndDate").datepicker("setStartDate", e.date);
                    $("#ClassEndDate").datepicker("setStartDate", e.date);
                });

            $("#EndDate").datepicker({
                startDate: $("#StartDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#StartDate").datepicker("setEndDate", e.date);

                    $("#PreEnrollmentEndDate").datepicker("setEndDate", e.date);
                    $("#EnrollmentEndDate").datepicker("setEndDate", e.date);
                    $("#ComplementaryEnrollmentEndDate").datepicker("setEndDate", e.date);
                    $("#RectificationEndDate").datepicker("setEndDate", e.date);
                    $("#ClassEndDate").datepicker("setEndDate", e.date);

                    $("#PreEnrollmentStartDate").datepicker("setEndDate", e.date);
                    $("#EnrollmentStartDate").datepicker("setEndDate", e.date);
                    $("#ComplementaryEnrollmentStartDate").datepicker("setEndDate", e.date);
                    $("#RectificationStartDate").datepicker("setEndDate", e.date);
                    $("#ClassStartDate").datepicker("setEndDate", e.date);
                });

            $("#PreEnrollmentStartDate").datepicker({
                startDate: $("#StartDate").val(),
                endDate: $("#PreEnrollmentEndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();
                    $("#PreEnrollmentEndDate").datepicker("setStartDate", e.date);
                });

            $("#PreEnrollmentEndDate").datepicker({
                startDate: $("#PreEnrollmentStartDate").val(),
                endDate: $("#EndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#PreEnrollmentStartDate").datepicker("setEndDate", e.date);
                });

            $("#EnrollmentStartDate").datepicker({
                startDate: $("#StartDate").val(),
                endDate: $("#EnrollmentEndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#EnrollmentEndDate").datepicker("setStartDate", e.date);
                });

            $("#EnrollmentEndDate").datepicker({
                startDate: $("#EnrollmentStartDate").val(),
                endDate: $("#EndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#EnrollmentStartDate").datepicker("setEndDate", e.date);
                });

            $("#ComplementaryEnrollmentStartDate").datepicker({
                startDate: $("#StartDate").val(),
                endDate: $("#ComplementaryEnrollmentEndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();
                    $("#ComplementaryEnrollmentEndDate").datepicker("setStartDate", e.date);
                });

            $("#ComplementaryEnrollmentEndDate").datepicker({
                startDate: $("#ComplementaryEnrollmentStartDate").val(),
                endDate: $("#EndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#ComplementaryEnrollmentStartDate").datepicker("setEndDate", e.date);
                });




            $("#RectificationStartDate").datepicker({
                startDate: $("#StartDate").val(),
                endDate: $("#RectificationEndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();
                    $("#RectificationEndDate").datepicker("setStartDate", e.date);
                });

            $("#RectificationEndDate").datepicker({
                startDate: $("#RectificationStartDate").val(),
                endDate: $("#EndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#RectificationStartDate").datepicker("setEndDate", e.date);
                });




            $("#ClassStartDate").datepicker({
                startDate: $("#StartDate").val(),
                endDate: $("#ClassEndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#ClassEndDate").datepicker("setStartDate", e.date);
                });

            $("#ClassEndDate").datepicker({
                startDate: $("#ClassStartDate").val(),
                endDate: $("#EndDate").val()
            })
                .on("changeDate", function (e) {
                    $(this).valid();

                    $("#ClassStartDate").datepicker("setEndDate", e.date);
                });
            ComplementaryEnrollmentEndDate
            $("#ResolutionDate").datepicker({
                endDate: "0d"
            });
        }
    };

    return {
        init: function () {
            form.init();
            datepicker.init();
        }
    };
}();


var Calendar = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/admin/periodos/calendario/${$("#term").val()}/fecha/get`.proto().parseURL(),
                type: "GET",
                dataSrc: ""
            },
            serverSide: false,
            columns: [
                {
                    data: "name",
                    orderable: false,
                    title: "Descripción"
                },
                {
                    data: "date",
                    orderable: false,
                    title: "Fecha"
                },
                //{
                //    data: "procedure",
                //    orderable: false,
                //    title: "Trámite"
                //},
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    render: function (row) {

                        if (row.editable) {
                            return `<button data-id="${row.id
                            }" class="btn btn-info btn-sm m-btn m-btn--icon edit"><span><i class="la la-edit"></i><span> Editar </span></span></button>` +
                                ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${
                                row.id}"><i class="la la-trash"></i></button>`;
                        }

                        return "---";
                    }
                }
            ],
            dom: 'Brtip',
            buttons: [
                {
                    text: "Excel",
                    action: function () {
                        var button = $(this)[0].node;
                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                        $.fileDownload(`/admin/periodos/calendario/${$("#term").val()}/excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET'
                            }
                        ).done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        })
                            .fail(function () {
                                toastr.error("Error al descargar el archivo", "Error");
                            })
                            .always(function () {
                                $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                            });
                    }
                },
                {
                    text: 'PDF',
                    action: function () {
                        var button = $(this)[0].node;
                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                        $.fileDownload(`/admin/periodos/calendario/${$("#term").val()}/pdf`.proto().parseURL(),
                            {
                                httpMethod: 'GET'
                            }
                        ).done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        })
                            .fail(function () {
                                toastr.error("Error al descargar el archivo", "Error");
                            })
                            .always(function () {
                                $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                            });
                    }
                }
            ]
        },
        init: function () {
            datatable.object = $("#ajax_data").DataTable(datatable.options);

            $("#ajax_data")
                .on("click", ".delete", function () {
                    var id = $(this).data("id");
                    form.delete.confirmation(id);
                })
                .on("click", ".edit", function () {
                    var id = $(this).data("id");
                    form.edit.load(id);
                });
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        adjust: function () {
            datatable.object.adjustCellsWidth();
        }
    };

    var form = {
        create: {
            object: $("#createForm").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        form.create.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
                $("#cProcedure").html("");

                $("#cIsRange").prop("checked", false);
                $("#cEndDate").val(null);
                $("#cEndDate").prop("disabled", true);
            }
        },
        edit: {
            object: $("#editForm").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        $("#eProcedure").html("");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#editAlertText").html(error.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);

                        $("#editAlert").removeClass("m--hide").show();
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/admin/periodos/fecha/editar/${id}`.proto().parseURL(),
                    type: "GET",
                    dataType: "json"
                }).done(function (result) {
                    $("#eId").val(result.id);
                    $("#eName").val(result.name);
                    $("#eStartDate").val(result.startDate);

                    if (result.isRange) {
                        $("#eIsRange").prop("checked", true);
                        $("#eEndDate").val(result.endDate);
                        $("#eEndDate").prop("disabled", false);
                    } else {
                        $("#eIsRange").prop("checked", false);
                        $("#eEndDate").val(null);
                        $("#eEndDate").prop("disabled", true);
                    }

                    //if (result.procedureId != null) {
                    //    $("#eProcedure").append(`<option value="${result.procedureId}" selected="selected">${result.procedure}</option>`);
                    //} else {
                    //    $("#eProcedure").html("");
                    //}

                    $("#editCalendarDetail").modal("toggle");
                }).fail(function (result) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            clear: function () {
                form.edit.object.resetForm();
                $("#eProcedure").html("");

                $("#eIsRange").prop("checked", false);
                $("#eEndDate").val(null);
                $("#eEndDate").prop("disabled", true);
            }
        },
        delete: {
            confirmation: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará la fecha seleccionada",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/periodos/fecha/eliminar".proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.reload();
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
    }

    var select = {
        init: function () {
            select.create.procedure();
            select.edit.procedure();
        },
        ajax: {
            procedure: {
                url: "/tramites/get".proto().parseURL(),
                dataType: "json",
                data: function (params) {
                    return {
                        term: params.term,
                        page: params.page
                    };
                },
                processResults: function (data, params) {
                    return {
                        results: data.items
                    };
                },
                cache: true
            }
        },
        create: {
            procedure: function () {
                $("#cProcedure").select2({
                    width: "100%",
                    dropdownParent: $("#addCalendarDetail"),
                    placeholder: "Buscar un trámite",
                    ajax: select.ajax.procedure,
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3,
                    allowClear: true
                });
            }
        },
        edit: {
            procedure: function () {
                $("#eProcedure").select2({
                    width: "100%",
                    dropdownParent: $("#editCalendarDetail"),
                    placeholder: "Buscar un trámite",
                    ajax: select.ajax.procedure,
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3,
                    allowClear: true
                });
            }
        }
    }

    var datepicker = {
        init: function () {
            datepicker.create.init();
            datepicker.edit.init();
        },
        create: {
            init: function () {
                $("#cStartDate").datepicker({
                    startDate: $("#StartDate").val(),
                    endDate: $("#EndDate").val()
                })
                    .on("changeDate", function (e) {
                        $("#cEndDate").datepicker("setStartDate", e.date);
                    });

                $("#cEndDate").datepicker({
                    startDate: $("#StartDate").val(),
                    endDate: $("#EndDate").val()
                })
                    .on("changeDate", function (e) {
                        $("#cStartDate").datepicker("setEndDate", e.date);
                    });
            }
        },
        edit: {
            init: function () {
                $("#eStartDate").datepicker({
                    startDate: $("#StartDate").val(),
                    endDate: $("#EndDate").val()
                })
                    .on("changeDate", function (e) {
                        $("#eEndDate").datepicker("setStartDate", e.date);
                    });

                $("#eEndDate").datepicker({
                    startDate: $("#StartDate").val(),
                    endDate: $("#EndDate").val()
                })
                    .on("changeDate", function (e) {
                        $("#eStartDate").datepicker("setEndDate", e.date);
                    });
            }
        }
    }

    var events = {
        init: function () {
            events.modal();
            events.checkbox();
        },
        modal: function () {
            $("#addAcademicYear").on("hidden.bs.modal",
                function () {
                    form.academicyear.reset();
                    $("#academicyear_msg").addClass("m--hide");
                });

            $("#addPreRequisite").on("hidden.bs.modal",
                function () {
                    form.requisite.reset();
                    $("#requisite_msg").addClass("m--hide");
                    $("#cRequisiteSearch").val(null).trigger("change");
                });
        },
        checkbox: function () {
            $("#cIsRange").change(function () {
                if ($(this).is(":checked")) {
                    $("#cEndDate").prop("disabled", false);
                } else {
                    $("#cEndDate").prop("disabled", true);
                    $("#cEndDate").val(null);

                    $("#cStartDate").datepicker("setEndDate", null);
                }
            });

            $("#eIsRange").change(function () {
                if ($(this).is(":checked")) {
                    $("#eEndDate").prop("disabled", false);
                } else {
                    $("#eEndDate").prop("disabled", true);
                    $("#eEndDate").val(null);

                    $("#eStartDate").datepicker("setEndDate", null);
                }
            });
        }
    }

    return {
        init: function () {
            datatable.init();
            events.init();
            select.init();
            datepicker.init();
        },
        reload: function () {
            datatable.reload();
        },
        adjustCellsWidth: function () {
            datatable.adjust();
        }
    };
}();

var AdmissionType = function () {

    var datatable = {
        object: null,
        options: {
            data: {
                source: {
                    read: {
                        method: "GET",
                        url: `/admin/periodos/modalidades/${$("#term").val()}/get`.proto().parseURL()
                    }
                }
            },
            sortable: false,
            pagination: false,
            columns: [
                {
                    field: "name",
                    title: "Modalidad"
                },
                //{
                //    field: "descount",
                //    title: "Descuento"
                //},
                {
                    field: "descount",
                    title: "Descuento (%)",
                    filterable: false,
                    width: 150,
                    template: function (row, index) {
                        return `<input hidden name='AdmissionTypes[${index}].Id' value='${row.id}'> <div class='form-group m-form__group'><input type='number' min=0 max=100 id='input_${row.id}' class='form-control m-input' name='AdmissionTypes[${index}].Descount' value="${row.descount}" required></div>`;
                    }
                }
            ]
        },
        init: function () {
            datatable.object = $("#admissiontype_data").mDatatable(datatable.options);
        },
        reload: function () {
            datatable.object.reload();
        },
        adjust: function () {
            datatable.object.adjustCellsWidth();
        }
    }

    var form = {
        init: function () {
            $("#descountsForm").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }).fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            });
        }
    }

    return {
        init: function () {
            //datatable.init();
            //form.init();
        },
        adjustCellsWidth: function () {
            //datatable.adjust();
        }
    }
}();

jQuery(document).ready(function () {
    Term.init();
    Calendar.init();
    AdmissionType.init();

    $(".nav-link.m-tabs__link").on("shown.bs.tab", function (event) {
        Calendar.adjustCellsWidth();
        AdmissionType.adjustCellsWidth();
    });
});
