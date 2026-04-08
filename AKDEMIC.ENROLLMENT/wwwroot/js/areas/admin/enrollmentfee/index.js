var InitApp = function () {

    var datatable = {
        enrollmentFees: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/cuotas-matricula/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        //data.termId = $("#term-select").val();
                        data.campusId = $("#campus-filter-select").val();
                        data.careerId = $("#career-filter-select").val();
                        data.termId = $("#term-filter-select").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Sede",
                        data: "campus",
                    },
                    {
                        title: "Escuela",
                        data: "career",
                    },
                    {
                        title: "Escala",
                        data: "scale",
                    },
                    {
                        title: "Monto",
                        data: "amount",
                        width: "150px",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "250px",
                        render: function (data) {
                            return `<button type="button" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button>`
                                + ` <button type="button" data-object="${data.proto().encode()}" class="btn btn-warning btn-sm m-btn m-btn--icon btn-schedule" title=""><i class="la la-list"></i> Cronograma</button>`
                                + ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();

                    form.edit.load(object);
                });

                $('#data-table').on('click', '.btn-schedule', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();

                    form.schedule.load(object);
                });


                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        details: {
            object: null,
            data: [],
            options: {
                bInfo: false,
                data: [],
                serverSide: false,
                filter: false,
                paging: false,
                ordering: false,
                //order: [[1, "asc"]],
                columns: [
                    {
                        title: "#",
                        data: null,
                        width: "60px",
                        render: function (data, type, full, meta) {
                            var html = `${data.number}`
                                + `<input name="Details[${meta.row}].Id" hidden value="${data.id}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "F. emisión",
                        data: null,
                        width: "100px",
                        render: function (data, type, full, meta) {
                            //var html = `${data.issueDate}`
                            //    + `<input name="Details[${meta.row}].IssueDate" hidden value="${data.issueDate}"/>`;
                            var html = `<input name="Details[${meta.row}].IssueDate" value="${data.issueDate}" class="form-control" id="issue-date-${data.number}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "F. vencimiento",
                        data: null,
                        width: "100px",
                        render: function (data, type, full, meta) {
                            //var html = `${data.dueDate}`
                            //    + `<input name="Details[${meta.row}].DueDate" hidden value="${data.dueDate}"/>`;
                            var html = `<input name="Details[${meta.row}].DueDate" value="${data.dueDate}" class="form-control" id="due-date-${data.number}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Monto",
                        data: null,
                        width: "80px",
                        render: function (data, type, full, meta) {
                            //var html = `${data.amount}`
                            //    + `<input name="Details[${meta.row}].Amount" hidden value="${data.amount}"/>`;
                            var html = `<input type="number" name="Details[${meta.row}].Amount" value="${data.amount}" class="form-control" min="0" step="0.01"/>`;

                            return html;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#schedule-table").DataTable(this.options);

                $('#schedule-table').on('click', '.btn-delete', function (e) {
                    datatable.details.object.row($(this).parents('tr')).remove().draw();

                    var data = datatable.details.object.rows().data().toArray();

                    datatable.details.object.clear();
                    datatable.details.object.rows.add(data).draw();
                });
            },
            add: function (object) {
                var data = this.object.rows().data().toArray();
                data.push(object);

                data.sort(function (a, b) {
                    if (a.orderingDate > b.orderingDate) {
                        return 1;
                    }
                    if (a.orderingDate < b.orderingDate) {
                        return -1;
                    }
                    return 0;
                });

                this.object.clear();
                this.object.rows.add(data).draw();
            },
            reset: function () {
                this.object.clear();
                var data = [];
                this.object.rows.add(data).draw();
            },
            load: function (data) {
                this.object.clear();
                this.object.rows.add(data).draw();
                this.object.columns.adjust().draw();
                //$(".schedule-date-picker").datepicker();

                $.each(data, function (index, value) {
                    $(`#issue-date-${value.number}`).datepicker({
                        endDate: $(`#due-date-${value.number}`).val()
                    })
                        .on("changeDate", function (e) {
                            console.log(e.date);
                            $(`#due-date-${value.number}`).datepicker("setStartDate", e.date);
                        });

                    $(`#due-date-${value.number}`).datepicker({
                        startDate: $(`#issue-date-${value.number}`).val()
                    })
                        .on("changeDate", function (e) {
                            $(`#issue-date-${value.number}`).datepicker("setEndDate", e.date);
                        });
                });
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
                        datatable.enrollmentFees.reload();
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
                form.create.object.resetForm();
            },
            init: function () {
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminarán las cuotas de matrícula para la modalidad seleccionada",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/cuotas-matricula/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.enrollmentFees.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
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
                        datatable.enrollmentFees.reload();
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
            clear: function () {
                form.edit.object.resetForm();
            },
            init: function () {
            },
            load: function (object) {
                $("#edit-id").val(object.id);
                $("#edit-total").val(object.amount);
                $("#edit-credit-total").val(object.creditAmount);
                $("#edit-campus-select").val(object.campusId).trigger("change");
                $("#edit-career-select").val(object.careerId).trigger("change");
                $("#edit-scale-select").val(object.scaleId).trigger("change");
                $("#edit-concept-select").val(object.conceptId).trigger("change");
                $("#edit-credit-concept-select").val(object.creditConceptId).trigger("change");
                $("#edit-term-id").val(object.termId);
                $("#edit-term-select").val(object.termId).trigger("change");
                $("#edit-modal").modal("show");
            }
        },
        schedule: {
            object: $("#schedule-form").validate({
                submitHandler: function (e) {

                    var totalAmount = 0;
                    var data = datatable.details.object.rows().data().toArray();
                    data.forEach(function (element) {
                        console.log(element);
                        var elementAmount = Number($(`input[name='Details[${element.number - 1}].Amount']`).val());
                        totalAmount += elementAmount;
                    });
                    var feeTotalAmount = Number($('#fee-total').val());

                    if (totalAmount != feeTotalAmount) {
                        $("#schedule-alert-text").html("Las cuotas deben sumar el total de la deuda");
                        $("#schedule-alert").removeClass("m--hide").show();
                        console.log(totalAmount);
                        return false;
                    }

                    mApp.block("#schedule-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function () {
                            //$(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            //datatable.enrollmentFees.reload();
                            //form.schedule.clear();
                        })
                        .fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#schedule-alert-text").html(error.responseText);
                            else $("#schedule-alert-text").html(_app.constants.ajax.message.error);
                            $("#schedule-alert").removeClass("m--hide").show();
                        })
                        .always(function () {
                            mApp.unblock("#schedule-modal .modal-content");
                        });
                }
            }),
            clear: function () {
                this.object.resetForm();
                datatable.details.reset();
            },
            init: function () {
                $("#btn-new-fee").click(function () {
                    var issueDate = $("#issue-date").val();
                    var dueDate = $("#due-date").val();
                    var amount = $("#amount").val();
                    if (issueDate == "" || issueDate == null
                        || dueDate == "" || dueDate == null
                        || amount == "" || amount == null) {
                        $("#schedule-alert-text").html("Debe completar todos los campos de la cuota");
                        $("#schedule-alert").removeClass("m--hide").show();
                        return false;
                    }

                    var date1 = $("#issue-date").datepicker("getDate");
                    var date2 = $("#due-date").datepicker("getDate");
                    if (date1 > date2) {
                        $("#schedule-alert-text").html("La fecha de emisión no puede ser mayor a la de vencimiento");
                        $("#schedule-alert").removeClass("m--hide").show();
                        return false;
                    }

                    var totalAmount = 0;
                    var data = datatable.details.object.rows().data().toArray();
                    data.forEach(function (element) {
                        var elementAmount = Number(element.amount);
                        totalAmount += elementAmount;
                    });

                    totalAmount += Number(amount);
                    var feeTotalAmount = Number($('#schedule-fee-total').val());

                    if (totalAmount > feeTotalAmount) {
                        $("#schedule-alert-text").html("Las cuotas no pueden exceder el total de la deuda");
                        $("#schedule-alert").removeClass("m--hide").show();
                        return false;
                    }

                    var object = {
                        id: _app.constants.guid.empty,
                        issueDate: issueDate,
                        dueDate: dueDate,
                        amount: amount,
                        orderingDate: date1,
                        generated: false,
                        available: false,
                    };

                    datatable.details.add(object);

                    $("#issue-date").val(null);
                    $("#due-date").val(null);
                    $("#amount").val(null);
                    $("#due-date").datepicker("setStartDate", null);
                    $("#issue-date").datepicker("setEndDate", null);

                    $(".m-alert").addClass("m--hide");
                });
            },
            load: function (object) {
                $("#fee-term-id").val(object.id);
                $("#enable-schedule").addClass("m--hide");
                $("#schedule-form").addClass("m--hide");
                $("#schedule-modal-message").removeClass("m--hide");
                $("#schedule-modal").modal("show");
            }
        },
        import: {
            object: $("#import-form").validate({
                submitHandler: function (e) {
                    mApp.block("#import-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: {
                            prevTermId: $("#import-fee-select").val(),
                            newTermId: $("#term-filter-select").val()
                        }
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.enrollmentFees.reload();
                        form.import.clear();
                        select.feeTerms.init();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#import-alert-text").html(error.responseText);
                        else $("#import-alert-text").html(_app.constants.ajax.message.error);
                        $("#import-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#import-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.import.object.resetForm();
            },
            init: function () {
            }
        },
        init: function () {
            form.create.init();
            form.edit.init();
            form.schedule.init();
        }
    };

    var select = {
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {

                    $("#term-select").select2({
                        data: data.items,
                        dropdownParent: $("#create-modal"),
                        minimumResultsForSearch: 10
                    });
                    $("#edit-term-select").select2({
                        data: data.items,
                        dropdownParent: $("#edit-modal"),
                        minimumResultsForSearch: 10
                    });

                    $("#term-filter-select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    if (data.selected !== null) {
                        $("#term-filter-select").val(data.selected);
                        $("#term-filter-select").trigger("change.select2");
                    }

                    select.campus.init();

                    $("#term-filter-select").on("change", function (e) {
                        datatable.enrollmentFees.reload();
                    });
                });
            }
        },
        campus: {
            init: function () {
                $.ajax({
                    url: ("/sedes/get").proto().parseURL()
                }).done(function (data) {
                    $("#campus-select").select2({
                        data: data.items,
                        dropdownParent: $("#create-modal"),
                        minimumResultsForSearch: 10
                    });

                    $("#edit-campus-select").select2({
                        data: data.items,
                        dropdownParent: $("#edit-modal"),
                        minimumResultsForSearch: 10
                    });

                    $("#campus-filter-select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    //if (data.selected !== null) {
                    //    $("#campus-filter-select").val(data.selected);
                    //    $("#campus-filter-select").trigger("change.select2");
                    //}

                    datatable.enrollmentFees.init();

                    $("#campus-filter-select").on("change", function (e) {
                        datatable.enrollmentFees.reload();
                    });
                });
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: ("/carreras/get").proto().parseURL()
                }).done(function (data) {
                    $("#career-select").select2({
                        data: data.items,
                        dropdownParent: $("#create-modal"),
                        minimumResultsForSearch: 10
                    });
                    $("#edit-career-select").select2({
                        data: data.items,
                        dropdownParent: $("#edit-modal"),
                        minimumResultsForSearch: 10
                    });

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                    $("#career-filter-select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    $("#career-filter-select").on("change", function (e) {
                        datatable.enrollmentFees.reload();
                    });
                });
            }
        },
        scales: {
            init: function () {
                $.ajax({
                    url: ("/escalas-pago/get").proto().parseURL()
                }).done(function (data) {
                    $("#scale-select").select2({
                        data: data.items,
                        dropdownParent: $("#create-modal")
                    });
                    $("#edit-scale-select").select2({
                        data: data.items,
                        dropdownParent: $("#edit-modal")
                    });
                });
            }
        },
        concepts: {
            init: function () {
                $.ajax({
                    url: ("/conceptos/get").proto().parseURL()
                }).done(function (data) {
                    $("#concept-select").select2({
                        data: data.items,
                        dropdownParent: $("#create-modal")
                    });
                    $("#edit-concept-select").select2({
                        data: data.items,
                        dropdownParent: $("#edit-modal")
                    });
                    $("#create-credit-concept-select").select2({
                        data: data.items,
                        dropdownParent: $("#create-modal")
                    });
                    $("#edit-credit-concept-select").select2({
                        data: data.items,
                        dropdownParent: $("#edit-modal")
                    });
                });
            }
        },
        feeTerms: {
            init: function () {
                $.ajax({
                    url: ("/admin/cuotas-matricula/get-periodos-pension").proto().parseURL()
                }).done(function (data) {
                    $("#import-fee-select").select2({
                        data: data.items,
                        dropdownParent: $("#import-modal")
                    });
                });
            }
        },
        init: function () {
            this.terms.init();
            //this.campus.init();
            this.careers.init();

            this.scales.init();
            this.concepts.init();
            this.feeTerms.init();
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.enrollmentFees.reload();
            });

            $("#enable-fee").change(function () {
                var checked = this.checked;

                if (checked) {
                    $("#enable-fee-module").removeClass("m--hide");
                }
                else {
                    $("#enable-fee-module").addClass("m--hide");
                }

                mApp.block(".m-portlet");

                $.ajax({
                    url: "/admin/cuotas-matricula/habilitar".proto().parseURL(),
                    type: "POST",
                    data: {
                        enable: checked
                    }
                }).done(function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    mApp.unblock(".m-portlet");
                });
            });

            $("#enable-batch-generation").change(function () {
                var checked = this.checked;

                if (checked) {
                    $("#btn-generate-all-fees").removeClass("m--hide");
                    $("#btn-generate-fees-date").addClass("m--hide");
                }
                else {
                    $("#btn-generate-fees-date").removeClass("m--hide");
                    $("#btn-generate-all-fees").addClass("m--hide");
                }

                mApp.block(".m-portlet");

                $.ajax({
                    url: "/admin/cuotas-matricula/habilitar-bloque".proto().parseURL(),
                    type: "POST",
                    data: {
                        enable: checked
                    }
                }).done(function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    mApp.unblock(".m-portlet");
                });
            });

            $('#create-modal').on('hidden.bs.modal', function () {
                form.create.clear();
                $(".m-alert").addClass("m--hide");
                datatable.details.reset();
            });

            $('#edit-modal').on('hidden.bs.modal', function () {
                form.edit.clear();
                $(".m-alert").addClass("m--hide");
            });

            $('#schedule-modal').on('hidden.bs.modal', function () {
                form.schedule.clear();
                $(".m-alert").addClass("m--hide");
                $("#enable-schedule").addClass("m--hide");
                $("#schedule-form").addClass("m--hide");
                $("#schedule-modal-message").removeClass("m--hide");
            });

            $("#btn-generate-fees-date").click(function () {
                swal({
                    title: "Generar deudas a la fecha",
                    text: "Se generarán las deudas correspondientes a las cuotas que tengan fecha de emisión hasta el día de hoy para la matrícula del periodo actual",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, generar",
                    confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/cuotas-matricula/generar-deudas-fecha",
                            type: "POST",
                            success: function () {
                                datatable.enrollmentFees.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function (error) {
                                var text = _app.constants.ajax.message.error;
                                if (error.responseText !== null && error.responseText !== "")
                                    text = error.responseText;

                                swal({
                                    title: _app.constants.toastr.title.error,
                                    text: text,
                                    type: "error",
                                    showCancelButton: false,
                                    confirmButtonText: "Ok",
                                    confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                                });
                            }
                        });
                    }
                });
            });

            $("#btn-generate-all-fees").click(function () {
                swal({
                    title: "Generar deudas totales",
                    text: "Se generarán las deudas correspondientes a todas las cuotas registradas para la matrícula del periodo activo",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, generar",
                    confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/cuotas-matricula/generar-deudas-fecha",
                            type: "POST",
                            success: function () {
                                datatable.enrollmentFees.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function (error) {
                                var text = _app.constants.ajax.message.error;
                                if (error.responseText !== null && error.responseText !== "")
                                    text = error.responseText;

                                swal({
                                    title: _app.constants.toastr.title.error,
                                    text: text,
                                    type: "error",
                                    showCancelButton: false,
                                    confirmButtonText: "Ok",
                                    confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                                });
                            }
                        });
                    }
                });
            });

            $(".btn-fee-count").click(function () {
                var number = $(this).data("count");
                events.loadFee(number);
            });

            $("#enable-fee-schedule").click(function () {
                var number = $("#fee-count").val();
                events.enableFee(number);
            });
        },
        loadFee: function (number) {
            mApp.block("#schedule-modal .modal-content");

            $.ajax({
                url: `/admin/cuotas-matricula/get-pension-info`.proto().parseURL(),
                type: "GET",
                data: {
                    feeCount: number,
                    enrollmentFeeTermId: $("#fee-term-id").val()
                }
            })
                .done(function (data) {
                    $(".m-alert").addClass("m--hide");

                    var text = `${number}`;
                    if (number == 1)
                        text += " cuota";
                    else text += " cuotas";

                    $(".schedule-fee-count").text(text);

                    $("#schedule-modal-message").addClass("m--hide");

                    if (data == null) {
                        $("#enable-schedule").removeClass("m--hide")
                        $("#schedule-form").addClass("m--hide");

                        $("#fee-count").val(number);
                    }
                    else {
                        $("#enable-schedule").addClass("m--hide")
                        $("#schedule-form").removeClass("m--hide");

                        $("#fee-id").val(data.id);
                        $("#fee-total").val(data.total);
                        datatable.details.load(data.details);
                    }

                })
                .fail(function (error) {
                    if (error.responseText !== null && error.responseText !== "") $("#create-alert-text").html(error.responseText);
                    else $("#create-alert-text").html(_app.constants.ajax.message.error);
                    $("#create-alert").removeClass("m--hide").show();
                })
                .always(function () {
                    mApp.unblock("#schedule-modal .modal-content");
                });
        },
        enableFee: function (number) {
            mApp.block("#schedule-modal .modal-content");

            $.ajax({
                url: `/admin/cuotas-matricula/crear-pension-cuotas`.proto().parseURL(),
                type: "POST",
                data: {
                    feeCount: number,
                    enrollmentFeeTermId: $("#fee-term-id").val()
                }
            })
                .done(function (data) {
                    $(".m-alert").addClass("m--hide");
                    events.loadFee(number);
                })
                .fail(function (error) {
                    if (error.responseText !== null && error.responseText !== "")
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    else
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);

                    mApp.unblock("#schedule-modal .modal-content");
                })
                .always(function () {
                });
        }
    };

    var datepicker = {
        init: function () {
            $("#issue-date").datepicker()
                .on("changeDate", function (e) {
                    $("#due-date").datepicker("setStartDate", e.date);
                });

            $("#due-date").datepicker()
                .on("changeDate", function (e) {
                    $("#issue-date").datepicker("setEndDate", e.date);
                });

            $("#edit-issue-date").datepicker()
                .on("changeDate", function (e) {
                    $("#edit-due-date").datepicker("setStartDate", e.date);
                });

            $("#edit-due-date").datepicker()
                .on("changeDate", function (e) {
                    $("#edit-issue-date").datepicker("setEndDate", e.date);
                });
        }
    };

    return {
        init: function () {
            select.init();

            datatable.details.init();

            datepicker.init();

            form.init();

            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});