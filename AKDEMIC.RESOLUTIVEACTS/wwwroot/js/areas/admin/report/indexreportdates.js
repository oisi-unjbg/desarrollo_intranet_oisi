var indexReportDate = function () {
    var dataTable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/admin/reportes/get`.proto().parseURL(),
            data: function (data) {
                data.startDate = $("#startDate").val();
                data.endDate = $("#endDate").val();
            },
            pageLength: 10,
            orderable: [],
            columns: [
                {
                    data: "number",
                    title: "Número"
                },
                {
                    data: "resolutionFormattedDate",
                    title: "Fec. Resolución"
                },
                {
                    data: "matter",
                    title: "Asunto"
                },
                {
                    data: "resolutionCategory.name",
                    title: "Cat. Resolución"
                },
                {
                    data: "sorter.name",
                    title: "Clasificador"
                },
                {
                    data: "dependency.name",
                    title: "Dependencia"
                },
                {
                    targets: -1,
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    render: function (row) {
                        var tmp = "";
                        tmp += "<button data-id='" + row.id + "' class='ml-1 btn btn-primary btn-sm m-btn--icon btn-print'><i class='la la-print'></i></button>";
                        return tmp;
                    }
                }
            ]
        }),
        reloadTable: function () {
            dataTable.object.ajax.reload();
        },
        searchForm: {
            object: $("#form_search"),
            events: {
                onClickSearch: function () {
                    $("#btn_search").click(function () {
                        var startdate = $("#startDate").val();
                        var endDate = $("#endDate").val();

                        if (startdate !== "" && endDate === "") {
                            toastr.error("Seleccionar fecha fin.", "Error");
                            return;
                        }

                        if (startdate === "" && endDate !== "") {
                            toastr.error("Seleccionar fecha inicio.", "Error");
                            return;
                        }
                        dataTable.reloadTable();
                    });
                },
                init: function () {
                    this.onClickSearch();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        events: {
            onPrint: function () {
                $(".main_acts_portlet").on("click", ".btn-print", function () {
                    var id = $(this).data("id");
                    var url = `/admin/actos-resolutivos/${id}/imprimir`;
                    window.open(url, '_blank');
                });
            },
            init: function () {
                this.onPrint();
            }
        },
        init: function () {
            this.searchForm.init();
            this.events.init();
            dataTable.object = $("#documents-datatable").DataTable(dataTable.options);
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
            dataTable.init();
            datepickers.init();
        }
    };
}();

$(function () {
    indexReportDate.init();
})