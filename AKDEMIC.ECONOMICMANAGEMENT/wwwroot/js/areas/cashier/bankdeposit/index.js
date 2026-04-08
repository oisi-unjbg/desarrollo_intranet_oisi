var InitApp = function () {

    var columns1 = [
        {
            title: "Número",
            data: "number"
        },
        {
            title: "Cuenta",
            data: "currentAccount"
        },
        {
            title: "Monto",
            data: null,
            render: function (data) {
                return data.amount.toFixed(2);
            }
        },
        {
            title: "Descripcion",
            data: "description"
        },
        {
            title: "Fecha",
            data: "date"
        },
        {
            title: "Opciones",
            data: null,
            orderable: false,
            render: function (data, type, row) {
                return '<button data-id="' + data.id + '" class="btn btn-info btn-sm m-btn m-btn--icon m-btn--icon-only edit" title="Editar"><i class="la la-edit"></i></button>' + ' <button data-id="' + data.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only delete" title="Delete"><i class="la la-trash"></i></button>';
            }

        }
    ]

    var datatable = {
        deposit: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                scrollX: true,
                url: "/depositos-bancarios/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search").val().toUpperCase();
                },
                pageLength: 50,
                orderable: [],
                columns: columns1
            }),
            init: function () {

                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.edit', function (e) {
                    var id = $(this).data("id");
                    form.edit.load(id);

                });

                $('#data-table').on('click', '.delete', function (e) {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Desea eliminar la Norma?",
                        text: "Una vez eliminado no podrá recuperarlo",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si, eliminar",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            mApp.blockPage();
                            $.ajax({
                                url: "/depositos-bancarios/eliminar/post".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                }
                            }).done(function () {
                                mApp.unblockPage();
                                datatable.deposit.object.ajax.reload();

                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            }).fail(function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            });

                        }
                    });
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {

            $("#search").doneTyping(function () {
                datatable.deposit.object.ajax.reload();
            });
        }

    };
    var form = {
        create: {
            show: function () {
                $("#addDeposit").modal("show");
                $("#addDeposit").one("hidden.bs.modal",
                    function () {
                        form.create.reset();
                    });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $("#create-existing-form").find(".btn-submit").addLoader();
                $("#create-existing-form").attr("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: "/depositos-bancarios/crear/post".proto().parseURL()
                })
                    .always(function () {
                        $("#create-existing-form").find(".btn-submit").removeLoader();
                        $("#create-existing-form").find("input, select, textarea").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task,
                            _app.constants.toastr.title.success);
                        $("#addDeposit").modal("hide");
                        datatable.deposit.object.ajax.reload();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#createAlertText").html(e.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);
                        $("#createAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                createForm.resetForm();
                $("#createAlert").addClass("m--hide").hide();
                $("#Add_Number").val("");
                $("#Add_Date").val("");
                $("#Add_Amount").val("");
                $("#Add_Description").val("");
                $("#Add_CurrentAccountId").prop("selectedIndex", 0).trigger("change");
            }
        },

        edit: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/depositos-bancarios/${id}/get`.proto().parseURL()
                })
                .always(function () {
                    mApp.unblockPage();
                })
                .done(function (result) {
                    var formElements = $("#edit-existing-form").get(0).elements;
                    formElements["Edit_Id"].value = result.id;
                    formElements["Edit_Number"].value = result.number;
                    $("#Edit_CurrentAccountId").val(result.currentAccountId).trigger("change");
                    formElements["Edit_Date"].value = result.date;
                    formElements["Edit_Amount"].value = result.amount;
                    formElements["Edit_Description"].value = result.description;

                    $("#editDeposit").modal("show");
                })
                .fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).attr("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $("#edit-existing-form").find(".btn-submit").removeLoader();
                        $("#edit-existing-form").find("input, select, textarea").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#editDeposit").modal("hide");
                        datatable.deposit.object.ajax.reload();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#editAlertText").html(e.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);
                        $("#editAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                editForm.resetForm();
                $("#editAlert").addClass("m--hide").hide();
            }
        }
    };

    var validate = {
        init: function () {
            createForm = $("#create-existing-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.create.submit(formElement);
                }
            });

            editForm = $("#edit-existing-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.edit.submit(formElement);
                }
            });
        }
    };

    var events = {
        init: function () {
            $("#btnAdd").on("click",
                function () {
                    form.create.reset();
                    form.create.show();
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
                    url: "/depositos-bancarios/cuentas/get".proto().parseURL()
                }).done(function (result) {
                    $("#Add_CurrentAccountId").select2({
                        data: result,
                        placeholder: "Cuenta",
                        dropdownParent: $("#addDeposit .modal-body")
                    });
                    $("#Edit_CurrentAccountId").select2({
                        data: result,
                        placeholder: "Cuenta",
                        dropdownParent: $("#editDeposit .modal-body")
                    });
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            $(".date-deposit").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();
                });
        }
    }

    return {
        init: function () {
            datatable.deposit.init();
            events.init();
            validate.init();
            search.init();
            select2.current.init();
            datepicker.init();
        }
    };
}();

$(function () {
    InitApp.init();
});