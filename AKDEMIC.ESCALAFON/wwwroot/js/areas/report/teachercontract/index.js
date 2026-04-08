var InitApp = function () {
    var datatable = {
        teachers: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/docentes-contratos-por-años/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                        data.year = $("#year").val();
                    }
                },
                pageLength: 30,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Fecha Inicio Contrato",
                        data: "beginDate"
                    },
                    {
                        title: "Fecha Fin Contrato",
                        data: "endDate"
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ]
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#data-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }

            },
        },
    };
    var events = {
        init: function () {
            $("#btn-search").on('click', function () {
                var year = parseInt("0");
                if ($("#year").val() == "" || $("#year").val() == "undefined") {
                    showToastrFail("Debe escribir una cantidad de años positiva mayor a 0");
                } else {
                    year = parseInt($("#year").val());
                    if (year < 0) {
                        showToastrFail("El valor minimo no puede ser menor a 0");
                        return false;
                    } else {
                        datatable.teachers.reload();
                    }
                }
            });
        }
    }
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.teachers.reload();
            });
        }
    };
    return {
        init: function () {
            search.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
})