var Calendar = function () {

    var datatable = {
        object: null,
        options: {
            data: {
                source: {
                    read: {
                        method: "GET",
                        url: `/admin/periodos/calendario/${$("#term").val()}/fecha/get`.proto().parseURL()
                    }
                }
            },
            columns: [
                {
                    field: "name",
                    title: "Descripción"
                },
                {
                    field: "date",
                    title: "Fecha"
                },
                //{
                //    field: "procedure",
                //    title: "Trámite"
                //}
            ]
        },
        init: function () {
            datatable.object = $(".m-datatable").mDatatable(datatable.options);
        },
        reload: function () {
            datatable.object.reload();
        }
    }

    return {
        init: function () {
            datatable.init();
        },
        reload: function () {
            datatable.reload();
        }
    }
}();

jQuery(document).ready(function () {
    Calendar.init();
});
