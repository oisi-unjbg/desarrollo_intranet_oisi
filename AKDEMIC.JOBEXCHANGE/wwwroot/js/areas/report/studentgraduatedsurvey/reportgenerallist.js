var InitApp = function () {
    var datatable = {
        general: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/encuesta-egresado/listado/general-datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#general-search").val();
                        data.termId = $("#tab_1 .select-terms").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "DNI",
                        data: "dni"
                    },
                    {
                        title: "Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Dirección",
                        data: "address"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Periodo de egreso",
                        data: "graduationTerm"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    }
                ],
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#general-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }

            }
        },
        employmentsituation: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/encuesta-egresado/listado/situacion-laboral-datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#employmentsituation-search").val();
                        data.termId = $("#tab_2 .select-terms").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "DNI",
                        data: "dni"
                    },
                    {
                        title: "Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Situación laboral",
                        data: "employmentSituation"
                    },
                    {
                        title: "Tipo de empresa",
                        data: "companyType"
                    },
                    {
                        title: "Nombre de empresa",
                        data: "companyName"
                    },
                    {
                        title: "Cargo",
                        data: "position"
                    },
                    {
                        title: "Fecha de inicio",
                        data: "startDate"
                    },
                    {
                        title: "Fecha de fin",
                        data: "endDate"
                    },
                    {
                        title: "Dirección de la empresa",
                        data: "companyAddress"
                    },
                    {
                        title: "Nombre del jefe",
                        data: "bossName"
                    }
                ],
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#employmentsituation-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }
            }
        },
    };

    var select = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/actual/get`.proto().parseURL()
                }).done(function (result) {
                    $("#tab_1 .select-terms").select2({
                        data: result.items,
                    });
                    $("#tab_2 .select-terms").select2({
                        data: result.items,
                    });

                    if (result.selected !== null) {
                        $("#tab_1 .select-terms").val(result.selected).trigger("change");
                        $("#tab_2 .select-terms").val(result.selected).trigger("change");
                    }
                });
            },
            events: function () {
                $("#tab_1 .select-terms").on('change', function () {
                    datatable.general.reload();
                })
                $("#tab_2 .select-terms").on('change', function () {
                    datatable.employmentsituation.reload();
                })
            }
        }
    };
    return {
        init: function () {
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})