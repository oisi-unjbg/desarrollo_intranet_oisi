var AssistanceTable = function () {


    var datatable;
    var formCreate;
    var formEdit;

    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `${location.pathname}/get`.proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "ind",
                title: "#",
                width: 20
            },
            {
                field: "fullName",
                title: "Alumno",
                width: 200
            },
            {
                field: "userName",
                title: "Código",
                width: 150
            },
            {
                field: "startDate",
                title: "Hora de Entrada",
                width: 120
            },
            {
                field: "",
                title: "Marcar Asistencia",
                sortable: false,
                filterable: false,
                template: function (row) {
                    return '<button data-id="' + row.userId + '" class="btn btn-info btn-sm m-btn m-btn--icon register"><span> Registrar </span></button>';
                }
            }
        ]
    };

    var exportExcel = function () {
        $(".btn-excel").on('click', function (e) {
            e.preventDefault();
            var $btn = $(this);
            $btn.addLoader();
            $.fileDownload(`${location.pathname}/exportar-excel`.proto().parseURL(), {
                httpMethod: 'GET', successCallback: function (url) {
                    $btn.removeLoader();
                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                },
                failCallback: function (responseHtml, url) {
                    $btn.removeLoader();
                    toastr.error("", "Error");
                }
            });
        });
    };


    var registerTeacherAssist = function (id) {
        $.ajax({
            url: `${location.pathname}/register/post`,
            type: "POST",
            data: {
                userId: id,
            },
            success: function () {
                datatable.reload();
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            },
            error: function () {
                toastr.error("Error al registrar la asitencia del alumno", _app.constants.toastr.title.error);
            }
        });
    };

    return {
        init: function () {
            datatable = $(".m-datatable").mDatatable(options);
            exportExcel();
            $(".m-datatable")
                .on("click", ".register", function () {
                    var id = $(this).data("id");
                    registerTeacherAssist(id);
                })
                .on("click", ".edit", function () {
                    var id = $(this).data("id");
                    loadTermData(id);
                });
        },
        reloadTable: function () {
            datatable.reload();
        }
    };
}();


jQuery(document).ready(function () {
    AssistanceTable.init();
});