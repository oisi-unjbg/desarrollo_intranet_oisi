var EntityFormatLoaderManagement = function () {
    var private = {
        objects: {}
    };

    var interactions = function () {
        $("input[name='AmountFlag']").on('change', function () {
            var currentValue = $(this);
            if (JSON.parse(currentValue.val().toLowerCase())) {

                mApp.block("#amount-render-div");
                $("#amount-render-div").html(`
                    <div class="col-6">
                        <label class="col-form-label">Entero</label>
                        <div class="row">
                            <div class="col-6">
                                <input type="number" id="a_WholeNumberInitialValue" class="form-control" name="WholeNumberInitialValue" min="0" value="0" required>
                            </div>
                            <div class="col-6">
                                <input type="number" id="a_WholeNumberLastValue" class="form-control" name="WholeNumberLastValue" min="0" value="0" required>
                            </div>
                        </div>
                    </div>
                    <div class="col-6">
                        <label class="col-form-label">Decimal</label>
                        <div class="row">

                            <div class="col-6">
                                <input type="number" id="a_DecimalNumberInitialValue" class="form-control" name="DecimalNumberInitialValue" min="0" value="0" required>
                            </div>
                            <div class="col-6">
                                <input type="number" id="a_DecimalNumberLastValue" class="form-control" name="DecimalNumberLastValue" min="0" value="0" required>
                            </div>
                        </div>
                    </div>
                `);
                mApp.unblock("#amount-render-div");

            } else {
                mApp.block("#amount-render-div");
                $("#amount-render-div").html(`
                    <div class="col-6 m-form__group-sub">
                        <input type="number" id="a_AmountInitialValue" class="form-control" name="AmountInitialValue" min="0" value="0" required>
                    </div>
                    <div class="col-6 m-form__group-sub">
                        <input type="number" id="a_AmountLastValue" class="form-control" name="AmountLastValue" min="0" value="0" required>
                    </div>                    
                `);
                mApp.unblock("#amount-render-div");
            }

        });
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
            url: `/admin/formato-carga-de-archivos/obtener-formatos-carga`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "description", title: "Entidad" },
            {
                title: "Opciones",
                data: null,
                render: function (data, type, row, meta) {
                    var tmp = "";
                    tmp += `<button type="button "data-id="${data.id}" class="btn btn-brand btn-sm detail"> <i class="fa fa-eye"></i></button>
                            <button type="button" data-id="${data.id}" class="btn btn-info btn-sm edit"> <i class="fa fa-edit"></i> </button> 
                            <button type="button" data-id="${data.id}" class="btn btn-danger btn-sm delete"> <i class="fa fa-trash"></i> </button>`;

                    return tmp;

                }
            }
        ]
    };


    var events = {
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".delete",
                function () {
                    var aid = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "La entidad y su configuración serán eliminadas permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/formato-carga-de-archivos/eliminar`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    Id: aid
                                },
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error("Existe data relacionada", _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });

                });
            private.objects["tbl-data"].on("click", ".edit",
                function () {
                    var aid = $(this).data("id");
                    window.location.href = `/admin/formato-carga-de-archivos/editar-formato/${aid}`.proto().parseURL();

                });
            private.objects["tbl-data"].on("click", ".detail",
                function () {
                    var aid = $(this).data("id");
                    window.location.href = `/admin/formato-carga-de-archivos/detalle-formato/${aid}`.proto().parseURL();           
                });
        }

    };
    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };   

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            interactions();

        }
    };
}();

$(function () {
    EntityFormatLoaderManagement.init();
});