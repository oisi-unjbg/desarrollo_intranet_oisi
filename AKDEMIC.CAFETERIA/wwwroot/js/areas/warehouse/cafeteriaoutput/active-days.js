var CafeteriaOutPutDays = function () {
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
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/almacen/registro-de-salidas/obtener-dias-activos`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.weekId = $("#weekId").val();
            }
        },
        columns: [
            { title: "Día", data: "dayOfWeek" },
            {
                title: "Opciones",
                data: null,
                render: function (data, type, row, meta) {
                    return `<button  data-day="${data.dayOfWeekInt}" class="btn btn-sm btn-info details"> <i class="fa fa-eye"></i> </button>`
                }
            }
        ]
    };

    var options_details = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/almacen/registro-de-salidas/obtener-turnos-activos`.proto().parseURL(),
            data: {}
        },
        columns: [
            { title: "Turno", data: "turn" },            
            {
                title: "Opciones",
                data: null,
                render: function (data, type, row, meta) {
                    if (data.canRegister) {
                        return `<button data-id="${data.menuPlateId}" class="btn btn-sm btn-info details"> Registrar salidas </button>`
                    }
                    else {
                        return '<span>No se encontraron insumos</span>' 
                    }
                    
                }
            }
        ]
    };

    var functionData = function (weekId, dayOfWeek) {
        return {
            searchValue : $("#search2").val(),
            weekId : weekId,
            dayOfWeek : dayOfWeek
        }
    };

    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".details", function () {
                $("#TurnViewModel").modal('show');
                if (private.objects["tbl-data-turn"] != null) {
                    private.objects["tbl-data-turn"].destroy();
                }
                var id = $("#weekId").val();
                var dayOfWeek = $(this).data('day');
                
                options_details.ajax.data = functionData(id, dayOfWeek);
                private.objects["tbl-data-turn"] = $("#tbl-data-turn").DataTable(options_details);
                private.objects["tbl-data-turn"].on("click", ".details", function () {
                    var weeklyScheduleId = $(this).data('id');
                    window.location.href = `/almacen/registro-de-salidas/registrar/${weeklyScheduleId}`.proto().parseURL();
                });
            });

        }

    };

    var dataTable = {
        init: function () {
            if (private.objects["tbl-data"] != null) {
                private.objects["tbl-data"].ajax.reload();
            } else {
                private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            }
            events.datatable_init();
        }
    };
    var validate = function () {
        $("#frm-register-output").validate({
            rules: {
                quantity: {
                    pattern: /^(\d*)?\d+$/
                },
            },
            messages: {
                test: {
                    pattern: 'Formato inválido'
                }
            },
            submitHandler: function (form) {
                $("#btn-send").addLoader();
                var formData = new FormData();
                $('.itemToSend').each(function (i, obj) {
                    var value = $(obj).val();
                    var providerSupplyId = $(obj).data('providersupply');
                    var turnType = $("#Turn").val();
                    formData.append('TurnType', turnType);
                    formData.append(`OutPutBySupplyDetails[${i}].ProviderSupplyId`, providerSupplyId);
                    formData.append(`OutPutBySupplyDetails[${i}].Quantity`, value );
                });
                $.ajax({
                    type: 'POST',
                    url: `/almacen/registro-de-salidas/registrar-salidas-de-insumos`.proto().parseURL(),
                    processData: false,
                    contentType: false,
                    data: formData,
                    success: function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        window.location.href = `/almacen/registro-de-salidas`.proto().parseURL();
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        $("#btn-send").removeLoader();
                    }
                });

               

            }
        });
    };


    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validate();
        }
    };
}();

$(function () {
    CafeteriaOutPutDays.init();
});