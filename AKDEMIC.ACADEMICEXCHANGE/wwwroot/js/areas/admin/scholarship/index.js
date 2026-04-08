var index = function () {
    var datatable = {
        object: null,
        options: getSimpleDataTableConfiguration({
            url: `/admin/becas/get`.proto().parseURL(),
            data: function (data) {
                data.program = $("#selectPrograms").val();
                data.date = $("#date").val();
                data.status = $("#selectStatus").val();
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            objects: {},
            columns: [
                {
                    data: "name",
                    title: "Nombre"
                },
                {
                    data: "careerName",
                    title: "Escuela Profesional"
                },
                {
                    data: "facultyName",
                    title: "Facultad"
                },
                {
                    data: null,
                    title: "Tipo",
                    render: function (row) {
                        return Constants.ScholarshipProgram[row.program].title;
                    }
                },
                {
                    data: "parsedStartDate",
                    title: "Fecha Inicio"
                },
                {
                    data: "target",
                    title: "Aplica para",
                    render: function (row) {
                        console.log(row);
                        var tpm = "";
                        if (row == 1) {
                            tpm = "Alumnos";
                        } else if (row == 2) {
                            tpm = "Docentes";
                        } else if (row == 3) {
                            tpm = "Administrativos";
                        }
                        else {
                            tpm = "-";
                        }
                        return tpm;
                    }
                },
                {
                    data: null,
                    title: "Estado",
                    render: function (row) {
                        return '<span class="m-badge ' + Constants.Status[row.status].class + ' m-badge--wide">' + Constants.Status[row.status].title + "</span>";
                    }
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tmp = "";
                        tmp += '<div class="dropdown ml-1"><a href="#" class="btn m-btn m-btn--hover-accent m-btn--icon m-btn--icon-only m-btn--pill" data-toggle="dropdown"><i class="la la-ellipsis-h"></i></a><div class="dropdown-menu dropdown-menu-right">';
                        tmp += `<a data-id=${row.id} title='Detalles' class="dropdown-item btn-view"  href="javascript:;"><i class="la la-eye"></i>Detalles</a>`;
                        tmp += `<a data-id=${row.id} title='Cuestionario' class="dropdown-item btn-questionnaire" href="javascript:;"><i class="la la-question-circle"></i>Cuestionario</a>`;
                        tmp += `<a data-id=${row.id} title='Galeria' class="dropdown-item btn-gallery"  href="javascript:;"><i class="la la-image"></i>Galería</a>`;
                        tmp += '</div>';
                        tmp += "<button data-id='" + row.id + "' title='Editar' class='ml-1 btn btn-primary btn-sm m-btn--icon btn-edit'><i class='la la-edit'></i></button>";
                        tmp += "<button data-id='" + row.id + "' title='Eliminar' class='ml-1 btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>";
                        return tmp;
                    }
                }
            ]
        }),
        events: {
            onDetail: function () {
                $("#scholarships-datatable").on("click", ".btn-view", function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/becas/detalles/${id}`;
                });
            },
            onSearch: function () {
                $("#search").doneTyping(function () {
                    datatable.reload();
                });
            },
            onQuestionnaire: function () {
                $("#scholarships-datatable").on("click", ".btn-questionnaire", function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/formulario/${id}/Editar`;
                });
            },
            onEdit: function () {
                $("#scholarships-datatable").on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/becas/editar/${id}`;
                });
            },
            onGallery: function () {
                $("#scholarships-datatable").on("click", '.btn-gallery', function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/galeria/${id}`.proto().parseURL();
                });
            },
            onDelete: function () {
                $("#scholarships-datatable").on("click", '.btn-delete', function () {
                    var id = $(this).data("id");
                    swal({
                        type: "warning",
                        title: "Eliminará la beca seleccionada.",
                        text: "¿Seguro que desea eliminarla?.",
                        confirmButtonText: "Aceptar",
                        showCancelButton: true,
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise(() => {
                                $.ajax({
                                    type: "POST",
                                    url: `/admin/becas/eliminar/${id}`.proto().parseURL()
                                })
                                    .done(function (data) {
                                        datatable.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "Beca eliminada satisfactoriamente.",
                                            confirmButtonText: "Aceptar"
                                        });
                                    })
                                    .fail(function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Aceptar",
                                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                        });
                                    });
                            });
                        }
                    });
                });
            },
            init: function () {
                this.onGallery();
                this.onQuestionnaire();
                this.onDetail();
                this.onEdit();
                this.onSearch();
                this.onDelete();
            }
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#scholarships-datatable").DataTable(datatable.options);
            datatable.events.init();
        }
    };

    var select2 = {
        program: {
            events: {
                onChange: function () {
                    $("#selectPrograms").on("change", function () {
                        datatable.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $("#selectPrograms").select2({
                    minimumResultsForSearch: -1,
                    placeholder: "Seleccionar programa..."
                });
                this.events.init();
            }
        },
        status: {
            events: {
                onChange: function () {
                    $("#selectStatus").on("change", function () {
                        datatable.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $("#selectStatus").select2({
                    placeholder: "Seleccionar estado...",
                    minimumResultsForSearch: -1
                });
                this.events.init();
            }
        },
        init: function () {
            select2.program.init();
            select2.status.init();
        }
    };

    var datepickers = {
        date: {
            events: {
                onChange: function () {
                    $("#date").on("change", function () {
                        datatable.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                $("#date").datepicker({
                    endDate: '+0d',
                    clearBtn: false,
                    orientation: "bottom",
                    format: _app.constants.formats.datetimepicker
                });
                this.events.init();
            }
        },
        init: function () {
            this.date.init();
        }
    };

    return {
        init: function () {
            datatable.init();
            datepickers.init();
            select2.init();
        }
    };
}();

$(function () {
    index.init();
})