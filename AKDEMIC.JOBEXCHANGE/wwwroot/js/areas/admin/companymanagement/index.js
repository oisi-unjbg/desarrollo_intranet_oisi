var InitApp = function () {
    var datatable = {
        company: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/gestion-de-empresas/obtener-empresas".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre de la empresa",
                        data: "name"
                    },
                    {
                        title: "RUC",
                        data: "ruc"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            var editUrl = `/admin/gestion-de-empresas/editar/${data.id}`.proto().parseURL();
                            var jobOfferUrl = `/admin/gestion-de-empresas/${data.id}/ofertas-laborales`.proto().parseURL();

                            //Detail
                            template += `<a href="${editUrl}"  `;
                            template += "class='btn btn-brand ";
                            template += "m-btn btn-sm m-btn--icon btn-edit' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-edit'></i></a> ";

                            //Ofertas de trabajo
                            template += `<a href="${jobOfferUrl}"  `;
                            template += "class='btn btn-brand ";
                            template += "m-btn btn-sm m-btn--icon btn-jobOffer' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-eye'></i><span>Ofertas</span></span></a> ";
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.company.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.company.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})


