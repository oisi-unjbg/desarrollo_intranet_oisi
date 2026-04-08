var resolutionUsers = function () {
    var datatable = {
        users: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/geograficos/usuarios".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search-resolution-users").val();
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
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Tipo Documento",
                        data: "documentType"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Estado Civil",
                        data: "civilStatus"
                    },
                    {
                        title: "Fech. Nacimiento",
                        data: "birthDate"
                    },
                    {
                        title: "País",
                        data: "country"
                    },
                    {
                        title: "Departamento",
                        data: "department"
                    },
                    {
                        title: "Provincia",
                        data: "province"
                    },
                    {
                        title: "Distrito",
                        data: "district"
                    },
                    {
                        title: "Dirección",
                        data: "address"
                    },
                    {
                        title: "Campus",
                        data: "campus"
                    },
                    {
                        title: "Pabellón",
                        data: "building"
                    },

                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#tbl-resolution-users").DataTable(this.options);
            },
        },
        init: function () {
            this.users.init();
        }
    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.users.reload();
            });
        }
    };





    var events = {
        init: function () {
            $("#btn-download-resolution-users").click(function () {
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/reportes/geograficos/usuarios/reporte".proto().parseURL(), {
                    httpMethod: "GET",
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
            events.init();
            inputs.init();
        }
    };

}();

$(function () {
    resolutionUsers.init();
});
