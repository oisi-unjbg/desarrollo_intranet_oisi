var InitApp = function () {

    var datatable = {
        requests: {
            object: null,
            options: {
                ajax: {
                    url: "/reporte/cursos-dirigidos/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;

                        data.search = $("#search").val();
                        data.termId = $("#termId").val();
                        data.careerId = $('#careerId').val();
                        data.facultyId = $('#facultyId').val();
                        data.courseId = $('#courseId').val();
                    }
                },
                columns: [
                    {
                        data: "course",
                        title: "Curso",
                        orderable: false
                    },
                    {
                        data: "term",
                        title: "Periodo",
                        orderable: false
                    },
                    {
                        data: "code",
                        title: "Código",
                        orderable: false
                    },
                    {
                        data: "course",
                        title: "Curso",
                        orderable: true
                    },
                    {
                        data: "name",
                        title: "Estudiante",
                        orderable: false
                    },
                    {
                        data: "teacher",
                        title: "Docente",
                        orderable: false
                    },
                    //{
                    //    data: "date",
                    //    title: "F. Solicitud",
                    //    orderable: false
                    //},
                    //{
                    //    data: "status",
                    //    title: "Estado",
                    //    orderable: false,
                    //    render: function (data) {
                    //        var status = {
                    //            1: { "title": "Pendiente", "class": " m-badge--metal" },
                    //            2: { "title": "Aprobado", "class": " m-badge--success" },
                    //            3: { "title": "Desaprobado", "class": " m-badge--danger" }
                    //        };
                    //        return '<span class="m-badge ' + status[data].class + ' m-badge--wide">' + status[data].title + "</span>";
                    //    }
                    //},
                ],
                rowGrop: {
                    dataSrc: ['course']
                },
                columnDefs: [
                    {
                        visible: false,
                        targets: [0]
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            $.fileDownload(`/reporte/cursos-dirigidos/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#termId").val(),
                                        careerId: $('#careerId').val(),
                                        facultyId: $('#facultyId').val(),
                                        courseId: $('#courseId').val(),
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
                                });
                        }
                    },
                    {
                        text: 'Reporte Detallado PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/cursos-dirigidos/reporte-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#termId").val(),
                                        careerId: $('#careerId').val(),
                                        facultyId: $('#facultyId').val(),
                                        courseId: $('#courseId').val(),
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
                        text: 'Reporte Matriculados PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/reporte/cursos-dirigidos/reporte-resumen-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#termId").val(),
                                        careerId: $('#careerId').val(),
                                        facultyId: $('#facultyId').val(),
                                        courseId: $('#courseId').val(),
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
                    }],
            },
            init: function () {

            },
            reload: function () {
                if (datatable.requests.object == undefined || datatable.requests.object == null) {
                    datatable.requests.object = $("#data-table").DataTable(this.options);
                } else {
                    datatable.requests.object.ajax.reload();
                }
            }
        }
    };
    var selects = {
        term: {
            load: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                })
                    .done(function (data) {
                        $("#termId").select2({
                            placeholder: "Seleccione una periodo académico",
                            data: data.items,
                        });
                        $("#termId").val(data.selected).trigger("change");
                    });
            },
            init: function () {
                this.load();
                this.onChange();
            },
            onChange: function () {
                $("#termId").on("change", function () {
                    var id = $(this).val();
                    selects.course.load($("#careerId").val(), id);
                });
            }
        },
        faculty: {
            load: function(){
                $.ajax({
                    url: `/facultades/get`.proto().parseURL()
                })
                    .done(function (data) {
                        data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                        $("#facultyId").select2({
                            placeholder: "Seleccione una facultad",
                            data: data.items
                        });
                    });
            },
            onChange: function () {
                $("#facultyId").on("change", function () {
                    var id = $(this).val();
                    selects.academicProgram.load(id);
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        academicProgram: {
            load: function (facultyId) {
                $("#careerId").empty();
                $("#courseId").empty();
                    $.ajax({
                        url: `/facultades/${facultyId}/carreras/get`.proto().parseURL()
                    })
                        .done(function (data) {
                            data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                            $("#careerId").select2({
                                placeholder: "Seleccione una escuela",
                                data: data.items,
                                disabled: false
                            });
                        });
            },
            onChange: function () {
                $("#careerId").on("change", function () {
                    var id = $(this).val();
                    selects.course.load(id, $("#termId").val());
                });
            },
            init: function () {
                $("#careerId").select2({
                    placeholder: "Seleccione una escuela",
                    disabled: true
                });
                this.onChange();
            }
        },
        course: {
            load: function (careerId, termid) {
                $("#courseId").empty();
                $.ajax({
                    url: `/carreras/${careerId}/cursos-dirigidos/get?termId=${termid}`.proto().parseURL()
                })
                .done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todos" });
                    $("#courseId").select2({
                        placeholder: "Seleccione un Curso",
                        data: data.items,
                        disabled: false
                    });
                });
            },
            init: function () {
                $("#courseId").select2({
                    placeholder: "Seleccione un Curso",
                    disabled: true,
                });
            }
        },
        init: function () {
            selects.term.init();
            selects.faculty.init();
            selects.academicProgram.init();
            selects.course.init();
        }
    }

    var events = {
        onSearch: function () {
            $(".btn-search").on("click", function () {
                datatable.requests.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            selects.init();
            //datatable.requests.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});