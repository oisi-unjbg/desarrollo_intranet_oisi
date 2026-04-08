var index = function () {

    var datatable = {
        career: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/acreditaciones-carreras/get-carreras",
                    type: "GET",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                        data.withAcreditationsActive = $("#acreditationsActive").is(":checked");
                    }
                },
                columns: [
                    {
                        data: "code",
                        title : "Código"
                    },
                    {
                        data: "name",
                        title : "Escuela Profesional"
                    },
                    {
                        data: "faculty",
                        title : "Facultad"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            return `<a href="/admin/acreditaciones-carreras/${row.id}/acreditaciones" class="btn btn-primary btn-sm m-btn m-btn m-btn--icon"><span><i class="la la-info-circle"></i><span>Detalle</span></span></a>`;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.career.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.career.reload();
            });
        },
        onChangeAcreditations: function() {
            $("#acreditationsActive").on("change", function () {
                datatable.career.reload();
            });
        },
        init: function () {
            this.onSearch();
            this.onChangeAcreditations();
        }
    };

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    };
}();

$(() => {
    index.init();
});
