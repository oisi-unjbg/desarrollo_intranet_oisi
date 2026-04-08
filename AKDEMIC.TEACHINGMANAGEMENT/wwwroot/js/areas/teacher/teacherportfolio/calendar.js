var index = function () {

    var datatable = {
        calendar: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: `/docente/portafolio/calendario/get-datatable`,
                    type: "GET",
                    dataSrc: "",
                },
                columns: [
                    {
                        data: "name",
                        orderable: false,
                        title: "Descripción"
                    },
                    {
                        data: "date",
                        orderable: false,
                        title: "Fecha"
                    },
                ]
            },
            reload: function () {
                datatable.calendar.object.ajax.reload();
            },
            init: function () {
                datatable.calendar.object = $("#calendar_datatable").DataTable(datatable.calendar.options);
            }
        },
        init: function () {
            datatable.calendar.init();
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
});