var InitApp = function () {
    var datatable = {
        userSuggestion: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/sugerencias/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Titulo",
                        data: "title"
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Nombres",
                        data: "fullName"
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.userSuggestion.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.userSuggestion.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})