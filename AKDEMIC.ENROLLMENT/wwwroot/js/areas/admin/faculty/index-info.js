const Datatable = function () {
    const id = "#faculty-datatable";
    let datatable;

    const options = {
        ajax: {
            url: "/admin/facultades/get".proto().parseURL(),
            type: "GET",
            dataType: "JSON",
            data: function (data) {
                delete data.columns;
                data.search = $("#search").val();
            }
        },
        serverSide: false,
        order: [[0, "asc"]],
        columns: [
            {
                title: "Código",
                data: "code"
            },
            {
                title: "Nombre",
                data: "name"
            },
            {
                title: "Res. decanal",
                orderable: false,
                data: "decanalResolutionNumber"
            },
            {
                title: "Res. rectoral",
                orderable: false,
                data: "rectoralResolutionNumber"
            }
        ],
        dom: 'Bfrtip',
        buttons: [
            {
                text: "Excel",
                action: function () {
                    var button = $(this)[0].node;
                    $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                    $.fileDownload(`/admin/facultades/facultades/excel`.proto().parseURL(), {
                        httpMethod: 'GET'
                    }).done(function () {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }).fail(function () {
                        toastr.error("Error al descargar el archivo", "Error");
                    }).always(function () {
                        $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                    });
                }
            },
            {
                text: "Pdf",
                action: function () {
                    var button = $(this)[0].node;
                    $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                    $.fileDownload(`/admin/facultades/facultades/pdf`.proto().parseURL(), {
                        httpMethod: 'GET'
                    }).done(function () {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }).fail(function () {
                        toastr.error("Error al descargar el archivo", "Error");
                    }).always(function () {
                        $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                    });
                }
            }
        ]
    };

    var loadDatatable = function () {
        $("#search").doneTyping(function () {
            datatable.ajax.reload();
        });
        datatable = $(id).DataTable(options);
    };

    return {
        init: function () {
            loadDatatable();
        },
        reload: function () {
            datatable.ajax.reload();
        }
    };
}();

$(function () {
    Datatable.init();
});