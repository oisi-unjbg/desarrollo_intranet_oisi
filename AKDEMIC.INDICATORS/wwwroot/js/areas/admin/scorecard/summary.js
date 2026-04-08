var InitApp = function () {
    var select = ".balance select";
    var datatable = {
        systemInformation: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/gestion-calidad/get/detalle/${$(select).val()}`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    },
                    dataSrc: ""
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "balance",
                        title: "Dimensión"
                    },
                    {
                        data: "detail",
                        title: "Nombre"
                    },
                    {
                        data: "standard",
                        title: "Estándar Relacionado"
                    },
                    {
                        data: "system",
                        title: "Sistema"
                    },
                    {
                        data: "value",
                        title: "Porcentaje"
                    },
                    {
                        data: "advance",
                        title: "Avance"
                    }
                ],
            },
            init: function (id) {
                if (this.object == null) {
                    this.options.ajax.url = `/admin/gestion-calidad/get/detalle/${id}`;
                    this.object = $("#data-table").DataTable(this.options);
                } else {
                    this.object.ajax.url(`/admin/gestion-calidad/get/detalle/${id}`);
                    this.object.ajax.reload();
                }
            }
        }
    };
    var events = {
        init: function () {
            $(".balance.main button").on("click", function () {
                var system = $(select).val();
                datatable.systemInformation.init(system);
                mApp.blockPage();
                $.ajax({
                    url: `/admin/gestion-calidad/resumen/${$(select).val()}`.proto().parseURL()
                }).done(function (result) {
                    if(result.d1 == -1)
                        $(".balance.d1 span b").text("-");
                    else
                        $(".balance.d1 span b").text(result.d1.toFixed(1) + "%");
                    if (result.d2 == -1)
                        $(".balance.d2 span b").text("-");
                    else
                        $(".balance.d2 span b").text(result.d2.toFixed(1) + "%");
                    if(result.d3 == -1)
                        $(".balance.d3 span b").text("-");
                    else
                        $(".balance.d3 span b").text(result.d3.toFixed(1) + "%");
                    if(result.d4)
                        $(".balance.d4 span b").text("-");
                    else
                        $(".balance.d4 span b").text(result.d4.toFixed(1) + "%");
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }).always(function () {
                    mApp.unblockPage();
                });
            });

            $(".system-select2").select2();
        }
    };
    return {
        init: function () {
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
});