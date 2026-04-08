var InitApp = function () {
    var datatable = {
        concept: {
            object: null,
            options: {
                ajax: {
                    url: `/conceptos/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.code = $("#code-search").val();
                        data.search = $("#search").val();
                        data.status = $("#status-select").val();
                        data.classifierId = $("#classifier-select").val();
                        data.dependencyId = $("#dependency-select").val();
                        data.showTaxed = $("#show-taxed-checkbox").is(":checked");
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código",
                        width: "100px"
                    },
                    {
                        data: "description",
                        title: "Concepto"
                    },
                    {
                        data: "amount",
                        title: "Costo",
                        width: "100px",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        data: "accounting",
                        title: "Clasificador"
                    },
                    {
                        data: "dependency",
                        title: "Centro de costo"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        width: "150px",
                        orderable: false,
                        render: function (data) {
                            return `<button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon edit"><span><i class="la la-edit"></i><span> Editar </span></span></button>` +
                                ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ],
                rowCallback: function (row, data, index) {
                    if (data.isEnabled == 0) {
                        $('td', row).css('color', 'Red');
                    }
                },
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Conceptos Bancarios (.xlsx)',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/conceptos/excel-banco`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        code: $("#code-search").val(),
                                        search: $("#search").val()
                                    },
                                    successCallback: function () {

                                    }
                                }
                            ).done(function () {
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },
                    {
                        text: 'Conceptos (.xlsx)',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/conceptos/excel-activos`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        code: $("#code-search").val(),
                                        search: $("#search").val()
                                    },
                                    successCallback: function () {

                                    }
                                }
                            ).done(function () {
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {

                this.object = $("#data-table").DataTable(this.options);

                this.object
                    .on("click", ".delete", function () {
                        var id = $(this).data("id");
                        form.delete.confirmation(id);
                    })
                    .on("click", ".edit", function () {
                        var id = $(this).data("id");
                        window.location = `/conceptos/${id}/editar`;
                    });
            }
        },
        init: function () {
            datatable.concept.init();
        }
    };

    var form = {
        loadConcept: {
            observation_table: null,
            init: function () {
                $("#uploadConceptForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#uploadConceptForm");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function (data
                        ) {
                            datatable.concept.reload();
                            $("#upload_modal_concept").modal("hide");

                            if (data.hasError) {
                                toastr.warning("Carga finalizada. Hay observaciones pendientes", "Advertencia");

                                if (form.loadConcept.observation_table != null && form.loadConcept.observation_table != undefined) {
                                    form.loadConcept.observation_table.destroy();
                                }

                                form.loadConcept.observation_table = $("#observations_table").DataTable({
                                    serverSide: false,
                                    columns: [
                                        {
                                            title: "Observaciones",
                                            orderable: false,
                                        },
                                    ]
                                });
                                $.each(data.observations, function (index, value) {
                                    form.loadConcept.observation_table.row.add([value]).draw(false);
                                })
                                $("#obs_btn").show();
                            }
                            else {
                                $("#obs_btn").hide();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            }
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#uploadConceptForm");
                        });

                        return false;
                    }
                });
            }
        },
        create: {
            object: $("#createForm").validate({
                submitHandler: function (e) {

                    mApp.block("#create-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        form.create.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.concept.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
                $("#cUcDependencyser").val(null).trigger("change");
                $("#cConceptDistributionBlock").addClass("m--hide");

                form.create.removeRules();

                $("#cIsFixedAmount").prop("checked", true);
            },
            addRules: function () {
                $("#OperativeUnitPercentage").rules("add", { required: true });
                $("#AdministrativePercentage").rules("add", { required: true });
                $("#InvestigationPercentage").rules("add", { required: true });
            },
            removeRules: function () {
                $("#OperativeUnitPercentage").rules("remove", "required");
                $("#AdministrativePercentage").rules("remove", "required");
                $("#InvestigationPercentage").rules("remove", "required");
            }
        },
        delete: {
            confirmation: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "Se eliminará el concepto seleccionado",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/conceptos/eliminar".proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                datatable.concept.reload();
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        },
        init: function () {
            this.loadConcept.init();
        }
    };

    var select = {
        accountingPlans: {
            init: function () {
                $.ajax({
                    url: "/planes-contables/get".proto().parseURL()
                }).done(function (data) {
                    $("#eAccountingPlan").select2({
                        data: data,
                        minimumResultsForSearch: 10,
                        dropdownParent: $("#edit-modal")
                    });

                    $("#cAccountingPlan").select2({
                        data: data,
                        minimumResultsForSearch: 10,
                        dropdownParent: $("#create-modal")
                    });
                });
            }
        },
        currentAccounts: {
            init: function () {
                $.ajax({
                    url: "/cuentas-corrientes/get".proto().parseURL()
                }).done(function (data) {

                    $("#cCurrentAccount").select2({
                        data: data,
                        minimumResultsForSearch: 10,
                        dropdownParent: $("#create-modal")
                    });
                });
            }
        },
        classifiers: {
            init: function () {
                $.ajax({
                    url: "/clasificadores/get".proto().parseURL()
                }).done(function (data) {

                    $("#cAccountingAccount").select2({
                        data: data.items,
                        minimumResultsForSearch: 10,
                        dropdownParent: $("#create-modal")
                    });

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });
                    $("#classifier-select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#classifier-select").on("change", function (e) {
                        datatable.concept.reload();
                    });
                });
            }
        },
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/usuario/get".proto().parseURL()
                }).done(function (data) {
                    $("#cDependency").select2({
                        data: data.items,
                        minimumResultsForSearch: 10,
                        dropdownParent: $("#create-modal")
                    });

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });
                    $("#dependency-select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#dependency-select").on("change", function (e) {
                        datatable.concept.reload();
                    });
                });
            }
        },
        conceptDistributions: {
            init: function () {
                $.ajax({
                    url: "/distribucion-conceptos/get".proto().parseURL()
                }).done(function (data) {
                    $("#cConceptDistribution").select2({
                        data: data.items,
                        minimumResultsForSearch: 10,
                        dropdownParent: $("#create-modal")
                    });
                });
            }
        },
        status: {
            init: function () {
                $("#status-select").select2();
                $("#status-select").on("change", function () {
                    datatable.concept.reload();
                });
            }
        },
        init: function () {
            this.accountingPlans.init();
            this.currentAccounts.init();
            this.classifiers.init();
            this.dependencies.init();
            this.conceptDistributions.init();
            this.status.init();
        }
    };

    var events = {
        init: function () {
            $('#create-modal').on('hidden.bs.modal', function () {
                form.create.clear();
            });

            //$('#addConcept').on('hidden.bs.modal', function () {
            //    form.create.clear();
            //});

            $('#cIsDivided').change(function () {
                if (this.checked) {
                    $("#cConceptDistributionBlock").removeClass("m--hide");
                    form.create.addRules();
                } else {
                    $("#cConceptDistributionBlock").addClass("m--hide");
                    form.create.removeRules();
                }
            });

            $("#search").doneTyping(function () {
                datatable.concept.reload();

            });

            $('#code-search').doneTyping(function () {
                datatable.concept.reload();
            });
            //$("#code-search").doneTyping(function () {
            //    console.log("tear");
            //    datatable.reload();
            //});

            $('#cCode').change(function () {
                $('#cBankCode').val($('#cCode').val());
            });

            $('#show-taxed-checkbox').change(function () {
                datatable.concept.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
            form.init();
        }
    };
}();

$(function () {
    InitApp.init();
});