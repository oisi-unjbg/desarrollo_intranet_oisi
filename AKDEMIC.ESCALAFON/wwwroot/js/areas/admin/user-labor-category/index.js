
var userCategory = function () {

    var baseUrl = "/admin/categorias-personal";

    var private = {
        objects: {}
    };

    var options = getDataTableConfiguration({
        url: `${baseUrl}/listar`,
        data: function (data) {
            data.search = $("#search").val();
            data.status = $("#search-status").val();
        },
        orderable: [],
        columns: [
            { data: "name" },
            { data: "workerLaborRegimen" },
            {
                data: null,
                render: function (data) {
                    return getStatusMessage(data.status);
                }
            },
            {
                data: null,
                orderable: false,
                render: function (data) {
                    return `<div class="table-options-section">
                                <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-simple-margin" title="${_app.sharedLocalizer.general.edit}"><i class="la la-edit"></i></button> 
                                <button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="${_app.sharedLocalizer.general.delete}"><i class="la la-trash"></i></button>
                            </div>`;
                }
            }
        ]
    });

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    }

    var select2 = {
        init: function () {
            this.regimen.init();

            $("#search-status").select2({
                minimumResultsForSearch: -1
            });

            $("#search-status").on("change", function (e) {
                private.objects["tbl-data"].draw();
            });
        },
        regimen: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: `/regimen/get`.proto().parseURL()
                }).done(function (result) {
                    $("#add-form .regimen-select").select2({
                        data: result,
                    });

                    $("#edit-form .regimen-select").select2({
                        data: result,
                    });
                })
            }
        }
    }

    var form = {
        submit: {
            create: function (formElement) {
                $("#add-form input, select, .btn-submit").attr("disabled", true);
                showModalLoaderForSaving();

                var formElements = formElement.elements;

                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        Name: formElements["Name"].value,
                        Status: formElements["Status"].value,
                        WorkerLaborRegimenId: formElements["WorkerLaborRegimenId"].value
                    }
                })
                    .always(function () {
                        $("#add-form input, select, .btn-submit").attr("disabled", false);
                        hideModalLoader();
                        private.objects["tbl-data"].draw();
                    })
                    .done(function () {
                        form.clear.add();
                        $("#add-modal").modal("hide");
                        showToastrSuccess();
                    })
                    .fail(function (e) {
                        showToastrFail(e.responseText);
                    });
            },
            edit: function (formElement) {
                $("#edit-form input, select, .btn-submit").attr("disabled", true);
                showModalLoaderForSaving();

                var formElements = formElement.elements;

                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        Id: formElements["Id"].value,
                        Name: formElements["Name"].value,
                        Status: formElements["Status"].value,
                        WorkerLaborRegimenId: formElements["WorkerLaborRegimenId"].value
                    }
                })
                    .always(function () {
                        $("#edit-form input, select, .btn-submit").attr("disabled", false);
                        hideModalLoader();
                        private.objects["tbl-data"].draw();
                    })
                    .done(function () {
                        form.clear.edit();
                        $("#edit-modal").modal("hide");
                        showToastrSuccess();
                    })
                    .fail(function (e) {
                        showToastrFail(e.responseText);
                    });
            }
        },
        load: {
            create: function () {
                $("#add-modal").modal("show");
                $("#add-modal").one("hidden.bs.modal", function () {
                    private.objects["add-form"].resetForm();
                });
                $("#add-form .status-select").select2({
                    minimumResultsForSearch: -1
                });
            },
            edit: function (id) {
                showPageLoaderForLoading();

                $.ajax({
                    type: "GET",
                    url: `${baseUrl}/${id}/detalle`.proto().parseURL()
                })
                    .always(function () {
                        hidePageLoader();
                    })
                    .done(function (result) {
                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Id"].value = result.id;
                        formElements["Name"].value = result.name;
                        formElements["Status"].value = result.status;
                        $("#edit-form .regimen-select").val(result.workerLaborRegimenId).trigger("change");

                        $("#edit-modal").modal("show");
                        $("#edit-modal").one("hidden.bs.modal", function () {
                            private.objects["edit-form"].resetForm();
                        });
                        $("#edit-form .status-select").select2({
                            minimumResultsForSearch: -1
                        });
                    })
                    .fail(function (e) {
                        showToastrFail(e.responseText);
                    });
            }
        },
        clear: {
            edit: function () {
                $("#edit-form .regimen-select").val(0).trigger("change");
            },
            add: function () {
                $("#add-form .regimen-select").val(0).trigger("change");
            }
        }
    }

    var validate = {
        init: function () {
            this.create.init();
            this.edit.init();
        },
        create: {
            init: function () {
                private.objects["add-form"] = $("#add-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.create(formElement);
                    }
                });
            }
        },
        edit: {
            init: function () {
                private.objects["edit-form"] = $("#edit-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.edit(formElement);
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            $(".btn-add").on("click",
                function () {
                    form.load.create();
                });

            private.objects["tbl-data"].on("click", ".btn-edit",
                function () {
                    var id = $(this).data("id");
                    form.load.edit(id);
                });

            private.objects["tbl-data"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                showConfirmSwal({
                    text: _app.localizer.deleteMessage.deleteConfirmMessage,
                    promise: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                type: "POST",
                                url: `${baseUrl}/${id}/eliminar`.proto().parseURL()
                            })
                                .always(function () {
                                    private.objects["tbl-data"].draw();
                                })
                                .done(function (result) {
                                    showSuccessSwal();
                                })
                                .fail(function (e) {
                                    showErrorSwal(e.responseText);
                                });
                        });
                    }
                });
            });
        }
    }

    var datatable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.init();
        }
    }

    return {
        init: function () {
            inputs.init();
            select2.init();
            datatable.init();
            validate.init();
        }
    }

}();

$(function () {
    userCategory.init();
});
