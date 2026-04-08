var Unit = function () {

    var unitDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        bFilter: false,
        order: [[1, 'asc']],
        //dom: 'Bfrtip',
        //buttons: [
        //    {
        //        text: 'Excel',
        //        action: function () {
        //            //var button = $(this)[0].node;
        //            //$(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
        //            $.fileDownload(`/admin/reportes/get-excel`.proto().parseURL(),
        //                {
        //                    httpMethod: 'GET',
        //                    data: {
        //                        time: $("#time-filter").val(),
        //                        search: $("#search").val().toUpperCase(),
        //                        career: $("#career-filter").val(),
        //                        academicyear: $("#academicyear-filter").val(),
        //                    },
        //                    successCallback: function () {
        //                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
        //                        //$(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
        //                    }
        //                }
        //            ).done(function () {
        //                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
        //                //$(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
        //            })
        //                .fail(function () {
        //                    toastr.error("Error al descargar el archivo", "Error");
        //                })
        //        }
        //    },
        //    {
        //        text: 'PDF',
        //        action: function () {
        //            //var $btn = $(this);
        //            //$btn.addLoader();
        //            $.fileDownload(`/admin/reportes/get-pdf`.proto().parseURL(),
        //                {
        //                    httpMethod: 'GET',
        //                    data: {
        //                        time: $("#time-filter").val(),
        //                        search: $("#search").val().toUpperCase(),
        //                        career: $("#career-filter").val(),
        //                        academicyear: $("#academicyear-filter").val(),
        //                    },
        //                    successCallback: function () {
        //                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
        //                    }
        //                })
        //                .always(function () {
        //                    // $btn.removeLoader();
        //                }).done(function () {
        //                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
        //                }).fail(function () {
        //                    toastr.error("No se pudo descargar el archivo", "Error");
        //                });
        //        }
        //    }
        //],
        ajax: {
            url: "/admin/reporte-unidades/get".proto().parseURL(),
            data: function (d) {
                delete d.columns;
                d.unit = $("#unit-filter").val();
                d.search = $("#search").val().toUpperCase();
            }
        },
        columns: [
            { title: "Codigo", data: "code" },
            { title: "Nombre", data: "name" },
            { title: "Unidad", data: "unit" },
            { title: "Atenciones", data: "attentd" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };
    var datatable = {
        init: function () {
            if (unitDatatable === null) {
                unitDatatable = $(".unit-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                unitDatatable.ajax.reload();
            }
        },
        initEvents: function () {

            unitDatatable.on("click", ".btn-detail", function () {
                var id = $(this).data("id");
                location.href = `/admin/reporte-unidades/${id}/detalle`.proto().parseURL();
            });
        }
    };


    var select2 = {
        init: function () {
            this.unit.init();
        },
        unit: {
            init: function () {
                $.ajax({
                    url: "/especialidades/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-unit")
                        .select2({
                            data: result.items,
                            dropdownParent: $(".select2-unit").closest(".modal-body")
                        });
                    $("#unit-filter")
                        .on("change", function () {
                            datatable.init();
                        }).select2({
                            data: result.items,
                            allowClear : true,
                            placeholder : "Seleccionar especialidad"
                        }).trigger("change");
                });
            }
        },
    }

    return {
        init: function () {
            search.init();
            select2.init();
        }
    }
}();

$(function () {
    Unit.init();
});