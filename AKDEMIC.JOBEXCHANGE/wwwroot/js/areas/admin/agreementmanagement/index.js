var AgreementManagement = function () {
    var private = {
        objects: {}
    };

    var extensions = function () {
        $('#IsUndefined').change(function () {
            if ($(this).is(":checked")) {
                $(this).next().val(1);
                $("#EndDate").val('');
                $("#EndDate").prop("disabled", true);
                if ($("#EndDate-error").length) {
                    $("#EndDateDiv").removeClass("has-danger");
                    $("#EndDate-error").remove();
                }


            } else {
                $(this).next().val(0);
                $("#EndDate").prop("disabled", false);
            }
        });
        $('#IsUndefinedEdit').change(function () {
            if ($(this).is(":checked")) {
                $(this).next().val(1);
                $("#EndDateEdit").val('');
                $("#EndDateEdit").prop("disabled", true);
                if ($("#EndDateEdit-error").length) {
                    $("#EndDateEditDiv").removeClass("has-danger");
                    $("#EndDateEdit-error").remove();
                }


            } else {
                $(this).next().val(0);
                $("#EndDateEdit").prop("disabled", false);
            }
        });
    }
    var datepickers = function () {
        $('.dt').datepicker();
        $('.dt-h').datepicker(
            {
                format: "yyyy",
                viewMode: "years",
                minViewMode: "years"
            });
        $('.dt-h').on('change', function () {
            $(this).valid();
        });
        $('.dt').on('change', function () {
            $(this).valid();
        });
        $("#StartDate").datepicker()
            .on("changeDate", function (e) {
                $(this).valid();
                $("#EndDate").datepicker("setStartDate", e.date);
            });

        $("#EndDate").datepicker()
            .on("changeDate", function (e) {
                $(this).valid();
                $("#StartDate").datepicker("setEndDate", e.date);
            });
        $("#StartDateEdit").datepicker()
            .on("changeDate", function (e) {
                $(this).valid();
                $("#EndDateEdit").datepicker("setStartDate", e.date);
            });

        $("#EndDateEdit").datepicker()
            .on("changeDate", function (e) {
                $(this).valid();
                $("#StartDateEdit").datepicker("setEndDate", e.date);
            });
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
            $(document).on('change', '.custom-file-input', function (event) {
                $(this).valid();
                $(this).next('.custom-file-label').html(event.target.files[0].name);
            });

        }
    };

    var modal_external = function () {
        $("#AddAgreement").on('click', function (e) {
            e.preventDefault();
            $("#IsUndefined").trigger('change');
            $("#AddAgreementModal").modal('show');
        });

        $("#AddAgreementModal").on('hidden.bs.modal', function () {
            $("#add-agreement-form input[id='Document']").next().html("Seleccione un archivo");
            $("#add-agreement-form").validate().resetForm();

        });

        $("#EditAgreementModal").on('hidden.bs.modal', function () {
            $("#edit-agreement-form").validate().resetForm();
        });

        $("#LinkAgreementModal").on('hidden.bs.modal', function () {
            $("#link-agreement-form").validate().resetForm();
            $("#LinkAgreementModal .select2-companies").empty();
            $("#linkAgreementName").empty();
        });
    };



    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/admin/convenios/obtener-convenios`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.state = $("#state").val();
                values.isActive = $("#viewAll").is(":checked")
            }
        },
        columns: [

            { data: "institution" },
            { data: "name" },
            { data: "endDateSituation"},
            {
                data: null,
                render: function (data, type, row, meta) {
                    if (data.state == true || data.state == "true" || data.state == "True") {
                        return `Activo`;
                    } else {
                        return `Vencido`;
                    }
                }
            },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-id="${data.id}" class="btn btn-sm btn-primary link"> <i class="fa fa-plus"></i> </button>
                            <button data-id="${data.id}" class="btn btn-sm btn-info edit"> <i class="fa fa-edit"></i> </button>
                            <button type="button" data-id="${data.id}" class="btn btn-sm btn-danger delete"> <i class="fa fa-trash"></i> </button>`;

                }
            }
        ]
    };

    var validate = {
        add: function () {

            $("#add-agreement-form").validate({
                rules: {
                    Institution: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Type: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Modality: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Name: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Objective: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Resolution: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Coordinator: {
                        NotAcceptSpace: true,
                        required: true
                    }
                },
                submitHandler: function (form) {
                    $("#cbtnSave").addLoader();
                    var formData = new FormData($(form).get(0));
                    $.ajax({
                        type: "POST",
                        url: `/admin/convenios/guardar-convenios`.proto().parseURL(),
                        data: formData,
                        contentType: false,
                        processData: false,
                        success: function () {
                            $("#AddAgreementModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            $("#cbtnSave").removeLoader();
                        }
                    });

                }
            });

        }
        ,
        edit: function () {

            $("#edit-agreement-form").validate({
                rules: {
                    Institution: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Type: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Modality: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Name: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Objective: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Resolution: {
                        NotAcceptSpace: true,
                        required: true
                    },
                    Coordinator: {
                        NotAcceptSpace: true,
                        required: true
                    }
                },
                submitHandler: function (form) {
                    $("#ebtnSave").addLoader();
                    var formData = new FormData($(form).get(0));
                    $.ajax({
                        type: "POST",
                        url: `/admin/convenios/editar-convenio`.proto().parseURL(),
                        data: formData,
                        contentType: false,
                        processData: false,
                        success: function () {
                            $("#EditAgreementModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            $("#ebtnSave").removeLoader();
                        }
                    });
                }
            });
        }

    };

    var modal = {
        link: {
            load: function (id) {
                $.ajax({
                    url: `/admin/convenios/obtener-convenio/${id}`.proto().parseURL(),
                    type: 'GET'
                }).done(function (result) {;
                    $("#linkAgreementId").val(result.id);
                    $("#linkAgreementName").text(result.name);
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            save: function () {
                $("#btnLink").addLoader();
                $.ajax({
                    url: `/admin/convenios/vincular-convenio/empresa`.proto().parseURL(),
                    type: 'POST',
                    data: {
                        agreementId: $("#linkAgreementId").val(),
                        companies: JSON.stringify($("#LinkAgreementModal .select2-companies").val())
                    }
                }).done(function (result) {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    $("#LinkAgreementModal").modal('hide');
                    $("#btnLink").removeLoader();
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    $("#btnLink").removeLoader();
                });
            },
            events: function () {
                $("#btnLink").on("click", function () {
                    $("#link-agreement-form").validate();
                    if ($('#link-agreement-form').valid()) {
                        modal.link.save();
                    }
                });
            },
            init: function () {
                this.events();
            }
        },
        init: function (){
            this.link.init();
        }
    };


    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".link",
                function () {
                    var id = $(this).data("id");
                    modal.link.load(id);
                    $("#LinkAgreementModal").modal('show');
                    select2.companies.load();
                });
            private.objects["tbl-data"].on("click", ".delete",
                function () {
                    var aid = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El convenio será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/convenios/eliminar-convenio/${aid}`.proto().parseURL(),
                                type: "POST",
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });

                });
            private.objects["tbl-data"].on("click", ".edit",
                function () {
                    var aid = $(this).data("id");
                    $.ajax({
                        url: `/admin/convenios/obtener-convenio/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#edit-agreement-form input[name='Id']").val(aid);
                            $("#edit-agreement-form input[name='Year']").val(data.year);
                            $("#edit-agreement-form input[name='Institution']").val(data.institution);
                            $("#edit-agreement-form input[name='Type']").val(data.type);
                            $("#edit-agreement-form input[name='Modality']").val(data.modality);
                            $("#edit-agreement-form input[name='Name']").val(data.name);
                            $("#edit-agreement-form textarea[name='Objective']").val(data.objective);
                            $("#edit-agreement-form input[name='Resolution']").val(data.resolution);
                            $("#edit-agreement-form input[name='Coordinator']").val(data.coordinator);

                            if (data.isUndefined === true) {
                                $("#edit-agreement-form input[name='IsUndefined']")[0].checked = true;
                                $("#edit-agreement-form input[name='IsUndefined']").trigger('change');
                            }
                            else {
                                $("#edit-agreement-form input[name='IsUndefined']")[0].checked = false;
                                $("#edit-agreement-form input[name='IsUndefined']").trigger('change');
                            }
                            $("#edit-agreement-form input[name='StartDate']").val(data.startDate);
                            $("#edit-agreement-form input[name='EndDate']").val(data.endDate);
                            $("#edit-agreement-form label").removeClass("selected");
                            $("#edit-agreement-form label[class='custom-file-label']").text("Cambiar archivo");
                        }
                    });
                    $("#EditAgreementModal").modal('show');


                });
        }

    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };

    var select2 = {
        companies: {
            load: function () {
                $.ajax({
                    url: "/empresas/sin-convenio/get".proto().parseURL()
                }).done(function (result) {
                    $("#LinkAgreementModal .select2-companies").select2({
                        data: result
                    });
                });
            },
        },
        states: {
            events: function() {
                $("#state").select2({
                    minimumResultsForSearch: -1
                });

                $("#state").on('change', function () {
                    private.objects["tbl-data"].draw();
                });

                $("#viewAll").on('change', function () {
                    private.objects["tbl-data"].draw();
                });
            },
            init: function() {
                this.events();
            }
        },
        init: function() {
            this.states.init();
        }

    };

    var reportExcel = {
        init: function () {
            this.jobOffer.init();
        },
        jobOffer: {
            init: function () {
                this.events();
            },
            events: function () {
                $(".btn-excel").on("click", function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/admin/convenios/aplicacion-a-ofertas-con-convenios/reporte-excel`.proto().parseURL(), {
                        httpMethod: 'GET',
                        successCallback: function (url) {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            $btn.removeLoader();
                        },
                        failCallback: function (responseHtml, url) {
                            toastr.error("No se pudo descargar el archivo", "Error");
                            $btn.removeLoader();
                        }
                    });
                });
            }
        }
    };

    return {
        init: function () {
            dataTable.init();
            datepickers();
            inputs.init();
            validate.add();
            validate.edit();
            modal_external();
            select2.init();
            extensions();
            reportExcel.init();
            modal.init();
        }
    };
}();

$(function () {
    AgreementManagement.init();
});