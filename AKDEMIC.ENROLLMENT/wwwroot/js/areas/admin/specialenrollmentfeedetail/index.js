var InitApp = function () {

    var datatable = {
        details: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/cuotas-matricula-especial/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = "";
                    }
                },
                //orderable: false,
                columns: [
                    //{
                    //    title: "Créditos min.",
                    //    data: "minCredits",
                    //},
                    //{
                    //    title: "Créditos max.",
                    //    data: "maxCredits",
                    //},
                    //{
                    //    title: "Rango de créditos",
                    //    data: "range",
                    //},
                    {
                        title: "Nro. de cuota",
                        data: "feeNumber",
                    },
                    {
                        title: "Fecha de emisión",
                        data: "issueDate",
                    },
                    {
                        title: "Fecha de venc.",
                        data: "dueDate",
                    },
                    {
                        title: "Opciones",
                        data: null,
                        width: "150px",
                        render: function (data) {
                            return `<button type="button" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button>`
                                + ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ],
                //order: [[0, 'asc']],
                rowGroup: {
                    dataSrc: 'range'
                }
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();

                    form.edit.load(object);
                });

                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.load(id);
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
                        datatable.details.reload();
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
                    text: "Se eliminará la cuota de matrícula especial seleccionada",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarla",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/cuotas-matricula-especial/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.details.reload();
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
                        datatable.details.reload();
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

                $("#edit-issue-date").val(object.issueDate);
                $("#edit-issue-date").datepicker("setEndDate", object.dueDate);
                //$("#edit-issue-date").datepicker({
                //    endDate: object.dueDate
                //});

                $("#edit-due-date").val(object.dueDate);
                $("#edit-due-date").datepicker("setStartDate", object.issueDate);

                $("#edit-fee-number").val(object.feeNumber);
                $("#edit-min-credits").val(object.minCredits);
                $("#edit-max-credits").val(object.maxCredits);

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
        init: function () {
            form.create.init();
            form.edit.init();
            form.schedule.init();
        }
    };

    var events = {
        init: function () {
            $('#create-modal').on('hidden.bs.modal', function () {
                form.create.clear();
                $(".m-alert").addClass("m--hide");
            });

            $('#edit-modal').on('hidden.bs.modal', function () {
                form.edit.clear();
                $(".m-alert").addClass("m--hide");
            });
        }
    };

    var datepicker = {
        init: function () {
            $("#create-issue-date").datepicker()
                .on("changeDate", function (e) {
                    $("#create-due-date").datepicker("setStartDate", e.date);
                });

            $("#create-due-date").datepicker()
                .on("changeDate", function (e) {
                    $("#create-issue-date").datepicker("setEndDate", e.date);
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