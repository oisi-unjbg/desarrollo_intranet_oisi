var InitApp = function () {
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.applications.object.draw();
            });
            $("#startDate").datepicker({
                maxDate: 0,
                clearBtn: false,
                "setDate": new Date(),
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).one("show", function () {
                if ($("#startDate").val() === "") {
                    $(this).datepicker("update").trigger("change");
                }
            }).on("change", function () {
                datatable.applications.object.draw();
            });
            $("#endDate").datepicker({
                minDate: 0,
                clearBtn: false,
                "setDate": new Date(),
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).one("show", function () {
                if ($("#endDate").val() === "") {
                    $(this).datepicker("update").trigger("change");
                }
            }).on("change", function () {
                datatable.applications.object.draw();
            });

            $("#report-excel").on("click", function () {
                var url = `/ofertas-laborales/postulaciones/get-excel`.proto().parseURL();
                url+="?searchValue="+ $("#search").val();
                url+="&startDate="+ $("#startDate").val();
                url+="&endDate="+ $("#endDate").val();
                window.open(url, "_blank");
            });
        }
    };
    var select = {
        init: function () {
            $.ajax({
                url: `/carreras/condicion`.proto().parseURL()
            }).then(function (data1) {
                $("#select-careers-1").select2({
                    data: data1
                });

                $("#select-careers-1")
                    .on("change", function () {
                        datatable.applications.object.draw();
                    });
            });
        }
    };
    var datatable = {
        applications: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/ofertas-laborales/postulaciones/get`.proto().parseURL(),   
                data: function (data) {
                    delete data.columns;
                    //var obj = new Array();

                    //$('#select-careers-1 option:selected').each(function (i) {
                    //    obj.push($(this).val());
                    //});

                    data.id = $("#joboffer").val();
                    data.searchValue = $("#search").val();
                    data.startDate = $("#startDate").val();
                    data.endDate = $("#endDate").val();
                    data.careersv2 = JSON.stringify($("#select-careers-1").val());
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Alumno",
                        data: "name"
                    },
                    {
                        title: "Escuela",
                        data: "career"
                    },

                    {
                        title: "Ciclo",
                        data: "year"
                    },
                    {
                        title: "Empresa",
                        data: "company"
                    },
                    {
                        title: "Obs.",
                        orderable: false,
                        data: "meritType"
                    },
                    {
                        title: "CV",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            if (data.hascv) {
                                return `<a href="/documentos/${data.cv}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only" download><i class="la la-download"></i></a>`;
                            } else {
                                return `-`;
                            }

                        }
                    },
                    {
                        title: "Estado",
                        data: "status",
                        orderable: false
                    }
                ]
            }),
            init: function () {
                datatable.applications.object = $("#applications-table").DataTable(datatable.applications.options);
            }
        }
    };
    return {
        init: function () {
            inputs.init();
            select.init();
            datatable.applications.init();

        }
    };
}();

$(function () {
    InitApp.init();
});