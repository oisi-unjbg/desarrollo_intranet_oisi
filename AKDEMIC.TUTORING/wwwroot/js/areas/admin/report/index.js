var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/reportes/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.time = $("#time-filter").val();
                        data.career = $("#career-filter").val();
                        data.academicyear = $("#academicyear-filter").val();
                        data.search = $("#search").val().toUpperCase();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    { title: "Codigo", data: "code" },
                    { title: "Nombre", data: "name" },
                    { title: "Modalidad", data: "time" },
                    { title: "Plan", data: "plan" },
                    { title: "Curso", data: "course" },
                    { title: "Seccion", data: "section" },
                    { title: "Telefono", data: "phone" },
                    { title: "Correo", data: "email" },
                    { title: "Escuela Profesional", data: "career" }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/admin/reportes/get-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        time: $("#time-filter").val(),
                                        search: $("#search").val().toUpperCase(),
                                        career: $("#career-filter").val(),
                                        academicyear: $("#academicyear-filter").val(),
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                                //toastr.success("Archivo descargado satisfactoriamente", "Éxito");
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
                        text: 'PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/admin/reportes/get-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        time: $("#time-filter").val(),
                                        search: $("#search").val().toUpperCase(),
                                        career: $("#career-filter").val(),
                                        academicyear: $("#academicyear-filter").val(),
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                }).done(function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }).fail(function () {
                                });
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
        },
        init: function () {
            this.students.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            });
        }
    };

    var select = {
        init: function () {
            this.time.init();
            this.careers.init();
            this.academicyear.init();
        },
        time: {
            init: function () {
                $(".select2-time").select2();
                this.events();
            },
            events: function () {
                $(".select2-time").on('change', function () {
                    datatable.students.reload();
                });
            }
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/api/carreras/get3".proto().parseURL()
                }).done(function (result) {
                    $(".select2-career").select2({
                        data: result.items,
                    })
                });
            },
            events: function () {
                $(".select2-career").on('change', function () {
                    datatable.students.reload();
                });
            }
        },
        academicyear: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: `/api/alumnos/semestre/get`.proto().parseURL(),
                }).done(function (data) {
                    $("#academicyear-filter").select2({
                        placeholder: "Seleccione un ciclo",
                        data: data.items,
                        minimumResultsForSearch: -1
                    });
                });
            },
            events: function () {
                $("#academicyear-filter").on('change', function () {
                    datatable.students.reload();
                });
            }
        },
        //events: {
        //    onChange: function () {
        //        $("#select_terms").on('change', function () {
        //            datatable.reloadTable();
        //        });
        //    },
        //    init: function () {
        //        this.onChange();
        //        $("#exportAsPdf").on('click', function () {
        //            var url = "/admin/reporte_matriculados/getEnrolledByTermPDF?termId=" + $("#select_terms").val();

        //            window.open((url).proto().parseURL(), "_blank");
        //        });

        //        $("#exportAsExcel").on('click', function () {
        //            var url = "/admin/reporte_matriculados/getEnrolledByTermEXCEl?termId=" + $("#select_terms").val();

        //            window.open((url).proto().parseURL(), "_blank");
        //        });
        //    }
        //},
    }

    return {
        init: function () {
            datatable.init();
            search.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
});



