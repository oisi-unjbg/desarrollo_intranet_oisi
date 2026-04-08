var Delivery = function () {
    var private = {
        objects: {}
    };

    var validation = function () {
        $("#confirm-delivery-form").validate({
            submitHandler: function (form) {
                $(form).find('button[type=submit]').addLoader();
                $.ajax({
                    type: "POST",
                    url: `/ordenes-de-compra/confirmacion`.proto().parseURL(),
                    data: $(form).serialize(),
                    success: function () {
                        private.objects["tbl-data"].draw();
                        $("#confirm-delivery-modal").modal('hide');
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
    }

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
            url: `/ordenes-de-compra/lista-server-entregados`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "title" },
            { data: "startDate" },
            { data: "endDate" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    var tmp = '';
                    tmp += `<button type="button" class="btn btn-secondary btn-sm details" data-id="${data.id}" > <i class="flaticon-eye"></i> </button> `;                    
                    return tmp;

                }
            }
        ]
    };
    var events = function () {
        private.objects["tbl-data"].on("click", ".details", function () {
            var aid = $(this).data("id");
            window.location.href = `/ordenes-de-compra/detalle/${aid}`.proto().parseURL();

        });
    
    }

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#datatable").DataTable(options);
            events();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validation();
        }
    };
}();

$(function () {
    Delivery.init();
});