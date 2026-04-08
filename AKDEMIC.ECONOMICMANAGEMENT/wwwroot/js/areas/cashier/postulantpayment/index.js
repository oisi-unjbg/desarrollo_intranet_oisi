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
                        width: 100,
                        textAlign: "center",
                        //selector: { class: "m-checkbox--solid m-checkbox--brand", name: "Payments" },
                        template: function (row) {
                            if (!row.wasPaid) {
                                return `<span style="width: 40px;"><label class="m-checkbox m-checkbox--single m-checkbox--solid m-checkbox--brand"><input type="checkbox" value="${row.id}" name="Payments"><span></span></label></span>`;
                            }
                            else {
                                return `<span class="m-badge m-badge--success m-badge--wide">Pagado</span>`;
                            }
                        }
                    },
                    {
                        field: "type",
                        title: "Tipo",
                        width: 100,
                        template: function (row) {
                            return `<span class="m-badge m-badge--brand m-badge--wide">${row.type}</span> <input hidden name="Type" value="${row.type}" />`;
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
            load: function (id) {
                $("#empty-message").hide();
                $("#btn-new").show();
                $(".btn-enrollment").show();

                if (datatable.payments.object !== undefined && $.trim($(".m-datatable").html()).length) datatable.payments.object.destroy();
                datatable.payments.options.data.source.read.url = `/pago-postulante/postulante/${id}/pagos/get`.proto().parseURL();
                datatable.payments.object = $("#ajax_data").mDatatable(datatable.payments.options);

                $(".m-checkbox--all input").prop("disabled", true);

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
        init: function () {

        }
    };

    var searchInput = {
        validate: function () {
            var code = $("#code_user").val();

            if (code === "") {
                datatable.payments.destroy();
                $("#info-portlet").addClass("m--hide");
                swal("Información", "Debe ingresar un documento válido.", "warning");
                return;
            }

            mApp.blockPage();

            $.ajax({
                type: "GET",
                url: `/pago-postulante/postulante/${code}/valida`.proto().parseURL(),
                data: {
                    applicationTerm: $("#application-term-select").val()
                }
            }).done(function (data) {
                $("#postulantId").val(data.id);
                datatable.payments.load(data.id);

                $("#info-portlet").removeClass("m--hide");
                $("#code").val(data.code);
                $("#fullname").val(data.name);
                $("#dni").val(data.dni);
            }).fail(function (e) {
                datatable.payments.destroy();
                $("#info-portlet").addClass("m--hide");
                swal("Código incorrecto", e.responseText, "error");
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
            $(".m-portlet__body").on("click", "input:checkbox[name='Payments']", function () {

                var currenttype = $(this).parent().parent().parent().parent().find($("input[name='Type']")).val();

                if (!multiplePaymetnsEnabled) {
                    var group = "input:checkbox[name='Payments']";

                    if (currenttype == "Matrícula") {
                        $(group)  // for all checkboxes
                            .each(function () {
                                var type = $(this).parent().parent().parent().parent().find($("input[name='Type']")).val();
                                if (type != "Matrícula") $(this).prop("checked", false);
                            });
                    }
                    else {
                        var selectedId = $(this).val();

                        $(group)  // for all checkboxes
                            .each(function () {
                                var id = $(this).val();
                                if (id != selectedId) $(this).prop("checked", false);
                            });

                        //$(group).prop("checked", false);
                        //$(this).prop("checked", true);
                    }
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
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/pago-postulante/periodos-admision/get"
                }).done(function (result) {

                    $("#application-term-select").select2({
                        minimumResultsForSearch: -1,
                        data: result.items
                    });

                    if (result.selected) {
                        $("#application-term-select").val(result.selected).trigger("change");
                    }
                });
            }
        }
    };

    return {
        init: function () {
            searchInput.init();
            datatable.init();
            events.init();

            select.search.init();
            select.terms.init();

        },
        adjustConcepts: function () {
            datatable.concepts.object.columns.adjust().draw();
        }
    };
}();

$(function () {
    InitApp.init();
});