var institutionalWelfareProductManagement = function () {
    var private = {
        objects: {}
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/admin/prestamo-de-bienes/obtener-prestamos`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "fullName", title: "Solicitante" },
            { data: "productName", title: "Bien" },           
            //{ data: "quantity", title: "Cantidad" },
            { data: "startTime", title: "Fecha inicio" },
            {
                data: null,
                title: "Fecha fin",
                render: function (data, type, row, meta) {
                    var tmp = "";
                    if (row.exceedLimitDate) {
                        tmp += `<span style="color:red" >${row.endTime}</span>`;
                    } else {
                        tmp += `<span>${row.endTime}</span>`;
                    }

                    return tmp;
                }
            },            
            {
                data: null,
                title:"Estado",
                render: function (data, type, row, meta) {
                    var tmp = "";
                    if (row.exceedLimitDate) {
                        tmp += `<span class="m-badge m-badge--danger m-badge--wide">No entregado</span>`;
                    } else {
                        if (row.wasReturned) {
                            tmp += `<span class="m-badge m-badge--success m-badge--wide">Devuelto</span>`;
                        } else {
                            tmp += `<span class="m-badge m-badge--info m-badge--wide">Prestado</span>`;
                            //tmp += `<button data-id="${data.id}" class="btn btn-sm btn-metal state"> <i class="fa fa-sync"></i> </button>`;
                        }
                    }
                   
                    return tmp;
                }
            },
            {
                data: null,
                title: "Opciones",
                render: function (data, type, row, meta) {
                     //<button data-id="${data.id}" class="btn btn-sm btn-info edit"> <i class="fa fa-edit"></i> </button>
                    var tmp = "";
                    if (!row.wasReturned) {
                        tmp += `<button data-id="${data.id}" class="btn btn-sm btn-metal state"> <i class="fa fa-sync"></i> </button>`;
                    }
                    
                    tmp += `<button data-id="${data.id}" class="btn btn-sm btn-danger delete"> <i class="fa fa-trash"></i> </button>`;
                  
                    if (row.exceedLimitDate) {
                        tmp += `<button data-endtime="${data.endTime}" data-productname="${data.productName}" data-id="${data.id}" class="btn btn-sm btn-brand generate-payment "> <i class="fa fa-eye"></i> </button>`;
                    }
                    return tmp;
                }
            }

        ]
    };

    var validate = {
        add: function () {
            $("#add-form").validate({
                submitHandler: function (form) {
                    var btn = $(form).find("button[type='submit']");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/prestamo-de-bienes/guardar-prestamo`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#AddModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                            $("#add-form").validate().resetForm();
                            $("#add-form").find("#UserId").val('').trigger('change');
                        }
                    });      
                }
            });

        }
        ,
        //edit: function () {
        //    $("#edit-form").validate({
        //        submitHandler: function (form) {
        //            var btn = $(form).find("button[type='submit']");
        //            btn.addLoader();
        //            $.ajax({
        //                type: "POST",
        //                url: `/admin/prestamo-de-bienes/editar-prestamo`.proto().parseURL(),
        //                data: $(form).serialize(),
        //                success: function () {
        //                    $("#EditModal").modal('hide');
        //                    private.objects["tbl-data"].draw();
        //                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
        //                },
        //                error: function () {
        //                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
        //                },
        //                complete: function () {
        //                    btn.removeLoader();
        //                }
        //            });
        //        }
        //    });
        //},
        changeState: function () {
            $("#change-state-form").validate({
                submitHandler: function (form) {
                    var btn = $(form).find("button[type='submit']");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/prestamo-de-bienes/actualizar-prestamo`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#ChangeStatusModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                            $("#change-state-form").validate().resetForm();
                        }
                    });
                }
            });
        },
        payment: function () {
            $("#payment-form").validate({
                submitHandler: function (form) {
                    var btn = $(form).find("button[type='submit']");
                    btn.addLoader();
                    $.ajax({
                        type: "POST",
                        url: `/admin/prestamo-de-bienes/generar-deuda`.proto().parseURL(),
                        data: $(form).serialize(),
                        success: function () {
                            $("#PaymentModal").modal('hide');
                            private.objects["tbl-data"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            btn.removeLoader();
                            $("#payment-form").validate().resetForm();
                        }
                    });
                }
            });
        },

    };


    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".delete",
                function () {
                    var aid = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El préstamo será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/prestamo-de-bienes/eliminar-prestamo/${aid}`.proto().parseURL(),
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
            private.objects["tbl-data"].on("click", ".edit",
                function () {
                    var aid = $(this).data("id");
                    $.ajax({
                        url: `/admin/prestamo-de-bienes/obtener-prestamo/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#EditModal").modal('show');
                            $("#edit-form input[name='Id']").val(data.id);
                            $("#edit-form select[id='InstitutionalWelfareProductId_e']").val(data.institutionalWelfareProductId_e).trigger("change");
                            $("#edit-form input[id='Quantity_e']").val(data.quantity);
                            $("#edit-form input[id='StartTime_e']").val(data.startTime);
                            $("#edit-form input[id='EndTime_e']").val(data.endTime);                            
                        }
                    });

                });
            private.objects["tbl-data"].on("click", ".state",
                function () {
                    var aid = $(this).data("id");
                    $.ajax({
                        url: `/admin/prestamo-de-bienes/obtener-prestamo/${aid}`.proto().parseURL(),
                        type: "GET",
                        success: function (data) {
                            $("#ChangeStatusModal").modal('show');
                            $("#change-state-form input[name='Id']").val(data.id);                           
                        }
                    });

                });
            private.objects["tbl-data"].on("click", ".generate-payment",
                function () {
                    var aid = $(this).data("id");
                    var aproductName = $(this).data("productname");
                    var aendTime = $(this).data("endtime");
                    $("#payment-form input[name='InstitutionalWelfareUserProductId']").val(aid);
                    $("#payment-form input[name='PaymentDescription']").val(`Compensación por ${aproductName} - ${aendTime}`);
                    $("#PaymentModal").modal('show');
                });
        }
    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };

    var modal = function () {
        $("#AddModal").on('hidden.bs.modal', function () {
            $("#add-form").validate().resetForm();
        });

        $("#EditModal").on('hidden.bs.modal', function () {
            $("#edit-form").validate().resetForm();
        });

        $("#addProduct").on('click', function () {
            $("#AddModal").modal('show');
        });
    };

    var select = {
        search: {
            init: function () {
                $("#UserId").select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    allowClear: true,
                    placeholderOption: "first",
                    ajax: {
                        url: "/alumnos/v3/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                searchValue: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items.results
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3,
                    dropdownParent: $('#AddModal')
                });
                $("#StartTime").datepicker();
                $("#EndTime").datepicker();
                $("#StartTime_e").datepicker();
                $("#EndTime_e").datepicker();
                $.ajax({
                    type: "GET",
                    url: "/admin/prestamo-de-bienes/obtener-bienes-select2",
                    success: function (result) {
                        $("#InstitutionalWelfareProductId").select2({
                            data: result,
                            dropdownParent: $('#AddModal')
                        });
                        $("#InstitutionalWelfareProductId_e").select2({
                            data: result,
                            dropdownParent: $('#EditModal')
                        });
                    }
                });
               
            }
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validate.add();
            //validate.edit();
            validate.changeState();
            validate.payment();
            select.search.init();
            modal();
        }
    };
}();

$(function () {
    institutionalWelfareProductManagement.init();
});