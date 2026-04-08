var LaborUsersApp = function () {
    var datatable = {
        laborUsers: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/laborales/usuarios".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search-users").val();
                    }
                },
                pageLength: 25,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "DNI",
                        data: "dni"
                    },
                    {
                        title: "Fecha de ingreso",
                        data: "entryDate"
                    },
                    {
                        title: "Régimen Laboral",
                        data: "laborRegime"
                    },
                    {
                        title: "Sistema de Pensión",
                        data: "retirementSystem",
                        orderable: false
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#users-table").DataTable(this.options);
            },
        },
        init: function () {
            this.laborUsers.init();
        }
    };


    var search = {
        init: function () {
            $("#search-users").doneTyping(function () {
                datatable.laborUsers.reload();
            });
        }
    };

    var events = {
        init: function () {
            $("#btn-download-users").click(function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/reportes/laborales/usuarios/reporte".proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        search: $("#search-users").val()
                    },
                    successCallback: function () {
                        $btn.removeLoader();
                        showToastrSuccess();
                    },
                    failCallback: function () {
                        showToastrFail();
                    }
                });
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
            events.init();
        }
    }
}();

$(function () {
    LaborUsersApp.init();
})


