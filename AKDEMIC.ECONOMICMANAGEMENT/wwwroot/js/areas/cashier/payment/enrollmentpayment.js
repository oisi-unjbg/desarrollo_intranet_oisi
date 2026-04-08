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
                        selector: { class: "m-checkbox--solid m-checkbox--brand select-cb-all", name: "Payments" }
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
                    },
                    {
                        field: "option",
                        title: " ",
                        width: 50,
                        //textAlign: "right",
                        template: function (row) {
                            if (row.isConcept) {
                                return `<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${row.id}"><i class="la la-trash"></i></button>`;
                            }
                            return ``;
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

                $(".m-checkbox--all input").prop("disabled", true);

                $("#ajax_data").on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");

                    swal({
                        title: "¿Está seguro?",
                        text: "Se eliminará permanentemente el pago pendiente del usuario",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: "/pagos/usuario/tramites/eliminar",
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.payments.object.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);



                                    $(".m-checkbox--all input").prop("disabled", true);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });

                datatable.payments.object.on("m-datatable--on-check m-datatable--on-uncheck m-datatable--on-layout-updated", function (e) {
                    $(".m-checkbox--all input").prop("disabled", true);

                    //var checkedNodes = datatable.payments.object.rows(".m-datatable__row--active").nodes();
                    //var count = checkedNodes.length;

                    //console.log(e);
                    //console.log("!");

                    //$("#m_datatable_selected_number").html(count);
                    //if (count > 0) {
                    //    $("#m_datatable_group_action_form").collapse("show");
                    //} else {
                    //    $("#m_datatable_group_action_form").collapse("hide");
                    //}
                });
            },
            destroy: function () {
                if (datatable.payments.object !== undefined && $.trim($(".m-datatable").html()).length) datatable.payments.object.destroy();

                $("#empty-message").show();
                $("#btn-new").hide();
                $(".btn-enrollment").hide();
            }
        },
        concepts: {
            object: null,
            options: {
                serverSide: true,
                ajax: {
                    url: "/pagos/conceptos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search2").val();
                    }
                },
                pageLength: 8,
                orderable: [],
                columns: [
                    {
                        title: "Cuenta",
                        width: 80,
                        data: "classifier"
                    },
                    {
                        title: "Código",
                        width: 50,
                        data: "code"
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Monto",
                        width: 70,
                        className: "text-right",
                        data: "amount",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        data: null,
                        width: 50,
                        orderable: false,
                        render: function (data) {
                            return `<div class="table-options-section">
                                <button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon m-btn--icon-only btn-confirmation" title=""><i class="la la-plus"></i></button>
                            </div>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#concept-table").DataTable(this.options);

                $('#concept-table').on('click', '.btn-confirmation', function (e) {
                    var id = $(this).data("id");
                    datatable.concepts.confirmation(id);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            },
            confirmation: function (id) {
                swal({
                    confirmButtonText: "Si",
                    cancelButtonText: "No",
                    showCancelButton: true,
                    title: "¿Desea generar el pago del concepto?",
                    text: "Se iniciará la solicitud del concepto seleccionado.",
                    type: "warning",
                    showLoaderOnConfirm: true,
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/pagos/usuario/${$("#user").val()}/conceptos/registrar`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    conceptId: id
                                },
                                success: function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    $("#concept_modal").modal("hide");
                                    datatable.payments.object.reload();
                                },
                                error: function (e) {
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
            datatable.concepts.init();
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
    };

    var events = {
        init: function () {
            $(".btn-enrollment").on('click', function (e) {

                var user = $("#user").val();

                swal({
                    title: "Generar pago matrícula",
                    text: "Se calculará los pagos correspondientes a la matrícula del estudiante y se le asignará la deuda",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, generar",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                }).then(function (result) {
                    if (result.value) {

                        mApp.blockPage();

                        $.ajax({
                            url: "/pagos/usuario/generar-matricula".proto().parseURL(),
                            type: "POST",
                            data: {
                                code: user
                            },
                            success: function () {
                                datatable.payments.object.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function (error) {

                                if (error.responseText !== null && error.responseText !== "") {
                                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                                }
                                else

                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            },
                            complete: function () {
                                mApp.unblockPage();
                            }
                        });
                    }
                });
            });

            $("#search2").doneTyping(function () {
                datatable.concepts.reload();
            });

            $(".m-portlet__body").on("click", "input:checkbox[name='Payments']", function () {

                if ($(this).is(":checked")){
                    $(this).prop("checked", true);
                } else {
                    $(this).prop("checked", false);
                }

                var count = $("input:checkbox[name='Payments']:checked").length;
                $("#m_datatable_selected_number").html(count);
                if (count > 0) {
                    $("#m_datatable_group_action_form").collapse("show");
                } else {
                    $("#m_datatable_group_action_form").collapse("hide");
                }
            });

            $('#concept_modal').on('shown.bs.modal', function (e) {
                datatable.concepts.object.columns.adjust().draw();
            });
        }
    };


    var select = {
        search: {
            init: function () {
                $("#user-select").select2({
                    dropdownParent: $("#users_modal"),
                    width: "100%",
                    placeholder: "Buscar...",
                    ajax: {
                        url: "/pagos/buscar".proto().parseURL(),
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
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });

                $("#btn-user").on("click", function () {
                    select.search.load();
                });
            },
            load: function () {
                var code = $("#user-select").val();

                if (code === "") {
                    swal("Seleccione un usuario", "Debe buscar y seleccionar un usuario primero", "warning");
                    return false;
                }
                $("#users_modal").modal("hide");

                $("#code_user").val(code);
                searchInput.validate();
            }
        }
    };
    return {
        init: function () {
            searchInput.init();
            datatable.init();
            events.init();

            select.search.init();
        },
        adjustConcepts: function () {
            datatable.concepts.object.columns.adjust().draw();
        }
    };
}();

$(function () {
    InitApp.init();
});