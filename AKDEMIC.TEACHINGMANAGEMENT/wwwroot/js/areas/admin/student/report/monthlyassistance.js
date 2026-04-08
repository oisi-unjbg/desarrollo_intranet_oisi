var TermTable = function () {
    var datatable;
    var formCreate;
    var formEdit;
    var options = {
        language: {
            "sProcessing": "<div class='m-blockui' style='display: inline; background: none; box-shadow: none;'><span>Cargando...</span><span><div class='m-loader  m-loader--brand m-loader--lg'></div></span></div>",
            "sLengthMenu": "Mostrar _MENU_ registros",
            "sZeroRecords": "No se encontraron resultados",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando _START_ - _END_ de _TOTAL_ registros",
            "sInfoEmpty": "Mostrando 0 - 0 de 0 registros",
            "sInfoFiltered": "(filtrado de _MAX_ registros)",
            "sInfoPostFix": "",
            "sSearch": "Buscar:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "<i class='la la-angle-double-left'></i>",
                "sLast": "<i class='la la-angle-double-right'></i>",
                "sNext": "<i class='la la-angle-right'></i>",
                "sPrevious": "<i class='la la-angle-left'></i>"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        lengthMenu: [10, 25, 50],
        lengthChange: false,
        orderMulti: false,
        pagingType: "full_numbers",
        processing: true,
        responsive: true,
        serverSide: false,
        info: false,
        order: [],
        searching: false,
        ordering: false,
        filter: false,
        pageLength: 20,
        paging: true,
    };

    var select2 = {
        init: function () {
            this.teachers.init();
        },
        teachers: {
            init: function () {
                $.ajax({
                    url: `/profesores/get`.proto().parseURL()
                }).done(function (result) {
                    $("#teachers-select").select2({
                        placeholder: "Todos",
                        data: result.items,
                        allowClear: true
                    });
                    select2.teachers.events();
                });
            },
            events: function () {
                $("#teachers-select").on("change", function () {
                   partialtable.init();
                });
            }
        },
    };
    var exportExcel = function () {
        $("#startSearchDate").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: "mm-yyyy",
            startView: "months", 
            minViewMode: "months"
        }).on("changeDate", function (e) {           
            partialtable.init();
        });
        $(".btn-excel").on('click', function (e) {
            e.preventDefault();
            var $btn = $(this);
            $btn.addLoader();
            $.fileDownload(`/admin/reportes/asistencia-mensual/exportar-excel?teacherId=${$("#teachers-select").val()}&startDate=${$("#startSearchDate").val()}&search=${$("#search").val()}`.proto().parseURL(), {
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
        $(".btn-pdf").on('click', function (e) {
            e.preventDefault();
            var $btn = $(this);
            $btn.addLoader();
            $.fileDownload(`/admin/reportes/asistencia-mensual/exportar-pdf?teacherId=${$("#teachers-select").val()}&startDate=${$("#startSearchDate").val()}&search=${$("#search").val()}`.proto().parseURL(), {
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
    partialtable = {
        init: function () {
            mApp.block("#div-datatable", { type: "loader", message: "Cargando..." });
           
            $.ajax({
                url: "/admin/reportes/asistencia-mensual/get".proto().parseURL(),
                data: {
                    teacherId :$("#teachers-select").val(),
                    startDate: $("#startSearchDate").val(),
                    search : $("#search").val(),
                }
            }).done(function (result) {
                $("#div-datatable").html(result);
                $("#data-table").DataTable(options);
                //$("#btn-apply").removeLoader();
                mApp.unblock();
            });
        },
        //$("#btn-apply").addLoader();
    };

    return {
        init: function () {
            //datatable = $("#data-table").DataTable(options);
            select2.init();
            exportExcel();
            partialtable.init();
        },
        reloadTable: function () {
            datatable.ajax.reload();
        }
    };
}();


jQuery(document).ready(function () {
    TermTable.init();
});