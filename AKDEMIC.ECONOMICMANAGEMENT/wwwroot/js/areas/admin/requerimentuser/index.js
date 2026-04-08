var UserRequirementManagement = function () {
    var private = {
        objects: {}
    };



    var budgetOfficeValidate = function () {
        $("#edit-budget-office-form").validate({
            rules: {
                'Cost': {
                    number: true
                }
            },
            submitHandler: function (form) {
                $(form).find('button[type=submit]').addLoader();
                $.ajax({
                    type: "POST",
                    url: `/listado-de-requerimientos-de-usuario/editar-oficina-presupuesto`.proto().parseURL(),
                    data: $(form).serialize(),
                    success: function () {
                        $("#detail_modal_budget_office").modal('hide');
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $(form).find('button[type=submit]').removeLoader();
                    }
                });
            }
        });
    };

    var clearModalAccep = function () {
        $("#motive_modal #motive_text").val("");
        $("#motive_modal2 #motive_text").val("");
    }
    var modalAcceptanceFormValidate = function () {

        $("#motive_modal").one("hidden.bs.modal",
                function () {
                    clearModalAccep();
                });

        $("#motive_modal #motive_modal-form").validate({
            rules: {
                'motive_text': {
                    required: true
                }
            },
            submitHandler: function (form, event) {
                event.preventDefault();
                $(form).find('button[type=submit]').addLoader();
                var aid = $("#motive_modal #Id").val();
                var pending = $("#motive_modal #acceptVariable").val();
                var toDerive = $("#motive_modal #toDeriveVariable").val();
                $.ajax({
                    url: `/listado-de-requerimientos-de-usuario/derivar-estado-requerimiento/`.proto().parseURL(),
                    data: { option: pending, motive: $("#motive_modal #motive_text").val(), urqid: aid, toDerive: toDerive },
                    type: "POST",
                    success: function () {
                        $("#motive_modal").modal('hide');
                        private.objects["tbl-data"].draw();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $(form).find('button[type=submit]').removeLoader();
                    }
                });
                return false;
            }
        });

    };

    var modalAcceptanceFormValidate2 = function () {
        $("#motive_modal2 #motive_modal-form").validate({
            rules: {
                'motive_text': {
                    required: true
                }
            },
            submitHandler: function (form, event) {
                event.preventDefault();
                $(form).find('button[type=submit]').addLoader();
                var aid = $("#motive_modal2 #Id").val();
                var toDerive = $("#motive_modal2 #toDeriveVariable").val();
                $.ajax({
                    url: `/listado-de-requerimientos-de-usuario/derivar-requerimiento/${aid}`.proto().parseURL(),
                    data: { urqid: aid, motive: $("#motive_modal2 #motive_text").val(), toDerive: toDerive },
                    type: "POST",
                    success: function () {
                        $("#motive_modal2").modal('hide');
                        private.objects["tbl-data"].draw();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $(form).find('button[type=submit]').removeLoader();
                    }
                });
                return false;
            }
        });

        $("#motive_modal2").one("hidden.bs.modal",
                function () {
                    $("#motive_modal2 #motive_text").val("");
                });
    };

    var modalAcceptanceFormValidate3 = function () {
        $("#motive_modal3 #motive_modal-form").validate({
            rules: {
                'motive_text': {
                    required: true
                }
            },
            submitHandler: function (form, event) {
                event.preventDefault();
                $(form).find('button[type=submit]').addLoader();
                var aid = $("#motive_modal3 #Id").val();
                $.ajax({
                    url: `/listado-de-requerimientos-de-usuario/derivar-requerimientos/${aid}`.proto().parseURL(),
                    data: { urqid: aid, motive: $("#motive_modal3 #motive_text").val() },
                    type: "POST",
                    success: function () {
                        $("#motive_modal3").modal('hide');
                        private.objects["tbl-data"].draw();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $(form).find('button[type=submit]').removeLoader();
                    }
                });
                return false;
            }
        });

        $("#motive_modal2").one("hidden.bs.modal",
                function () {
                    $("#motive_modal2 #motive_text").val("");
                });
    };

    var modalAcceptanceFormValidate4 = function () {

        $("#motive_modal4").one("hidden.bs.modal",
                function () {
                    clearModalAccep();
                });

        $("#motive_modal4 #motive_modal-form").validate({
            rules: {
                'motive_text': {
                    required: true
                }
            },
            submitHandler: function (form, event) {
                event.preventDefault();
                $(form).find('button[type=submit]').addLoader();
                var aid = $("#motive_modal4 #Id").val();
                var pending = $("#motive_modal4 #acceptVariable").val();
                $.ajax({
                    url: `/listado-de-requerimientos-de-usuario/derivar-estado-requerimientos/`.proto().parseURL(),
                    data: { option: pending, motive: $("#motive_modal4 #motive_text").val(), urqid: aid },
                    type: "POST",
                    success: function () {
                        $("#motive_modal4").modal('hide');
                        private.objects["tbl-data"].draw();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $(form).find('button[type=submit]').removeLoader();
                    }
                });
                return false;
            }
        });

    };

    var selectionProcessOfficeValidate = function (aid) {
        $("#edit-selection-process-office-form").validate({
            submitHandler: function (form) {
                $(form).find('button[type=submit]').addLoader();
                var formData = new FormData($(form)[0]);
                formData.append("phaseId", aid);
                $.ajax({
                    type: "POST",
                    url: `/listado-de-requerimientos-de-usuario/editar-proceso-de-seleccion`.proto().parseURL(),
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function () {
                        $("#detail_modal_selection_process_office").modal('hide');
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        private.objects["tbl-data"].draw();
                    },
                    error: function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $(form).find('button[type=submit]').removeLoader();
                    }
                });
            }


        })
    }


    var selectSuppliersByRequirement = function (id) {
        $.ajax({
            type: 'GET',
            url: `/listado-de-requerimientos-de-usuario/obtener-proveedores-lista/${id}`.proto().parseURL()
        }).done(function (data) {
            $("#spofSupplierId").select2({
                data: data
            });
        });

    };

    var selectDependencies = function (id) {
        $.ajax({
            type: 'GET',
            url: `/listado-de-requerimientos-de-usuario/obtener-dependencias`.proto().parseURL()
        }).done(function (data) {
            if ($("#DependencyId").length) {
                $("#DependencyId").select2({
                    data: data
                });
            } else {
                return true;
            }


        });

    };


    var selectFilterValueUIT = function () {
        $("#FilterUit").on('change', function () {
            private.objects["tbl-data"].draw();

        })
    }

    var selectStatusIndex = function () {

        $("#statusIndex")
           .on("change", function () {
               private.objects["tbl-data"].draw();
           }).select2({
           }).trigger("change");

    };




    var actions = function () {
        $("#btn-add").on('click', function () {
            window.location.href = `/listado-de-requerimientos-de-usuario/creacion-de-requerimiento`.proto().parseURL();
        });
        $(document).on('change', '.custom-file-input', function (event) {
            $(this).valid();
            $(this).next('.custom-file-label').html(event.target.files[0].name);
        });

    };

    var inputs = {
        init: function () {
            $("#tbCode").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
            $("#DependencyId").on('change', function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        dom: 'Bfrtip',
        buttons: [
            {
                extend: "csv",
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-quote-right'></i><span>CSV</span>",
                orientation: 'landscape',
                titleAttr: "CSV",
                footer: true
            },
            {
                text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                action: function () {
                    $.fileDownload(`/listado-de-requerimientos-de-usuario/reporte-excel`.proto().parseURL(),
                        {
                            httpMethod: 'GET',
                            data: function (values) {
                                values.code = $("#tbCode").val();
                                if ($("#FilterUit").length) {
                                    values.filterValue = $("#FilterUit").val();
                                }
                                if ($("#DependencyId").length) {
                                    values.dependencyId = $("#DependencyId").val();
                                }
                            },
                            successCallback: function () {
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            }
                        }
                    ).done(function () {
                        //console.log("entro");
                    })
                        .fail(function () { alert('Falló la descarga del archivo!'); })

                        .always(function () {
                            console.log("always");
                        });
                }
            },
            {
                text: "<i class='la la-file-pdf-o'></i><span>Pdf</span>",
                action: function () {
                    window.open('/listado-de-requerimientos-de-usuario/pdf-requerimientos', '_blank');
                    //window.location = '/listado-de-requerimientos-de-usuario/pdf-requerimientos';
                    //$(this).attr('href', `/listado-de-requerimientos-de-usuario/pdf-requerimientos`);
                }
            }
        ],
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/listado-de-requerimientos-de-usuario/obtener-requerimientos-usuario`.proto().parseURL(),
            data: function (values) {
                delete values.columns;
                values.code = $("#tbCode").val();
                values.status = $("#statusIndex").val();
                if ($("#FilterUit").length) {
                    values.filterValue = $("#FilterUit").val();
                }
                if ($("#DependencyId").length) {
                    values.dependencyId = $("#DependencyId").val();
                }
            }
        },
        columns: [

            { data: "code" },
            { data: "dependency" },
            { data: "subject" },
            { data: "updatedAt" },
            { data: "item" },
            { data: "meta" },
            { data: "status" },
            { data: "area" },
            {
                data: null,
                width: 100,
                render: function (data, type, row, meta) {
                    var tmp = '';
                    switch (data.userRequirementIndex) {
                        case 1:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            if (data.canDerive) {
                                tmp += `<button type="button" class="btn btn-info btn-sm edit-cost-center" data-id="${data.id}" > <i class="flaticon-edit-1"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-primary btn-sm derived-requirements" data-id="${data.id}" > <i class="flaticon-interface-6"></i> </button>`;
                            }
                            break;
                        case 2:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;

                            if (data.canDerive && data.statusInt == 1) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                //tmp += `<button type="button" class="btn btn-info btn-sm edit-unit-program" data-id="${data.id}" > <i class="flaticon-edit-1"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 2 && !data.less8Uit) {

                                tmp += `<button type="button" class="btn btn-primary btn-sm derived-unit-to-marks" data-id="${data.id}" data-toggle="modal" data-target="#sendMarkModalABCD"> <i class="flaticon-interface-6"></i> </button >`;
                                //tmp += `<button type="button" class="btn btn-primary btn-sm derived-unit" data-id="${data.id}" > <i class="flaticon-interface-6"></i> </button >`;
                            }
                            if (data.canDerive && data.statusInt == 2 && data.less8Uit) {
                                tmp += `<button type="button" class="btn btn-primary btn-sm derived-unit-adqui" data-id="${data.id}" > <i class="flaticon-interface-6"></i> </button >`;
                            }
                            if (data.canDerive && data.statusInt == 5) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm registeradd" data-id="${data.id}" > <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 6) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm status-to-derive" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                //tmp += `<button type="button" class="btn btn-secondary btn-sm addcam" data-toggle="modal" data-target="#addcamModal" data-id="${data.id}" > <i class="fa flaticon-add-circular-button"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 8) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derived-unit-to-marks2" data-id="${data.id}" data-toggle="modal" data-target="#sendMarkModalABCD" > <i class="fa flaticon-interface-6"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 10) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-to-basic-service" data-id="${data.id}" > <i class="fa flaticon-interface-6"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 11) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-to-logi" data-id="${data.id}" > <i class="fa flaticon-interface-6"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 14) {
                                //tmp += `<button type="button" class="btn btn-secondary btn-sm accept-unit-to-logi2" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-unit-to-logi2" data-id="${data.id}"> <i class="fa flaticon-interface-6"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 15) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-unit-to-logi2" data-id="${data.id}"> <i class="fa flaticon-interface-6"></i> </button> `;
                            }
                            if (data.canDerive && (data.statusInt == 18 || data.statusInt == 19)) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-unit-to-process"  data-id="${data.id}" >  <i class="flaticon-interface-6"></i> </button> `;
                            }
                            break;
                        case 3:
                            if (data.canDerive) {
                                tmp += `<button type="button" class="btn btn-info btn-sm budget-office" data-id="${data.id}" > <i class="flaticon-edit-1"></i> </button> `;
                            }
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            if (data.canDerive) {
                                tmp += `<button type="button" class="btn btn-primary btn-sm derive" data-id="${data.id}" > <i class="flaticon-interface-6"></i> </button >`;
                            }
                            break;
                        case 4:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            if (data.hasOrder && data.canDerive && data.statusInt == 1) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm deny" data-id="${data.id}" > <i class="fa fa-times"></i> </button> `;
                            }

                            if (!data.hasOrder && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-primary btn-sm asign" data-id="${data.id}"> Asignar </button >`;
                            }
                            if (data.canDerive && data.statusInt == 2) {
                                tmp += `<button type="button" class="btn btn-primary btn-sm derive-adqui" data-toggle="modal" data-target="#adquiModal" data-id="${data.id}" > <i class="flaticon-interface-6"></i> </button >`;
                            }
                            if (data.canDerive && data.statusInt == 8) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept-to-purchase" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm deny" data-id="${data.id}" > <i class="fa fa-times"></i> </button> `;
                            }
                            if (data.statusInt == 10 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derived-adqui-to-purchase" data-toggle="modal" data-target="#sendPurchaseModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.canDerive && data.hasOrder ) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm execution-observation" data-id="${data.id}"> <i class="flaticon-book"></i> </button> `;
                            }

                            break;
                        case 5:
                            if (data.canDerive) {
                                tmp += `<button type="button" class="btn btn-info btn-sm selection-process-office" data-id="${data.id}" > <i class="flaticon-edit-1"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-success btn-sm suppliers" data-id="${data.id}" > Proveedores </button> `;
                            }
                            if (data.canDerive && data.statusInt == 9) {
                                tmp += `<button type="button" class="btn btn-info btn-sm selection-process-office" data-id="${data.id}" > <i class="flaticon-edit-1"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 21) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-logi-to-finish" data-toggle="modal" data-target="#derivedFinishModal"  data-id="${data.id}" >  <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.canDerive && (data.statusInt == 18 || data.statusInt == 19)) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-process-to-unit"  data-id="${data.id}" >  <i class="flaticon-interface-6"></i> </button> `;
                            }
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            //if (data.canDerive) {
                            //    tmp += `<button type="button" class="btn btn-primary btn-sm derive" data-id="${data.id}" > <i class="flaticon-interface-6"></i> </button >`;
                            //}
                            if (data.canDerive && data.hasOrder) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm execution-observation" data-id="${data.id}"> <i class="flaticon-book"></i> </button> `;
                            }
                            break;
                        case 6:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            if (data.statusInt == 1 && data.canDerive) {
                                //PRIMERA MODAL
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept-requeriments" data-id="${data.id}" > <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm deny-requeriments" data-id="${data.id}" > <i class="fa fa-times"></i> </button> `;
                            }
                            if (data.statusInt == 4 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept-form" data-id="${data.id}" > <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm deny" data-id="${data.id}" > <i class="fa fa-times"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derived" data-toggle="modal" data-target="#sendModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.statusInt == 6 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-to-unit-to-form" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 11) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept-certi" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm deny" data-id="${data.id}" > <i class="fa fa-times"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 12) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-logi-to-adqui" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 14) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-logi-to-finish" data-toggle="modal" data-target="#derivedFinishModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 15) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept-logi-to-process" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.canDerive && data.statusInt == 16) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-logi-to-process" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if ((data.canDerive && data.statusInt == 18) || (data.canDerive && data.statusInt == 19)) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-logi-to-process" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            break;
                        case 7:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            }
                            if (data.statusInt == 4 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derivedMark" data-toggle="modal" data-target="#sendMarkModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.statusInt == 13 && data.canDerive) {
                                //tmp += `<button type="button" class="btn btn-secondary btn-sm accept-to-unit" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm addcam" data-toggle="modal" data-target="#addcamModal" data-id="${data.id}" > <i class="fa flaticon-add-circular-button"></i> </button> `;
                            }
                            if (data.statusInt == 14 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-mark-to-unit2" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            }
                            if (data.statusInt == 17 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm mark-to-quote" data-toggle="modal" data-target="#markToQuote" data-id="${data.id}"> <i class="fa flaticon-coins"></i> </button> `;
                            }
                            if (data.statusInt == 20 && data.canDerive) {
                                //tmp += `<button type="button" class="btn btn-secondary btn-sm accept-to-unit" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm addcam" data-toggle="modal" data-target="#addcamModal" data-id="${data.id}" > <i class="fa flaticon-add-circular-button"></i> </button> `;
                            }
                            break;
                        case 8:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            //if (data.statusInt == 1 && data.canDerive) {
                            //    tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            //}
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-adqui" data-toggle="modal" data-target="#adquiModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            break;
                        case 9:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            //if (data.statusInt == 1 && data.canDerive) {
                            //    tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            //}
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondarybtn-sm derive-adqui" data-toggle="modal" data-target="#adquiModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            break;
                        case 10:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            //if (data.statusInt == 1 && data.canDerive) {
                            //    tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            //}
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-adqui" data-toggle="modal" data-target="#adquiModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            break;
                        case 11:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            //if (data.statusInt == 1 && data.canDerive) {
                            //    tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            //}
                            //if (data.statusInt == 1 && data.canDerive) {
                            //    tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            //}
                            //if (data.statusInt == 2 && data.canDerive) {
                            //    tmp += `<button type="button" class="btn btn-secondary btn-sm derive-adqui" data-toggle="modal" data-target="#adquiModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            //}
                            break;
                        case 12:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept-form" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derived-unit" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.statusInt == 6 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-info btn-sm edit-unit-program" data-id="${data.id}" > <i class="flaticon-edit-1"></i> </button> `;
                            }

                            break;
                        case 13:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            }
                            if (data.statusInt == 4 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derivedMark" data-toggle="modal" data-target="#sendMarkModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.statusInt == 13 && data.canDerive) {
                                //tmp += `<button type="button" class="btn btn-secondary btn-sm accept-to-unit" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm addcam" data-toggle="modal" data-target="#addcamModal" data-id="${data.id}" > <i class="fa flaticon-add-circular-button"></i> </button> `;
                            }
                            if (data.statusInt == 14 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-mark-to-unit2" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            }
                            if (data.statusInt == 17 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm mark-to-quote" data-toggle="modal" data-target="#markToQuote" data-id="${data.id}"> <i class="fa flaticon-coins"></i> </button> `;
                            }
                            if (data.statusInt == 20 && data.canDerive) {
                                //tmp += `<button type="button" class="btn btn-secondary btn-sm accept-to-unit" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm addcam" data-toggle="modal" data-target="#addcamModal" data-id="${data.id}" > <i class="fa flaticon-add-circular-button"></i> </button> `;
                            }
                            break;
                        case 14:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            }
                            if (data.statusInt == 4 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derivedMark" data-toggle="modal" data-target="#sendMarkModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.statusInt == 13 && data.canDerive) {
                                //tmp += `<button type="button" class="btn btn-secondary btn-sm accept-to-unit" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm addcam" data-toggle="modal" data-target="#addcamModal" data-id="${data.id}" > <i class="fa flaticon-add-circular-button"></i> </button> `;
                            }
                            if (data.statusInt == 14 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-mark-to-unit2" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            }
                            if (data.statusInt == 17 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm mark-to-quote" data-toggle="modal" data-target="#markToQuote" data-id="${data.id}"> <i class="fa flaticon-coins"></i> </button> `;
                            }
                            if (data.statusInt == 20 && data.canDerive) {
                                //tmp += `<button type="button" class="btn btn-secondary btn-sm accept-to-unit" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm addcam" data-toggle="modal" data-target="#addcamModal" data-id="${data.id}" > <i class="fa flaticon-add-circular-button"></i> </button> `;
                            }
                            break;
                        case 15:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            }
                            if (data.statusInt == 4 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derivedMark" data-toggle="modal" data-target="#sendMarkModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            if (data.statusInt == 13 && data.canDerive) {
                                //tmp += `<button type="button" class="btn btn-secondary btn-sm accept-to-unit" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm addcam" data-toggle="modal" data-target="#addcamModal" data-id="${data.id}" > <i class="fa flaticon-add-circular-button"></i> </button> `;
                            }
                            if (data.statusInt == 14 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-mark-to-unit2" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            }
                            if (data.statusInt == 17 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm mark-to-quote" data-toggle="modal" data-target="#markToQuote" data-id="${data.id}"> <i class="fa flaticon-coins"></i> </button> `;
                            }
                            if (data.statusInt == 20 && data.canDerive) {
                                //tmp += `<button type="button" class="btn btn-secondary btn-sm accept-to-unit" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                                tmp += `<button type="button" class="btn btn-secondary btn-sm addcam" data-toggle="modal" data-target="#addcamModal" data-id="${data.id}" > <i class="fa flaticon-add-circular-button"></i> </button> `;
                            }
                            break;
                        case 16:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            //if (data.statusInt == 1 && data.canDerive) {
                            //    tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            //}
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-adqui" data-toggle="modal" data-target="#adquiModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            break;
                        case 17:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            //if (data.statusInt == 1 && data.canDerive) {
                            //    tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            //}
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-adqui" data-toggle="modal" data-target="#adquiModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            break;
                        case 18:
                            tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                            //if (data.statusInt == 1 && data.canDerive) {
                            //    tmp += `<button type="button" class="btn btn-secondary btn-sm technical-validation" data-id="${data.id}"> <i class="fa flaticon-file"></i> </button> `;
                            //}
                            if (data.statusInt == 1 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm accept" data-id="${data.id}"> <i class="fa fa-check"></i> </button> `;
                            }
                            if (data.statusInt == 2 && data.canDerive) {
                                tmp += `<button type="button" class="btn btn-secondary btn-sm derive-adqui" data-toggle="modal" data-target="#adquiModal" data-id="${data.id}"> <i class="flaticon-interface-6"></i> </button> `;
                            }
                            break;
                    }

                    return tmp;

                }
            }
        ]
    };

    var events = function () {


        private.objects["tbl-data"].on("click", ".details", function () {
            var aid = $(this).data("id");
            window.location.href = `/listado-de-requerimientos-de-usuario/detalle-del-requerimiento/${aid}`.proto().parseURL();

        });
        private.objects["tbl-data"].on("click", ".accept", function () {
            var aid = $(this).data("id");
            var aceptar = 2;
            swal({
                title: "¿Está seguro?",
                text: "El requerimiento será aceptado",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                        data: { option: aceptar },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });
        });

        private.objects["tbl-data"].on("click", ".accept-requeriments", function () {
            var aid = $(this).data("id");
            var aceptar = 2;
            swal({
                title: "¿Está seguro?",
                text: "El requerimiento será aceptado",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estados/${aid}`.proto().parseURL(),
                        data: { option: aceptar },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });
        });

        private.objects["tbl-data"].on("click", ".accept-to-unit", function () {
            var aid = $(this).data("id");
            var aceptar = 14;
            swal({
                title: "¿Está seguro?",
                text: "El requerimiento será aceptado",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                        data: { option: aceptar },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });

        });
        private.objects["tbl-data"].on("click", ".accept-unit-to-logi2", function () {
            var aid = $(this).data("id");
            var aceptar = 15;
            swal({
                title: "¿Está seguro?",
                text: "El requerimiento será aceptado",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                        data: { option: aceptar },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });

        });
        private.objects["tbl-data"].on("click", ".accept-logi-to-process", function () {
            var aid = $(this).data("id");
            var aceptar = 16;
            swal({
                title: "¿Está seguro?",
                text: "El requerimiento será aceptado",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                        data: { option: aceptar },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });

        });
        private.objects["tbl-data"].on("click", ".accept-form", function () {
            var aid = $(this).data("id");
            var aceptar = 6;
            swal({
                title: "¿Está seguro?",
                text: "El requerimiento será aceptado",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                        data: { option: aceptar },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });

        });
        private.objects["tbl-data"].on("click", ".accept-certi", function () {
            var aid = $(this).data("id");
            var aceptar = 12;
            swal({
                title: "¿Está seguro?",
                text: "El requerimiento será aceptado",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                        data: { option: aceptar },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });

        });
        private.objects["tbl-data"].on("click", ".accept-to-purchase", function () {
            var aid = $(this).data("id");
            var aceptar = 10;
            swal({
                title: "¿Está seguro?",
                text: "El requerimiento será aceptado",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                        data: { option: aceptar },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });

        });
        private.objects["tbl-data"].on("click", ".registeradd", function () {
            var aid = $(this).data("id");
            var status = 6;
            swal({
                title: "¿Está seguro?",
                text: "El requerimiento estará en Pendiente Registro",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                        data: { option: status },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });

        });
        private.objects["tbl-data"].on("click", ".deny", function () {
            var aid = $(this).data("id");
            var aceptar = 3;
            $("#motive_modal .motive_header").text("Motivo de Rechazo");
            $("#motive_modal .motive_label").text("Motivo de Rechazo:");
            $("#motive_modal #Id").val(aid);
            $("#motive_modal #acceptVariable").val(aceptar);
            $("#motive_modal").modal('show');
        });

        private.objects["tbl-data"].on("click", ".deny-requeriments", function () {
            var aid = $(this).data("id");
            var aceptar = 3;
            $("#motive_modal4 .motive_header").text("Motivo de Rechazo");
            $("#motive_modal4 .motive_label").text("Motivo de Rechazo:");
            $("#motive_modal4 #Id").val(aid);
            $("#motive_modal4 #acceptVariable").val(aceptar);
            $("#motive_modal4").modal('show');
        });

        private.objects["tbl-data"].on("click", ".technical-validation", function () {
            var aid = $(this).data("id");
            var pending = 17;
            swal({
                title: "¿Está seguro de la Validación Técnica?",
                text: "El requerimiento estará en pendiente de firma",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                        data: { option: pending },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });

        });

        private.objects["tbl-data"].on("click", ".derived-requirements", function () {
            var aid = $(this).data("id");
            var pending = 1;
            $("#motive_modal3 .motive_header").text("Motivo de Derivación");
            $("#motive_modal3 .motive_label").text("Motivo de Derivación:");
            $("#motive_modal3 #Id").val(aid);
            $("#motive_modal3 #acceptVariable").val(pending);
            $("#motive_modal3").modal('show');

        });

        private.objects["tbl-data"].on("click", ".derived-unit", function () {
            var aid = $(this).data("id");
            var pending = 1;
            var toDerive = 3;
            $("#motive_modal .motive_header").text("Motivo de Derivación");
            $("#motive_modal .motive_label").text("Motivo de Derivación:");
            $("#motive_modal #Id").val(aid);
            $("#motive_modal #acceptVariable").val(pending);
            $("#motive_modal #toDeriveVariable").val(toDerive);
            $("#motive_modal").modal('show');

        });
        private.objects["tbl-data"].on("click", ".derive-unit-to-logi2", function () {
            var aid = $(this).data("id");
            var toDerive = 5;
            $("#motive_modal2 .motive_header").text("Motivo de Derivación");
            $("#motive_modal2 .motive_label").text("Motivo de Derivación:");
            $("#motive_modal2 #Id").val(aid);
            $("#motive_modal2 #toDeriveVariable").val(toDerive);
            $("#motive_modal2").modal('show');

        });


        private.objects["tbl-data"].on("click", ".mark-to-quote", function () {
            var aid = $(this).data("id");
            formMarkToQuote.init(aid);
        });

        private.objects["tbl-data"].on("click", ".derived-unit-to-marks", function () {
            var aid = $(this).data("id");
            formUnitToMark.init(aid);
        });
        private.objects["tbl-data"].on("click", ".derived-unit-to-marks2", function () {
            var aid = $(this).data("id");
            formUnitToMark2.init(aid);
        });
        private.objects["tbl-data"].on("click", ".derived-adqui-to-purchase", function () {
            var aid = $(this).data("id");
            formAdquiToPurchase.init(aid);
        });
        private.objects["tbl-data"].on("click", ".derive-to-basic-service", function () {
            var aid = $(this).data("id");
            var pending = 1;

            var toDerive = 4;
            $("#motive_modal .motive_header").text("Motivo de Derivación");
            $("#motive_modal .motive_label").text("Motivo de Derivación:");
            $("#motive_modal #Id").val(aid);
            $("#motive_modal #acceptVariable").val(pending);
            $("#motive_modal #toDeriveVariable").val(toDerive);
            $("#motive_modal").modal('show');

        });
        private.objects["tbl-data"].on("click", ".derive-logi-to-adqui", function () {
            var aid = $(this).data("id");
            var pending = 8;
            var toDerive = 7;
            $("#motive_modal .motive_header").text("Motivo de Derivación");
            $("#motive_modal .motive_label").text("Motivo de Derivación:");
            $("#motive_modal #Id").val(aid);
            $("#motive_modal #acceptVariable").val(pending);
            $("#motive_modal #toDeriveVariable").val(toDerive);
            $("#motive_modal").modal('show');


        });
        private.objects["tbl-data"].on("click", ".derive-logi-to-process", function () {
            var aid = $(this).data("id");
            var toDerive = 2;
            var pending = 16;
            $("#motive_modal .motive_header").text("Motivo de Derivación");
            $("#motive_modal .motive_label").text("Motivo de Derivación:");
            $("#motive_modal #Id").val(aid);
            $("#motive_modal #acceptVariable").val(pending);
            $("#motive_modal #toDeriveVariable").val(toDerive);
            $("#motive_modal").modal('show');
        });

        private.objects["tbl-data"].on("click", ".derive-unit-to-process", function () {
            var aid = $(this).data("id");
            var toDerive = 1;
            var pending = 16;
            $("#motive_modal .motive_header").text("Motivo de Derivación");
            $("#motive_modal .motive_label").text("Motivo de Derivación:");
            $("#motive_modal #Id").val(aid);
            $("#motive_modal #acceptVariable").val(pending);
            $("#motive_modal #toDeriveVariable").val(toDerive);
            $("#motive_modal").modal('show');
        });

        private.objects["tbl-data"].on("click", ".derive-logi-to-finish", function () {
            var aid = $(this).data("id");
            formDerivedFinish.init(aid);
        });

        private.objects["tbl-data"].on("click", ".derived-unit-adqui", function () {
            var aid = $(this).data("id");
            var pending = 1;
            var toDerive = 2;
            $("#motive_modal .motive_header").text("Motivo de Derivación");
            $("#motive_modal .motive_label").text("Motivo de Derivación:");
            $("#motive_modal #Id").val(aid);
            $("#motive_modal #acceptVariable").val(pending);
            $("#motive_modal #toDeriveVariable").val(toDerive);
            $("#motive_modal").modal('show');

        });

        private.objects["tbl-data"].on("click", ".derive-process-to-unit", function () {
            var aid = $(this).data("id");
            var toDerive = 1
            $("#motive_modal2 .motive_header").text("Motivo de Derivación");
            $("#motive_modal2 .motive_label").text("Motivo de Derivación:");
            $("#motive_modal2 #toDeriveVariable").val(toDerive);
            $("#motive_modal2 #Id").val(aid);
            $("#motive_modal2").modal('show');

        });
        

        private.objects["tbl-data"].on("click", ".addcam", function () {
            var aid = $(this).data("id");
            formAddcam.init(aid);

        });

        private.objects["tbl-data"].on("click", ".status-to-derive", function () {
            var aid = $(this).data("id");
            var aceptar = 8;

            swal({
                title: "¿Está seguro?",
                text: "El requerimiento será derivado al área correspondiente",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                        data: { option: aceptar },
                        type: "POST",
                        success: function () {
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                    });
                }
            });

        });

        private.objects["tbl-data"].on("click", ".edit-cost-center", function () {
            var aid = $(this).data("id");
            window.location.href = `/listado-de-requerimientos-de-usuario/centro-costo/edicion-de-requerimiento/${aid}`.proto().parseURL();

        });

        private.objects["tbl-data"].on("click", ".derived", function () {
            var aid = $(this).data("id");
            formDeriveStatus.init(aid);
        });

        private.objects["tbl-data"].on("click", ".derivedMark", function () {
            var aid = $(this).data("id");
            formMarkDeriveStatus.init(aid);
        });
        private.objects["tbl-data"].on("click", ".derive-adqui", function () {
            var aid = $(this).data("id");
            formAdqui.init(aid);
        });
        private.objects["tbl-data"].on("click", ".derive",
            function () {
                var buttomRef = $(this);
                var aid = $(this).data("id");
                var toDerive = 3
                $("#motive_modal2 .motive_header").text("Motivo de Derivación");
                $("#motive_modal2 .motive_label").text("Motivo de Derivación:");
                $("#motive_modal2 #Id").val(aid);
                $("#motive_modal2").modal('show');

            });

        private.objects["tbl-data"].on("click", ".derive-to-unit-to-form",
            function () {
                var buttomRef = $(this);
                var aid = $(this).data("id");
                var pending = 6;
                var toDerive = 1;
                $("#motive_modal .motive_header").text("Motivo de Derivación");
                $("#motive_modal .motive_label").text("Motivo de Derivación:");
                $("#motive_modal #Id").val(aid);
                $("#motive_modal #acceptVariable").val(pending);
                $("#motive_modal #toDeriveVariable").val(toDerive);
                $("#motive_modal").modal('show');

            });

        private.objects["tbl-data"].on("click", ".derive-mark-to-unit2",
            function () {
                var buttomRef = $(this);
                var aid = $(this).data("id");
                var pending = 14;
                var toDerive = 7;
                $("#motive_modal .motive_header").text("Motivo de Derivación");
                $("#motive_modal .motive_label").text("Motivo de Derivación:");
                $("#motive_modal #Id").val(aid);
                $("#motive_modal #acceptVariable").val(pending);
                $("#motive_modal #toDeriveVariable").val(toDerive);
                $("#motive_modal").modal('show');

            });

        private.objects["tbl-data"].on("click", ".derive-to-logi",
            function () {
                var buttomRef = $(this);
                var aid = $(this).data("id");
                var pending = 4;
                var toDerive = 5;
                $("#motive_modal .motive_header").text("Motivo de Derivación");
                $("#motive_modal .motive_label").text("Motivo de Derivación:");
                $("#motive_modal #Id").val(aid);
                $("#motive_modal #acceptVariable").val(pending);
                $("#motive_modal #toDeriveVariable").val(toDerive);
                $("#motive_modal").modal('show');

            });

        private.objects["tbl-data"].on("click", ".derive-to",
            function () {
                var buttomRef = $(this);
                var aid = $(this).data("id");
                var pending = 1;
                var toDerive = 1;
                $("#motive_modal .motive_header").text("Motivo de Derivación");
                $("#motive_modal .motive_label").text("Motivo de Derivación:");
                $("#motive_modal #Id").val(aid);
                $("#motive_modal #acceptVariable").val(pending);
                $("#motive_modal #toDeriveVariable").val(toDerive);
                $("#motive_modal").modal('show');


            });
        private.objects["tbl-data"].on("click", ".edit-unit-program",
            function () {
                var aid = $(this).data("id");
                window.location.href = `/listado-de-requerimientos-de-usuario/unidad-de-programacion/edicion-de-requerimiento/${aid}`.proto().parseURL();
                //$.ajax({
                //    type: 'GET',
                //    url: `/listado-de-requerimientos-de-usuario/obtener-unidad-programacion/${id}`.proto().parseURL(),
                //}).done(function (data) {

                //    $("#edit-unit-program-form input[id='upId']").val(id);
                //    if (data.status == 1) {
                //        $("#edit-unit-program-form select[id='upStatusInt']").val(2).trigger('change');
                //    } else {
                //        $("#edit-unit-program-form select[id='upStatusInt']").val(data.status).trigger('change');
                //    }

                //    $("#edit-unit-program-form select[id='upSubStatusInt']").val(data.subStatus).trigger('change');
                //    $("#edit-unit-program-form input[id='upCost']").val(data.cost);
                //    $("#edit-unit-program-form textarea[id='upComment']").val(data.comment);
                //    $("#edit-unit-program-form input[id='upIsPac']").prop("checked", data.isPAC);
                //    $("#detail_modal_program_unit").modal('show');



                //});             

            });

        private.objects["tbl-data"].on("click", ".budget-office",
            function () {
                var id = $(this).data('id');
                $.ajax({
                    type: 'GET',
                    url: `/listado-de-requerimientos-de-usuario/obtener-oficina-presupuesto/${id}`.proto().parseURL(),
                }).done(function (data) {
                    $("#edit-budget-office-form input[id='boId']").val(id);
                    $("#edit-budget-office-form input[id='boCost']").val(data.cost);
                    $("#detail_modal_budget_office").modal('show');
                });


            });

      

        //private.objects["tbl-data"].on("click", ".procurement-office",
        //    function () {
        //        var id = $(this).data('id');
        //        $.ajax({
        //            type: 'GET',
        //            url: `/listado-de-requerimientos-de-usuario/obtener-oficina-adquisicion/${id}`.proto().parseURL(),
        //        }).done(function (data) {
        //            $("#edit-procurements-office-form input[id='dmpStatusOrder']").val(data.status);                    
        //            $("#detail_modal_procurements_office").modal('show');
        //        });


        //    });

        private.objects["tbl-data"].on("click", ".asign",
            function () {
                var aid = $(this).data("id");
                window.location.href = `/listado-de-requerimientos-de-usuario/adquisicion/asignacion-de-oferta/${aid}`.proto().parseURL();

            });

        private.objects["tbl-data"].on("click", ".suppliers", function () {
            var aid = $(this).data("id");
            window.location.href = `/listado-de-requerimientos-de-usuario/proveedores/${aid}`.proto().parseURL();

        });

        private.objects["tbl-data"].on("click", ".execution-observation", function () {
            var id = $(this).data("id");
            window.location.href = `/listado-de-requerimientos-de-usuario/observacion-ejecucion/${id}`.proto().parseURL();

        });

        private.objects["tbl-data"].on("click", ".selection-process-office", function () {
            var id = $(this).data("id");
            window.location.href = `/listado-de-requerimientos-de-usuario/asignar-requerimiento/${id}`.proto().parseURL();
            //clearModal();
            //$("#edit-selection-process-office-form input[id='spofId']").val(aid);
            //selectSuppliersByRequirement(aid);
            //$("#detail_modal_selection_process_office").modal('show');
            //selectionProcessOfficeValidate(aid);
            //getSelectionProcessOffice(aid);

        });

    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#datatable").DataTable(options);
            events();
        }
    };
    var select = {
        filter: {
            init: function () {
                $("#FilterUit").select2({

                });
            }
        },
        processType: {
            init: function () {
                $("#ProcessType").select2({

                });
            }
        },
        itemPackage: {
            init: function () {
                $("#ItemPackage").select2({

                });
            }
        },
        unit: {
            init: function () {
                $.ajax({
                    url: ("/listado-de-requerimientos-de-usuario/get-unidades").proto().parseURL()
                }).done(function (data) {
                    $(".unit").select2({
                        data: data
                    });
                });
            }
        },
        mark: {
            init: function () {
                $.ajax({
                    url: ("/listado-de-requerimientos-de-usuario/get-unidades-mark").proto().parseURL()
                }).done(function (data) {
                    $(".mark").select2({
                        data: data
                    });
                });
            }
        },
        purchase: {
            init: function () {
                $.ajax({
                    url: ("/listado-de-requerimientos-de-usuario/get-unidades-purchase").proto().parseURL()
                }).done(function (data) {
                    $(".purchase").select2({
                        data: data
                    });
                });
            }
        },
        adqui: {
            init: function () {
                $.ajax({
                    url: ("/listado-de-requerimientos-de-usuario/get-unidades-adqui").proto().parseURL()
                }).done(function (data) {
                    for (var i = 0; i < data.length; i++) {
                        if (data[i].rol === data[i].text) {
                            data.splice(i, 1);
                        }
                    }
                    $(".adqui").select2({
                        data: data
                    });
                });
            }
        },
        markABCD: {
            init: function () {
                $.ajax({
                    url: ("/listado-de-requerimientos-de-usuario/get-estudios-mercado").proto().parseURL()
                }).done(function (data) {
                    $(".mark-a-b-c-d").select2({
                        data: data
                    });
                });
            }
        },
        finishLogi: {
            init: function () {
                $(".finish-logi").select2({

                });
            }
        }

    };

    var formAdquiToPurchase = {
        load: {
            init: function (aid) {
                $("#adquiToPurchaseForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#adquiToPurchaseForm");

                        var formData = new FormData($(e)[0]);
                        formData.append("urqid", aid);
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            private.objects["tbl-data"].draw();
                            $("#sendPurchaseModal").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                            else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $(".modal-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#adquiToPurchaseForm");
                        });

                        return false;
                    }
                });
                $("#sendPurchaseModal").one("hidden.bs.modal",
                    function () {
                        formAdquiToPurchase.reset();
                    });
            }
        },
        reset: function () {
            $("#sendPurchaseModal #motive").val("");
        },
        init: function (aid) {
            this.load.init(aid);
        }
    }

    var formMarkToQuote = {
        load: {
            init: function (aid) {
                $.ajax({
                    type: 'GET',
                    url: `/listado-de-requerimientos-de-usuario/listar-item-requerimiento/${aid}`.proto().parseURL(),
                }).done(function (data) {
                    $("#code").val(data.code);
                    $("#descriptionItem").val(data.description);
                    $("#codeUnitMeasurement").val(data.codeUnitMeasurement);
                    $("#unitMeasurement").val(data.unitMeasurement);
                    $("#type").val(data.type);
                    $("#quantity").val(data.quantity);
                    $("#value").val(data.value);
                    $("#urid").val(aid);
                });
            }
        },
        submit: function (aid) {
            $("#markToQuoteForm").validate({
                submitHandler: function (e) {
                    $(".m-alert").addClass("m--hide");

                    mApp.block("#markToQuoteForm");
                    var formData = new FormData($(e)[0]);
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        private.objects["tbl-data"].draw();
                        $("#markToQuote").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                        else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                        $(".modal-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#markToQuoteForm");
                    });

                    return false;
                }
            });
        },
        init: function (aid) {
            this.load.init(aid);
            this.submit(aid);
        }
    }

    var formUnitToMark = {

        load: {
            init: function (aid) {
                $("#markABCDDeriveAndStatusForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#markABCDDeriveAndStatusForm");
                        var toDerive = 3;
                        var formData = new FormData($(e)[0]);
                        formData.append("urqid", aid);
                        formData.append("toDerive", toDerive);
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            private.objects["tbl-data"].draw();
                            $("#sendMarkModalABCD").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                            else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $(".modal-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#markABCDDeriveAndStatusForm");
                        });

                        return false;
                    }
                });
                $("#sendMarkModalABCD").one("hidden.bs.modal",
                    function () {
                        formUnitToMark.reset();
                    });
            }
        },
        reset: function () {
            $("#sendMarkModalABCD #motive").val("");
        },
        init: function (aid) {
            this.load.init(aid);
        }

    }

    var formUnitToMark2 = {

        load: {
            init: function (aid) {
                $("#markABCDDeriveAndStatusForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#markABCDDeriveAndStatusForm");
                        var toDerive = 6;
                        var formData = new FormData($(e)[0]);
                        formData.append("urqid", aid);
                        formData.append("toDerive", toDerive);
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            private.objects["tbl-data"].draw();
                            $("#sendMarkModalABCD").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                            else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $(".modal-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#markABCDDeriveAndStatusForm");
                        });

                        return false;
                    }
                });
                $("#sendMarkModalABCD").one("hidden.bs.modal",
                    function () {
                        formUnitToMark2.reset();
                    });
            }
        },
        reset: function () {
            $("#sendMarkModalABCD #motive").val("");
        },
        init: function (aid) {
            this.load.init(aid);
        }

    }

    var formDeriveStatus = {
        load: {
            init: function (aid) {
                $("#deriveAndStatusForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#deriveAndStatusForm");

                        var formData = new FormData($(e)[0]);
                        formData.append("urqid", aid);
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            private.objects["tbl-data"].draw();
                            $("#sendModal").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                            else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $(".modal-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#deriveAndStatusForm");
                        });

                        return false;
                    }
                });
                $("#sendModal").one("hidden.bs.modal",
                    function () {
                        formDeriveStatus.reset();
                    });
            }
        },
        reset: function () {
            $("#sendModal #motive").val("");
        },
        init: function (aid) {
            this.load.init(aid);
        }
    };

    var formMarkDeriveStatus = {
        load: {
            init: function (aid) {
                $("#markDeriveAndStatusForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#markDeriveAndStatusForm");

                        var formData = new FormData($(e)[0]);
                        formData.append("urqid", aid);
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            private.objects["tbl-data"].draw();
                            $("#sendMarkModal").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                            else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $(".modal-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#markDeriveAndStatusForm");
                        });

                        return false;
                    }
                });
                $("#sendMarkModal").one("hidden.bs.modal",
                    function () {
                        formMarkDeriveStatus.reset();
                    });
            }
        },
        reset: function () {
            $("#sendMarkModal #motive").val("");
        },
        init: function (aid) {
            this.load.init(aid);
        }
    };

    var formDerivedFinish = {
        load: {
            init: function (aid) {
                $("#derivedFinishForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#derivedFinishForm");

                        var formData = new FormData($(e)[0]);
                        formData.append("id", aid);
                        $.ajax({
                            url: `/listado-de-requerimientos-de-usuario/cambiar-estado/${aid}`.proto().parseURL(),
                            data: formData,
                            type: "POST",
                            contentType: false,
                            processData: false
                        }).done(function () {
                            private.objects["tbl-data"].draw();
                            $("#derivedFinishModal").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                            else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $(".modal-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#derivedFinishForm");
                        });
                        return false;
                    }
                });
                $("#derivedFinishModal").one("hidden.bs.modal",
                    function () {
                        formDerivedFinish.reset();
                    });
            }
        },
        reset: function () {
            $("#derivedFinishModal #motive").val("");
        },
        init: function (aid) {
            this.load.init(aid);

        }
    };
    var formAddcam = {
        load: {
            init: function (aid) {
                $.ajax({
                    type: 'GET',
                    url: `/listado-de-requerimientos-de-usuario/detalle-del-requerimiento/get/${aid}`.proto().parseURL(),
                }).done(function (data) {
                    switch (data.processType)
                    {
                        case "Licitación": $("#ProcessType").val(1).trigger("change"); break;
                        case "Pública Concurso": $("#ProcessType").val(2).trigger("change"); break;
                        case "Público": $("#ProcessType").val(3).trigger("change"); break;
                        case "Adjudicación Simplificada": $("#ProcessType").val(4).trigger("change"); break;
                        case "Selección de Consultores Individuales": $("#ProcessType").val(5).trigger("change"); break;
                        case "Comparación de Precios": $("#ProcessType").val(6).trigger("change"); break;
                        case "Subasta Inversa Electrónica": $("#ProcessType").val(7).trigger("change"); break;
                        case "Contratación Directa": $("#ProcessType").val(8).trigger("change"); break;
                        default: break;
                    }
                    $("#ProcessNomenclature").val(data.processNomenclature);
                    $("#PurposeHiring").val(data.purposeHiring);
                    $("#AmountReferenceValue").val(data.amountReferenceValue);
                    $("#ItemPackage").val(data.relation).trigger("change");
                    $("#References").val(data.references);
                });

                $("#addcamForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#addcamForm");

                        var formData = new FormData($(e)[0]);
                        formData.append("urqid", aid);
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            private.objects["tbl-data"].draw();
                            $("#addcamModal").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                            else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $(".modal-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#addcamForm");
                        });

                        return false;
                    }
                });
                $("#addcamModal").one("hidden.bs.modal",
                    function () {
                        formAddcam.reset();
                    });
            }
        },
        reset: function () {
            $("#addcamModal #motive").val("");
        },
        init: function (aid) {
            this.load.init(aid);
        }
    };

    var datepicker = {
        init: function () {
            $("#summonedDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();
                });

            $("#awardedDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();
                });

            $("#grantingGoodProDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();
                });

            $("#spoiledDate").datepicker()
                .on("changeDate", function (e) {
                    $(this).valid();
                });

        }
    };

    var validateSelectDate = {
        init: function () {
            var data = [
                {
                    id: "Sí",
                    text: "Sí"
                },
                {
                    id: "No",
                    text: "No"
                }
            ];

            var data2 = [
                {
                    id: "Orden de Compra",
                    text: "Orden de Compra"
                },
                {
                    id: "Orden de Servicio",
                    text: "Orden de Servicio"
                }
            ];
            $('#summoned').select2({
                data: data
            });
            $('#awarded').select2({
                data: data
            });
            $('#grantingGoodPro').select2({
                data: data
            });
            $('#spoiled').select2({
                data: data
            });
            $('#serviceOrPurchaseOrder').select2({
                data: data2
            });


            $('#summoned').on('change', function () {
                $("#summonedDate").val("");

                if ($("#summoned option:selected").val() == "No") {
                    $("#summonedDate").removeAttr("required");
                    $("#summonedDate").hide();
                    $("#summonedDateLb").hide();
                }

                if ($("#summoned option:selected").val() == "Sí") {
                    $("#summonedDate").attr("required");
                    $("#summonedDate").show();
                    $("#summonedDateLb").show();
                }

            });

            $('#awarded').on('change', function () {
                $("#awardedDate").val("");

                if ($("#awarded option:selected").val() == "No") {
                    $("#awardedDate").removeAttr("required");
                    $("#awardedDate").hide();
                    $("#awardedDateLb").hide();
                }
                if ($("#awarded option:selected").val() == "Sí") {
                    $("#awardedDate").attr("required");
                    $("#awardedDate").show();
                    $("#awardedDateLb").show();
                }

            });

            $('#grantingGoodPro').on('change', function () {
                $("#grantingGoodProDate").val("");

                if ($("#grantingGoodPro option:selected").val() == "No") {
                    $("#grantingGoodProDate").removeAttr("required");
                    $("#grantingGoodProDate").hide();
                    $("#grantingGoodProDateLb").hide();
                }

                if ($("#grantingGoodPro option:selected").val() == "Sí") {
                    $("#grantingGoodProDate").attr("required");
                    $("#grantingGoodProDate").show();
                    $("#grantingGoodProDateLb").show();
                }

            });

            $('#spoiled').on('change', function () {
                $("#spoiledDate").val("");

                if ($("#spoiled option:selected").val() == "No") {
                    $("#spoiledDate").removeAttr("required");
                    $("#spoiledDate").hide();
                    $("#spoiledDateLb").hide();
                }

                if ($("#spoiled option:selected").val() == "Sí") {
                    $("#spoiledDate").attr("required");
                    $("#spoiledDate").show();
                    $("#spoiledDateLb").show();
                }

            });

        }
    };

    var formAdqui = {
        load: {
            init: function (aid) {
                $("#adquiForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#adquiForm");

                        var formData = new FormData($(e)[0]);
                        formData.append("urqid", aid);
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            private.objects["tbl-data"].draw();
                            $("#adquiModal").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                            else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $(".modal-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#adquiForm");
                        });

                        return false;
                    }
                });

                $("#adquiModal").one("hidden.bs.modal",
                    function () {
                        formAdqui.reset();
                    });
            }
        },
        reset: function () {
            $("#adquiModal #motive").val("");
        },
        init: function (aid) {
            this.load.init(aid);
        }
    };

    var getSelectionProcessOffice = function (aid) {

        $.ajax({
            type: 'GET',
            url: `/listado-de-requerimientos-de-usuario/obtener-proceso-de-seleccion/${aid}`.proto().parseURL()
        }).done(function (data) {
            if (data != null) {
                $("#summoned").val(data.summoned);
                $('#summoned').select2().trigger('change');

                $("#summonedDate").val(data.summonedDate);


                $("#awarded").val(data.awarded);
                $('#awarded').select2().trigger('change');

                $("#awardedDate").val(data.awardedDate);


                $("#grantingGoodPro").val(data.grantingGoodPro);
                $('#grantingGoodPro').select2().trigger('change');

                $("#grantingGoodProDate").val(data.grantingGoodProDate);


                $("#spoiled").val(data.spoiled);
                $('#spoiled').select2().trigger('change');

                $("#spoiledDate").val(data.spoiledDate);

                $("#contractNumber").val(data.contractNumber);
                $("#serviceOrPurchaseOrder").val(data.serviceOrPurchaseOrder);
                $('#serviceOrPurchaseOrder').select2().trigger('change');
                $("#serviceOrPurchaseOrderNumber").val(data.serviceOrPurchaseOrderNumber);
            }
            else
                clearModal();
        });

    };

    var clearModal = function () {

        $("#summoned").val($("#summoned option:first").val()).trigger("change");
        $("#summonedDate").val("");
        $("#awarded").val($("#awarded option:first").val()).trigger("change");
        $("#awardedDate").val("");
        $("#grantingGoodPro").val($("#grantingGoodPro option:first").val()).trigger("change");
        $("#grantingGoodProDate").val("");
        $("#spoiled").val($("#spoiled option:first").val()).trigger("change");
        $("#spoiledDate").val("");
        $("#contractNumber").val("");
        $("#serviceOrPurchaseOrder").val($("#documentType option:first").val()).trigger("change");
        $("#serviceOrPurchaseOrderNumber").val("");

    };
    return {
        init: function () {
            actions();
            dataTable.init();
            inputs.init();
            budgetOfficeValidate();
            modalAcceptanceFormValidate();
            modalAcceptanceFormValidate2();
            modalAcceptanceFormValidate3();
            modalAcceptanceFormValidate4();
            //procurementOfficeValidate();
            selectFilterValueUIT();
            selectDependencies();
            select.unit.init();
            select.adqui.init();
            select.mark.init();
            select.markABCD.init();
            select.purchase.init();
            select.processType.init();
            select.itemPackage.init();
            select.finishLogi.init();
            select.filter.init();
            datepicker.init();
            validateSelectDate.init();
            selectStatusIndex();
            //isForeCastCondition();



        }
    };
}();

$(function () {
    UserRequirementManagement.init();
});