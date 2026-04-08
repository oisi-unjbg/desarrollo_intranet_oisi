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
                    }
                ]
            },
            load: function (code) {
                $("#empty-message").hide();
                $("#btn-new").show();
                $(".btn-enrollment").show();

                if (datatable.payments.object !== undefined && $.trim($(".m-datatable").html()).length) datatable.payments.object.destroy();
                datatable.payments.options.data.source.read.url = `/tesoreria/exoneracion-pagos/usuario/${code}/get`.proto().parseURL();
                datatable.payments.object = $("#ajax_data").mDatatable(datatable.payments.options);

                $(".m-checkbox--all input").prop("disabled", true);

                datatable.payments.object.on("m-datatable--on-check m-datatable--on-uncheck m-datatable--on-layout-updated", function (e) {
                    $(".m-checkbox--all input").prop("disabled", true);
                });
            },
            destroy: function () {
                if (datatable.payments.object !== undefined && $.trim($(".m-datatable").html()).length) datatable.payments.object.destroy();

                $("#empty-message").show();
                $("#btn-new").hide();
                $(".btn-enrollment").hide();
            }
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
                url: `/tesoreria/exoneracion-pagos/usuario/${code}/valida`.proto().parseURL()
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
                        url: "/tesoreria/exoneracion-pagos/buscar".proto().parseURL(),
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
                        cache: true,
                        delay: 250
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

    var form = {
        exonerate: {
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    var formData = new FormData($(e)[0]);
                    mApp.block(".m-portlet__body");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.payments.object.reload();
                            form.exonerate.reset();
                            $("#file-label").html("Seleccione un archivo");

                            $("#m_datatable_group_action_form").collapse("hide");

                        })
                        .fail(function (error) {
                            if (error.responseText !== null) $("#alert-text").html(error.responseText);
                            else $("#alert-text").html(_app.constants.toastr.message.error.task);
                            $("#m-form_alert").removeClass("m--hide").show();
                        })
                        .always(function () {
                            mApp.unblock(".m-portlet__body");
                        });
                }
            }),
            reset: function () {
                form.exonerate.object.resetForm();
            }
        }
      
    };
    return {
        init: function () {
            searchInput.init();
            events.init();

            select.search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});