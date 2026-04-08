var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                ajax: {
                    url: "/admin/reportes/alumnos-matriculados/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.term = $("#term_select").val();
                        data.career = $("#career_select").val();
                        data.cycle = $("#cycle_select").val();
                        data.search = $("#search").val();
                    }
                },
                order: [[3, "asc"]],
                columns: [
                    {
                        data: "faculty",
                        width: "250px"
                    },
                    {
                        data: "career",
                        width: "250px"
                    },
                    {
                        data: "code",
                        width: "50px"
                    },
                    {
                        data: "name"
                    },
                    {
                        data: "academicYear"
                    },
                    {
                        data: "credits"
                    }
                ],
                dom: 'Bfrtip',
                bFilter: false,
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/admin/reportes/alumnos-matriculados/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        term: $("#term_select").val(),
                                        career: $("#career_select").val(),
                                        year: $("#cycle_select").val()
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                                console.log("entro");
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },
                    {
                        text: 'Generar Reporte PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/admin/reportes/alumnos-matriculados/reporte-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        careerId: $("#career_select").val(),
                                        studentAcademicYear: $("#cycle_select").val(),
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    }
                ]
            },
            init: function () {
                if (datatable.students.object === null) {
                    datatable.students.object = $("#students_table").DataTable(datatable.students.options);
                    //this.load();
                }
                else {
                    datatable.students.object.ajax.reload();
                }
            },
            load: function () {
                datatable.students.object.ajax.reload();
            }
        }
    };

    var select = {
        init: function () {
            select.term.init();
            select.academicyear.init();
        },
        term: {
            init: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $("#term_select").select2({
                        data: result.items
                    });
                    if (result.selected !== null) $("#term_select").val(result.selected).trigger("change.select2");
                    $("#term_select").on("change", function () {
                        select.careers.init();
                    }).trigger("change");
                });
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/api/carreras/get3".proto().parseURL()
                }).done(function (result) {
                    $("#career_select")
                        .select2({
                            data: result.items,
                            dropdownParent: $("#career_select").closest(".modal-body")
                        });
                    $("#career_select")
                        .on("change", function () {
                            datatable.students.init();
                        }).select2({
                            data: result.items
                        }).trigger("change");
                });
            }
        },
        academicyear: {
            init: function () {
                $("#cycle_select").prop("disabled", true);
                $.ajax({
                    url: `/api/alumnos/semestre/get`.proto().parseURL(),
                }).done(function (data) {
                    $("#cycle_select").prop("disabled", false);
                    $("#cycle_select").select2({
                        placeholder: "Seleccione un ciclo",
                        data: data.items,
                        minimumResultsForSearch: -1
                    });
                    $("#cycle_select")
                        .on("change", function () {
                            datatable.students.init();
                        }).select2({
                            data: data.items
                        });
                });
            }
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.load();
            });
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

jQuery(document).ready(function () {
    InitApp.init();
});