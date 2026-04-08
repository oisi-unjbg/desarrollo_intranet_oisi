var InitApp = function () {
    var datatable = {
        teacherbirthday: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/profesores-honomastico/datatable/get`.proto().parseURL(),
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
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Fecha Cumpleaños",
                        data: "birthDate"
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#teacherbirthday-table").DataTable(this.options);
            },
        },

        teachercontract: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/profesores-contratos/datatable/get`.proto().parseURL(),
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
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Fecha Vencimiento",
                        data: "contractEndDate"
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#teachercontract-table").DataTable(this.options);
            },
        },


        teacherlicense: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/profesores-licencias/datatable/get`.proto().parseURL(),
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
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Fecha Vencimiento",
                        data: "licenseEndDate"
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#teacherlicense-table").DataTable(this.options);
            },
        },
        init: function () {
            this.teacherbirthday.init();
            this.teachercontract.init();
            this.teacherlicense.init();
        }
    };

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(function () {
    InitApp.init();
})


