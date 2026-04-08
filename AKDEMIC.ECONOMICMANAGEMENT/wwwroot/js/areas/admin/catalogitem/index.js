var InitApp = function () {
    var isProgramUnit = $("#IsPorgramUnit").val();
    var columns1 = [
        {
            title: "Código",
            data: "code"
        },
        {
            title: "Nombre",
            data: "description"
        },
        {
            title: "Unidad de Medida",
            data: "unitMeasurement"
        },
        {
            title: "Tipo",
            data: "type"
        },
        {
            title: "Opciones",
            data: null,
            orderable: false,
            render: function (data, type, row) {
                if (isProgramUnit)
                    return '<button data-id="' + data.id + '" class="btn btn-info btn-sm m-btn m-btn--icon m-btn--icon-only edit" title="Editar"><i class="la la-edit"></i></button>' + ' <button data-id="' + data.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only delete" title="Delete"><i class="la la-trash"></i></button>';
                else
                    return '';
            }

        }
    ]
    var columns2 = [
            {
                title: "Código",
                data: "code"
            },
            {
                title: "Nombre",
                data: "description"
            },
            {
                title: "Unidad de Medida",
                data: "unitMeasurement"
            },
            {
                title: "Tipo",
                data: "type"
            }
    ]

    var columns = [];
    if (isProgramUnit)
        columns = columns1;
    else
        columns = columns2;
    var datatable = {
        items: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                scrollX: true,
                url: "/catalogo-items/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.type = $("#type-filter").val();
                    data.searchCode = $("#search-code").val().toUpperCase();
                    data.searchName = $("#search-name").val().toUpperCase();
                },
                pageLength: 50,
                orderable: [],
                columns: columns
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
                                url: "/catalogo-items/eliminar/post".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                }
                            }).done(function () {
                                mApp.unblockPage();
                                datatable.items.object.ajax.reload();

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
            $("#search-code").doneTyping(function () {
                datatable.items.object.ajax.reload();
            });

            $("#search-name").doneTyping(function () {
                datatable.items.object.ajax.reload();
            });
        }

    };
    var form = {
        loadIncome: {
            init: function () {
                $("#uploadItemsForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#uploadItemsForm");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            datatable.items.object.ajax.reload();

                            $("#upload_modal_items").modal("hide");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#uploadItemsForm");
                        });

                        return false;
                    }
                });
            }
        },
        create: {
            show: function () {
                $("#addItem").modal("show");
                $("#addItem").one("hidden.bs.modal",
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
                    url: "/catalogo-items/crear/post".proto().parseURL()
                })
                    .always(function () {
                        $("#create-existing-form").find(".btn-submit").removeLoader();
                        $("#create-existing-form select").attr("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task,
                            _app.constants.toastr.title.success);
                        $("#addItem").modal("hide");
                        datatable.items.object.ajax.reload();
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
                $("#Add_Code").val("");
                $("#Add_Description").val("");
                $("#Add_CodeUnitMeasurement").val("");
                $("#Add_Type").prop("selectedIndex", 0).trigger("change");
                $("#Add_UnitMeasurement").prop("selectedIndex", 0).trigger("change");
            }
        },

        edit: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/catalogo-items/${id}/get`.proto().parseURL()
                })
                .always(function () {
                    mApp.unblockPage();
                })
                .done(function (result) {
                    var formElements = $("#edit-existing-form").get(0).elements;
                    formElements["Edit_Id"].value = result.id;
                    formElements["Edit_Code"].value = result.code;
                    formElements["Edit_Description"].value = result.description;
                    $("#Edit_UnitMeasurement").val(result.codeUnitMeasurement).trigger("change");
                    $("#Edit_Type").val(result.type).trigger("change");
                    $('#Edit_Type').prop('disabled', 'disabled');

                    $("#editItem").modal("show");
                })
                .fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $("#edit-existing-form").find(".btn-submit").addLoader();
                $("#edit-existing-form").attr("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: "/catalogo-items/edit/post".proto().parseURL()
                })
                    .always(function () {
                        $("#edit-existing-form").find(".btn-submit").removeLoader();
                        $("#edit-existing-form select").attr("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#editItem").modal("hide");
                        datatable.items.object.ajax.reload();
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
        },
        init: function () {
            this.loadIncome.init();
        }
    };

    var select2 = {
        init: function () {
            this.typeTime.init();
            this.typeTime2.init();
            this.unitMeasurement.init();
        },
        typeTime: {
            init: function () {
                $.ajax({
                    url: "/catalogo-items/tipo/get".proto().parseURL()
                }).done(function (result) {
                    $("#type-filter").select2({
                        data: result.items
                    });
                    $("#type-filter").on("change", function () {
                        datatable.items.object.ajax.reload();
                    }).trigger("change");
                });
            }
        },
        typeTime2: {
            init: function () {
                $(".select2-type").prop("disabled", true);
                $.ajax({
                    url: "/catalogo-items/tipo/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-type").prop("disabled", false);
                    $("#Add_Type").select2({
                        data: result.items,
                        placeholder: "Tipo",
                        dropdownParent: $("#addItem .modal-body")
                    });
                    $("#Edit_Type").select2({
                        data: result.items,
                        placeholder: "Tipo",
                        dropdownParent: $("#editItem .modal-body")
                    });
                });
            }
        },  
        unitMeasurement: {
            init: function () {
                $(".select2-unitMeasurement").select2({
                });
            }
        },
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
            //$("#btnEdit").on("click",
            //    function () {
            //        form.edit.load();
            //    });


        }
    };

    return {
        init: function () {
            datatable.items.init();
            select2.init();
            events.init();
            validate.init();
            search.init();
            form.init();
        }
    };
}();

$(function () {
    InitApp.init();
});