var index = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/transparencia/get".proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    //delete data.columns;
                    data.dateTime = $("#date").val();
                }
            },
            columns: [
                {
                    title: "FECHA",
                    data: "visitFormattedDate",
                    orderable : false
                },
                {
                    title: "VISITANTE",
                    data: "visitorInformation.externalUser.fullName",
                    orderable: false
                },
                {
                    title: "RUC COMPAÑIA",
                    data: "visitorInformation.companyRuc",
                    orderable: false
                },
                {
                    title: "MOTIVO",
                    data: "reason",
                    orderable: false
                },
                {
                    title: "DEPENDENCIA",
                    data: "dependency.name",
                    orderable: false
                },
                {
                    title: "EMPLEADO",
                    data: "userToVisit.fullName",
                    orderable: false
                },
                {
                    title: "HORA INGRESO",
                    data: "visitFormattedTime",
                    orderable: false
                }
            ],
            responsive: true,
            processing: true,
            serverSide: true
        },
        reload: function () {
            this.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#visits").DataTable(datatable.options);
        }
    };

    var datepicker = {
        init: function () {
            $("#date").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    };

    var events = {
        onChange: function () {
            $("#btn_search").click(function () {
                datatable.reload();
            });
        },
        init: function () {
            this.onChange();
        }
    };

    return {
        init: function () {
            datatable.init();
            datepicker.init();
            events.init();
        }
    };
}();

$(function () {
    index.init();
});

