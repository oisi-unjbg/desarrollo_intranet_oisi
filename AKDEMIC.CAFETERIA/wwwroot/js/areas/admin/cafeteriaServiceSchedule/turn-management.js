var InitApp = function () {
    var MenuPlateDisplay = $("#Toogle");
    var weekId = $("#weekId").val();
    var cafeteriaweeklyscheduleId = $("#cafeteriaweeklyscheduleId").val();

    var select = function () {
                    
    };

    var select_events = function (turnType) {

        $.ajax({
            type: 'GET',
            url: `/admin/horario-semanal/obtener-proveedores`.proto().parseURL()
        }).done(function (dataServer) {
            $("#provider_select").select2({
                data: dataServer,
                dropdownParent: $("#menuplate_modal")
            });
            $("#provider_select").on('change', function () {
                var providerId = $(this).val();
                $("#supply_select").prop('disabled', false);
                $.ajax({
                    type: 'GET',
                    url: `/admin/horario-semanal/obtener-insumos-proveedor/${providerId}/${turnType}`.proto().parseURL()
                }).done(function (dataServer2) {
                    $("#supply_select").select2({
                        data: dataServer2,
                        placeholder: "Seleccionar",
                        allowClear: true,
                        dropdownParent: $("#menuplate_modal")
                    });
                    //$("#provider_select").on('change', function () {
                    //    dataTable.init();
                    //});
                });
            });     
        }); 
        

        //$("#provider_select_edit").on('change', function () {
        //    var providerIdEdit = $(this).val();
        //    $("#supply_select_edit").prop('disabled', false);
        //    $.ajax({
        //        type: 'GET',
        //        url: `/admin/horario-semanal/obtener-insumos-proveedor/${providerIdEdit}/${turnType}`.proto().parseURL()
        //    }).done(function (dataServer2) {
        //        $("#supply_select_edit").select2({
        //            data: dataServer2,
        //            placeholder: "Seleccionar",
        //            allowClear: true,
        //            dropdownParent: $("#menuplate_modal_edit")
        //        });
        //        //$("#provider_select").on('change', function () {
        //        //    dataTable.init();
        //        //});
        //    });
        //});
    };    

    var private = {
        objects: {}
    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data-turn-management"].draw();
            });
        }
    };

    var datepicker = function () {
        $("input[name='StartTime']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',                                    
            dropdown: true,
            scrollbar: true
        });
        $("input[name='EndTime']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',                  
            ropdown: true,
            scrollbar: true
        });
    };

    var options_turn_management = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/admin/horario-semanal/obtener-turnos`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.weeklyScheduleId = $("#cafeteriaweeklyscheduleId").val();
            }
        },
        columns: [

            { data: "turnType", title: "Turno" },
            { data: "formatedStartTime", title: "Hora de inicio" },
            { data: "formatedEndTime", title: "Hora de finalización" },
            {
                data: null,
                title: "Opciones del turno",
                render: function (data, type, row, meta) {
                    return `<button type="button" data-id="${data.id}" class="btn btn-info  btn-sm m-btn m-btn--icon edit"> <i class="la la-edit"></i> </button>                             
                            <button type="button" data-id="${data.id}" class="btn btn-danger  btn-sm m-btn m-btn--icon delete"> <i class="la la-trash"></i> </button>`;

                }
            },
            {
                data: null,
                title: "Opciones del menú",
                render: function (data, type, row, meta) {
                    if (data.hasMenu) {
                        return `<button type="button" data-id="${data.id}" data-menu="${data.menuPlateId}" data-turn="${data.turnTypeByte}" class="btn btn-primary  btn-sm m-btn m-btn--icon editmenusupply"> <i class="la la-edit"></i></button>`;
                    } else {
                        return `<button type="button" data-id="${data.id}" data-turn="${data.turnTypeByte}" class="btn btn-success  btn-sm m-btn m-btn--icon addmenusupply"> <span><i class="la la-eye"></i><span>Agregar</span></span> </button>`;
                    }
                    

                }
            }
        ]
    };

    var options_menu_plate = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: ''
        },
        columns: [

            { data: "name", title: "Insumo" },
            { data: "quantity", title: "Cantidad" },            
            {
                data: null,
                title: "Opciones",
                render: function (data, type, row, meta) {
                    return `<button type="button" data-id="${data.id}" class="btn btn-danger  btn-sm m-btn m-btn--icon delete-menu-detail"> <i class="la la-trash"></i> </button>`;

                }
            }
        ]
    };


    var events = function () {
        private.objects["tbl-data-turn-management"].on('click', '.delete', function () {
            var aid = $(this).data("id");
            swal({
                title: "¿Está seguro?",
                text: "Este turno será eliminado permanentemente",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/admin/horario-semanal/eliminar-turno`.proto().parseURL(),
                        type: "POST",
                        data: {
                            "Id": aid
                        },
                        success: function () {
                            private.objects["tbl-data-turn-management"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
                }
            });
        });

        private.objects["tbl-data-turn-management"].on('click', '.edit', function () {
            var id = $(this).data('id');

            $.ajax({
                type: 'GET',
                url: `/admin/horario-semanal/obtener-turno/${id}`.proto().parseURL(),
                success: function (data) {
                    $("#management_turn_form_edit input[name='Id']").val(data.id);
                    $("#management_turn_form_edit select[name='Type']").val(data.type).trigger('change');
                    $("#management_turn_form_edit input[name='StartTime']").val(data.formatedStartTime);
                    $("#management_turn_form_edit input[name='EndTime']").val(data.formatedEndTime);
                    $("#edit_turn_management_modal").modal('show');
                }
            });
        });

        private.objects["tbl-data-turn-management"].on('click', '.plate', function () {
            var turnDetailId = $(this).data('id');
            var turnByte = $(this).data('turn');
            $("#menu_plate_form input[name='TurnDetailId']").val(turnDetailId);

            $("#menu_plate_detail_form input[name='turnAdded']").val(turnByte);

            $("#menuplate_modal").modal('show');

            $("#menuplate_modal").on('hide.bs.modal', function () {
                var buttonForm = $("#menu_plate_form").find(':submit');                
                $("#menu_description").val('');
                $("#menu_description").prop('disabled', false);
                buttonForm.css({ 'display': 'inline-block' });
                MenuPlateDisplay.css({ 'display': 'none' });               
                private.objects["tbl-data-turn-management"].draw();
            });
        });

        private.objects["tbl-data-turn-management"].on('click', '.editmenu', function () {
            $("#menuplate_modal_edit").modal('show');

        });       

        private.objects["tbl-data-turn-management"].on('click', '.addmenusupply', function () {
            var weekId = $("#weekId").val();
            var cafeteriaweeklyscheduleId = $("#cafeteriaweeklyscheduleId").val();
            var turnDetailId = $(this).data('id');
            var turnId = $(this).data('turn');
            window.location.href = `/admin/horario-semanal/agregar-insumos-del-menu/${weekId}/${cafeteriaweeklyscheduleId}/${turnDetailId}/${turnId}`.proto().parseURL();
        })

        private.objects["tbl-data-turn-management"].on('click', '.editmenusupply', function () {
            var weekId = $("#weekId").val();
            var cafeteriaweeklyscheduleId = $("#cafeteriaweeklyscheduleId").val();
            var menuplateid = $(this).data('menu');
            var turnId = $(this).data('turn');
            window.location.href = `/admin/horario-semanal/editar-insumos-del-menu/${weekId}/${cafeteriaweeklyscheduleId}/${menuplateid}/${turnId}`.proto().parseURL();
        })
        
        
        
    };

    var datatable_turn_management = function () {
        private.objects["tbl-data-turn-management"] = $("#turn-management-datatable").DataTable(options_turn_management);
        events();
    };

    var datatable_menu = function (menuPlateId) {

        options_menu_plate.ajax.url = `/admin/horario-semanal/obtener-menu-insumos/${menuPlateId}`.proto().parseURL();

        private.objects["tbl-data-menu"] = $("#menu-plate-datatable").DataTable(options_menu_plate);
        private.objects["tbl-data-menu"].on('click', '.delete-menu-detail', function () {
            var aid = $(this).data("id");
            swal({
                title: "¿Está seguro?",
                text: "Este insumo será eliminado permanentemente",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar"
            }).then(function (result) {
                if (result.value) {
                    $.ajax({
                        url: `/admin/horario-semanal/eliminar-insumo-proveedor`.proto().parseURL(),
                        type: "POST",
                        data: {
                            "Id": aid
                        },
                        success: function () {
                            private.objects["tbl-data-menu"].draw();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        },
                        error: function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
                }
            });
        });
    };

    var validate = function () {
        $("#management_turn_form").validate({
            submitHandler: function (form) {
                var buttonSubmit = $(form).find(':submit');
                buttonSubmit.addLoader();
                var today = new Date();
                var dd = today.getDate();
                var mm = today.getMonth() + 1;
                var yyyy = today.getFullYear();
                if (dd < 10) {
                    dd = '0' + dd;
                }
                if (mm < 10) {
                    mm = '0' + mm;
                }

                var vals = $(form).serializeArray();
                vals.push({ name: 'CafeteriaWeeklyScheduleId', value: cafeteriaweeklyscheduleId });
                vals.push({ name: 'Date', value: `${dd}/${mm}/${yyyy}`});
                $.ajax({
                    type: "POST",
                    url: `/admin/horario-semanal/creacion-de-turnos`.proto().parseURL(),
                    data: $.param(vals),
                    success: function () {                                                
                        private.objects["tbl-data-turn-management"].draw();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (err) {
                        toastr.error(err.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        buttonSubmit.removeLoader();
                    }
                });
            }
        });

        $("#management_turn_form_edit").validate({
            submitHandler: function (form) {
                var buttonSubmit = $(form).find(':submit');
                buttonSubmit.addLoader();
                var vals = $(form).serializeArray();
                vals.push({ name: 'CafeteriaWeeklyScheduleId', value: cafeteriaweeklyscheduleId });
                $.ajax({
                    type: "POST",
                    url: `/admin/horario-semanal/editar-turno`.proto().parseURL(),
                    data: $.param(vals),
                    //data: $(form).serialize(),
                    success: function () {
                        private.objects["tbl-data-turn-management"].draw();
                        $("#edit_turn_management_modal").modal('hide');
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (err) {
                        toastr.error(err.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        buttonSubmit.removeLoader();
                    }
                });
            }
        });

        $("#menu_plate_form").validate({
            rules: {
                Description: {
                    required: true
                }
            },
            submitHandler: function (form) {
                var buttonSubmit = $(form).find(':submit');
                buttonSubmit.addLoader();
                if ($("#menu_description").val() === "")
                    return;

                //var vals = $(form).serializeArray();
                //vals.push({ name: 'CafeteriaWeeklyScheduleId', value: cafeteriaweeklyscheduleId });
                $.ajax({
                    type: "POST",
                    url: `/admin/horario-semanal/creacion-del-menu`.proto().parseURL(),
                    //data: $.param(vals),
                    data: $(form).serialize(),
                    
                }).done(function (menuPlateId) {
                    $("#menu_description").prop('disabled', true);
                    MenuPlateDisplay.css({ 'display': 'block' });
                    buttonSubmit.css({ 'display': 'none' });
                    $("#menu_plate_detail_form input[name='menuPlateAdded']").val(menuPlateId);
                    select();
                    select_events($("#menu_plate_detail_form input[name='turnAdded']").val());
                    datatable_menu(menuPlateId); 
                }).always(function () {
                    buttonSubmit.removeLoader();
                    });;
            }
        });

        $("#menu_plate_detail_form").validate({
            rules: {
                quantity: {
                    required: true
                }
            },
            submitHandler: function (form) {
                var buttonSubmit = $(form).find(':submit');
                buttonSubmit.addLoader();              

                //var vals = $(form).serializeArray();
                //vals.push({ name: 'CafeteriaWeeklyScheduleId', value: cafeteriaweeklyscheduleId });
                $.ajax({
                    type: "POST",
                    url: `/admin/horario-semanal/creacion-insumo-proveedor`.proto().parseURL(),
                    //data: $.param(vals),
                    data: {
                        MenuPlateId: $("#menu_plate_detail_form input[name='menuPlateAdded']").val(),
                        ProviderSupplyId: $("#menu_plate_detail_form select[id='supply_select']").val(),
                        Quantity: $("#menu_plate_detail_form input[id='quantity']").val(),
                        TurnId: $("#menu_plate_detail_form input[name='turnAdded']").val(),
                    },
                    success: function () {                        
                        private.objects["tbl-data-menu"].draw();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (err) {
                        toastr.error(err.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        buttonSubmit.removeLoader();

                    }
                });
            }
        });
            
    };

    return {
        init: function () {
            MenuPlateDisplay.css({ 'display': 'none' });
            inputs.init();
            datepicker();
            datatable_turn_management();
            validate();
        
            //select();
            
        }
    };
}();


$(function () {
    InitApp.init();
});