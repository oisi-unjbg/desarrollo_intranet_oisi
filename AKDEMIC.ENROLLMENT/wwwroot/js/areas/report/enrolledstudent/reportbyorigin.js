var index = function() {

    //var datatable = {
    //    students: {
    //        object: null,
    //        options: {
    //            columnDefs: [
    //                { "orderable": false, "targets": [] }
    //            ],
    //            ajax: {
    //                url: "/reporte/matricula-alumnos/por-origen/get".proto().parseURL(),
    //                type: "GET",
    //                dataType: "JSON",
    //                data: function (data) {
    //                    delete data.columns;
    //                    data.termId = $("#term_select").val();
    //                    data.deparment = $("#department_select").val();
    //                    data.province = $("#province_select").val();
    //                    data.district = $("#district_select").val();
    //                    data.careersId = JSON.stringify($("#career_select").val());
    //                    //data.careerId = $("#career_select").val();
    //                }
    //            },
    //            order: [[1, "asc"]],
    //            columns: [
    //                {
    //                    data: "code",
    //                    width: "50px"
    //                },
    //                {
    //                    data: "name",
    //                    width: "250px"
    //                },
    //                {
    //                    data: "email",
    //                    width: "200px"
    //                },
    //                {
    //                    data: "career",
    //                    width: "200px"
    //                },
    //                {
    //                    data: "phoneNumber",
    //                    width: "50px"
    //                },
    //                {
    //                    data: "department",
    //                    width: "50px"
    //                },
    //                {
    //                    data: "province",
    //                    width: "50px"
    //                },
    //                {
    //                    data: "district",
    //                    width: "50px"
    //                }
    //            ],
    //            dom: 'Bfrtip',
    //            buttons: [
    //                {
    //                    text: 'Excel',
    //                    action: function () {
    //                        $.fileDownload(`/reporte/matricula-alumnos/por-origen/reporte-excel`.proto().parseURL(),
    //                            {
    //                                httpMethod: 'GET',
    //                                data: {
    //                                    termId: $("#term_select").val(),
    //                                    deparment: $("#department_select").val(),
    //                                    province: $("#province_select").val(),
    //                                    district: $("#district_select").val(),
    //                                    careerId: JSON.stringify($("#career_select").val())
    //                                },
    //                                successCallback: function () {
    //                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
    //                                }
    //                            }
    //                        ).done(function () {
    //                        })
    //                            .fail(function () {
    //                                toastr.error("Error al descargar el archivo", "Error");
    //                            })
    //                            .always(function () {
    //                            });
    //                    }
    //                },
    //                {
    //                    text: 'Generar Reporte PDF',
    //                    action: function () {
    //                        var button = $(this)[0].node;
    //                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
    //                        $.fileDownload(`/reporte/matricula-alumnos/por-origen/reporte-pdf`.proto().parseURL(),
    //                            {
    //                                httpMethod: 'GET',
    //                                data: {
    //                                    termId: $("#term_select").val(),
    //                                    deparment: $("#department_select").val(),
    //                                    province: $("#province_select").val(),
    //                                    district: $("#district_select").val(),
    //                                    careerId: JSON.stringify($("#career_select").val())
    //                                },
    //                                successCallback: function () {
    //                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
    //                                }
    //                            }
    //                        ).done(function () {
    //                            console.log("entro");
    //                        })
    //                            .fail(function () {
    //                                toastr.error("Error al descargar el archivo", "Error");
    //                            })
    //                            .always(function () {
    //                                $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
    //                            });
    //                    }
    //                }
    //            ]
    //        },
    //        init: function () {
    //            datatable.students.object = $("#students_table").DataTable(datatable.students.options);
    //        },
    //        load: function () {
    //            datatable.students.object.ajax.reload();
    //        }
    //    }
    //};


    var datatable = {
        students: {
            object: null,
            options: {
                dom: "<'top'i>rt<'bottom'lp><'clear'>",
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
                //drawCallback: function (settings) {
                //    var api = this.api();
                //    var rows = api.rows({ page: 'current' }).nodes();
                //    var last = null;

                //    api.column(1, { page: 'current' }).data().each(function (group, i) {
                //        if (last !== group) {
                //            $(rows).eq(i).before(
                //                '<tr class="group"><td colspan="12" style="text-align:left">' + group + '</td></tr>'
                //            );

                //            last = group;
                //        }
                //    });
                //},
                //columnDefs: [
                //    {
                //        visible: false,
                //        targets: 1
                //    }
                //],
            },
            init: function () {
                $("#btn-apply").addLoader();
                $.ajax({
                    url: `/reporte/matricula-alumnos/por-origen/get-datable`.proto().parseURL(),
                    data: {
                        termId: $("#term_select").val(),
                        deparment: $("#department_select").val(),
                        province: $("#province_select").val(),
                        district: $("#district_select").val(),
                        careersId: JSON.stringify($("#career_select").val()),
                    }
                }).done(function (result) {
                    $("#btn-apply").removeLoader();
                    $("#div-datatable").html(result);
                    $("#data-table").DataTable(datatable.students.options);
                });
            }
        },
        init: function () {
            datatable.students.init();
        }
    };
    var select = {
        load: function () {
            $.ajax({
                url: "/periodos/get"
            })
                .done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });
                    if (data.selected !== null) {
                        $("#term_select").val(data.selected);
                        $("#term_select").trigger("change.select2");
                    }
                    $("#print_pdf").attr("disabled", false);
                    //datatable.students.init();
                    $("#term_select").on("change", function () {
                       // datatable.students.load();
                    });
                })
        },
        init: function () {
            select.load();
        }
    };

    var loadCareersSelect = function () {
        var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
        $.ajax({
            type: 'GET',
            url: `/carreras/get`.proto().parseURL()
        }).done(function (data) {
            $("#career_select").select2({
                data: data.items
            });
            //$('#career_select').prepend(objectAll).val(_app.constants.guid.empty).trigger('change');
            $("#career_select").on("change", function () {
               // datatable.students.load();
            });
        });
    }
    var getDeparments = function () {
        var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
        $.ajax({
            type: 'GET',
            url: ('/departamentos/get').proto().parseURL()
        }).done(function (data) {
            $("#department_select").select2({
                data: data.items
            });
            $('#department_select').prepend(objectAll).val(_app.constants.guid.empty).trigger('change');
            $("#department_select").on("change", function () {
                //datatable.students.load();
            });
        });
    }
    var getProvinces = function () {
        var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
        $("#department_select").on('change', function () {
            var Id = $(this).val();
            if (Id === _app.constants.guid.empty) {
                $("#province_select").empty();
                $("#province_select").prepend(objectAll);
                $("#province_select").select2().trigger('change');
            } else {
                $.ajax({
                    type: 'GET',
                    url: ('/departamentos/' + Id + '/provincias/get').proto().parseURL()
                }).done(function (data) {
                    //$("#province_select").empty();
                    $("#province_select").select2({
                        data: data.items
                    }).trigger('change');
                    $("#province_select").on("change", function () {
                      //  datatable.students.load();
                    });
                });
            }
        });
    }
    var getDistricts = function () {
        var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
        $("#province_select").on('change', function () {
            var Id = $(this).val();
            var IdDepartamento = $("#department_select").val();
            if (IdDepartamento === _app.constants.guid.empty) {
                $("#district_select").empty();
                $("#district_select").prepend(objectAll);
                $("#district_select").select2().trigger('change');
            } else {
                $.ajax({
                    type: 'GET',
                    url: ('/departamentos/' + IdDepartamento + '/provincias/' + Id + '/distritos/get').proto().parseURL()
                }).done(function (data) {
                    //$("#district_select").empty();
                    $("#district_select").select2({
                        data: data.items
                    });
                    $("#district_select").on("change", function () {
                      //  datatable.students.load();
                    });
                });
            }
        });
    }

    var events = {

        onPrintPdf: function () {

            $("#btn-apply").on('click', function () {
                var termId = $("#term_select").val();
                if (termId == null) {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                    return;
                } else {
                    datatable.init();
                }
            });

            $("#print_pdf").on("click", function () {
                var termId = $("#term_select").val();
                var url = `/reporte/matricula-alumnos/por-origen/pdf?termId=${termId}`;
                window.open(url, "_blank");
            })
            $("#print_pdf2").on("click", function () {
                var termId = $("#term_select").val();
                var department = $("#department_select").val();
                var province = $("#province_select").val();
                var district = $("#district_select").val();
                var careers = JSON.stringify($("#career_select").val());
                if (termId != null) {
                    $(this).addLoader();
                    var url = "/reporte/matricula-alumnos/por-origen/reporte-pdf-datatable?termId=" + termId + "&deparment=" + department + "&province=" + province + "&district=" + district + "&careerId=" + careers;

                    window.open((url).proto().parseURL(), "_blank");
                    $(this).removeLoader();
                } else {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                }
            })
        },
        init: function () {
            this.onPrintPdf();
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
            loadCareersSelect();
            getDeparments();
            getProvinces();
            getDistricts();
        }
    }
}();

$(() => {
    index.init();
})