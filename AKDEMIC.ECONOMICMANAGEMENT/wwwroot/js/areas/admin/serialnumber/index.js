InitApp = function () {

    var datatable = {
        users: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/numero-serie/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.term = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "type",
                        render: function (data) {
                            switch (data) {
                                case 2: return "<span class='m-badge m-badge--warning m-badge--wide'>Boleta</span>";
                                case 3: return "<span class='m-badge m-badge--success m-badge--wide'>Factura</span>";
                                default:
                                    return "<span class='m-badge m-badge--primary m-badge--wide'>Boleta interna</span>";
                            }
                        }
                    },
                    {
                        data: "series"
                    },
                    {
                        data: "username"
                    },
                    {
                        data: null,
                        render: function (data) {
                            return `<div class="table-options-section">
                                <button data-id="${data.id}" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-pencil-square"></i> Editar</button> 
                                <button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only btn-delete" title=""><i class="la la-trash"></i></button> 
                            </div>`;
                        }
                    }
                ]
            },
            init: function () {
                datatable.users.object = $("#users_table").DataTable(datatable.users.options);
                
                $("#search").doneTyping(function () {
                    datatable.users.object.destroy();
                    datatable.users.object = $("#users_table").DataTable(datatable.users.options);
                });

                $("#users_table").on("click", ".btn-edit", function (e) {
                    //var id = $(this).data("id");
                    //form.edit.load(id);

                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.edit.load(object);

                });

                $("#users_table").on("click", ".btn-delete", function (e) {
                    var id = $(this).data("id");
                    form.delete.confirmation(id);
                });
            },
            reload: function() {
                datatable.users.object.ajax.reload();
            },
            adjust: function () {
                datatable.users.object.columns.adjust();
            }
        },
        init: function() {
            datatable.users.init();
        },
        reload: function () {
            datatable.users.reload();
        }
    }


    var select = {
        init: function() {
            //select.create.users();
            //select.edit.users();

            $.ajax({
                url: "/admin/numero-serie/usuarios".proto().parseURL()
            }).done(function (data) {
                $("#cUser").select2({
                    width: "100%",
                    dropdownParent: $("#addSeries"),
                    placeholder: "Buscar un usuario",
                    data: data.items,
                    allowClear: true
                });

                $("#eUser").select2({
                    width: "100%",
                    dropdownParent: $("#editSeries"),
                    placeholder: "Buscar un usuario",
                    data: data.items,
                    allowClear: true
                });
            });
        },
        ajax: {
            concept: {
                url: "/admin/numero-serie/usuarios".proto().parseURL(),
                dataType: "json",
                data: function(params) {
                    return {
                        term: params.term,
                        page: params.page
                    };
                },
                processResults: function(data, params) {
                    return {
                        results: data.items
                    };
                },
                cache: true
            }
        },
        create: {
            users: function() {
                $("#cUser").select2({
                    width: "100%",
                    dropdownParent: $("#addSeries"),
                    placeholder: "Buscar un usuario",
                    ajax: select.ajax.concept,
                    escapeMarkup: function(markup) {
                        return markup;
                    },
                    minimumInputLength: 3,
                    allowClear: true
                });
            }
        },
        edit: {
            users: function() {
                $("#eUser").select2({
                    width: "100%",
                    dropdownParent: $("#editSeries"),
                    placeholder: "Buscar un usuario",
                    ajax: select.ajax.concept,
                    escapeMarkup: function(markup) {
                        return markup;
                    },
                    minimumInputLength: 3,
                    allowClear: true
                });
            }
        }
    }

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
                        //if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        //else $("#createAlertText").html(_app.constants.ajax.message.error);
                        //$("#createAlert").removeClass("m--hide").show();

                        if (error.responseText !== null && error.responseText !== "")
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        else
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
                $("#cUser").val(null).trigger("change");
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

                        form.edit.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.reload();
                    }).fail(function (error) {
                        //if (error.responseText !== null && error.responseText !== "") $("#editAlertText").html(error.responseText);
                        //else $("#editAlertText").html(_app.constants.ajax.message.error);
                        //$("#editAlert").removeClass("m--hide").show();

                        if (error.responseText !== null && error.responseText !== "")
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        else
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                    });
                }
            }),
            //load: function (id) {
            //    $.ajax({
            //        url: `/admin/numero-serie/editar/${id}`.proto().parseURL(),
            //        type: "GET",
            //        dataType: "json"
            //    }).done(function (result) {
            //        $("#eId").val(result.id);
            //        $("#eDocumentType").val(result.documentType);

            //        if (result.documentType == 2) {
            //            $("#eSeries").inputmask("B999", { numericInput: !0 })
            //        } else if (result.documentType == 3) {
            //            $("#eSeries").inputmask("F999", { numericInput: !0 })
            //        } else {
            //            $("#eSeries").inputmask("V999", { numericInput: !0 })
            //        }
            //        $("#eSeries").val(result.series);
            //        $("#eCorrelative").val(result.correlative);
            //        //$("#eUser").append(`<option value="${result.userId}" selected="selected">${result.user}</option>`);

            //        $("#eUser").val(result.userId).trigger('change');

            //        $("#eIsBankSerialNumber").prop('checked', result.isBankSerialNumber);

            //        $("#editSeries").modal("toggle");
            //    }).fail(function (result) {
            //        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            //    });
            //},
            load: function (object) {
                $("#eId").val(object.id);
                $("#eDocumentType").val(object.type);

                switch (object.type) {
                    case 2:
                        $("#eSeries").inputmask("B999", { numericInput: !0 });
                        break;
                    case 3:
                        $("#eSeries").inputmask("F999", { numericInput: !0 });
                        break;
                    default:
                        $("#eSeries").inputmask("V999", { numericInput: !0 });
                        break;
                }

                $("#eSeries").val(object.series);
                //$("#eCorrelative").val(object.correlative);
                $("#eUser").val(object.userId).trigger('change');
                $("#eIsBankSerialNumber").prop('checked', object.isBankSerial);
                $("#editSeries").modal("toggle");
            },
            clear: function () {
                form.edit.object.resetForm();
                $("#eUser").val(null).trigger("change");
            }
        },
        delete: {
            confirmation: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará el número de serie seleccionado",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/numero-serie/eliminar".proto().parseURL(),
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



    var masks = {
        init: function () {
            $("#cSeries").inputmask("V999", { numericInput: !0 })

            $("#cDocumentType").on("change", function (e) {
                console.log($(this).val());
                var type = $(this).val();

                $("#cSeries").val("");
                if (type == 2) {
                    $("#cSeries").inputmask("B999", { numericInput: !0 })
                } else if (type == 3) {
                    $("#cSeries").inputmask("F999", { numericInput: !0 })
                } else {
                    $("#cSeries").inputmask("V999", { numericInput: !0 })
                }
            });

            $("#eDocumentType").on("change", function (e) {
                console.log($(this).val());
                var type = $(this).val();

                $("#eSeries").val("");
                if (type == 2) {
                    $("#eSeries").inputmask("B999", { numericInput: !0 })
                } else if (type == 3) {
                    $("#eSeries").inputmask("F999", { numericInput: !0 })
                } else {
                    $("#eSeries").inputmask("V999", { numericInput: !0 })
                }
            });
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
            masks.init();
        }
    }
}();

$(function () {
    InitApp.init();
})