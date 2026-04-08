var index = function () {
    var datatable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: "/admin/reportes/get-reporte-fechas".proto().parseURL(),
            data: function (data) {
                data.startDate = $("#startDate").val();
                data.endDate = $("#endDate").val();
            },
            pageLength: 10,
            orderable: [],
            columns: [
                {
                    data: "visitFormattedDateTime",
                    title: "Fecha/Hora de Visita"
                },
                {
                    data: "visitorInformation.type",
                    title: "Tipo",
                    render: function (type) {
                        if (type === 0) {
                            return "Personal";
                        } else {
                            return "Empresa";
                        }
                    }
                },
                {
                    data: "dependency.name",
                    title: "Dependencia"
                },
                {
                    data: "userToVisit.fullName",
                    title: "Usuario a Visitar"
                },
                {
                    title: "Opciones",
                    data: null,
                    render: function (row) {
                        var tmp = "";
                        tmp += "<button data-id='" + row.id + "' title='Detalles' class='btn btn-primary btn-sm m-btn--icon btn-detail'><i class='la la-eye'></i></button>";
                        return tmp;
                    }
                }
            ]
        }),
        events: {
            onDetail: function () {
                $("#visit-datatable").on("click", ".btn-detail", function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/visitas/detalles?id=${id}`;
                });
            },
            init: function () {
                this.onDetail();
            }
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.options.order = [["0", "desc"]];
            datatable.object = $("#visit-datatable").DataTable(datatable.options);
            datatable.events.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#btn_search").click(function () {
                var startdate = $("#startDate").val();
                var endDate = $("#endDate").val();

                if (startdate === "" && endDate === "") {
                    toastr.error("Debe seleccionar las fechas.", "Error");
                    return;
                }

                if (startdate !== "" && endDate === "") {
                    toastr.error("Seleccionar fecha fin.", "Error");
                    return;
                }

                if (startdate === "" && endDate !== "") {
                    toastr.error("Seleccionar fecha inicio.", "Error");
                    return;
                }
                datatable.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };

    var datepickers = {
        init: function () {
            $("#startDate").datepicker({
                minDate: 0,
                clearBtn: false,
                "setDate": new Date(),
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker,
                endDate: '+0d'
            }).on('changeDate', function (selected) {
                $("#endDate").datepicker('setStartDate', $(this).val());
            });

            $("#endDate").datepicker({
                minDate: 0,
                clearBtn: false,
                "setDate": new Date(),
                orientation: "bottom",
                endDate: '+0d',
                format: _app.constants.formats.datetimepicker
            }).on('changeDate', function (selected) {
                $("#startDate").datepicker('setEndDate', $(this).val());
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
            datepickers.init();
        }
    };
}();

$(function () {
    index.init();
});