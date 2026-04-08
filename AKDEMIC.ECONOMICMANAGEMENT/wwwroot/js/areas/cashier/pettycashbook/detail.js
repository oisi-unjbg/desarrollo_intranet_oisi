var InitApp = function () {

    var incomes = 0.0;
    var outcomes = 0.0;
    var total = 0.0;

    var datatable = {
        accounts: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: `/cajero/libro-diario/detalle/${$("#Id").val()}/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    },
                    dataSrc: ""
                },
                columns: [
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Número",
                        data: "number"
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Ingreso",
                        data: "income",
                        render: function (data) {
                            if (data > 0) {
                                return data.toFixed(2);
                            }
                            return "";
                        }
                    },
                    {
                        title: "Egreso",
                        data: "outcome",
                        render: function (data, type) {
                            if (data > 0) {
                                return data.toFixed(2);
                            }
                            return "";
                        }
                    },
                    {
                        title: "Nro. cuenta",
                        data: "account"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {


                            if (data.type == 2)
                                return `<button type="button" data-object="${data.proto().encode()}" class="btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only btn-edit" title=""><i class="la la-edit"></i></button> ` +
                                    `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            else return "";
                        }
                    }
                ],
                rowCallback: function (row, data, index) {
                    if (data.annulled == false) {
                        incomes = incomes + data.income;
                        outcomes = outcomes + data.outcome;
                        total = total + data.income - data.outcome;
                    }                  

                    $("#totalIncome").text(incomes.toFixed(2));
                    $("#totalOutcome").text(outcomes.toFixed(2));
                    $("#totalAmount").text(total.toFixed(2));
                },
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ],
                buttons: [
                    {
                        extend: "excel",
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4, 5]
                        },
                        className: "btn m-btn m-btn--icon",
                        text: "Excel",
                        titleAttr: "Excel",
                        footer: true
                    },
                    {
                        text: 'Reporte PDF',
                        action: function () {
                            window.open(`/cajero/libro-diario/reporte/${$("#Id").val()}`.proto().parseURL(), '_blank');
                        }
                    }]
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
                incomes = 0;
                outcomes = 0;
                total = 0;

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

                        datatable.accounts.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-form-alert-txt").html(error.responseText);
                        else $("#create-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#create-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
                $("#PettyCashBookId").val($("#Id").val());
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
                    })
                        .done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.accounts.reload();
                            form.edit.clear();
                        })
                        .fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#edit-form-alert-txt").html(error.responseText);
                            else $("#edit-form-alert-txt").html(_app.constants.ajax.message.error);

                            $("#edit-form-alert").removeClass("m--hide").show();
                        })
                        .always(function () {
                            mApp.unblock("#edit-modal .modal-content");
                        });
                }
            }),
            load: function (object) {
                $("#edit-modal").modal("toggle");

                $("#eId").val(object.id);
                $("#eDate").val(object.date);
                $("#eNumber").val(object.number);
                $("#eCurrentAccountId").val(object.accountId).trigger("change");
                $("#eAmount").val(object.outcome);
                $("#eDescription").val(object.description);
            },
            clear: function () {
                form.edit.object.resetForm();
                $("#ePettyCashBookId").val($("#Id").val());
            }
        },
        delete: {
            load: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará el depósito permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/cajero/libro-diario/detalle/eliminar",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.accounts.reload();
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
                datatable.accounts.reload();
            });
        }

    };

    var select2 = {
        init: function () {
            this.current.init();
        },
        current: {
            init: function () {
                $.ajax({
                    url: "/cuentas-corrientes/get".proto().parseURL()
                }).done(function (result) {
                    $("#cCurrentAccountId").select2({
                        data: result,
                        placeholder: "Cuenta corriente",
                        dropdownParent: $("#create-modal")
                    });

                    $("#eCurrentAccountId").select2({
                        data: result,
                        placeholder: "Cuenta corriente",
                        dropdownParent: $("#editDeposit .modal-body")
                    });
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            $("#Date").datepicker();
            $("#eDate").datepicker();
        }
    };

    return {
        init: function () {
            datatable.accounts.init();
            //search.init();
            select2.init();
            datepicker.init();

            $("#PettyCashBookId").val($("#Id").val());
            $("#ePettyCashBookId").val($("#Id").val());
        }
    };
}();

$(function () {
    InitApp.init();
});