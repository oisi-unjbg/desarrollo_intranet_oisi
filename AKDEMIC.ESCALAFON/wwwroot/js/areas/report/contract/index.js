
var scaleReport = function () {

    var datatable = {
        users: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reportes/contratos/usuarios/datatable".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.dedicationId = $("#Dedication").val();
                        data.conditionId = $("#LaborCondition").val();
                    }
                },
                pageLength: 50,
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
                        data: null,
                        orderable: false,
                        render: function (data) {
                            return `<div class="table-options-section">
                                <button data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="${_app.sharedLocalizer.general.detail}"><i class="la la-eye"></i></button>
                            </div>`;
                        }
                    }
                ]
            },
            load: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on("click", ".btn-detail", function () {
                    var id = $(this).data("id");
                    location.href = `/reportes/contratos/usuario/${id}/detalle`.proto().parseURL();
                });
            }
        },
        init: function () {
            this.users.init();
        }
    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.users.load();
            });
        }
    };

    var select2 = {
        init: function () {
            this.dedication.init();
            this.condition.init();
        },
        dedication: {
            init: function () {
                $("#Dedication").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/dedicacion/get`.proto().parseURL()
                }).then(function (data) {
                    $("#Dedication").select2({
                        data: data
                    });
                });
            },
            events: function () {
                $("#Dedication").on("change", function () {
                    datatable.users.load();
                });
            }
        },
        condition: {
            init: function () {
                $("#LaborCondition").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/condiciones-laborales/get`.proto().parseURL()
                }).then(function (data) {
                    $("#LaborCondition").select2({
                        data: data
                    });
                });
            },
            events: function () {
                $("#LaborCondition").on("change", function () {
                    datatable.users.load();
                });
            }
        }
    }

    return {
        init: function () {
            select2.init();
            inputs.init();
            datatable.init();
        }
    };

}();

$(function () {
    scaleReport.init();
});
