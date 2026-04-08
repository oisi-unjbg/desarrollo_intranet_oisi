var indexReportType = function () {
    var dataTable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/admin/reportes/get`.proto().parseURL(),
            data: function (data) {
                data.sorterId = $("#sorterId").val();
                data.categoryId = $("#categoryId").val();
                data.year = $("#year").val();
                data.matter = $("#matter").val();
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
                    data: "statusStr",
                    title: "Estado"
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
                    var url = `/admin/actos-resolutivos/${id}/imprimir-html`;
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

    var select2 = {
        sorter: {
            events: {
                getData: function () {
                    $.ajax({
                        url: `/get-clasificadores`.proto().parseURL()
                    }).done(function (data) {
                        $("#sorterId").select2({
                            placeholder: "Seleccione clasificador",
                            minimumResultsForSearch: 1,
                            allowClear: true,
                            data: data
                        });
                    });
                },
                onChange: function () {
                    $("#sorterId").on("change", function () {
                        dataTable.reloadTable();
                    });
                },
                init: function () {
                    this.getData();
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        resolutionCategory: {
            events: {
                getData: function () {
                    $.ajax({
                        url: `/get-categorias-resolucion`.proto().parseURL()
                    }).done(function (data) {
                        $("#categoryId").select2({
                            placeholder: "Seleccione categoria de resolución",
                            minimumResultsForSearch: 1,
                            allowClear: true,
                            data: data
                        });
                    });
                },
                onChange: function () {
                    $("#categoryId").on("change", function () {
                        dataTable.reloadTable();
                    });
                },
                init: function () {
                    this.getData();
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.sorter.init();
            this.resolutionCategory.init();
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
    }

    return {
        init: function () {
            dataTable.init();
            select2.init();
            datepickers.init();
        }
    };
}();

$(function () {
    indexReportType.init();
});