var newreport69 = function () {

    var datatable = {
        object: null,
        options: {
            serverSide: true,
            filter: false,
            lengthChange: false,
            ajax: {
                url: `/admin/indicadores/datatable-r65`.proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    data.search = $("#search").val();
                }
            },
            dom: 'Bfrtip',
            buttons: [
                'csv', 'excel', 'pdf'
            ],
            pageLength: 20,
            orderable: [],
            columns: [
                {
                    title: "Docente",
                    data: "fullName"
                },
                {
                    title: "Usuario",
                    data: "userName"
                },
                {
                    title: "DNI",
                    data: "dni"
                },
                {
                    title: "Email",
                    data: "email"
                },
                {
                    title: "Cantidad de Proyectos",
                    data: "count"
                }
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        events: {
            timing: 0,
            onSearch: function () {
                $("#search").keyup(function () {
                    clearTimeout(datatable.events.timing);
                    datatable.events.timing = setTimeout(function () {
                        datatable.reload();
                    }, 500);
                });
            },
            init: function () {
                this.onSearch();
            }
        },
        init: function () {
            this.events.init();
            datatable.object = $("#data-table").DataTable(datatable.options);
        }
    };
  
    return {
        init: function () {
            datatable.init();
        }
    };
}();

$(function () {
    newreport69.init();
})