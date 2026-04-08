var index = function () {
    var datatable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/convenios/get`.proto().parseURL(),
            data: function (data) {
                data.careerId = ($("#selectCarrer").val() == "") ? _app.constants.guid.empty : $("#selectCarrer").val();
                data.facultyId = ($("#selectFaculty").val() == "") ? _app.constants.guid.empty : $("#selectFaculty").val();
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            objects: {},
            columns: [
                {
                    data: null,
                    title: "Número Resolución",
                    render: function (row) {
                        var str = row.academicAgreement.resolutionNumber + "";
                        var pad = "000000";
                        var ans = pad.substring(0, pad.length - str.length) + str;
                        return ans;
                    }
                },
                {
                    data: null,
                    title: "Tipo",
                    render: function (row) {
                        var status = private.AgreementType;
                        return status[row.academicAgreement.type].title;
                    }
                },
                {
                    data: "academicAgreement.name",
                    title: "Nombre"
                },
                {
                    data: "academicAgreement.career.name",
                    title: "Carrera"
                },
                {
                    data: "formattedPublicationDate",
                    title: "Fecha Publicación"
                },
                {
                    data: null,
                    title: "Opciones",
                    sortable: false,
                    filterable: false,
                    render: function (row) {
                        var result = "";
                        result += AddDetailsButton(row.academicAgreement.id);
                        return result;
                    }
                },
            ]
        }),
        reload: function () {
            datatable.object.ajax.reload();
        },
        events: {
            onSearch: function () {
                $("#search").doneTyping(function () {
                    datatable.reload();
                });
            },
            onViewDetails: function () {
                $("#agreement-datatable").on("click", '.btn-details-standard', function () {
                    var id = $(this).data("id");
                    window.location.href = `/convenios/detalles/${id}`.proto().parseURL();
                });
            },
            init: function () {
                this.onSearch();
                this.onViewDetails();
            }
        },
        init: function () {
            datatable.events.init();
            datatable.object = $("#agreement-datatable").DataTable(datatable.options);
        }
    };


    var select2 = {
        career: {
            events: {
                onChange: function () {
                    $("#selectCarrer").change(function () {
                        datatable.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $.ajax({
                    url: (`/general/getCarrers`).proto().parseURL()
                }).done(function (data) {
                    $("#selectCarrer").select2({
                        data: data.items,
                        minimumResultsForSearch: -1,
                        placeholder: "Seleccione un carrera"
                    });
                });
            }
        },
        init: function () {
            this.career.init();
        }
    };

    var private = {
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            objects: {}
        },
        ExchangeAgreementStatus: {
            "1": { "title": "Vigente", "class": " m-badge--success" },
            "2": { "title": "Pendiente", "class": " m-badge--info" },
            "3": { "title": "Próximo a vencer", "class": " m-badge--warning" },
            "4": { "title": "Vencido", "class": " m-badge--danger" },
        },
        AgreementType: {
            "1": { "title": "Beca", "class": " m-badge--success" },
            "2": { "title": "Convenio", "class": " m-badge--info" },
        }
    };

    return {
        init: function () {
            datatable.init();
            select2.init();
        }
    };
}();

$(function () {
    index.init();
});