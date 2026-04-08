var NoDelivery = function () {
    var private = {
        objects: {}
    };

    var historyDatatable = null;
    var itemsDatatable = null;

    var validation = function () {
        $("#confirm-delivery-form").validate({
            submitHandler: function (form) {
                $(form).find('button[type=submit]').addLoader();
                var formData = new FormData($(form).get(0));

                var params = [];

                for (var i = 0; i < itemsDatatable.rows().count(); ++i) {
                    params.push({
                        QuantityReceived: itemsDatatable.cell(i, 4).nodes().to$().find('input').val(),
                        UserRequirementId: itemsDatatable.cell(i, 4).nodes().to$().find('input').data("id")
                    });
                }

                for (var i = 0; i < params.length; ++i) {
                    formData.append("ReceivedOrders[" + i + "].QuantityReceived", params[i].QuantityReceived);
                    formData.append("ReceivedOrders[" + i + "].UserRequirementId", params[i].UserRequirementId);
                }

                $.ajax({
                    type: "POST",
                    url: `/ordenes-de-compra/confirmacion`.proto().parseURL(),
                    data: formData,
                    contentType: false,
                    processData: false,
                })
                    .always(function () {
                        $(form).find('button[type=submit]').removeLoader();
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task,
                            _app.constants.toastr.title.success);
                        private.objects["tbl-data"].draw();
                        $("#confirm-delivery-modal").modal('hide');
                    })
                    .fail(function (e) {
                        //toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#createAlertText").html(e.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);
                        $("#createAlert").removeClass("m--hide").show();
                    });
            }
        });
    }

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
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/ordenes-de-compra/lista-server-no-entregados`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { data: "code" },
            { data: "title" },
            { data: "startDate" },
            { data: "endDate" },
            { data: "status" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    var tmp = '';
                    tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;
                    tmp += `<button type="button" class="btn btn-primary btn-sm confirm" data-id="${data.id}" data-status="${data.statusId}"> Gestionar entrega </button> `;
                    tmp += `<button type="button" class="btn btn-primary btn-sm history" data-id="${data.id}"> <i class="flaticon-list-3"></i> </button> `;
                    return tmp;

                }
            }
        ]
    };

    var options2 = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [[4, 'desc']],
        ajax: {
            url: ""
        },
        columns: [
            { title: "Título", data: "title" },
            { title: "Estado Anterior", data: "statusPre" },
            { title: "Estado Posterior", data: "statusPost" },
            { title: "Fecha", data: "createAt" },
            {
                data: null,
                title: "Opciones",
                orderable: false,
                render: function (row) {
                    var report = `/ordenes-de-compra/descargar-archivo/${row.path}`.proto().parseURL();
                    return `<a href="${report}" class="btn btn-brand btn-sm m-btn m-btn--icon report" target="_blank"><span><i class="la la-file-text-o"></i><span> Archivo</span></span></a>`;
                }
            }
        ]
    };

    var options3 = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: ""
        },
        columns: [
            { title: "Item", data: "item" },
            { title: "Und. Medida", data: "unitMeasurementItem" },
            { title: "Req Cant.", data: "quantityItem" },
            { title: "Recepcionadas", data: "received" },
            {
                title: "Recibir",
                data: null,
                render: function (data, type, row) {
                    return `<input id="${data.id}" data-id="${data.id}" type="number" class="form-control m-input quantity-it" min="0" value="0">`
                }
            },
        ]
    };

    var events = function () {
        private.objects["tbl-data"].on("click", ".details", function () {
            var aid = $(this).data("id");
            window.location.href = `/ordenes-de-compra/detalle/${aid}`.proto().parseURL();
            //gaaa

        });
        private.objects["tbl-data"].on("click", ".confirm", function () {
            var aid = $(this).data("id");
            var status = $(this).data("status");
            changeSelect.init(status);

            $("#confirm-delivery-modal").one("shown.bs.modal", function () {
                dataTable.items.init(aid);
            });
            $("#confirm-delivery-modal").modal("show");

            $("#confirm-delivery-form input[id='cdOrderId']").val(aid);
            $("#cdStatus").val(status).trigger("change");

        });

        private.objects["tbl-data"].on("click", ".history", function () {
            var orderId = $(this).data("id");

            $("#history-delivery-modal").one("shown.bs.modal", function () {
                dataTable.history.init(orderId);
            });
            $("#history-delivery-modal").modal("show");

        });

    }

    var eventhide = function () {
        $("#history-delivery-modal").on("hidden.bs.modal", function () {
            dataTable.history.destroy();
        });
        $("#confirm-delivery-modal").on("hidden.bs.modal", function () {
            dataTable.items.destroy(); $("#createAlert").addClass("m--hide").hide();
        });
    }

    var changeSelect = {
        init: function (status) {

            if (status == '4') {
                $("#cdNumberFreckle").prop('required', true);
                $("#cdDatetime").prop('required', true);
                $("#cdNumberGuide").prop('required', true);
                $(".internado").show();
            }
            else {
                $("#cdNumberFreckle").prop('required', false);
                $("#cdDatetime").prop('required', false);
                $("#cdNumberGuide").prop('required', false);
                $(".internado").hide();
            }
        },
        change: function () {

            $('.select2-status').on("change", function () {
                if ($(this).val() == '4') {
                    $("#cdNumberFreckle").prop('required', true);
                    $("#cdDatetime").prop('required', true);
                    $("#cdNumberGuide").prop('required', true);
                    $(".internado").show();
                }
                else {
                    $("#cdNumberFreckle").prop('required', false);
                    $("#cdDatetime").prop('required', false);
                    $("#cdNumberGuide").prop('required', false);
                    $(".internado").hide();
                }
            });
        }

    }

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#datatable").DataTable(options);
            events();
        },
        history: {
            init: function (orderId) {
                options2.ajax.url = `/ordenes-de-compra/lista-server-no-entregados/historial/${orderId}`.proto().parseURL();
                if (historyDatatable != null) {
                    historyDatatable.destroy();
                }
                else {
                    historyDatatable = $(".history-datatable").DataTable(options2);
                    
                }
            },
            reload: function () {
                historyDatatable.ajax.reload();
            },
            destroy: function () {
                historyDatatable.destroy();
                $(".history-datatable").empty();
                historyDatatable = null;
            }
        },
        items: {
            init: function (aid) {
                options3.ajax.url = `/ordenes-de-compra/lista-server-no-entregados/items/${aid}`.proto().parseURL();
                if (itemsDatatable != null) {
                    itemsDatatable.destroy();
                }
                else {
                    itemsDatatable = $(".items-datatable").DataTable(options3);

                }
            },
            reload: function () {
                itemsDatatable.ajax.reload();
            },
            destroy: function () {
                itemsDatatable.destroy();
                $(".items-datatable").empty();
                itemsDatatable = null;
            }
        }
    };

    var select2 = {
        init: function () {
            this.status.init();
        },
        status: {
            init: function () {
                $.ajax({
                    url: "/ordenes/estado/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-status")
                        .select2({
                            data: result.items,
                            dropdownParent: $(".select2-status").closest(".modal-body")
                        });
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            this.dates.init();
        },
        dates: {
            init: function () {
                $("#cdDatetime").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });
            }
        },
    }
    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validation();
            select2.init();
            changeSelect.change();
            datepicker.init();
            eventhide();
        }
    };
}();

$(function () {
    NoDelivery.init();
});