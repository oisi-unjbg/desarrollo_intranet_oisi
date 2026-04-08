var index = function () {

    var datatable = {
        object : null,
        options: {
            ajax: {
                url: "/reportes/docentes/destitucion-get".proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    data.searchValue = $("#search").val();
                }
            },
            columns: [
                {
                    title: "Usuario",
                    data : "username"
                },
                {
                    title: "Nombre Completo",
                    data : "fullName"
                },
                {
                    title: "DNI",
                    data : "dni"
                },
                {
                    title: "Carrera",
                    data : "career"
                }
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            events.init();
            datatable.init();
        }
    }
}();

$(() => {
    index.init();
});
