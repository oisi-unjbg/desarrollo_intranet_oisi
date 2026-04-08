var InitApp = function () {
    var datatable = {
        requests: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/matricula-extemporanea/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                columns: [
                    {
                        data: "term",
                        title: "Periodo Académico",
                    },
                    {
                        data: "code",
                        title: "Código",
                        width: 150
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "date",
                        title: "F. Solicitud"
                    },
                    //{
                    //    field: "options",
                    //    title: "Opciones",
                    //    sortable: false,
                    //    filterable: false,
                    //    template: function (row) {
                    //        var editUrl = `/admin/periodos/editar/${row.id}`.proto().parseURL();
                    //        var detailUrl = `/admin/periodos/detalle/${row.id}`.proto().parseURL();

                    //        if (row.state === "Inactivo") {
                    //            return `<a href="${editUrl}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a>` +
                    //                ' <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="' + row.id + '"><i class="la la-trash"></i></button>';

                    //        }

                    //        if (row.state === "Activo") {
                    //            return `<a href="${editUrl}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Editar </span></span></a>`;
                    //        }

                    //        return `<a href="${detailUrl}" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-calendar"></i><span> Detalle </span></span></a>`;
                    //    }
                    //}
                ]
            },
            init: function () {
                datatable.requests.object = $("#enrollment-reservation-datatable-get").DataTable(datatable.requests.options);
            }
        }
    };

    return {
        init: function () {
            datatable.requests.init();
        }
    };
}();

$(function () {
    InitApp.init();
});