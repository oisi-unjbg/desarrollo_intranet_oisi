var HomeManagement = function () {
    var datatable = {
        jobOffer: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/home/ofertas-trabajo/datatable/get`,
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 5,
                orderable: [],
                columns: [
                    {
                        title: "Puesto",
                        data: "position"
                    },
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Empresa",
                        data: "companyName"
                    },
                    {
                        title: "Fecha Inicio",
                        data: "startDate"
                    },
                    {
                        title: "Fecha Fin",
                        data: "endDate"
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#jobOffer-table").DataTable(this.options);
            },
        },
        userLogin: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/home/ultima-actividad-estudiantes/datatable/get`,
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 5,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "code"
                    },
                    {
                        title: "Nombre Completo",
                        data: "name"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Último Acceso",
                        data: "lastLoginStr"
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#userLogin-table").DataTable(this.options);
            },
        },
        companyRequest: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/home/solicitudes-empresa/datatable/get`,
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                    }
                },
                pageLength: 5,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Empresa",
                        data: "fullName"
                    },
                    {
                        title: "RUC",
                        data: "ruc"
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#companyRequest-table").DataTable(this.options);
            },
        },
        init: function () {
            this.jobOffer.init();
            this.userLogin.init();
            this.companyRequest.init();
        }
    };
    var home = {
        init: function () {
            $(".btn-download").on('click', function () {
                var $btn = $(this);
                var id = $btn.data('id');
                window.open(`/descargar-comunicado/pdf/${id}`.proto().parseURL(), '_blank');
            });
        }
    };
    return {
        init: function () {
            home.init();
            datatable.init();
        }
    }
}();

$(function () {
    HomeManagement.init();
});