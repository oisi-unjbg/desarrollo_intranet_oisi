var InitApp = function () {
    
    var weekId = $("#weekId").val();
    var cafeteriaweeklyscheduleId = $("#cafeteriaweeklyscheduleId").val();
    var turnDetailId = $("#turnDetailId").val();
    var turnId = $("#turnId").val();


    var select = function () {
        $.ajax({
            type: 'GET',
            url: `/admin/horario-semanal/obtener-proveedores`.proto().parseURL()
        }).done(function (dataServer) {
            $("#provider_select").select2({
                data: dataServer,                
            });
            
         });

        $("#provider_select").on('change', function () {
            var providerId = $(this).val();
            $("#supply_select").prop('disabled', false);
            $.ajax({
                type: 'GET',
                url: `/admin/horario-semanal/obtener-insumos-proveedor/${providerId}/${turnId}`.proto().parseURL()
            }).done(function (dataServer2) {
                $("#supply_select").select2({
                    data: dataServer2,
                    placeholder: "Seleccionar",
                    allowClear: true,                    
                });
                //$("#provider_select").on('change', function () {
                //    dataTable.init();
                //});
            });
        });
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
                    $("#btn-add-menu-supply").prop('disabled', false); 
                    buttonSubmit.css({ 'display': 'none' });
                    $("#menu_plate_detail_form input[name='menuPlateAdded']").val(menuPlateId);                                        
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
                        TurnId: $("#turnId").val(),
                        CafeteriaWeeklyScheduleId: $("#cafeteriaweeklyscheduleId").val()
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
            
            inputs.init();        
            select();
            validate();

            //select();

        }
    };
}();


$(function () {
    InitApp.init();
});