var detail = function () {

    var datatable = {
        requirement: {
            object: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: false,
                bInfo: false,
                ajax: {
                    url: (userProcedureRecordId == null || userProcedureRecordId == "") ? `${"/tramites/requisitos/tramites/usuarios/".proto().parseURL()}${userProcedureId}/get` : `${"/tramites/requisitos/tramites/usuarios/expedientes/".proto().parseURL()}${userProcedureRecordId}/get`,
                    method: 'GET',
                    dataSrc: "",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre del Requisito",
                        render: function (row) {
                            var template = "";

                            template += "<span class=\"name\">";
                            template += row;
                            template += "</span>";

                            return template;
                        }
                    },
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "cost",
                        title: "Costo",
                        render: function (row) {
                            var template = "";
                            if (row == null) {
                                template = "-";
                            }else{
                                template += "S/. ";
                                template += row.toFixed(2);
                            }
                            return template;
                        }
                    },
                    {
                        data: "hasUserProcedureRecordRequirement",
                        title: "Cumplido",
                        render: function (row) {
                            var template = "";

                            if (row.hasUserProcedureRecordRequirement) {
                                template += "Sí";
                            } else {
                                template += "No";
                            }

                            return template;
                        }
                    }
                ]
            },
            init: function () {
                datatable.requirement.object = $("#procedure-requirement-datatable-get").DataTable(datatable.requirement.options);
            }
        },
        derivations: {
            object: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: false,
                bInfo: false,
                ajax: {
                    url: `${"/tramites/usuarios/derivaciones/".proto().parseURL()}${userProcedureId}/get`,
                    method: 'GET',
                    dataSrc: "",
                },
                columns: [
                    {
                        data: "dependency.name",
                        title: "Nombre de la Dependencia"
                    }
                ]
            },
            init: function () {
                datatable.derivations.object = $("#user-procedure-derivation-datatable-get").DataTable(datatable.derivations.options);
            }
        },
        init: function () {
            datatable.requirement.init();
            datatable.derivations.init();
        }
    }

    return {
        init: function () {
            datatable.init();
        }
    }
}();

$(function () {
    detail.init();
});
