var InitApp = function () {
    var datatable = {
        expenses: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                url: "/ventanilla/egresos-siaf/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.search = "";
                    data.status = $("#select_status").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Expediente",
                        data: "record"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Nombre",
                        data: "client"
                    },
                    {
                        title: "Monto",
                        data: "amount",
                        textAlign: "right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Docu. A.",
                        data: "documenta"
                    },
                    {
                        title: "Concepto",
                        data: "description"
                    },
                    {
                        title: "Obs.",
                        data: null,
                        render: function (data) {
                            return `<button class="btn btn-brand btn-sm m-btn--icon btn-sm m-btn--icon-only btn-observations" data-received="${data.received}" data-id="${data.id}" data-obs="${data.observations}"><i class="la la-eye"></i></button>`;
                        }

                    },
                    {
                        title: "Recibir",
                        data: null,
                        width: 100,
                        render: function (data) {
                            if (data.received) {
                                return `Recibido`;
                            }

                            if (data.derived) {
                                return `Derivado`;
                            }

                            return `<button class="btn btn-primary btn-sm m-btn--icon btn-sm m-btn--icon-only btn-received" data-id="${data.id}"><i class="la la-check"></i></button>` +
                                ` <button class="btn btn-brand btn-sm m-btn--icon btn-sm m-btn--icon-only btn-derive" data-id="${data.id}"><i class="la la-arrow-right"></i></button>`;
                        }
                    }                   
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-received', function (e) {
                    var id = $(this).data("id");

                    mApp.block(".m-portlet__body");

                    $.ajax({
                        url: "/ventanilla/egresos-siaf/recibido".proto().parseURL(),
                        type: "POST",
                        data: {
                            id: id
                        }
                    }).done(function () {                   
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.expenses.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#msg_txt").html(error.responseText);
                        else $("#msg_txt").html(_app.constants.ajax.message.error);

                        $("#modal-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock(".m-portlet__body");
                    });
                });
                
                $('#data-table').on('click', '.btn-observations', function (e) {
                    var id = $(this).data("id");
                    var observations = $(this).data("obs");
                    var received = $(this).data("received");

                    console.log(received);
                    $("#expenseId2").val(id);
                    $("#observations").text(observations);

                    if (received == true) {
                        $("#btn-modal-submit").prop("disabled", true);
                        $("#expenseId2").prop("disabled", true);
                        $("#observations").prop("disabled", true);
                    }
                    else {
                        $("#btn-modal-submit").prop("disabled", false);
                        $("#expenseId2").prop("disabled", false);
                        $("#observations").prop("disabled", false);
                    }

                    $("#observationsModal").modal("toggle");
                });

                $('#data-table').on('click', '.btn-derive', function (e) {
                    var id = $(this).data("id");
                    $("#expenseId").val(id);

                    $("#deriveModal").modal("toggle");
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#deriveForm").validate({
                submitHandler: function (e) {
                    mApp.block("#deriveForm");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");

                        $("#createAlert").addClass("m--hide");

                        form.create.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.expenses.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#deriveForm");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
            }
        },
        observations: {
            object: $("#observationsForm").validate({
                submitHandler: function (e) {
                    mApp.block("#observationsForm");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");

                        $("#observationsAlertText").addClass("m--hide");

                        form.observations.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.expenses.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#observationsAlertText").html(error.responseText);
                        else $("#observationsAlertText").html(_app.constants.ajax.message.error);

                        $("#observationsAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#observationsForm");
                    });
                }
            }),
            clear: function () {
                form.observations.object.resetForm();
            }
        }
    };

    var select = {
        status: {
            init: function () {
                $("#select_status").select2({
                    minimumResultsForSearch: 10
                });

                $("#select_status").on("change", function (e) {
                    datatable.expenses.reload();
                });
            }
        },
        roles: {
            init: function () {
                $.ajax({
                    url: "/ventanilla/egresos-siaf/roles/get".proto().parseURL()
                }).done(function (data) {
                    $("#role").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        }
    };

    return {
        init: function () {
            datatable.expenses.init();
            select.roles.init();
            select.status.init();
        }
    };
}();

$(function () {
    InitApp.init();
});