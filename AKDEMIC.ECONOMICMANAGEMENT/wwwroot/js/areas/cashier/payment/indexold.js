var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {
                data: {
                    source: {
                        read: {
                            method: "GET",
                            url: null
                        }
                    }
                },
                columns: [
                    {
                        field: "id",
                        title: "#",
                        sortable: false,
                        width: 40,
                        textAlign: "center",
                        selector: { class: "m-checkbox--solid m-checkbox--brand", name: "Payments" }
                    },
                    {
                        field: "type",
                        title: "Tipo",
                        width: 100,
                        template: function (row) {
                            return `<span class="m-badge m-badge--brand m-badge--wide">${row.type}</span>`;
                        }
                    },
                    {
                        field: "concept",
                        title: "Concepto"
                    },
                    {
                        field: "issueDate",
                        title: "Fecha emisión"
                    },
                    {
                        field: "totalamount",
                        title: "Monto Total",
                        textAlign: "right",
                        template: function (row) {
                            return "S/. " + row.totalamount.toFixed(2);
                        }
                    }
                ]
            },
            load: function (code) {
                $("#empty-message").hide();
                $("#btn-new").show();
                $(".btn-enrollment").show();

                if (datatable.payments.object !== undefined && $.trim($(".m-datatable").html()).length) datatable.payments.object.destroy();
                datatable.payments.options.data.source.read.url = `/pagos/usuario/${code}/get`.proto().parseURL();
                datatable.payments.object = $("#ajax_data").mDatatable(datatable.payments.options);

                datatable.payments.object.on("m-datatable--on-check m-datatable--on-uncheck m-datatable--on-layout-updated", function (e) {
                    var checkedNodes = datatable.payments.object.rows(".m-datatable__row--active").nodes();
                    var count = checkedNodes.length;

                    $("#m_datatable_selected_number").html(count);
                    if (count > 0) {
                        $("#m_datatable_group_action_form").collapse("show");
                    } else {
                        $("#m_datatable_group_action_form").collapse("hide");
                    }
                });
            },
            destroy: function () {
                if (datatable.payments.object !== undefined && $.trim($(".m-datatable").html()).length) datatable.payments.object.destroy();

                $("#empty-message").show();
                $("#btn-new").hide();
                $(".btn-enrollment").hide();
            }
        },
        procedures: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: null,
                data: function (data) {
                    data.search = "";
                },
                orderable: [2, 3],
                columns: [
                    {
                        data: "category"
                    },
                    { data: "name" },
                    {
                        data: null,
                        render: function (data) {
                            return "S/. " + data.totalamount.toFixed(2);
                        }
                    },
                    {
                        data: null,
                        render: function (data) {
                            return `<div class="table-options-section">
                                <button onclick=InitApp.confirmation("${data.id}") data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon m-btn--icon-only btn-detail" title=""><i class="la la-plus"></i></button> 
                            </div>`;
                        }
                    }
                ]
            }),
            load: function () {
                if (datatable.procedures.object !== undefined && datatable.procedures.object !== null) {
                    var url = `/pagos/usuario/${$("#user").val()}/tramites/get`.proto().parseURL();
                    datatable.procedures.object.ajax.url(url).load();
                } else {
                    datatable.procedures.options.ajax.url =
                        `/pagos/usuario/${$("#user").val()}/tramites/get`.proto().parseURL();
                    datatable.procedures.object = $("#procedures_table").DataTable(datatable.procedures.options);
                }
            },
            adjust: function () {
                datatable.procedures.object.columns.adjust();
            },
            confirmation: function (id) {
                swal({
                    confirmButtonText: "Si",
                    cancelButtonText: "No",
                    showCancelButton: true,
                    title: "¿Desea solicitar el trámite?",
                    text: "Se iniciará el trámite para el usuario seleccionado.",
                    type: "warning",
                    showLoaderOnConfirm: true,
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/pagos/usuario/${$("#user").val()}/tramites/registrar`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    procedureId: id
                                },
                                success: function (result) {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    $("#procedure_modal").modal("hide");

                                    datatable.payments.object.reload();
                                },
                                error: function (errormessage) {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                },
                                complete: function () {
                                    swal.close();
                                }
                            });
                        });
                    },
                    allowOutsideClick: () => !swal.isLoading()
                });
            }
        },
        init: function () {
            $("#btn-new").on("click", function () {
                datatable.procedures.load();
            });

            $(".modal").on("shown.bs.modal",
                function () {
                    datatable.procedures.object.columns.adjust();
                });
        }
    };

    var searchInput = {
        validate: function () {
            var code = $("#code_user").val();

            if (code === "") {
                datatable.payments.destroy();
                $("#info-portlet").addClass("m--hide");

                swal("Debe ingresar un usuario", "Debe ingresar un código de usuario primero.", "warning");
                return;
            }

            mApp.blockPage();

            $.ajax({
                type: "GET",
                url: `/pagos/usuario/${code}/valida`.proto().parseURL()
            }).done(function (data) {
                $("#user").val(code);
                datatable.payments.load(code);

                $("#info-portlet").removeClass("m--hide");
                $("#code").val(data.code);
                $("#fullname").val(data.name);
                $("#dni").val(data.dni);
            }).fail(function () {
                datatable.payments.destroy();
                $("#info-portlet").addClass("m--hide");
                swal("Usuario incorrecto", "El código de usuario ingresado no existe.", "error");
            }).always(function () {
                mApp.unblockPage();
            });
        },
        init: function () {
            $("#code_search").on("click", function () {
                searchInput.validate();
            });
            $("#code_user").on("keypress", function (e) {
                if (e.keyCode === 13) searchInput.validate();
            });
        }
    }

    return {
        init: function () {
            searchInput.init();
            datatable.init();
        },
        confirmation: function (id) {
            datatable.procedures.confirmation(id);
        }
    };
}();

$(function () {
    InitApp.init();
});